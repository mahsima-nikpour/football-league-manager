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
    public partial class FrmInsertGoals : Form
    {
        int _MatchId;
        public FrmInsertGoals(int matchId)
        {
            InitializeComponent();
            _MatchId = matchId;
        }
         
        Match db = new Match();
        private void button1_Click(object sender, EventArgs e)
        {
            int homeGoals = (int)numericUpDown1.Value;
            int awayGoals = (int)numericUpDown2.Value;
            bool success;
            success = db.UpdateMatchResult(_MatchId, homeGoals, awayGoals);
            if (success)
            {
                this.Hide();
            }
            else
            {
                MessageBox.Show("ثبت نشد!");
            }
        }
    }
}
