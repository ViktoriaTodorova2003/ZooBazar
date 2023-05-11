using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using ZooBazaar.ModelBusinesslayer.Animals;
using ZooBazaar.ModelBusinesslayer.Jobs;
using ZooBazaar.ModelBusinesslayer.Users;
using ZooBazaar.Operations;
//using ZooBazaar.UserControls;
//using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace ZooBazaar.OperationsPersistancelayer
{
    internal class AnimalRepository
    {

        public List<Animal> GetAnimals()
        {
            List<Animal> animals = new List<Animal>();
            using (SqlConnection conn = DatabaseConnection.CreateConnection())
            {
                string sql = "SELECT * FROM Animal";
                SqlCommand cmd = new SqlCommand(sql, conn);
                conn.Open();

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    Animal animal = new Animal(
                        dr.GetString("Name"),
                        dr.GetInt32("Age"),
                        dr.GetString("Tag"),
                        dr.GetString("Species"),
                        dr.GetString("Domain"),
                        dr.GetString("Diet"),
                        dr.GetString("DietType"),
                        dr.GetString("Status"));
                    animals.Add(animal);
                }
            }
            return animals;
        }

        public List<Animal> GetAnimals(Employee employee)
        {
            List<Animal> animals = new List<Animal>();
            using (SqlConnection conn = DatabaseConnection.CreateConnection())
            {
                string sql = "SELECT DISTINCT animal.* FROM Animal LEFT JOIN Tasks ON Animal.Tag = Tasks.Animal WHERE Tasks.Assignee = @AssigneeId";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("AssigneeId", employee.Id);
                conn.Open();

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    Animal animal = new Animal(
                        dr.GetString("Name"),
                        dr.GetInt32("Age"),
                        dr.GetString("Tag"),
                        dr.GetString("Species"),
                        dr.GetString("Domain"),
                        dr.GetString("Diet"),
                        dr.GetString("DietType"),
                        dr.GetString("Status"));
                    animals.Add(animal);
                }
            }
            return animals;
        }

        public List<Animal> GetAnimals(string searchText)
        {
            List<Animal> animals = new List<Animal>();
            using (SqlConnection conn = DatabaseConnection.CreateConnection())
            {
                string sql = "SELECT DISTINCT animal.* FROM Animal WHERE Animal.Tag LIKE CONCAT('%', @SearchText, '%') OR Animal.Name LIKE CONCAT('%', @SearchText, '%') OR Animal.Species LIKE CONCAT('%', @SearchText, '%');";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("SearchText", searchText);
                conn.Open();

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    Animal animal = new Animal(
                        dr.GetString("Name"),
                        dr.GetInt32("Age"),
                        dr.GetString("Tag"),
                        dr.GetString("Species"),
                        dr.GetString("Domain"),
                        dr.GetString("Diet"),
                        dr.GetString("DietType"),
                        dr.GetString("Status"));
                    animals.Add(animal);
                }
            }
            return animals;
        }

        public List<Animal> GetAnimals(string searchText, Employee employee)
        {
            List<Animal> animals = new List<Animal>();
            using (SqlConnection conn = DatabaseConnection.CreateConnection())
            {
                string sql = "SELECT DISTINCT animal.* FROM Animal LEFT JOIN Tasks ON Animal.Tag = Tasks.Animal WHERE Tasks.Assignee = @AssigneeId AND Animal.Tag LIKE CONCAT('%', @SearchText, '%') OR Animal.Name LIKE CONCAT('%', @SearchText, '%') OR Animal.Species LIKE CONCAT('%', @SearchText, '%')";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("SearchText", searchText);
                cmd.Parameters.AddWithValue("AssigneeId", employee.Id);
                conn.Open();

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    Animal animal = new Animal(
                        dr.GetString("Name"),
                        dr.GetInt32("Age"),
                        dr.GetString("Tag"),
                        dr.GetString("Species"),
                        dr.GetString("Domain"),
                        dr.GetString("Diet"),
                        dr.GetString("DietType"),
                        dr.GetString("Status"));
                    animals.Add(animal);
                }
            }
            return animals;
        }

        public void StoreAnimal(Animal animal)
        {
            using (SqlConnection conn = DatabaseConnection.CreateConnection())
            {
                string sql = "INSERT INTO Animal(Tag, Species, Age, Name, Domain, Diet, DietType, Status) VALUES(@Tag, @Species, @Age, @Name, @Domain, @Diet, @DietType, @Status)";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("Tag", animal.GetTag());
                cmd.Parameters.AddWithValue("Species", animal.GetSpecies());
                cmd.Parameters.AddWithValue("Age", animal.GetAge());
                cmd.Parameters.AddWithValue("Name", animal.GetName());
                cmd.Parameters.AddWithValue("Domain", animal.GetDomain());
                cmd.Parameters.AddWithValue("Diet", animal.GetDiet());
                cmd.Parameters.AddWithValue("DietType", animal.GetDietType());
                cmd.Parameters.AddWithValue("Status", animal.GetStatus());
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteAnimal(Animal animal)
        {
            using (SqlConnection conn = DatabaseConnection.CreateConnection())
            {
                string sql = "DELETE FROM Animal WHERE Tag=@animalTag";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("animalTag", animal.GetTag()); ;
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<AnimalLog> GetAnimalLogs(string animalId)
        {
            EmployeeManager employeeManager = new EmployeeManager();
            List<Employee> employees = employeeManager.GetEmployees();
            AnimalManager animalManager = new AnimalManager();
            List<Animal> animals = animalManager.GetAnimals();
            List<AnimalLog> logs = new List<AnimalLog>();
            using (SqlConnection conn = DatabaseConnection.CreateConnection())
            {
                string sql = $"SELECT * FROM Logs WHERE AnimalId = '{animalId}'";
                SqlCommand cmd = new SqlCommand(sql, conn);
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    Employee edittedBy = null;
                    foreach (Employee employee in employees)
                    {
                        if (employee.Id == dr.GetInt32("EdittedBy"))
                        {
                            edittedBy = employee;
                        }
                    }

                    Animal selectedAnimal = null;
                    foreach (Animal animal in animals)
                    {
                        if (animal.tag == dr.GetString("AnimalId"))
                        {
                            selectedAnimal = animal;
                        }
                    }

                    AnimalLog log = new AnimalLog(
                        dr.GetInt32("Id"),
                        selectedAnimal,
                        dr.GetString("Notes"),
                        dr.GetDateTime("LastUpdated"),
                        edittedBy);
                    logs.Add(log);
                }
            }
            return logs;
        }
        public void StoreLog(AnimalLog log)
        {
            using (SqlConnection conn = DatabaseConnection.CreateConnection())
            {
                string sql = "INSERT INTO Logs(AnimalId, Notes, LastUpdated, EdittedBy) VALUES(@AnimalId, @Notes, @LastUpdated, @EdittedBy)";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("AnimalId", log.Animal.GetTag());
                cmd.Parameters.AddWithValue("Notes", log.notes);
                cmd.Parameters.AddWithValue("LastUpdated", log.lastUpdated);
                cmd.Parameters.AddWithValue("EdittedBy", log.author.Id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void ChangeStatus(Animal animal, string status)
        {
            using (SqlConnection conn = DatabaseConnection.CreateConnection())
            {
                string sql = "UPDATE Animal SET Status = @Status WHERE Tag = @animalTag";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("Status", status);
                cmd.Parameters.AddWithValue("animalTag", animal.GetTag());
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
