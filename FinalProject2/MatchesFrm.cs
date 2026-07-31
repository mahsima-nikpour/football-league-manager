using FinalProject2.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static FinalProject2.Match;

namespace FinalProject2
{
    public partial class MatchesFrm : Form
    {
        public MatchesFrm()
        {
            InitializeComponent();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Hide();
        }
        Match matchDB = new Match();
        private void MatchesFrm_Load(object sender, EventArgs e)
        {
 

            DataTable scheduleData = matchDB.SelectAllMatches();
            dataGridView1.DataSource = scheduleData;

        }

        private void btnInsertScors_Click(object sender, EventArgs e)
        {

            int MatchId = 0;
            if (dataGridView1.CurrentRow != null)
                MatchId = int.Parse(dataGridView1.CurrentRow.Cells[0].Value.ToString());
            FrmInsertDateTime frm = new FrmInsertDateTime(MatchId);
            frm.ShowDialog();
            dataGridView1.DataSource = matchDB.SelectAllMatches();

        }
  
        private void btnInsertScores_Click(object sender, EventArgs e)
        {
            int MatchId = 0;
            if (dataGridView1.CurrentRow != null)
                MatchId = int.Parse(dataGridView1.CurrentRow.Cells[0].Value.ToString());
            FrmInsertGoals frm = new FrmInsertGoals(MatchId);
            frm.ShowDialog();
            dataGridView1.DataSource = matchDB.SelectAllMatches();
            
        }
    } 
}
