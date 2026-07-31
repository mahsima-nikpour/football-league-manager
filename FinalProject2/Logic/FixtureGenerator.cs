using FinalProject2.Extensions;
using FinalProject2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;


namespace FinalProject2.Logic
{
    public static class FixtureGenerator
    {
        private const int NumTeams = 16;
        private const int WeeksPerHalf = NumTeams - 1;
        public static List<Weeks> GenerateFixtures(List<Team> initialTeams)
        {
            if (initialTeams.Count != NumTeams)
                throw new ArgumentException($"The team count must be exactly {NumTeams}.");

            var teams = initialTeams.Shuffle();
            Team fixedTeam = teams[0];
            List<Team> rotatingTeams = teams.GetRange(1, WeeksPerHalf);
            var firstHalf = new List<Weeks>();

            for (int i = 0; i < WeeksPerHalf; i++)
            {
                var week = new Weeks { WeekNumber = i + 1 };
                Team opponentOfFixed = rotatingTeams[WeeksPerHalf - 1];
                if (i % 2 == 0)
                {
                    week.matches.Add(new Matches { HomeTeamId = fixedTeam.TeamId, AwayTeamId = opponentOfFixed.TeamId });
                }
                else
                {
                    week.matches.Add(new Matches { HomeTeamId = opponentOfFixed.TeamId, AwayTeamId = fixedTeam.TeamId });
                }
                for (int j = 0; j < (WeeksPerHalf / 2); j++)
                {
                    Team team1 = rotatingTeams[j];
                    Team team2 = rotatingTeams[WeeksPerHalf - 2 - j];

                    if (j % 2 == 0)
                    {
                        week.matches.Add(new Matches { HomeTeamId = team1.TeamId, AwayTeamId = team2.TeamId });
                    }
                    else
                    {
                        week.matches.Add(new Matches {HomeTeamId = team2.TeamId, AwayTeamId = team1.TeamId });
                    }
                }
                firstHalf.Add(week);
                Team last = rotatingTeams[WeeksPerHalf - 1];
                rotatingTeams.RemoveAt(WeeksPerHalf - 1);
                rotatingTeams.Insert(0, last);
            }
            var secondHalf = GenerateSecondHalf(firstHalf);


            var fullFixtures = new List<Weeks>();
            fullFixtures.AddRange(firstHalf);
            fullFixtures.AddRange(secondHalf);

            return fullFixtures;
        }

        private static List<Weeks> GenerateSecondHalf(List<Weeks> firstHalf)
        {
            var secondHalf = new List<Weeks>();
            int startWeek = WeeksPerHalf + 1;
            for (int i = 0; i < firstHalf.Count; i++)
            {
                var originalWeek = firstHalf[i];
                var newWeek = new Weeks { WeekNumber = startWeek + i };
                foreach (var match in originalWeek.matches)
                {
                    newWeek.matches.Add(new Matches
                    {
                        HomeTeamId = match.AwayTeamId,
                        AwayTeamId = match.HomeTeamId
                    });
                    

                }
                secondHalf.Add(newWeek);
            }
            return secondHalf;
        }
    }
}
