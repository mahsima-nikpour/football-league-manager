using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;

namespace FinalProject2
{
    internal class Users : IUsers
    {
        public string GetPassword(string username)
        {


            // رشته اتصال خود را جایگذاری کنید!
            string connectionString = ConfigurationManager.ConnectionStrings["MyDbConnection"].ConnectionString;
            string plainPasswordFromDb = null;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                // کوئری SELECT: رمز عبور (Plain Text) را برای نام کاربری پیدا شده انتخاب کن
                string query = "SELECT Password FROM Users WHERE username = @Username";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    // !!! برای جلوگیری از SQL Injection همچنان از پارامترها استفاده می‌کنیم !!!
                    command.Parameters.AddWithValue("@Username", username);
                    connection.Open();

                    object result = command.ExecuteScalar();

                    if (result != null)
                    {
                        plainPasswordFromDb = result.ToString();
                    }
                }
            }
            return plainPasswordFromDb;

        }
    }
}
