using DapperProject.Models;
using System.Data.SqlClient;
using Dapper;

namespace DapperProject
{
    class Program
    {
        static void Main(string[] args)
        {
            string conn = "Server=.;Database=Dapper;Trusted_Connection=True;";

            using (var connection = new SqlConnection(conn))
            {
                connection.Open();

                string selectQuery = "SELECT * FROM Users";
                var users = connection.Query<User>(selectQuery).ToList();

                Console.WriteLine("=== Users from Database ===");
                foreach (var user in users)
                {
                    Console.WriteLine($"{user.Id} - {user.Name} - {user.Email}");
                }
            }
        }
    }
}
