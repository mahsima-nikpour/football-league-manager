using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace FinalProject2
{
    public partial class FormEditTeam : Form
    {
        public FormEditTeam(int teamId)
        {
            InitializeComponent();
            TeamId = teamId;
        }
        int TeamId;
        Teams db = new Teams();
        private void FormEditTeam_Load(object sender, EventArgs e)
        {
            DataTable dt = db.SelectRow(TeamId);
            textBox1.Text = dt.Rows[0][1].ToString();
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            bool isSuccess;
            isSuccess = db.Update(TeamId, textBox1.Text);
            if (isSuccess)

                MessageBox.Show("عملیات با موفقیت انجام شد", "موفقیت", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show("عملیات با شکست مواجه شد", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
            this.Hide();
        }
    }
}
