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
    internal class AddStock:Action
    {
        public int Id { get; set; }
        public int SupplierId { get; set; }
        public double Qty { get; set; }
        public int ProductId { get; set; }
        public double Cost { get; set; }
        public double Total { get; set; }
        private string _sql = "";
        private int _rowEffectd;
        DataGridViewRow DGV = null;
        public override void Create(DataGridView dg)
        {
            try
            {

                this.Total = this.Cost * this.Qty;
                this._sql = @"INSERT INTO tblStock
                               (SupplierId, ProductId, Qty, Cost, Total, CreateBy, CreateAt, UpdateBy, UpdateAt)
                               VALUES (@SupplierId, @ProductId, @Qty, @Cost, @Total, @CreateBy, @CreateAt, @UpdateBy, @UpdateAt);";

                Databesc.Cmd = new SqlCommand(this._sql, Databesc.Con);
                Databesc.Cmd.Parameters.AddWithValue("@SupplierId", this.SupplierId);
                Databesc.Cmd.Parameters.AddWithValue("@ProductId", this.ProductId);
                Databesc.Cmd.Parameters.AddWithValue("@Qty", this.Qty);
                Databesc.Cmd.Parameters.AddWithValue("@Cost", this.Cost);
                Databesc.Cmd.Parameters.AddWithValue("@Total", this.Total);
                Databesc.Cmd.Parameters.AddWithValue("@CreateBy", this.CreateBy);
                Databesc.Cmd.Parameters.AddWithValue("@CreateAt", this.CreateAt);
                Databesc.Cmd.Parameters.AddWithValue("@UpdateBy", this.UpdateBy);
                Databesc.Cmd.Parameters.AddWithValue("@UpdateAt", this.UpdateAt);

                this._rowEffectd = Databesc.Cmd.ExecuteNonQuery();

                if (this._rowEffectd == 1)
                {
                    MessageBox.Show("Stock created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.GetData(dg);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Create Add Stock:" + ex.Message);
            }
        }
        public override void GetData(DataGridView dg)
        {
            try
            {
                this._sql = "Select *from tblStock; ";
                Databesc.Cmd = new SqlCommand(this._sql, Databesc.Con);
                Databesc.Cmd.ExecuteNonQuery();
                Databesc.da = new SqlDataAdapter(Databesc.Cmd);
                Databesc.tbl = new DataTable();
                Databesc.da.Fill(Databesc.tbl);
                dg.Rows.Clear();
                foreach (DataRow r in Databesc.tbl.Rows)
                {
                    this.Id = int.Parse(r["Id"].ToString());
                    this.SupplierId = int.Parse(r["SupplierId"].ToString());
                    this.ProductId = int.Parse(r["ProductId"].ToString());
                    this.Qty = int.Parse(r["Qty"].ToString());
                    this.Cost = Convert.ToDouble(r["Cost"].ToString());
                    this.Total = Convert.ToDouble(r["Total"].ToString()); 
                    this.CreateBy = int.Parse(r["CreateBy"].ToString());
                    if (r["CreateAt"] != DBNull.Value)
                    {
                        this.CreateAt = Convert.ToDateTime(r["CreateAt"]);
                    }
                    this.UpdateBy = int.Parse(r["UpdateBy"].ToString());
                    if (r["UpdateAt"] != DBNull.Value)
                    {
                        this.UpdateAt = Convert.ToDateTime(r["UpdateAt"]);
                    }

                    object[] row =
                    {
                        this.Id,
                        this.SupplierId,
                        this.ProductId,
                        this.Qty,
                        this.Cost,
                        this.Total,
                        this.CreateBy,
                        this.CreateAt.ToString("yyyy-MM-dd"),
                        this.UpdateBy,
                       this.UpdateAt.ToString("yyyy-MM-dd")
                    };
                    dg.Rows.Add(row);

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error GetData Add Stock:" + ex.Message);
            }
        }
        public override void Delete(DataGridView dg)
        {
            try
            {
                if (dg.Rows.Count == 0) return;
                var click = MessageBox.Show("Do you want to Delete Stock", "Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (click != DialogResult.Yes) return;
                this.DGV =new DataGridViewRow();
                this.DGV = dg.SelectedRows[0];
                this.Id= int.Parse(this.DGV.Cells[0].Value.ToString());
                this._sql = "DELETE FROM tblStock WHERE Id = @Id;";
                Databesc.Cmd = new SqlCommand(this._sql,Databesc.Con);
                Databesc.Cmd.Parameters.AddWithValue("@Id", this.Id);
                this._rowEffectd= Databesc.Cmd.ExecuteNonQuery();
                if(this._rowEffectd == 1)
                {
                    MessageBox.Show("Stock deleted successfully!", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dg.Rows.Remove(this.DGV);
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show("Error GetData Add Stock:" + ex.Message);
            }
        }
        public void TranSferDataToConterol(DataGridView dg,ComboBox comboBoxSupplierId,ComboBox comboBoxProductId,
            NumericUpDown numericUpDownQty,TextBox textBoxCost)
        {
            try
            {
                if (dg.Rows.Count == 0) return;
                this.DGV = new DataGridViewRow();
                this.DGV = dg.SelectedRows[0];

                this._sql = "SELECT Id, Name FROM tblProduct;";
                Databesc.Cmd = new SqlCommand(this._sql, Databesc.Con);
                Databesc.da = new SqlDataAdapter(Databesc.Cmd);
                DataTable tblProduct = new DataTable();
                Databesc.da.Fill(tblProduct);
                comboBoxProductId.DataSource = tblProduct;
                comboBoxProductId.DisplayMember = "Name";
                comboBoxProductId.ValueMember = "Id";

                this._sql = "SELECT Id, Name FROM tblSupplier;";
                Databesc.Cmd = new SqlCommand(this._sql, Databesc.Con);
                Databesc.da = new SqlDataAdapter(Databesc.Cmd);
                DataTable tblSupplier = new DataTable();
                Databesc.da.Fill(tblSupplier);
                comboBoxSupplierId.DataSource = tblSupplier;
                comboBoxSupplierId.DisplayMember = "Name";
                comboBoxSupplierId.ValueMember = "Id";

                comboBoxSupplierId.SelectedValue = Convert.ToInt32(this.DGV.Cells[1].Value);
                comboBoxProductId.SelectedValue = Convert.ToInt32(this.DGV.Cells[2].Value);
                numericUpDownQty.Value = Convert.ToDecimal(this.DGV.Cells[3].Value);
                textBoxCost.Text = this.DGV.Cells[4].Value.ToString();


            }
            catch (Exception ex)
            {
                MessageBox.Show("Error TranSferDataToConterol Add Stock:" + ex.Message);
            }
        }
        public override void Update(DataGridView dg)
        {
            try
            {
                this.Total = this.Cost * this.Qty;
                if (dg.Rows.Count == 0) { return; }
                this.DGV = new DataGridViewRow();
                this.DGV = dg.SelectedRows[0];
                this.Id = int.Parse(this.DGV.Cells[0].Value.ToString());
                this._sql = "UPDATE tblStock SET  SupplierId = @SupplierId,ProductId = @ProductId,Qty = @Qty,  Cost = @Cost ,Total=@Total,UpdateBy=@UpdateBy, UpdateAt = @UpdateAt WHERE Id = @Id;";
                Databesc.Cmd = new SqlCommand(this._sql, Databesc.Con);
                Databesc.Cmd.Parameters.AddWithValue("@Id", this.Id);
                Databesc.Cmd.Parameters.AddWithValue("@SupplierId", this.SupplierId);
                Databesc.Cmd.Parameters.AddWithValue("@ProductId", this.ProductId);
                Databesc.Cmd.Parameters.AddWithValue("@Qty", this.Qty);
                Databesc.Cmd.Parameters.AddWithValue("@Cost", this.Cost);
                Databesc.Cmd.Parameters.AddWithValue("@Total", this.Total);
                Databesc.Cmd.Parameters.AddWithValue("@UpdateBy", this.UpdateBy);
                Databesc.Cmd.Parameters.AddWithValue("@UpdateAt", this.UpdateAt);

                this._rowEffectd = Databesc.Cmd.ExecuteNonQuery();
                if (this._rowEffectd == 1)
                {
                    MessageBox.Show("Update User SuccessFuly");
                    this.GetData(dg);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Update Add Stock:" + ex.Message);
            }
        }
        public override void Search(DataGridView dg)
        {
            try
            {
                this._sql = "SELECT * FROM tblStock WHERE Id=@Id;";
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
                    this.SupplierId = int.Parse(r["SupplierId"].ToString());
                    this.ProductId = int.Parse(r["ProductId"].ToString());
                    this.Qty = int.Parse(r["Qty"].ToString());
                    this.Cost = Convert.ToDouble(r["Cost"].ToString());
                    this.Total = Convert.ToDouble(r["Total"].ToString());
                    this.CreateBy = int.Parse(r["CreateBy"].ToString());
                    if (r["CreateAt"] != DBNull.Value)
                    {
                        this.CreateAt = Convert.ToDateTime(r["CreateAt"]);
                    }
                    this.UpdateBy = int.Parse(r["UpdateBy"].ToString());
                    if (r["UpdateAt"] != DBNull.Value)
                    {
                        this.UpdateAt = Convert.ToDateTime(r["UpdateAt"]);
                    }

                    object[] row =
                    {
                        this.Id,
                        this.SupplierId,
                        this.ProductId,
                        this.Qty,
                        this.Cost,
                        this.Total,
                        this.CreateBy,
                        this.CreateAt.ToString("yyyy-MM-dd"),
                        this.UpdateBy,
                        this.UpdateAt.ToString("yyyy-MM-dd")
                    };
                    dg.Rows.Add(row);

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Search Add Stock:" + ex.Message);
            }
        }

    }
}
