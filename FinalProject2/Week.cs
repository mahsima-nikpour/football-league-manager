using FinalProject2.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject2
{
    public class Week
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["MyDbConnection"].ConnectionString;
        public bool DeleteAllWeeks()
        {
            string query = "DELETE FROM Weeks";
            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                try
                {
                    connection.Open();
                    command.ExecuteNonQuery();
                    return true;
                }
                catch (Exception ex)
                {
                    return false;
                }
            }
        }



        public int InsertWeek(int seasonId, int weekNumber, DateTime startDate, DateTime endDate)
        {

            int newWeekId = 0;


            string sqlQuery = @"
            INSERT INTO Weeks (SeasonId, WeekNumber, StartDate, EndDate) 
            VALUES (@SeasonID, @WeekNumber, @StartDate, @EndDate);
        
            -- این دستور کلید اصلی (ID) رکورد تازه‌وارد شده را برمی‌گرداند.
            SELECT SCOPE_IDENTITY();";


            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(sqlQuery, connection))
            {

                command.Parameters.AddWithValue("@SeasonID", seasonId);
                command.Parameters.AddWithValue("@WeekNumber", weekNumber);
                command.Parameters.AddWithValue("@StartDate", startDate);
                command.Parameters.AddWithValue("@EndDate", endDate);

                try
                {
                    connection.Open();


                    object result = command.ExecuteScalar();


                    if (result != null && result != DBNull.Value)
                    {

                        newWeekId = Convert.ToInt32(result);
                    }
                }
                catch (Exception ex)
                {

                }
            }


            return newWeekId;
        }
        public int GetCurrentSeasonId()
        {

            string sqlQuery = "SELECT TOP 1 SeasonId FROM Seasons ORDER BY SeasonId DESC";
            int currentSeasonId = 0;

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(sqlQuery, connection))
            {
                try
                {
                    connection.Open();


                    object result = command.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                    {

                        currentSeasonId = Convert.ToInt32(result);
                    }
                }
                catch (Exception ex)
                {

                }
            }

            return currentSeasonId;
        }





        public List<Weeks> GetAllWeeks()
        {
            List<Weeks> allWeeks = new List<Weeks>();
            string sqlQuery = "SELECT WeekId, SeasonId, WeekNumber, StartDate, EndDate FROM Weeks ORDER BY WeekNumber ASC";

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(sqlQuery, connection))
            {
                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            allWeeks.Add(new Weeks
                            {
     
                                WeekId = Convert.ToInt32(reader["WeekId"]),
                                SeasonId = Convert.ToInt32(reader["SeasonId"]),
                                WeekNumber = Convert.ToInt32(reader["WeekNumber"]),
                                StartDate = Convert.ToDateTime(reader["StartDate"]),
                                EndDate = Convert.ToDateTime(reader["EndDate"])
                            });
                        }
                    }
                }
                catch (Exception ex)
                {

                }
            }
            return allWeeks;
        }


    }
}



