using POS_System_C_III_Midter.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace POS_System_C_III_Midter.Views
{
    public partial class LogInForm : Form
    {
        public LogInForm()
        {
            InitializeComponent();
        }

        private void ButtonLogIn_Click(object sender, EventArgs e)
        {
            LogIn logIn = new LogIn();
            if (string.IsNullOrWhiteSpace(textBoxName.Text))
            {
                textBoxName.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(textBoxPassword.Text))
            {
                textBoxPassword.Focus(); return;
            }
            logIn.UserName =textBoxName.Text.Trim();
            logIn.Password =textBoxPassword.Text.Trim();
            logIn.LogInUser(this);
        }

        private void checkBoxShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxShowPassword.Checked)
            {
                textBoxPassword.UseSystemPasswordChar = true;
            }
            else
            {
                textBoxPassword.UseSystemPasswordChar= false;
            }
        }
    }
}
