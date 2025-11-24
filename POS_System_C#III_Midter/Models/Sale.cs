using POS_System_C_III_Midter.Views;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace POS_System_C_III_Midter.Models
{
    internal class Sale : Action
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public DateTime SaleDate { get; set; }
        public int UserId { get; set; }
        public double TotalAmount { get; set; }
        private string _sql = "";
        private int _rowEffectd;
        DataGridViewRow DGV = null;
        public override void Create(DataGridView dg)
        {
            try
            {
                this._sql =
                    "INSERT INTO tblSale(CustomerId, UserId, SaleDate, TotalAmount) " +
                    "VALUES (@CustomerId, @UserId, @SaleDate, @TotalAmount);";
                Databesc.Cmd = new SqlCommand(this._sql, Databesc.Con);
                Databesc.Cmd.Parameters.AddWithValue("@CustomerId", this.CustomerId);
                Databesc.Cmd.Parameters.AddWithValue("@UserId", this.UserId);
                Databesc.Cmd.Parameters.AddWithValue("@SaleDate", this.SaleDate);
                Databesc.Cmd.Parameters.AddWithValue("@TotalAmount", this.TotalAmount);

                this._rowEffectd = Databesc.Cmd.ExecuteNonQuery();

                if (this._rowEffectd == 1)
                {
                    MessageBox.Show("Sale Created Successfully");
                    this.GetData(dg);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Create Sale:" + ex.Message);
            }
        }
        public override void GetData(DataGridView dg)
        {
            try
            {
                this._sql = "select *from tblSale;";
                Databesc.Cmd = new SqlCommand(this._sql, Databesc.Con);
                Databesc.Cmd.ExecuteNonQuery();
                Databesc.da = new SqlDataAdapter(Databesc.Cmd);
                Databesc.tbl = new DataTable();
                Databesc.da.Fill(Databesc.tbl);
                dg.Rows.Clear();
                foreach (DataRow r in Databesc.tbl.Rows)
                {
                    this.Id = int.Parse(r["Id"].ToString());
                    this.CustomerId = int.Parse(r["CustomerId"].ToString());
                    this.UserId = int.Parse(r["UserId"].ToString());
                    this.SaleDate = Convert.ToDateTime(r["SaleDate"].ToString());
                    this.TotalAmount = Convert.ToDouble(r["TotalAmount"].ToString());

                    object[] row = {
                        this.Id,
                        this.CustomerId,
                        this.UserId,
                        this.SaleDate,
                        this.TotalAmount,
                    };

                    dg.Rows.Add(row);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error GetData Sale:" + ex.Message);
            }
        }
        public override void Delete(DataGridView dg)
        {
            try
            {
                if (dg.Rows.Count == 0) { return; }
                var click = MessageBox.Show("Do you want to Delete Sale?", " Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (click != DialogResult.Yes) { return; }
                this.DGV = new DataGridViewRow();
                this.DGV = dg.SelectedRows[0];
                this.Id = int.Parse(this.DGV.Cells[0].Value.ToString());
                this._sql = "DELETE FROM tblSale WHERE Id = @Id";
                Databesc.Cmd = new SqlCommand(this._sql, Databesc.Con);
                Databesc.Cmd.Parameters.AddWithValue("@Id", this.Id);
                this._rowEffectd = Databesc.Cmd.ExecuteNonQuery();
                if (this._rowEffectd == 1)
                {
                    MessageBox.Show("Delete Sale Successfuly");
                    dg.Rows.Remove(this.DGV);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Delete Sale:" + ex.Message);
            }
        }
        public void TransferDataToControl(DataGridView dg, ComboBox comboBoxCustomerId, ComboBox comboBoxUseId)
        {
            if (dg.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a row!");
                return;
            }
            this.DGV = new DataGridViewRow();
            this.DGV = dg.SelectedRows[0];
            this.Id = Convert.ToInt32(DGV.Cells[0].Value.ToString());
            this._sql = "SELECT * FROM tblSale WHERE Id=@Id;";
            Databesc.Cmd = new SqlCommand(this._sql, Databesc.Con);
            Databesc.Cmd.Parameters.AddWithValue("@Id", this.Id);
            Databesc.da = new SqlDataAdapter(Databesc.Cmd);
            Databesc.tbl = new DataTable();
            Databesc.da.Fill(Databesc.tbl);
            if (Databesc.tbl.Rows.Count > 0)
            {
                DataRow dr = Databesc.tbl.Rows[0];
                comboBoxCustomerId.Text = dr["CustomerId"].ToString();
                comboBoxUseId.Text = dr["UserId"].ToString();
            }
        }
    }
}
