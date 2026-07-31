using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FinalProject2.Models;

namespace FinalProject2.Models
{
    public class Matches
    {
        public int SeasonId { get; set; }
        public int HomeTeamId { get; set; } 
        public int AwayTeamId { get; set; }
        public int MatchWeek { get; set; }
        public DateTime MatchDateTime { get; set; }
        public bool IsPlayed { get; set; } = false;
        public int HomeGoals { get; set; }
        public int AwayGoals { get; set; }

        public int MatchId { get; set; }
    }
}
