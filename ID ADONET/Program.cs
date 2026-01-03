using Microsoft.Data.SqlClient;

namespace ID_ADONET
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {

                string masterConnection = "Data Source=SUN06\\MAIN;Integrated Security=True;TrustServerCertificate=True";
                using (SqlConnection connection = new SqlConnection(masterConnection))
                {
                    connection.Open();
                    Console.WriteLine("Master bazaya qosuldu");

                    SqlCommand command = new SqlCommand("IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'Students') CREATE DATABASE Students", connection);
                    command.ExecuteNonQuery();
                    Console.WriteLine("Database yaradildi");
                }


                string connectionString = "Data Source=SUN06\\MAIN;Initial Catalog=Students;Integrated Security=True;TrustServerCertificate=True";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    Console.WriteLine("Students bazasina qosuldu");

                    SqlCommand command = new SqlCommand(@"
                       IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'StudentsTable')
                       CREATE TABLE StudentsTable (
                           Id INT PRIMARY KEY IDENTITY(1,1),
                           Name NVARCHAR(100),
                           Description NVARCHAR(500),
                           Age INT
                       )", connection);
                    command.ExecuteNonQuery();
                    Console.WriteLine("StudentsTable yaradildi");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"XETA: {ex.Message}");
            }

            Console.ReadLine();

            void AddStudent(string name, string description, int age)
            {
                string connectionString = "Data Source=SUN06\\MAIN;Initial Catalog=Students;Integrated Security=True;TrustServerCertificate=True";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    SqlCommand command = new SqlCommand("INSERT INTO StudentsTable (Name, Description, Age) VALUES (@name, @description, @age)", connection);
                    command.Parameters.AddWithValue("@name", name);
                    command.Parameters.AddWithValue("@description", description);
                    command.Parameters.AddWithValue("@age", age);
                    command.ExecuteNonQuery();
                    Console.WriteLine("Student elave edildi");
                }
            }
            void GetStudents()
            {
                string connectionString = "Data Source=SUN06\\MAIN;Initial Catalog=Students;Integrated Security=True;TrustServerCertificate=True";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    SqlCommand command = new SqlCommand("SELECT * FROM StudentsTable", connection);
                    SqlDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        Console.WriteLine($"Id: {reader["Id"]}, Name: {reader["Name"]}, Description: {reader["Description"]}, Age: {reader["Age"]}");
                    }
                }
            }
            void UpdateStudent(int id, string name, string description, int age)
            {
                string connectionString = "Data Source=SUN06\\MAIN;Initial Catalog=Students;Integrated Security=True;TrustServerCertificate=True";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    SqlCommand command = new SqlCommand("UPDATE StudentsTable SET Name=@name, Description=@description, Age=@age WHERE Id=@id", connection);
                    command.Parameters.AddWithValue("@id", id);
                    command.Parameters.AddWithValue("@name", name);
                    command.Parameters.AddWithValue("@description", description);
                    command.Parameters.AddWithValue("@age", age);
                    command.ExecuteNonQuery();
                    Console.WriteLine("Student yenilendi");
                }
            }
            void DeleteStudent(int id)
            {
                string connectionString = "Data Source=SUN06\\MAIN;Initial Catalog=Students;Integrated Security=True;TrustServerCertificate=True";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    SqlCommand command = new SqlCommand("DELETE FROM StudentsTable WHERE Id=@id", connection);
                    command.Parameters.AddWithValue("@id", id);
                    command.ExecuteNonQuery();
                    Console.WriteLine("Student silindi");
                }
            }
            
        }
    }
}
