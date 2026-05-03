using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using WebApplication1.Models;
using Microsoft.Data.SqlClient;

namespace WebApplication1.services
{
    public class UserService : Controller,IUsserService
    {
        private readonly string _connectionString;
        public UserService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }
        public List<User> GetUsers()
        {
            var users = new List<User>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "SELECT Id, FullName, Email FROM Users";
                SqlCommand cmd = new SqlCommand(query, conn);

                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        users.Add(new User

                        { 
                            FirstName= reader["FirstName"].ToString(),
                            LastName= reader["LastName"].ToString()
                        });
                    }
                }
            }
            return users;
        }
        
    }
}
