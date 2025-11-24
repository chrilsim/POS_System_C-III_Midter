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
    public partial class AddStockForm : Form
    {
        public AddStockForm()
        {
            InitializeComponent();
            Databesc.ConectionDB();
            AddStock addStock = new AddStock();
            addStock.GetData(dataGridViewAddStock);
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

            this._sql = "SELECT Id, Name FROM tblProduct";
            Databesc.Cmd = new SqlCommand(this._sql, Databesc.Con);
            Databesc.da = new SqlDataAdapter(Databesc.Cmd);
            DataTable tblProduct = new DataTable();
            Databesc.da.Fill(tblProduct);

            comboBoxPruductId.DataSource = tblProduct;
            comboBoxPruductId.DisplayMember = "Name"; 
            comboBoxPruductId.ValueMember = "Id";     
            comboBoxPruductId.SelectedIndex = -1;

            this._sql = "SELECT Id, Name FROM tblSupplier";
            Databesc.Cmd = new SqlCommand(this._sql, Databesc.Con);
            Databesc.da = new SqlDataAdapter(Databesc.Cmd);
            DataTable tblSupplier = new DataTable();
            Databesc.da.Fill(tblSupplier);

            comboBoxSupplierId.DataSource = tblSupplier;
            comboBoxSupplierId.DisplayMember = "Name";
            comboBoxSupplierId.ValueMember = "Id";
            comboBoxSupplierId.SelectedIndex = -1;

        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void AddStockForm_Load(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dataGridViewAddStock_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void ButtonCreate_Click(object sender, EventArgs e)
        {
            AddStock addStock = new AddStock();
            if(comboBoxPruductId == null)
            {
                comboBoxPruductId.Focus();
                return;
            }
            if(comboBoxSupplierId == null)
            {
                comboBoxSupplierId.Focus();
                return;
            }
            if (string.IsNullOrEmpty(textBoxCost.Text.Trim()))
            {
                textBoxCost.Focus();
                return;
            }
            addStock.SupplierId = Convert.ToInt32(comboBoxSupplierId.SelectedValue);
            addStock.ProductId = Convert.ToInt32(comboBoxPruductId.SelectedValue);
            addStock.Qty = Convert.ToInt32(numericUpDownQty.Value);
            addStock.Cost = Convert.ToDouble(textBoxCost.Text.Trim());
            addStock.UpdateAt= DateTime.Now;
            addStock.CreateBy = LogIn.IdUserLogIn;
            addStock.Total = addStock.Cost * addStock.Qty;
            addStock.Create(dataGridViewAddStock);
            comboBoxSupplierId.SelectedIndex = -1;
            comboBoxPruductId.SelectedIndex = -1;
            numericUpDownQty.Value = 0;
            textBoxCost.Clear();



        }

        private void ButtonDelete_Click(object sender, EventArgs e)
        {
            AddStock addStock = new AddStock();

            addStock.Delete(dataGridViewAddStock);
        }

        private void dataGridViewAddStock_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            AddStock addStock = new AddStock();
            
            addStock.TranSferDataToConterol(dataGridViewAddStock, comboBoxSupplierId, comboBoxPruductId, numericUpDownQty, textBoxCost);
        }

        private void ButtonUpdate_Click(object sender, EventArgs e)
        {
            AddStock addStock = new AddStock();
            if (comboBoxPruductId == null)
            {
                comboBoxPruductId.Focus();
                return;
            }
            if (comboBoxSupplierId == null)
            {
                comboBoxSupplierId.Focus();
                return;
            }
            if (string.IsNullOrEmpty(textBoxCost.Text.Trim()))
            {
                textBoxCost.Focus();
                return;
            }
            addStock.SupplierId = Convert.ToInt32(comboBoxSupplierId.SelectedValue);
            addStock.ProductId = Convert.ToInt32(comboBoxPruductId.SelectedValue);
            addStock.Qty = Convert.ToInt32(numericUpDownQty.Value);
            addStock.Cost = Convert.ToDouble(textBoxCost.Text.Trim());
            addStock.UpdateAt = DateTime.Now;
            addStock.UpdateBy = LogIn.IdUserLogIn;
            addStock.Total = addStock.Cost * addStock.Qty;
            addStock.Update(dataGridViewAddStock);
            comboBoxSupplierId.SelectedIndex = -1;
            comboBoxPruductId.SelectedIndex = -1;
            numericUpDownQty.Value = 0;
            textBoxCost.Clear();
        }

        private void textBoxSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            AddStock aadStock = new AddStock();
            if(e.KeyChar == (char)Keys.Enter)
            {
                if (string.IsNullOrWhiteSpace(textBoxSearch.Text))
                {
                    return;
                }

                aadStock.Id = Convert.ToInt32(textBoxSearch.Text.Trim());

                aadStock.Search(dataGridViewAddStock);

            }
            
            
        }
    }
}
