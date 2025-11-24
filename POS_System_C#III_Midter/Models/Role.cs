using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Data;

namespace POS_System_C_III_Midter.Models
{
    internal class Role:Action
    {
        public int Id { get; set; }
        public string RoleName { get; set; }
        public string Status { get; set; }
        private string _sql = "";
        private int _rowEffectd;
        
        DataGridViewRow DGV = null;
        public override void Create(DataGridView dg)
        {
            try
            {
                this._sql = "insert into tblRole(RoleName,CreateBy,CreateAt,UpdateBy,UpdateAt) values(@RoleName,@CreateBy,@CreateAt,@UpdateBy,@UpdateAt);";
                Databesc.Cmd = new SqlCommand(this._sql, Databesc.Con);
                Databesc.Cmd.Parameters.AddWithValue("@RoleName", this.RoleName);
                Databesc.Cmd.Parameters.AddWithValue("@CreateBy", this.CreateBy);
                Databesc.Cmd.Parameters.AddWithValue("@CreateAt", this.CreateAt);
                Databesc.Cmd.Parameters.AddWithValue("@UpdateBy", this.UpdateBy);
                Databesc.Cmd.Parameters.AddWithValue("@UpdateAt", this.UpdateAt);
                this._rowEffectd = Databesc.Cmd.ExecuteNonQuery();
                if (this._rowEffectd == 1)
                {
                    MessageBox.Show("Create Role Successfuly:");
                    this.GetData(dg);

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Create Roole:" + ex.Message);
            }
            
        }
        public override void GetData(DataGridView dg)
        {
            try
            {
                this._sql = "SELECT * FROM tblRole;";
                Databesc.Cmd = new SqlCommand(this._sql, Databesc.Con);
                Databesc.Cmd.ExecuteNonQuery();
                Databesc.da= new SqlDataAdapter(Databesc.Cmd);
                Databesc.tbl= new DataTable();
                Databesc.da.Fill(Databesc.tbl);
                dg.Rows.Clear();
                foreach (DataRow r in Databesc.tbl.Rows)
                {
                    this.Id= int.Parse(r["Id"].ToString());
                    this.RoleName = r["RoleName"].ToString();
                    this.CreateBy = r["CreateBy"] != DBNull.Value ? Convert.ToInt32(r["CreateBy"]) :0;
                    this.UpdateBy = r["UpdateBy"] != DBNull.Value ? Convert.ToInt32(r["UpdateBy"]) : 0;
                    if (r["CreateAt"] != DBNull.Value)
                    {
                        this.CreateAt = Convert.ToDateTime(r["CreateAt"]);
                    }
                    
                    if (r["UpdateAt"] != DBNull.Value)
                    {
                        this.UpdateAt = Convert.ToDateTime(r["UpdateAt"]);
                    }

                    object[] Row = {
                    this.Id,
                    this.RoleName,
                    this.CreateBy,
                    this.CreateAt == DateTime.MinValue ? "" : this.CreateAt.ToString("yyyy-MM-dd ,HH:mm"),
                    this.UpdateBy,
                    this.UpdateAt == DateTime.MinValue ? "" : this.UpdateAt.ToString("yyyy-MM-dd")
                    };
                    dg.Rows.Add(Row);

                }


            }
            catch (Exception ex) 
            {
                MessageBox.Show("Error GetData Role:" + ex.Message);
            }
        }
        public override void Delete(DataGridView dg)
        {
            try
            {
                if(dg.Rows.Count== 0) { return; }
                var click = MessageBox.Show("Do you want to Delete Role?", "Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (click != DialogResult.Yes) { return; }
                this.DGV = new DataGridViewRow();
                this.DGV = dg.SelectedRows[0];
                this.Id = int.Parse(this.DGV.Cells[0].Value.ToString());
                this._sql = "delete from tblRole where Id=@Id";
                Databesc.Cmd = new SqlCommand(this._sql,Databesc.Con);
                Databesc.Cmd.Parameters.AddWithValue("@Id",this.Id);
                this._rowEffectd= Databesc.Cmd.ExecuteNonQuery();
                if(this._rowEffectd== 1)
                {
                    MessageBox.Show("Delete Role Successfuly");
                    dg.Rows.Remove(this.DGV);

                }

            }
            catch (Exception ex) 
            {
                MessageBox.Show(" Error Delete Role :"+ex.Message);
            }
            
        }
        public void TransferDataTocontrol(DataGridView dg,ComboBox comboBoxRoleName ,RadioButton radioButtonTrue,RadioButton radioButtonFale)
        {
            try
            {
                if (dg.Rows.Count == 0) { return; }
                Role role = new Role();
                this.DGV = new DataGridViewRow();
                this.DGV = dg.SelectedRows[0];
                comboBoxRoleName.Text = DGV.Cells[1].Value.ToString();
                string status = this.DGV.Cells[2].Value.ToString();

                if (status == "True" || status == "1")
                {
                    radioButtonTrue.Checked = true;
                    radioButtonFale.Checked = false;
                }
                else
                {
                    radioButtonTrue.Checked = false;
                    radioButtonFale.Checked = true;
                }

            }
            catch(Exception ex)
            {
                MessageBox.Show("Error TransferData Role:" + ex.Message);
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
                this._sql = " UPDATE tblRole SET  RoleName = @RoleName , UpdateBy=@UpdateBy, UpdateAt = @UpdateAt WHERE Id = @Id;";
                Databesc.Cmd = new SqlCommand(this._sql, Databesc.Con);
                Databesc.Cmd.Parameters.AddWithValue("@Id", this.Id);
                Databesc.Cmd.Parameters.AddWithValue("@RoleName", this.RoleName);
                Databesc.Cmd.Parameters.AddWithValue("@Status", this.Status);
                Databesc.Cmd.Parameters.AddWithValue("@UpdateBy", this.UpdateBy);
                Databesc.Cmd.Parameters.AddWithValue("@UpdateAt", this.UpdateAt);

                this._rowEffectd = Databesc.Cmd.ExecuteNonQuery();
                if (this._rowEffectd == 1)
                {
                    MessageBox.Show("Update Role Successfuly");
                    this.GetData(dg);
                }

            }
            catch(Exception ex)
            {
                MessageBox.Show("Error Update Role:" + ex.Message);
            }
           
        }
        public override void Search(DataGridView dg)
        {
            try
            {
                this._sql = " SELECT * FROM tblRole WHERE RoleName LIKE '%' + @RoleName + '%';";
                Databesc.Cmd = new SqlCommand(this._sql, Databesc.Con);
                Databesc.Cmd.Parameters.AddWithValue("@RoleName", this.RoleName);
                Databesc.Cmd.ExecuteNonQuery();
                Databesc.da = new  SqlDataAdapter(Databesc.Cmd);
                Databesc.tbl= new DataTable();
                Databesc.da.Fill(Databesc.tbl);
                dg.Rows.Clear();
                foreach(DataRow r in Databesc.tbl.Rows)
                {
                    this.Id= int.Parse(r["Id"].ToString());
                    this.RoleName = r["RoleName"].ToString();
                    this.CreateBy = r["CreateBy"] != DBNull.Value ? Convert.ToInt32(r["CreateBy"]) : 0;
                    this.UpdateBy = r["UpdateBy"] != DBNull.Value ? Convert.ToInt32(r["UpdateBy"]) : 0;
                    if (r["CreateAt"] != DBNull.Value)
                    {
                        this.CreateAt = Convert.ToDateTime(r["CreateAt"]);
                    }

                    if (r["UpdateAt"] != DBNull.Value)
                    {
                        this.UpdateAt = Convert.ToDateTime(r["UpdateAt"]);
                    }
                    object[] Row = {
                    this.Id,
                    this.RoleName,
                    this.CreateBy,
                    this.CreateAt == DateTime.MinValue ? "" : this.CreateAt.ToString("yyyy-MM-dd ,HH:mm"),
                    this.UpdateBy,
                    this.UpdateAt == DateTime.MinValue ? "" :this.UpdateAt.ToString("yyyy-MM-dd")
                    };
                    dg.Rows.Add(Row);

                }



            }
            catch(Exception ex)
            {
                MessageBox.Show("Error Search Role:" + ex.Message);
            }
        }
      
    }
}
