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
    public partial class CategoryForm : Form
    {
        public CategoryForm()
        {
            InitializeComponent();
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

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void ButtonCreate_Click(object sender, EventArgs e)
        {
            Category category = new Category();
            if (string.IsNullOrWhiteSpace(textBoxcategoryName.Text))
            {
                MessageBox.Show("Please enter a category name.", "Input Required",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxcategoryName.Focus();
                return;
            }
            category.CategoryName = textBoxcategoryName.Text.Trim();

            if (RadioButtonTrue.Checked)
            {
                category.Status = "True";
            }
            else if (RadioButtonFalse.Checked)
            {
                category.Status = "False";
            }
            category.UpdateAt = DateTime.Now;
            category.CreateBy =LogIn.IdUserLogIn;
            category.Create(dataGridViewcategory);
            textBoxcategoryName.Clear();
        }

        private void CategoryForm_Load(object sender, EventArgs e)
        {
            Databesc.ConectionDB();
            Category category = new Category();
            category.GetData(dataGridViewcategory);
        }

        private void ButtonDelete_Click(object sender, EventArgs e)
        {
            Category category =new Category();
            category.Delete(dataGridViewcategory);
        }

        private void dataGridViewcategory_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            Category category = new Category();
            category.TranSferdataToControl(dataGridViewcategory, textBoxcategoryName, RadioButtonTrue,RadioButtonFalse);
        }

        private void ButtonUpdate_Click(object sender, EventArgs e)
        {
            Category category = new Category();
            if (string.IsNullOrWhiteSpace(textBoxcategoryName.Text))
            {
                MessageBox.Show("Please enter a category name.", "Input Required",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxcategoryName.Focus();
                return;
            }
            category.CategoryName = textBoxcategoryName.Text.Trim();

            if (RadioButtonTrue.Checked)
            {
                category.Status = "True";
            }
            else if (RadioButtonFalse.Checked)
            {
                category.Status = "False";
            }
            category.UpdateAt = DateTime.Now;
            category.UpdateBy = LogIn.IdUserLogIn;
            category.Update(dataGridViewcategory);
            textBoxcategoryName.Clear();
            
        }

        private void textBoxSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                Category category = new Category();
                category.CategoryName= textBoxSearch.Text.Trim();
                category.Search(dataGridViewcategory);
            }
        }
    }
}
