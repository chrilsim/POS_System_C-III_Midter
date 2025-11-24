using POS_System_C_III_Midter.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace POS_System_C_III_Midter.Views
{
    public partial class UserRoleForm : Form
    {
        public UserRoleForm()
        {
            InitializeComponent();
            Databesc.ConectionDB();
            if (LogIn.RoleName == "Admin" || LogIn.RoleName == "IT")
            {

                ButtonDelete.Enabled = true;
                ButtonUpdate.Enabled = true;
            }
            else
            {

                ButtonDelete.Enabled = false;
                ButtonDelete.BackColor = Color.LightGray;
                ButtonDelete.ForeColor = Color.DarkGray;

                ButtonUpdate.Enabled = false;
                ButtonUpdate.BackColor = Color.LightGray;
                ButtonUpdate.ForeColor = Color.DarkGray;
            }
        }
        private string _sql;
        
        
  

        private void UserRoleForm_Load(object sender, EventArgs e)
        {
            UserRole userRole = new UserRole();
            userRole.GetData(dataGridViewUserRole);
        }

        private void ButtonCreate_Click(object sender, EventArgs e)
        {
            UserRole userRole = new UserRole();
            try
            {
                
                userRole.UpdateAt = DateTime.Now;
                userRole.UpdateBy = 1;
                User.IdUser = userRole.UserId;
                User.IdRole = userRole.RoleId;
                userRole.Create(dataGridViewUserRole);
                
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creating user role: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void ButtonDelete_Click(object sender, EventArgs e)
        {
            UserRole role = new UserRole(); 
            role.Delete(dataGridViewUserRole);
        }

        private void dataGridViewUserRole_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void textBoxSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar ==(char)Keys.Enter)
            {
                UserRole userRole = new UserRole();
                if(string.IsNullOrEmpty(textBoxSearch.Text))
                {
                    return;
                }
                if (!int.TryParse(textBoxSearch.Text, out int value))
                {
                    MessageBox.Show("Please enter a valid number.");
                    return;
                }
                if (string.IsNullOrEmpty(textBoxSearch.Text)) { return; }
                userRole.Id = Convert.ToInt32(textBoxSearch.Text);
                userRole.Search(dataGridViewUserRole);
            }
           

        }

        private void ButtonUpdate_Click(object sender, EventArgs e)
        {
           
        }

        private void comboBoxUserId_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void textBoxSearch_TextChanged(object sender, EventArgs e)
        {
            
        }
    }
}
