using System.Data;
using System.Data.SqlClient;
using System.Text;
using ZooBazaar.ModelBusinesslayer.Animals;
using ZooBazaar.ModelBusinesslayer.Jobs;
using ZooBazaar.ModelBusinesslayer.Users;
using ZooBazaar.Operations;

namespace ZooBazaar.OperationsPersistancelayer
{
    public class JobRepository
    {
        private int effectedRows;

        public List<Job> GetAllJobs()
        {
            EmployeeManager employeeManager = new EmployeeManager();
            List<Employee> employees = employeeManager.GetEmployees();
            AnimalManager animalManager = new AnimalManager();
            List<Animal> animals = animalManager.GetAnimals();
            List<Job> jobs = new List<Job>();
            using(SqlConnection conn = DatabaseConnection.CreateConnection())
            {
                string sql = "SELECT * FROM Tasks WHERE Assignee IS NOT NULL AND Animal IS NOT NULL ORDER BY 'Priority'";
                SqlCommand cmd = new SqlCommand(sql, conn);
                conn.Open();

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    Job job= new Job();
                    job.Id = dr.GetInt32("Id");
                    job.StartDate = dr.GetDateTime("StartDate");
                    job.EndDate = dr.GetDateTime("EndDate");
                    job.Name = dr.GetString("Name");
                    job.Description = dr.GetString("Description");
                    job.Status = dr.GetString("Status");
                    job.Priority =dr.IsDBNull("Priority") ? "" : dr.GetString("Priority");

                    foreach (Employee employee in employees)
                    {

                        if (employee.Id == dr.GetInt32("Assignee"))
                        {
                            job.Assignee = employee;
                        }
                        
                    }

                    foreach (Animal animal in animals)
                    {
                        if (animal.tag == dr.GetString("Animal"))
                        {
                            job.Animal = animal;
                        }
                    }

                    jobs.Add(job);
                }
            }
            return jobs;
        }

        public List<Job> GetUnclaimedJobs()
        {
            AnimalManager animalManager = new AnimalManager();
            List<Animal> animals = animalManager.GetAnimals();
            List<Job> jobs = new List<Job>();
            using (SqlConnection conn = DatabaseConnection.CreateConnection())
            {
                string sql = "SELECT * FROM Tasks WHERE Status = 'UNASSIGNED' ORDER BY 'Priority'";
                SqlCommand cmd = new SqlCommand(sql, conn);
                conn.Open();

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    Job job = new Job();
                    job.Id = dr.GetInt32("Id");
                    job.StartDate = dr.GetDateTime("StartDate");
                    job.EndDate = dr.GetDateTime("EndDate");
                    job.Name = dr.GetString("Name");
                    job.Description = dr.GetString("Description");
                    job.Status = dr.GetString("Status");
                    job.Priority = dr.IsDBNull("Priority") ? "" : dr.GetString("Priority");

                    //foreach (Animal animal in animals)
                    //{
                    //    if (animal.tag == dr.GetString("Animal"))
                    //    {
                    //        job.Animal = animal;
                    //    }
                    //}

                    jobs.Add(job);
                }
            }
            return jobs;
        }

        public bool AddJob(DateTime startDate, DateTime endDate, string name, string description, string status, string domain, string priority)
        {
            using(SqlConnection conn =DatabaseConnection.CreateConnection())
            {

                string sql = "INSERT INTO Tasks(StartDate, EndDate, Name, Description, Status, Domain, Priority) VALUES(@StartDate, @EndDate, @Name, @Description, @Status, @Domain, @Priority)";
                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("StartDate", startDate);
                cmd.Parameters.AddWithValue("EndDate", endDate);
                cmd.Parameters.AddWithValue("Name", name);
                cmd.Parameters.AddWithValue("Description", description);
                cmd.Parameters.AddWithValue("Status", status);
				cmd.Parameters.AddWithValue("Domain", domain);
				cmd.Parameters.AddWithValue("Priority", priority);
				conn.Open();
                effectedRows = cmd.ExecuteNonQuery();                      
            }
            if(effectedRows == 0)
            {
                return false;
            }
            else
            {
                return true;
            }
        }
        public void EditJob(DateTime startDate, DateTime endDate, Employee assignedTo, Animal animal, string name, string description, string status, string jobName, int interval/* string priority*/)
        {
            using (SqlConnection conn = DatabaseConnection.CreateConnection())
            {
                string sql = "UPDATE Tasks SET StartDate=@StartDate, EndDate=@EndDate, Assignee=@Assignee, Name=@Name, Description=@Description, Status=@Status, Animal=@Animal, @TimeIntervalDays=@Interval WHERE Name=@jobName";
                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("jobName", jobName);
                cmd.Parameters.AddWithValue("StartDate", startDate);
                cmd.Parameters.AddWithValue("EndDate", endDate);
                cmd.Parameters.AddWithValue("Assignee", assignedTo);
                cmd.Parameters.AddWithValue("Animal", animal.tag);
                cmd.Parameters.AddWithValue("Name", name);
                cmd.Parameters.AddWithValue("Description", description);
                cmd.Parameters.AddWithValue("Status", status);
                cmd.Parameters.AddWithValue("Interval", interval);
                //cmd.Parameters.AddWithValue("Priority", priority);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteJob(Job job)
        {
            using(SqlConnection conn= DatabaseConnection.CreateConnection())
            {
                string sql = "DELETE FROM Tasks WHERE Id=Id";
                SqlCommand cmd= new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("Id", job.Id);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void EditStatus(Job job)
        {
            using (SqlConnection conn = DatabaseConnection.CreateConnection())
            {
                string sql = "UPDATE Tasks SET Status=@Status WHERE Id=@ID";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("ID", job.Id);
                cmd.Parameters.AddWithValue("Status", job.Status);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }   
        
        public void EditDate(Job job)
        {
            using (SqlConnection conn = DatabaseConnection.CreateConnection())
            {
                string sql = "UPDATE Tasks SET StartDate=@StartDate, EndDate=@EndDate WHERE Id=@ID";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("ID", job.Id);
                cmd.Parameters.AddWithValue("StartDate", job.StartDate);
                cmd.Parameters.AddWithValue("EndDate", job.EndDate);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
