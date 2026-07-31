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
    public partial class LogIn : Form
    {
        public LogIn()
        {
            InitializeComponent();
        }
        Users user = new Users();
        private void btnLogIn_Click(object sender, EventArgs e)
        {
            string username = txtUserName.Text;
            string enteredPassword = txtPassword.Text; 

            string storedPassword = user.GetPassword(username);

            // بررسی: اگر چیزی برنگشت (کاربر وجود ندارد)، یا رمزها مطابقت ندارند.
            // مقایسه مستقیم: رمز وارد شده == رمز دیتابیس
            if (storedPassword != null && storedPassword.Equals(enteredPassword))
            {
                MessageBox.Show("ورود موفقیت آمیز!", "تأیید", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Hide();
                MainForm frm = new MainForm();
                frm.ShowDialog();
            }
            else
            {
                MessageBox.Show("نام کاربری یا رمز عبور اشتباه است.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtUserName.Text = "";
                txtPassword.Text = "";
            }

        }
    }
}
