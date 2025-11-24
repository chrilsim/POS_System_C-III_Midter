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
    public partial class CustomerForm : Form
    {
        public CustomerForm()
        {
            InitializeComponent();
            Databesc.ConectionDB();
            Customer customer = new Customer();
            customer.GetData(dataGridViewCustomer);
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
        private void ButtonBrows_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                pictureBoxPhoto.Image = Image.FromFile(openFileDialog.FileName);
                Customer.PhatPhoto = openFileDialog.FileName;
            }
        }
        private void ButtonCreate_Click(object sender, EventArgs e)
        {
            Customer customer = new Customer();
            customer.CustomerName =textBoxCustomerName.Text.Trim();
            customer.Email =textBoxEmail.Text.Trim();
            customer.Address =textBoxAddress.Text.Trim();
            customer.Tell =textBoxTell.Text.Trim();
           if(radioButtonMale.Checked )
            {
                customer.Gender = "Male";
            }
            else
            {
                customer.Gender = "Female";
            }
            customer.Photo = Customer.PhatPhoto;
            customer.Create(dataGridViewCustomer);
        }

        private void ButtonDelete_Click(object sender, EventArgs e)
        {
            Customer customer = new Customer();
            customer.Delete(dataGridViewCustomer);
        }

        private void dataGridViewCustomer_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            Customer customer = new Customer();
            customer.TranSferDataToControl(dataGridViewCustomer, textBoxCustomerName, radioButtonMale, radioButtonFemale, textBoxTell, textBoxAddress, textBoxEmail, pictureBoxPhoto);

        }

        private void ButtonUpdate_Click(object sender, EventArgs e)
        {
            Customer customer = new Customer();
            customer.CustomerName = textBoxCustomerName.Text.Trim();
            customer.Email = textBoxEmail.Text.Trim();
            customer.Address = textBoxAddress.Text.Trim();
            customer.Tell = textBoxTell.Text.Trim();
            if (radioButtonMale.Checked)
            {
                customer.Gender = "Male";
            }
            else
            {
                customer.Gender = "Female";
            }
            customer.Photo = Customer.PhatPhoto;
            customer.Update(dataGridViewCustomer);
        }

        private void textBoxSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(e.KeyChar == (char)Keys.Enter)
            {
                Customer customer =new Customer();
                customer.CustomerName= textBoxSearch.Text.Trim();
                customer.Search(dataGridViewCustomer);
            }
        }
    }
}
