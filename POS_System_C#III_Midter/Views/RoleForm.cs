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
    public partial class RoleForm : Form
    {
        public RoleForm()
        {
            InitializeComponent();
            Databesc.ConectionDB();
           Role role = new Role();
           role.GetData(dataGridViewRole);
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

        private void RoleForm_Load(object sender, EventArgs e)
        {

        }

        private void rjButton1_Click(object sender, EventArgs e)
        {
            Role role = new Role();
            
            role.UpdateAt = DateTime.Now;
            role.UpdateBy = 1;
            role.RoleName= comboBoxRoleName.Text;
            role.CreateAt= DateTime.Now;
            role.CreateBy = LogIn.IdUserLogIn;
            role.Create(dataGridViewRole);
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dataGridViewRole_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void ButtonDelete_Click(object sender, EventArgs e)
        {
            Role role = new Role();
            role.Delete(dataGridViewRole);
        }

        private void dataGridViewRole_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            Role role = new Role();
            role.TransferDataTocontrol(dataGridViewRole, comboBoxRoleName,radioButtonTrue,radioButtonFalse);
        }

        private void ButtonUpdate_Click(object sender, EventArgs e)
        {
            Role role = new Role();
            role.UpdateAt = DateTime.Now;
            role.UpdateBy = 1;
            role.RoleName = comboBoxRoleName.Text;
            if (radioButtonTrue.Checked)
            {
                role.Status = "True";
            }else
            {
                role.Status = "False";
            }
            role.UpdateAt= DateTime.Now;
            role.UpdateBy = LogIn.IdUserLogIn;
            role.Update(dataGridViewRole);
        }

        private void textBoxSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                Role role  = new Role();
                role.RoleName =textBoxSearch.Text;
                role.Search(dataGridViewRole);
            }
        }
    }
}
