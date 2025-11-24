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
    public partial class SaleDetailForm : Form
    {
        public SaleDetailForm()
        {
            InitializeComponent();
            Databesc.ConectionDB();
            SaleDetail saleDetail = new SaleDetail();
            saleDetail.GetData(dataGridViewSaleDetail);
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
        private string _sql = "";
        public void LoadComboBoxes()
        {

            this._sql = "SELECT Id FROM tblSale";
            Databesc.Cmd = new SqlCommand(this._sql, Databesc.Con);
            Databesc.da = new SqlDataAdapter(Databesc.Cmd);
            Databesc.tbl = new DataTable();
            Databesc.da.Fill(Databesc.tbl);
            comboBoxSaleId.DataSource = Databesc.tbl;
            comboBoxSaleId.DisplayMember = "Id";
            comboBoxSaleId.ValueMember = "Id";
            comboBoxSaleId.SelectedIndex = -1;
            // --- Load Role IDs ---
            this._sql = "SELECT Id FROM tblProduct";
            Databesc.Cmd = new SqlCommand(this._sql, Databesc.Con);
            Databesc.da = new SqlDataAdapter(Databesc.Cmd);
            Databesc.tbl = new DataTable();
            Databesc.da.Fill(Databesc.tbl);
            comboBoxProductId.DataSource = Databesc.tbl;
            comboBoxProductId.DisplayMember = "Id";
            comboBoxProductId.ValueMember = "Id";
            comboBoxProductId.SelectedIndex = -1;



        }
        private void ButtonCreate_Click(object sender, EventArgs e)
        {
            SaleDetail saleDetail = new SaleDetail();
            if (string.IsNullOrWhiteSpace(comboBoxSaleId.Text)){
                comboBoxSaleId.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(comboBoxProductId.Text))
            {
                comboBoxProductId.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(numericUpDownQty.Text))
            {
                numericUpDownQty.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(textBoxPrice.Text))
            {
                textBoxPrice.Focus();
                return;
            }
            saleDetail.SaleId = int.Parse(comboBoxSaleId.Text.Trim());
            saleDetail.ProductId = int.Parse(comboBoxProductId.Text.Trim());
            saleDetail.Qty = int.Parse(numericUpDownQty.Text.Trim());
            saleDetail.Price = Convert.ToDouble(textBoxPrice.Text.Trim());
            saleDetail.Amount = saleDetail.Price*saleDetail.Qty;
            saleDetail.Create(dataGridViewSaleDetail);
            comboBoxSaleId.SelectedValue = -1;
            comboBoxProductId.SelectedValue = -1;
            numericUpDownQty.Value = 0;
            textBoxPrice.Clear();
        }

        private void ButtonDelete_Click(object sender, EventArgs e)
        {
            SaleDetail saleDetail = new SaleDetail();
            saleDetail.Delete(dataGridViewSaleDetail);
        }

        private void dataGridViewSaleDetail_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            SaleDetail saleDetail =new SaleDetail();
            saleDetail.TranSferDataToControl(dataGridViewSaleDetail, comboBoxSaleId, comboBoxProductId, numericUpDownQty, textBoxPrice);

        }

        private void ButtonUpdate_Click(object sender, EventArgs e)
        {
            SaleDetail saleDetail = new SaleDetail();
            if (string.IsNullOrWhiteSpace(comboBoxSaleId.Text))
            {
                comboBoxSaleId.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(comboBoxProductId.Text))
            {
                comboBoxProductId.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(numericUpDownQty.Text))
            {
                numericUpDownQty.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(textBoxPrice.Text))
            {
                textBoxPrice.Focus();
                return;
            }
            saleDetail.SaleId = int.Parse(comboBoxSaleId.Text.Trim());
            saleDetail.ProductId = int.Parse(comboBoxProductId.Text.Trim());
            saleDetail.Qty = int.Parse(numericUpDownQty.Text.Trim());
            saleDetail.Price = Convert.ToDouble(textBoxPrice.Text.Trim());
            saleDetail.Amount = saleDetail.Price * saleDetail.Qty;
            saleDetail.Update(dataGridViewSaleDetail);
            comboBoxSaleId.SelectedValue = -1;
            comboBoxProductId.SelectedValue = -1;
            numericUpDownQty.Value = -1;
            textBoxPrice.Clear();
        }

        private void textBoxSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(e.KeyChar ==(char)Keys.Enter)
            {
                SaleDetail saleDetail = new SaleDetail();
                if (string.IsNullOrWhiteSpace(textBoxSearch.Text))
                {
                    return;
                }
                saleDetail.Id = int.Parse(textBoxSearch.Text.Trim());
                saleDetail.Search(dataGridViewSaleDetail);

            }
        }
    }
}
