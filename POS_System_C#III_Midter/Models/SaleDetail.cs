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
    internal class SaleDetail : Action
    {
        public int Id { get; set; }
        public int SaleId { get; set; }
        public int ProductId { get; set; }
        public int Qty { get; set; }
        public Double Price { get; set; }
        public Double Amount { get; set; }
        private string _sql = "";
        private int _rowEffectd;
        DataGridViewRow DGV = null;
        public override void Create(DataGridView dg)
        {
            try
            {
                this._sql =
                   "INSERT INTO tblSaleDetail(SaleId, ProductId, Qty, Price, Amount) " +
                   "VALUES (@SaleId, @ProductId, @Qty, @Price, @Amount);";


                Databesc.Cmd = new SqlCommand(this._sql, Databesc.Con);
                Databesc.Cmd.Parameters.AddWithValue("@SaleId", this.SaleId);
                Databesc.Cmd.Parameters.AddWithValue("@ProductId", this.ProductId);
                Databesc.Cmd.Parameters.AddWithValue("@Qty", this.Qty);
                Databesc.Cmd.Parameters.AddWithValue("@Price", this.Price);
                Databesc.Cmd.Parameters.AddWithValue("@Amount", this.Amount);


                this._rowEffectd = Databesc.Cmd.ExecuteNonQuery();

                if (this._rowEffectd == 1)
                {
                    MessageBox.Show("SaleDetail Created Successfully");
                    this.GetData(dg);

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Create User:" + ex.Message);
            }
        }
        public override void GetData(DataGridView dg)
        {
            try
            {
                this._sql = "select *from tblSaleDetail;";
                Databesc.Cmd = new SqlCommand(this._sql, Databesc.Con);
                Databesc.Cmd.ExecuteNonQuery();
                Databesc.da = new SqlDataAdapter(Databesc.Cmd);
                Databesc.tbl = new DataTable();
                Databesc.da.Fill(Databesc.tbl);
                dg.Rows.Clear();
                foreach (DataRow r in Databesc.tbl.Rows)
                {
                    this.Id = int.Parse(r["Id"].ToString());
                    this.SaleId = int.Parse(r["SaleId"].ToString());
                    this.ProductId = int.Parse(r["ProductId"].ToString());
                    this.Qty = int.Parse(r["Qty"].ToString());
                    this.Price = Convert.ToDouble(r["Price"].ToString());
                    this.Amount = Convert.ToDouble(r["Amount"].ToString());


                    object[] row = {
                        this.Id,
                        this.SaleId,
                        this.ProductId,
                        this.Qty,
                        this.Price,
                        this.Amount,

                    };

                    dg.Rows.Add(row);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error GetDara SaleSetail:" + ex.Message);

            }
        }
        public override void Delete(DataGridView dg)
        {
            try
            {

                if (dg.Rows.Count == 0) { return; }
                var click = MessageBox.Show("Do you want to Delete SaleSetail?", " Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (click != DialogResult.Yes) { return; }
                this.DGV = new DataGridViewRow();
                this.DGV = dg.SelectedRows[0];
                this.Id = int.Parse(this.DGV.Cells[0].Value.ToString());
                this._sql = "delete from tblSaleDetail where Id=@Id";
                Databesc.Cmd = new SqlCommand(this._sql, Databesc.Con);
                Databesc.Cmd.Parameters.AddWithValue("@Id", this.Id);
                this._rowEffectd = Databesc.Cmd.ExecuteNonQuery();
                if (this._rowEffectd == 1)
                {
                    MessageBox.Show("Delete User Successfuly");
                    dg.Rows.Remove(this.DGV);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Delete SaleSetail:" + ex.Message);

            }
        }
        public void TranSferDataToControl(DataGridView dg, ComboBox comboBoxSaleId, ComboBox comboBoxProductId
            , NumericUpDown numericUpDownQty, TextBox textBoxPrice)
        {
            try
            {
                User user = new User();
                if (dg.Rows.Count == 0) { return; }
                this.DGV = new DataGridViewRow();
                this.DGV = dg.SelectedRows[0];
                comboBoxSaleId.Text = this.DGV.Cells[1].Value.ToString();
                comboBoxProductId.Text = this.DGV.Cells[2].Value.ToString();
                numericUpDownQty.Text = this.DGV.Cells[3].Value.ToString();
                textBoxPrice.Text = this.DGV.Cells[4].Value.ToString();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error TranSferDataToControl" + ex.Message);
            }


        }
        public override void Update(DataGridView dg)
        {
            try
            {
                if (dg.Rows.Count == 0) { return; }
                this.DGV = new DataGridViewRow();
                this.DGV = dg.SelectedRows[0];
                this.Id = int.Parse(this.DGV.Cells[0].Value.ToString());
                this._sql = "UPDATE tblSaleDetail SET  SaleId = @SaleId,ProductId = @ProductId,Qty = @Qty,  Price = @Price,Amount = @Amount WHERE Id = @Id;";
                Databesc.Cmd = new SqlCommand(this._sql, Databesc.Con);
                Databesc.Cmd.Parameters.AddWithValue("@Id", this.Id);
                Databesc.Cmd.Parameters.AddWithValue("@SaleId", this.SaleId);
                Databesc.Cmd.Parameters.AddWithValue("@ProductId", this.ProductId);
                Databesc.Cmd.Parameters.AddWithValue("@Qty", this.Qty);
                Databesc.Cmd.Parameters.AddWithValue("@Price", this.Price);
                Databesc.Cmd.Parameters.AddWithValue("@Amount", this.Amount);

                this._rowEffectd = Databesc.Cmd.ExecuteNonQuery();
                if (this._rowEffectd == 1)
                {
                    MessageBox.Show("Update SaleDetail SuccessFuly");
                    this.GetData(dg);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Update User :" + ex.Message);
            }
        }
        public override void Search(DataGridView dg)
        {
            try
            {
                this._sql = "SELECT * FROM tblSaleDetail WHERE Id = @Id;";
                Databesc.Cmd = new SqlCommand(this._sql, Databesc.Con);
                Databesc.Cmd.Parameters.AddWithValue("@Id", this.Id);
                Databesc.Cmd.ExecuteNonQuery();
                Databesc.da = new SqlDataAdapter(Databesc.Cmd);
                Databesc.tbl = new DataTable();
                Databesc.da.Fill(Databesc.tbl);
                dg.Rows.Clear();
                foreach (DataRow r in Databesc.tbl.Rows)
                {
                    this.Id = int.Parse(r["Id"].ToString());
                    this.SaleId = int.Parse(r["SaleId"].ToString());
                    this.ProductId = int.Parse(r["ProductId"].ToString());
                    this.Qty = int.Parse(r["Qty"].ToString());
                    this.Price = Convert.ToDouble(r["Price"].ToString());
                    this.Amount = Convert.ToDouble(r["Amount"].ToString());


                    object[] row = {
                        this.Id,
                        this.SaleId,
                        this.ProductId,
                        this.Qty,
                        this.Price,
                        this.Amount,

                    };
                    dg.Rows.Add(row);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Search User:" + ex.Message);

            }
        }
    }
    
}
