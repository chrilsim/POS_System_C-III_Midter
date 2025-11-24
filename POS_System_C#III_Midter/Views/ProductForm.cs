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
    public partial class ProductForm : Form
    {
        public ProductForm()
        {
            InitializeComponent();
            Databesc.ConectionDB();
            Product product = new Product();
            product.GetData(dataGridViewProduct);
            LoadComboBoxes();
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
        private string _sql;
        public void LoadComboBoxes()
        {

            this._sql = "SELECT Id, CategoryName FROM tblCategory";
            Databesc.Cmd = new SqlCommand(this._sql, Databesc.Con);
            Databesc.da = new SqlDataAdapter(Databesc.Cmd);
            DataTable tblCategory = new DataTable();
            Databesc.da.Fill(tblCategory);
            comboBoxCategoryId.DataSource = tblCategory;
            comboBoxCategoryId.DisplayMember = "CategoryName";
            comboBoxCategoryId.ValueMember = "Id";
            comboBoxCategoryId.SelectedIndex = -1;

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void ProductForm_Load(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void ButtonCreate_Click(object sender, EventArgs e)
        {
            Product product = new Product();
            if (string.IsNullOrWhiteSpace(textBoxProductName.Text))
            {
                textBoxProductName.Focus();
                return;
               
            }
            if (string.IsNullOrWhiteSpace(textBoxProductName.Text))
            {
                textBoxProductName.Focus();
                return;

            }
            if (string.IsNullOrWhiteSpace(textBoxSellPrice.Text))
            {
                textBoxSellPrice.Focus();
                return;

            }
            if (string.IsNullOrWhiteSpace(textBoxQtylnstock.Text))
            {
                textBoxQtylnstock.Focus();
                return;

            }
            if (string.IsNullOrWhiteSpace(comboBoxCategoryId.Text))
            {
                comboBoxCategoryId.Focus();
                return;

            }
            product.Name = textBoxProductName.Text.Trim();
            product.Barcode = long.Parse(textBoxBarcode.Text.Trim());
            product.SellPrice = Convert.ToDouble(textBoxSellPrice.Text.Trim());
            product.UnitInStock = int.Parse(textBoxQtylnstock.Text.Trim());
            product.CategoryId = Convert.ToInt32(comboBoxCategoryId.SelectedValue);
            product.Photo = Product.PhatPhoto;
            product.UpdateAt = DateTime.Now;
            product.CreateBy = LogIn.IdUserLogIn;
            product.Create(dataGridViewProduct);
            textBoxProductName.Clear();
            textBoxBarcode.Clear();
            textBoxQtylnstock.Clear();
            textBoxSellPrice.Clear();
           pictureBoxPhoto.Image = null;

        }

        private void ButtonBrows_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                pictureBoxPhoto.Image = Image.FromFile(openFileDialog.FileName);
                Product.PhatPhoto = openFileDialog.FileName;
            }
            openFileDialog.Dispose();
        }

        private void ButtonDelete_Click(object sender, EventArgs e)
        {
            Product product = new Product();
            product.Delete(dataGridViewProduct);
        }

        private void dataGridViewProduct_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            Product product = new Product();
            
            product.STrsnSferDataToControl(dataGridViewProduct, textBoxProductName, textBoxBarcode, textBoxSellPrice, textBoxQtylnstock, pictureBoxPhoto, comboBoxCategoryId);
        }

        private void ButtonUpdate_Click(object sender, EventArgs e)
        {
            Product product = new Product();
            if (string.IsNullOrWhiteSpace(textBoxProductName.Text))
            {
                textBoxProductName.Focus();
                return;

            }
            if (string.IsNullOrWhiteSpace(textBoxProductName.Text))
            {
                textBoxProductName.Focus();
                return;

            }
            if (string.IsNullOrWhiteSpace(textBoxSellPrice.Text))
            {
                textBoxSellPrice.Focus();
                return;

            }
            if (string.IsNullOrWhiteSpace(textBoxQtylnstock.Text))
            {
                textBoxQtylnstock.Focus();
                return;

            }
            if (string.IsNullOrWhiteSpace(comboBoxCategoryId.Text))
            {
                comboBoxCategoryId.Focus();
                return;

            }
            product.Name = textBoxProductName.Text.Trim();
            product.Barcode = long.Parse(textBoxBarcode.Text.Trim());
            product.SellPrice = Convert.ToDouble(textBoxSellPrice.Text.Trim());
            product.UnitInStock = int.Parse(textBoxQtylnstock.Text.Trim());
            product.CategoryId = Convert.ToInt32(comboBoxCategoryId.SelectedValue);
            product.Photo = Product.PhatPhoto;
            product.UpdateAt = DateTime.Now;
            product.UpdateBy = LogIn.IdUserLogIn;
            product.Update(dataGridViewProduct);
            textBoxProductName.Clear();
            textBoxBarcode.Clear();
            textBoxQtylnstock.Clear();
            textBoxSellPrice.Clear();
            pictureBoxPhoto.Image = null;
        }

        private void textBoxSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            Product product = new Product();
            if(e.KeyChar ==(char)Keys.Enter)
            {
                product.Name =textBoxSearch.Text.Trim();
                product.Search(dataGridViewProduct);
            }
        }
    }
}
