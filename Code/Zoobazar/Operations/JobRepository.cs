using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZooBazaar.Model__Business_layer_.Jobs;
using ZooBazaar.Model__Business_layer_.Users;
using ZooBazaar.Operations;

namespace ZooBazaar.Operations__Persistance_layer_
{
    public class JobRepository
    {
        public List<Job> GetJobs()
        {
            List<Job> jobs = new List<Job>();
            using(SqlConnection conn = DatabaseConnection.CreateConnection())
            {
                string sql = "SELECT * FROM Tasks";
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
                    job.Location = dr.GetString("Location");
                    job.Status = dr.GetString("Status");
                    jobs.Add(job);
                }
            }
            return jobs;
        }

        public void AddJob(DateTime startDate, DateTime endDate, Employee assignedTo, string location, string name, string description, string status)
        {
            using(SqlConnection conn =DatabaseConnection.CreateConnection())
            {
                string sql = "INSERT INTO Tasks(StartDate, EndDate, AssignedTo, Location, Name, Description, Status) VALUES(@StartDate, @EndDate, @AssignedTo, @Name, @Description, @Status)";
                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("StartDate", startDate);
                cmd.Parameters.AddWithValue("EndDate", endDate);
                cmd.Parameters.AddWithValue("AssignedTo", assignedTo);
                cmd.Parameters.AddWithValue("Location", location);
                cmd.Parameters.AddWithValue("Name", name);
                cmd.Parameters.AddWithValue("Description", description);
                cmd.Parameters.AddWithValue("Status", status);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public void EditJob(Job job)
        {
            using (SqlConnection conn = DatabaseConnection.CreateConnection())
            {
                string sql = "UPDATE Tasks SET StartDate=@StartDate, EndDate=@EndDate, AssignedTo=@AssignedTo, Location=@Location, Name=@Name, Description=@Description, Status=@Status WHERE Id=@Id";
                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("Id", job.Id);
                cmd.Parameters.AddWithValue("StartDate", job.StartDate);
                cmd.Parameters.AddWithValue("EndDate", job.EndDate);
                cmd.Parameters.AddWithValue("AssignedTo", job.Assignee);
                cmd.Parameters.AddWithValue("Location", job.Location);
                cmd.Parameters.AddWithValue("Name", job.Name);
                cmd.Parameters.AddWithValue("Description", job.Description);
                cmd.Parameters.AddWithValue("Status", job.Status);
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
    }
}
