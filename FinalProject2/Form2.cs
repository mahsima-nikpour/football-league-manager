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
    public partial class FrmTeams : Form
    {
        public FrmTeams()
        {
            InitializeComponent();
        }
        Teams db = new Teams();
        private void FrmTeams_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = db.SelectAll();
        }

        private void btnAddTeam_Click(object sender, EventArgs e)
        {
            FormAddTeam frm = new FormAddTeam();
            frm.ShowDialog();
            dataGridView1.DataSource = db.SelectAll();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                string TeamName = dataGridView1.CurrentRow.Cells[1].Value.ToString();
                if (MessageBox.Show($"Are you sure you want to delete '{TeamName}'?", "توجه", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    int contactId = int.Parse(dataGridView1.CurrentRow.Cells[0].Value.ToString());
                    db.Delete(contactId);
                    dataGridView1.DataSource = db.SelectAll();
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            int TeamId = 0;
            if (dataGridView1.CurrentRow != null)
                TeamId = int.Parse(dataGridView1.CurrentRow.Cells[0].Value.ToString());
            FormEditTeam frm = new FormEditTeam(TeamId);
            frm.ShowDialog();
            dataGridView1.DataSource = db.SelectAll();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            dataGridView1.DataSource = db.Search(textBox1.Text);
        }
    }
}
