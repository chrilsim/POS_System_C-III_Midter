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
    public partial class SupplierForm : Form
    {
        public SupplierForm()
        {
            InitializeComponent();
            Databesc.ConectionDB();
            Supplier supplier = new Supplier();
            supplier.GetData(dataGridViewSupplier);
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

        private void rjButton1_Click(object sender, EventArgs e)
        {
            Supplier supplier = new Supplier();
            if (string.IsNullOrWhiteSpace(textBoxName.Text))
            {
                textBoxName.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(textBoxTell.Text))
            {
                textBoxTell.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(richTextBoxAddress.Text))
            {
                richTextBoxAddress.Focus();
                return;
            }
            supplier.Name =textBoxName.Text.Trim();
            supplier.Tell= textBoxTell.Text.Trim();
            supplier.Address= richTextBoxAddress.Text.Trim();
            supplier.UpdateAt = DateTime.Now;
            supplier.CreateBy =LogIn.IdUserLogIn;
            supplier.Create(dataGridViewSupplier);
            textBoxName.Clear();
            textBoxTell.Clear();
            richTextBoxAddress.Clear();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            Supplier supplier = new Supplier();
            supplier.Name = textBoxSearch.Text.Trim();
            supplier.Search(dataGridViewSupplier);
        }

        private void SupplierForm_Load(object sender, EventArgs e)
        {
            
        }

        private void ButtonDelete_Click(object sender, EventArgs e)
        {
            Supplier supplier = new Supplier();
            supplier.Delete(dataGridViewSupplier);
        }

        private void dataGridViewSupplier_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            Supplier supplier = new Supplier();
            supplier.TraanSferDataToControl(dataGridViewSupplier, textBoxName, textBoxTell, richTextBoxAddress);
        }

        private void ButtonUpdate_Click(object sender, EventArgs e)
        {
            Supplier supplier = new Supplier();
            if (string.IsNullOrWhiteSpace(textBoxName.Text))
            {
                textBoxName.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(textBoxTell.Text))
            {
                textBoxTell.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(richTextBoxAddress.Text))
            {
                richTextBoxAddress.Focus();
                return;
            }
            supplier.Name = textBoxName.Text.Trim();
            supplier.Tell = textBoxTell.Text.Trim();
            supplier.Address = richTextBoxAddress.Text.Trim();
            supplier.UpdateAt = DateTime.Now;
            supplier.UpdateBy = LogIn.IdUserLogIn;
            supplier.Update(dataGridViewSupplier);
            textBoxName.Clear();
            textBoxTell.Clear();
            richTextBoxAddress.Clear();
        }
    }
}
