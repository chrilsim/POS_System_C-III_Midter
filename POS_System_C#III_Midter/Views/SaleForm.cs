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
    public partial class SaleForm : Form
    {
        public SaleForm()
        {
            InitializeComponent();
            panelSearch.Visible= false;
            Databesc.ConectionDB();
            Sale sale = new Sale();
            sale.GetData(dataGridViewSale);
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


            this._sql = "SELECT Id FROM tblUser";
            Databesc.Cmd = new SqlCommand(this._sql, Databesc.Con);
            Databesc.da = new SqlDataAdapter(Databesc.Cmd);
            Databesc.tbl = new DataTable();
            Databesc.da.Fill(Databesc.tbl);
            comboBoxUserId.DataSource = Databesc.tbl;
            comboBoxUserId.DisplayMember = "Id";
            comboBoxUserId.ValueMember = "Id";
            comboBoxUserId.SelectedIndex = -1;
            // --- Load Role IDs ---
            this._sql = "SELECT Id FROM tblCustomer";
            Databesc.Cmd = new SqlCommand(this._sql, Databesc.Con);
            Databesc.da = new SqlDataAdapter(Databesc.Cmd);
            Databesc.tbl = new DataTable();
            Databesc.da.Fill(Databesc.tbl);
            comboBoxCustomerId.DataSource = Databesc.tbl;
            comboBoxCustomerId.DisplayMember = "Id";
            comboBoxCustomerId.ValueMember = "Id";
            comboBoxCustomerId.SelectedIndex = -1;



        }
        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void ButtonSearch_Click(object sender, EventArgs e)
        {
            panelSearch.Visible = true;
        }

        private void toolStripLabel1_Click(object sender, EventArgs e)
        {

        }

        private void ButtonCreate_Click(object sender, EventArgs e)
        {
            Sale sale = new Sale();
            SaleDetail detail = new SaleDetail();
            sale.CustomerId = int.Parse(comboBoxCustomerId.Text.Trim());
            sale.UserId=int.Parse(comboBoxUserId.Text.Trim());
            sale.SaleDate = dateTimePickerSaleDate.Value;
            sale.Create(dataGridViewSale);
        }

        private void ButtonDelete_Click(object sender, EventArgs e)
        {
            Sale sale = new Sale();
            sale.Delete(dataGridViewSale);
        }

        private void dataGridViewSale_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            Sale sale= new Sale();
            sale.TransferDataToControl(dataGridViewSale,comboBoxCustomerId,comboBoxUserId);

        }
    }
}
