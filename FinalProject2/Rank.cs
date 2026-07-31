using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FinalProject2
{
    public partial class Rank : Form
    {
        public Rank()
        {
            InitializeComponent();
        }
        private void LoadAndDisplayStandings()
        {
            // 1. ایجاد نمونه از کلاس دسترسی به داده
            Match db = new Match();
            DataTable standingsData = db.GetLeagueStandings();
            dataGridViewStanding.DataSource = standingsData;
        }
        private void Rank_Load(object sender, EventArgs e)
        {
            Match db = new Match();
            DataTable standingsData = db.GetLeagueStandings();
            if (standingsData != null && standingsData.Rows.Count > 0)
            {
                dataGridViewStanding.DataSource = standingsData;
            }
            else
            {
                MessageBox.Show("داده ای یافت نشد!");
            }
        }
    }
}
