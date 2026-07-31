using FinalProject2.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject2
{
    internal interface ITeams
    {
        DataTable SelectAll();
        DataTable SelectRow(int TeamId);
        DataTable Search(string parameter);
        bool Insert(string TeamName);
        bool Update(int TeamId, string TeamName);
        bool Delete(int TeamId);
        List<Team> GetTeamsForGenerator();
    }
}
