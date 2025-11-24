using POS_System_C_III_Midter.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace POS_System_C_III_Midter.Views
{
    public partial class UserForm : Form
    {
        public UserForm()
        {
            InitializeComponent();
            dataGridViewUser.RowTemplate.Height = 40;
            dataGridViewUser.AlternatingRowsDefaultCellStyle.BackColor = Color.LightBlue;
            User user = new User();
            user.GetDataRole(comboBoxRole);

            if (LogIn.RoleName == "Admin" || LogIn.RoleName == "IT")
            {
                ButtonCreate.Enabled = true;  
                ButtonDelete.Enabled = true;
                ButtonUpdate.Enabled = true;
            }
            else
            {
                ButtonCreate.Enabled = false;
                ButtonCreate.BackColor = Color.LightGray;
                ButtonCreate.ForeColor = Color.DarkGray;

                ButtonDelete.Enabled = false;
                ButtonDelete.BackColor = Color.LightGray;
                ButtonDelete.ForeColor = Color.DarkGray;

                ButtonUpdate.Enabled = false;
                ButtonUpdate.BackColor = Color.LightGray;
                ButtonUpdate.ForeColor = Color.DarkGray;
            }


        }
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void UserForm_Load(object sender, EventArgs e)
        {
            Databesc.ConectionDB();
            User user = new User();
            user.GetData(dataGridViewUser);



        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void rjTextBox1__TextChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void textBoxPassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void ButtonUpdate_Click(object sender, EventArgs e)
        {
            User user = new User();
            if (string.IsNullOrWhiteSpace(textBoxuserName.Text))
            {
                MessageBox.Show("Please enter User Name", "Input Required",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxuserName.Focus();
                textBoxuserName.BackColor = Color.LightPink;
                return;
            }
            else
            {
                textBoxuserName.BackColor = SystemColors.Window;
                user.UserName = textBoxuserName.Text.Trim();
            }
            if (comboBoxGender.SelectedItem == null)
            {
                MessageBox.Show("Please Select Gender", "Input Required",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                comboBoxGender.Focus();
                comboBoxGender.BackColor = Color.LightPink;
                return;

            }
            else
            {
                user.Gender = comboBoxGender.Text;
                comboBoxGender.BackColor = SystemColors.Window;
            }
            if (string.IsNullOrWhiteSpace(textBoxPassword.Text))
            {
                MessageBox.Show("Please  input Password", "Input Required",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxPassword.Focus();
                textBoxPassword.BackColor = Color.LightPink;
                return;
            }
            else
            {
                textBoxPassword.BackColor = SystemColors.Window;
                user.Password = textBoxPassword.Text.Trim();
            }
            if (string.IsNullOrWhiteSpace(textBoxEmail.Text))
            {
                MessageBox.Show("Please  input Email", "Input Required",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxEmail.Focus();
                textBoxEmail.BackColor = Color.LightPink;
                return;
            }
            else
            {
                textBoxEmail.BackColor = SystemColors.Window;
                user.Email = textBoxEmail.Text.Trim();
            }
            if (radioButtonTrue.Checked)
            {
                user.Status = "True";
            }
            else if (radioButtonFalse.Checked)
            {
                user.Status = "False";
            }
            user.UpdateAt = DateTime.Now;
            user.UpdateBy =LogIn.IdUserLogIn;
            user.Update(dataGridViewUser);
            textBoxuserName.Clear();
            textBoxPassword.Clear();
            textBoxEmail.Clear();
            
        }

        private void ButtonCreate_Click(object sender, EventArgs e)
        {
            User user = new User();
            if (string.IsNullOrWhiteSpace(textBoxuserName.Text))
            {
                MessageBox.Show("Please enter User Name", "Input Required",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxuserName.Focus();
                textBoxuserName.BackColor = Color.LightPink; 
                return;
            }
            else
            {
                textBoxuserName.BackColor = SystemColors.Window; 
                user.UserName = textBoxuserName.Text.Trim();
            }
            if (comboBoxGender.SelectedItem==null) 
            {
                MessageBox.Show("Please Select Gender", "Input Required",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                comboBoxGender.Focus();
                comboBoxGender.BackColor = Color.LightPink;
                return;

            }else
            {
                user.Gender = comboBoxGender.Text;
                comboBoxGender.BackColor= SystemColors.Window;
            }
            if (string.IsNullOrWhiteSpace(textBoxPassword.Text))
            {
                MessageBox.Show("Please  input Password", "Input Required",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxPassword.Focus();
                textBoxPassword.BackColor = Color.LightPink;
                return;
            }
            else
            {
                textBoxPassword.BackColor = SystemColors.Window;
                user.Password = textBoxPassword.Text.Trim();
            }
            if (string.IsNullOrWhiteSpace(textBoxEmail.Text))
            {
                MessageBox.Show("Please  input Email", "Input Required",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxEmail.Focus();
                textBoxEmail.BackColor = Color.LightPink;
                return;
            }
            else
            {
                textBoxEmail.BackColor = SystemColors.Window;
                user.Email = textBoxEmail.Text.Trim();
            }
            if (radioButtonTrue.Checked) 
            {
                user.Status = "True";
            }else if (radioButtonFalse.Checked)
            {
                user.Status = "False";
            }
            user.CreateBy = LogIn.IdUserLogIn;
            user.CreateAt = DateTime.Now;
            user.Create(dataGridViewUser);
            textBoxuserName.Clear();
            textBoxPassword.Clear();
            textBoxEmail.Clear();
        }

        private void radioButtonFalse_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButtonTrue_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void textBoxEmail_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void ButtonDelete_Click(object sender, EventArgs e)
        {
            User user=new User();
            user.Delete(dataGridViewUser);
        }

        private void dataGridViewUser_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            User user = new User();
            user.TranSferDataToControl(dataGridViewUser, textBoxuserName, comboBoxGender,textBoxPassword,textBoxEmail,radioButtonTrue,radioButtonFalse,comboBoxRole);
        }

        private void textBoxSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            
            if(e.KeyChar ==(char)Keys.Enter)
            {
              
                User user = new User();
                user.UserName = textBoxSearch.Text.Trim();
                user.Search(dataGridViewUser);
            }
        }

        private void comboBoxRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxRole.SelectedValue != null)
            {
                int selectedId = Convert.ToInt32(comboBoxRole.SelectedValue);
                User.IdRole = selectedId; 
                                          
            }
        }
    }
}
