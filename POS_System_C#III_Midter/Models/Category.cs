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
    internal class Category:Action
    {
        public int Id { get; set; }
        public string CategoryName { get; set; }
        public string Status { get; set; }
        private string _sql;
        private int _rowEffecd;
        DataGridViewRow DGV=null;
        public override void Create(DataGridView dg)
        {
            try
            {
                this._sql = " insert into tblCategory(CategoryName,Status,CreateBy,CreateAt,UpdateBy,UpdateAt) " +
                    "values(@CategoryName,@Status,@CreateBy,@CreateAt,@UpdateBy,@UpdateAt);";
                Databesc.Cmd =new SqlCommand(this._sql,Databesc.Con);
                Databesc.Cmd.Parameters.AddWithValue("@CategoryName", this.CategoryName);
                Databesc.Cmd.Parameters.AddWithValue("@Status", this.Status);
                Databesc.Cmd.Parameters.AddWithValue("@CreateBy", this.CreateBy);
                Databesc.Cmd.Parameters.AddWithValue("@CreateAt", this.CreateAt);
                Databesc.Cmd.Parameters.AddWithValue("@UpdateBy", this.UpdateBy);
                Databesc.Cmd.Parameters.AddWithValue("@UpdateAt", this.UpdateAt);
                this._rowEffecd = Databesc.Cmd.ExecuteNonQuery();
                if(this._rowEffecd ==1)
                {
                    MessageBox.Show("Category Created Successfully");
                    this.GetData(dg);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Create Category" + ex.Message);
            }
        }
        public override void GetData(DataGridView dg)
        {
            try
            {
               
                this._sql = "select*from tblCategory;";
                Databesc.Cmd = new SqlCommand(this._sql, Databesc.Con);
               
                Databesc.Cmd.ExecuteNonQuery();
                Databesc.da = new SqlDataAdapter(Databesc.Cmd);
                Databesc.tbl = new DataTable();
                Databesc.da.Fill(Databesc.tbl);
                dg.Rows.Clear();
                foreach(DataRow r in Databesc.tbl.Rows)
                {
                    this.Id = int.Parse(r["Id"].ToString());
                    this.CategoryName = r["CategoryName"].ToString();
                    this.Status = r["Status"].ToString();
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
                        this.CategoryName,
                        this.Status,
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
                MessageBox.Show("Error GetData Category:" + ex.Message);
            }
        }
        public override void Delete(DataGridView dg)
        {
            try
            {
                if(dg.Rows.Count==0) { return; }
                var click = MessageBox.Show("do yuo want to Delete Category ?", "Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (click != DialogResult.Yes) { return; }
                this.DGV = new DataGridViewRow();
                this.DGV = dg.SelectedRows[0];
                this.Id = int.Parse(this.DGV.Cells[0].Value.ToString());
                this._sql = "delete from tblCategory where Id=@Id";
                Databesc.Cmd = new SqlCommand(this._sql, Databesc.Con);
                Databesc.Cmd.Parameters.AddWithValue("@Id",this.Id);
                this._rowEffecd = Databesc.Cmd.ExecuteNonQuery();
                if(this._rowEffecd == 1)
                {
                    MessageBox.Show("Category Delete Successfully");
                    dg.Rows.Remove(this.DGV);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Delete Category:" + ex.Message);
            }
        }
        public void TranSferdataToControl(DataGridView dg,TextBox textBoxCategoryName,RadioButton radioButtonTrue,RadioButton radioButtonFalse)
        {
            try
            {
                Category category = new Category();
                if (dg.Rows.Count == 0) { return; }
                this.DGV = new DataGridViewRow();
                this.DGV = dg.SelectedRows[0];
                textBoxCategoryName.Text = this.DGV.Cells[1].Value.ToString();
                string status = this.DGV.Cells[2].Value.ToString().Trim();
                if (status == "True")
                {
                    radioButtonTrue.Checked = true;
                    radioButtonFalse.Checked = false;
                }
                else
                {
                    radioButtonTrue.Checked = false;
                    radioButtonFalse.Checked = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error TranSferdataToControl Category:" + ex.Message);
            }
        }
        public override void Update(DataGridView dg)
        {
            try
            {
                if (dg.Rows.Count == 0) return;
                this.DGV = new DataGridViewRow();
                this.DGV = dg.SelectedRows[0];
                this.Id = int.Parse(this.DGV.Cells[0].Value.ToString());
                this._sql = "UPDATE tblCategory SET CategoryName=@CategoryName, Status=@Status ,UpdateBy=@UpdateBy,UpdateAt=@UpdateAt WHERE Id=@Id;";
                Databesc.Cmd = new SqlCommand(this._sql, Databesc.Con);
                Databesc.Cmd.Parameters.AddWithValue("@Id", this.Id);
                Databesc.Cmd.Parameters.AddWithValue("@CategoryName", this.CategoryName);
                Databesc.Cmd.Parameters.AddWithValue("@Status", this.Status);
                Databesc.Cmd.Parameters.AddWithValue("@UpdateBy", this.UpdateBy);
                Databesc.Cmd.Parameters.AddWithValue("@UpdateAt", this.UpdateAt);
                this._rowEffecd = Databesc.Cmd.ExecuteNonQuery();
                if (this._rowEffecd == 1)
                {
                    MessageBox.Show("Category Update Successfully","successfuly");
                    this.GetData(dg);
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Update Category:" + ex.Message);
            }
        }
        public override void Search(DataGridView dg)
        {
            try
            {
                this._sql = "SELECT * FROM tblCategory WHERE CategoryName LIKE '%' + @CategoryName + '%';";
                Databesc.Cmd =new SqlCommand(this._sql,Databesc.Con);
                Databesc.Cmd.Parameters.AddWithValue("@CategoryName", this.CategoryName);
                Databesc.Cmd.ExecuteNonQuery();
                Databesc.da = new SqlDataAdapter(Databesc.Cmd);
                Databesc.tbl = new DataTable();
                Databesc.da.Fill(Databesc.tbl);
                dg.Rows.Clear();
                foreach (DataRow r in Databesc.tbl.Rows)
                {
                    this.Id = int.Parse(r["Id"].ToString());
                    this.CategoryName = r["CategoryName"].ToString();
                    this.Status = r["Status"].ToString();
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
                        this.CategoryName,
                        this.Status,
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
                MessageBox.Show("Error Search Category:" + ex.Message);
            }
        }
    }

}
