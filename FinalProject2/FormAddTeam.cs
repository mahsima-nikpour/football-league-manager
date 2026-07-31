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
    public partial class FormAddTeam : Form
    {
        public FormAddTeam()
        {
            InitializeComponent();
        }
        Teams db = new Teams();
        private void btnAdd_Click(object sender, EventArgs e)
        {
            bool isSuccess = db.Insert(textBox1.Text);
            if (isSuccess)
                MessageBox.Show("عملیات با موفقیت انجام شد", "موفقیت", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show("عملیات با شکست مواجه شد", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);

            this.Hide();
        }
    }
}
