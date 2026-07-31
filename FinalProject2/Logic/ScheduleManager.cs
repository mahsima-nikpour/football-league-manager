using FinalProject2.Extensions;
using FinalProject2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FinalProject2.Logic
{

    public class ScheduleManager
    {

        private readonly Match _matchDB = new Match();
        private readonly Week _weekDB = new Week();


        public int GetCurrentSeasonId() { return 1; }

        public bool GenerateAndSaveSchedule(List<Team> initialTeams, DateTime leagueStartDate)
        {
            bool isSuccessful = true;

            _matchDB.DeleteAllMatches();
            _weekDB.DeleteAllWeeks();

   
            List<Weeks> fullFixtures;
            try
            {
                fullFixtures = FixtureGenerator.GenerateFixtures(initialTeams);
            }
            catch (ArgumentException)
            {
                MessageBox.Show("خطا: تعداد تیم‌ها برای قرعه‌کشی مناسب نیست.");
                return false;
            }


            DateTime currentWeekStartDate = leagueStartDate.Date;
            int currentSeasonId = GetCurrentSeasonId();


            foreach (var week in fullFixtures)
            {

                week.StartDate = currentWeekStartDate;
                week.EndDate = currentWeekStartDate.AddDays(6);


                int newWeekId = _weekDB.InsertWeek(
                    currentSeasonId,
                    week.WeekNumber,
                    week.StartDate,
                    week.EndDate
                );
                currentWeekStartDate = currentWeekStartDate.AddDays(7); 

                if (newWeekId == 0) { isSuccessful = false; break; }

                // ب) ذخیره بازی‌های درون آن هفته
                foreach (var match in week.matches)
                {

                    int newMatchId = _matchDB.InsertMatch(
                        newWeekId,
                        match.HomeTeamId,
                        match.AwayTeamId
  
                    );

                    if (newMatchId == 0) { isSuccessful = false; break; }
                }
                if (!isSuccessful) break;
            }

            if (isSuccessful)
            {
                MessageBox.Show("قرعه‌کشی و ذخیره‌سازی برنامه مسابقات جدید با موفقیت انجام شد.");
            }
            else
            {
                MessageBox.Show("خطا در ذخیره‌سازی برنامه مسابقات رخ داد. عملیات متوقف شد.");
            }

            return isSuccessful;
        }


        public Weeks GetWeekForDate(List<Weeks> weeksList, DateTime targetDate)
        {
            DateTime targetDateOnly = targetDate.Date;


            var foundWeek = weeksList.FirstOrDefault(w =>
                targetDateOnly >= w.StartDate.Date && targetDateOnly <= w.EndDate.Date
            );

            return foundWeek;
        }


        public bool UpdateMatchDate(int matchId, DateTime newDate)
        {
            return _matchDB.UpdateMatchDate(matchId, newDate);
        }
    }
}
