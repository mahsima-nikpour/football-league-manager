using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using FinalProject2.Models;
using FinalProject2.Extensions;
using FinalProject2.Logic;


namespace FinalProject2
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnTeams_Click(object sender, EventArgs e)
        {
            FrmTeams frm = new FrmTeams();
            frm.ShowDialog();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        Teams db = new Teams();
        Match matchDB = new Match();
        Week weekDB = new Week();
        private void btnLottery_Click(object sender, EventArgs e)
        {
            List<Team> initialTeams = db.GetTeamsForGenerator();
            if (initialTeams.Count != 16)
            {
                MessageBox.Show("Error: The database must contain exactly 16 teams to proceed with the draw.");
                return;
            }
            DateTime leagueStartDate = new DateTime(2025, 9, 23);
            ScheduleManager manager = new ScheduleManager();
            bool success = manager.GenerateAndSaveSchedule(initialTeams, leagueStartDate);
            
            if (success)
            {
                MessageBox.Show("عملیات با موفقیت انجام شد");
            }
            else
            {
                MessageBox.Show("خطا در قرعه کشی");
            }
        }

        private void btnMatches_Click(object sender, EventArgs e)
        {
            MatchesFrm matchesFrm = new MatchesFrm();
            matchesFrm.ShowDialog();
        }

        private void btnRank_Click(object sender, EventArgs e)
        {
            Rank frmRank = new Rank();
            frmRank.ShowDialog();
        }
    }

    
}
