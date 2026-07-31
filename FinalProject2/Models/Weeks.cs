using FinalProject2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace FinalProject2.Models
{
    public class Weeks
    {
        public int WeekNumber { get; set; }
        public int WeekId { get; set; }
        public List<Matches> matches { get; set; } = new List<Matches>();
        public int SeasonId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }
}
