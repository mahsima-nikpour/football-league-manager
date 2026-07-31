using FinalProject2.Logic;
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
    public partial class FrmInsertDateTime : Form
    {
        public FrmInsertDateTime(int matchId)
        {
            InitializeComponent();
            MatchId = matchId;
        }
        int MatchId;

        private void btnResult_Click(object sender, EventArgs e)
        {
            DateTime dateOnly = dateTimePicker1.Value.Date;
            int hour = (int)NumHour.Value;
            int minute = (int)NumMin.Value;
            DateTime finalDateTime = dateOnly.AddHours(hour).AddMinutes(minute);

            ScheduleManager manager = new ScheduleManager();
            manager.UpdateMatchDate(MatchId, finalDateTime);
            this.Hide();
        }
    }
}
