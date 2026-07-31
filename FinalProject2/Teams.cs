using FinalProject2.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;

namespace FinalProject2
{
    public class Teams : ITeams
    {


        private string connectionString = ConfigurationManager.ConnectionStrings["MyDbConnection"].ConnectionString;
        public bool Delete(int TeamId)
        {
            SqlConnection connection = new SqlConnection(connectionString);
            try
            {
                string query = "DELETE FROM Teams WHERE TeamId=@id";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@id", TeamId);
                connection.Open();
                command.ExecuteNonQuery();
                return true;
            }
            catch
            {
                return false;
            }

        }

        public bool Insert(string TeamName)
        {
            SqlConnection connection = new SqlConnection(connectionString);
            try
            {
                string query = "INSERT INTO Teams (TeamName) VALUES (@teamName)";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@teamName", TeamName);


                connection.Open();
                command.ExecuteNonQuery();
                return true;
            }
            catch
            {
                return false;
            }
            finally
            {
                connection.Close();
            }
        }

        public DataTable Search(string parameter)
        {
            string query = "SELECT * FROM Teams WHERE TeamName LIKE @parameter";
            SqlConnection connection = new SqlConnection(connectionString);
            SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
            adapter.SelectCommand.Parameters.AddWithValue("@parameter", "%" + parameter + "%");
            DataTable data = new DataTable();
            adapter.Fill(data);
            return data;
        }

        public DataTable SelectAll()
        {
            string query = "SELECT * FROM Teams";
            SqlConnection connection = new SqlConnection(connectionString);
            SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
            DataTable data = new DataTable();
            adapter.Fill(data);
            return data;
        }

        public DataTable SelectRow(int TeamId)
        {
            string query = "SELECT * FROM Teams WHERE TeamId=" + TeamId;
            SqlConnection connection = new SqlConnection(connectionString);
            SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
            DataTable data = new DataTable();
            adapter.Fill(data);
            return data;
        }

        public bool Update(int TeamId, string TeamName)
        {
            SqlConnection connection = new SqlConnection(connectionString);
            try
            {
                string query = "UPDATE Teams SET TeamName=@name WHERE TeamId=@id";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@id", TeamId);
                command.Parameters.AddWithValue("@name", TeamName);

                connection.Open();
                command.ExecuteNonQuery();
                return true;
            }
            catch
            {
                return false;
            }
            finally
            {
                connection.Close();
            }
        }
        public List<Team> GetTeamsForGenerator()
        {
            DataTable dt = SelectAll(); 
            var teamsList = new List<Team>();
            foreach (DataRow row in dt.Rows)
            {
    
                var team = new Team
                {

                    TeamId = (int)row["TeamId"],
                    TeamName = row["TeamName"].ToString()
                };
                teamsList.Add(team);
            }

            return teamsList; 
        }
    }


}

