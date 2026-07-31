using FinalProject2.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;


namespace FinalProject2
{
    public class Match
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["MyDbConnection"].ConnectionString;
        public bool Delete(int MatchId)
        {
            SqlConnection connection = new SqlConnection(connectionString);
            try
            {
                string query = "DELETE FROM Matches WHERE MatchId=@id";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@id", MatchId);
                connection.Open();
                command.ExecuteNonQuery();
                return true;
            }
            catch
            {
                return false;
            }
        }
        public bool DeleteAllMatches()
        {
            string query = "DELETE FROM Matches";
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

        public bool UpdateMatchDate(int matchId, DateTime newDateTime)
        {

            string sqlQuery = @"
            UPDATE Matches 
            SET MatchDate = @NewDate
            WHERE MatchId = @MatchId;
            ";


            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(sqlQuery, connection))
            {

                command.Parameters.AddWithValue("@NewDate", newDateTime);
                command.Parameters.AddWithValue("@MatchId", matchId);

                try
                {
                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();


                    return rowsAffected == 1;
                }
                catch (Exception ex)
                {

                    MessageBox.Show($"خطا در به‌روزرسانی تاریخ بازی: {ex.Message}");
                    return false;
                }
            }
        }

        public int InsertMatch(int weekId, int homeTeamId, int awayTeamId)
        {

            string sqlQuery = @"
            INSERT INTO Matches (WeekId, HomeTeamId, AwayTeamId) 
            VALUES (@WeekID, @HomeTeamID, @AwayTeamID)
            SELECT SCOPE_IDENTITY();";

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(sqlQuery, connection))
            {
                // ۱. تعریف پارامترها
                command.Parameters.AddWithValue("@WeekID", weekId);
                command.Parameters.AddWithValue("@HomeTeamID", homeTeamId);
                command.Parameters.AddWithValue("@AwayTeamID", awayTeamId);


                try
                {
                    connection.Open();

                    Object result = command.ExecuteNonQuery();
                    if (result != null && result != DBNull.Value)
                    {
                        return Convert.ToInt32(result);
                    }

                    return 0;
                }
                catch (Exception ex)
                {

                    return 0;
                }
            }
        }

        public Matches GetMatchById(int matchId)
        {

            string sqlQuery = "SELECT MatchId, WeekId, HomeTeamId, AwayTeamId, MatchDate FROM Matches WHERE MatchId = @MatchId";

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(sqlQuery, connection))
            {
                command.Parameters.AddWithValue("@MatchId", matchId);

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {

                            return new Matches
                            {
                                MatchId = Convert.ToInt32(reader["Id"]),
                                MatchWeek = Convert.ToInt32(reader["WeekId"]),
                                HomeTeamId = Convert.ToInt32(reader["HomeTeamId"]),
                                AwayTeamId = Convert.ToInt32(reader["AwayTeamId"]),
                                MatchDateTime = Convert.ToDateTime(reader["MatchDate"])
                            };
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"خطا در خواندن اطلاعات بازی: {ex.Message}");
                }
            }
            return null;
        }
        public DataTable SelectAllMatches()
        {
            string query = "SELECT ";

            // 1. ستون‌های ضروری از Matches
            query += "M.MatchId, M.HomeGoals, M.AwayGoals, M.MatchDate, ";

            // 2. ستون شماره هفته از Weeks
            query += "W.WeekNumber, ";

            // 3. نام تیم‌ها (با دو Join)
            query += "home.TeamName AS HomeTeamName, ";
            query += "away.TeamName AS AwayTeamName ";

            // 4. FROM و JOIN های لازم
            query += "FROM Matches M ";

            // Join به Weeks برای گرفتن شماره هفته
            query += "INNER JOIN Weeks W ON M.WeekId = W.WeekId ";

            // Join به Teams (به عنوان home) برای گرفتن نام تیم میزبان
            query += "INNER JOIN Teams AS home ON M.HomeTeamId = home.TeamId ";

            // Join به Teams (به عنوان away) برای گرفتن نام تیم مهمان
            query += "INNER JOIN Teams AS away ON M.AwayTeamId = away.TeamId ";

            // 5. مرتب‌سازی برای نمایش درست
            query += "ORDER BY W.WeekNumber ASC, M.MatchDate ASC;";


            DataTable data = new DataTable();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    adapter.Fill(data);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("خطا در خواندن داده‌ها: " + ex.Message);
                }
            }

            return data;
        }

        public bool UpdateMatchResult(int matchId, int homeScore, int awayScore)
        {
            // این کوئری HomeScore، AwayScore را به‌روز می‌کند و 
            // IsPlayed را روی 1 (True) تنظیم می‌کند چون بازی انجام شده است.
            string query = @"
            UPDATE Matches 
            SET 
            HomeGoals = @HomeScore, 
            AwayGoals = @AwayScore
            WHERE MatchId = @MatchId";

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@HomeScore", homeScore);
                command.Parameters.AddWithValue("@AwayScore", awayScore);
                command.Parameters.AddWithValue("@MatchId", matchId);

                try
                {
                    connection.Open();
                    // اگر حداقل یک ردیف به‌روز شود، یعنی موفقیت‌آمیز بوده است
                    return command.ExecuteNonQuery() > 0;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error!");
                    return false;
                }
            }
        }
        public DataTable GetLeagueStandings()
        {
            string query = @"
            SELECT 
                T.TeamId, 
                T.TeamName,
                
                -- آمار اصلی
                COUNT(M.MatchId) AS Played,
                
                -- بردها (3 امتیاز)
                SUM(CASE WHEN (T.TeamId = M.HomeTeamId AND M.HomeGoals > M.AwayGoals) OR 
                           (T.TeamId = M.AwayTeamId AND M.AwayGoals > M.HomeGoals) THEN 1 ELSE 0 END) AS Wins,
                
                -- مساوی (1 امتیاز)
                SUM(CASE WHEN M.HomeGoals = M.AwayGoals THEN 1 ELSE 0 END) AS Draws,
                
                -- باخت‌ها (0 امتیاز)
                SUM(CASE WHEN (T.TeamId = M.HomeTeamId AND M.HomeGoals < M.AwayGoals) OR 
                           (T.TeamId = M.AwayTeamId AND M.AwayGoals < M.HomeGoals) THEN 1 ELSE 0 END) AS Losses,
                
                -- گل زده (GF)
                SUM(CASE WHEN T.TeamId = M.HomeTeamId THEN M.HomeGoals ELSE M.AwayGoals END) AS GF,
                
                -- گل خورده (GA)
                SUM(CASE WHEN T.TeamId = M.HomeTeamId THEN M.AwayGoals ELSE M.HomeGoals END) AS GA,
                
                -- تفاضل گل (GD)
                SUM(CASE WHEN T.TeamId = M.HomeTeamId THEN M.HomeGoals - M.AwayGoals ELSE M.AwayGoals - M.HomeGoals END) AS GD,
                
                -- امتیاز کل (Points)
                SUM(CASE WHEN (T.TeamId = M.HomeTeamId AND M.HomeGoals > M.AwayGoals) OR 
                           (T.TeamId = M.AwayTeamId AND M.AwayGoals > M.HomeGoals) THEN 3 
                           WHEN M.HomeGoals = M.AwayGoals THEN 1 
                           ELSE 0 END) AS Points

                FROM Teams T
                -- LEFT JOIN برای اطمینان از حضور تیم‌هایی که هنوز بازی نکرده‌اند
                LEFT JOIN Matches M
                    ON T.TeamId = M.HomeTeamId OR T.TeamId = M.AwayTeamId
                -- فقط بازی‌هایی که نتیجه آنها ثبت شده باشد (حالت NULL نباشند) را لحاظ می‌کند
                WHERE M.HomeGoals IS NOT NULL AND M.AwayGoals IS NOT NULL
                -- گروه‌بندی بر اساس تیم
                GROUP BY T.TeamId, T.TeamName
                -- مرتب‌سازی استاندارد فوتبال: امتیاز، تفاضل گل، گل زده
                ORDER BY Points DESC, GD DESC, GF DESC;";

            DataTable data = new DataTable();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    adapter.Fill(data);
                }
                catch (Exception ex)
                {
                    // در صورت بروز هرگونه خطای دیتابیس (مثل نام ستون اشتباه)، به کاربر اطلاع می‌دهد
                    MessageBox.Show("خطا در محاسبه جدول رده‌بندی: " + ex.Message, "خطای دیتابیس", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            return data;
        }
    }

}


