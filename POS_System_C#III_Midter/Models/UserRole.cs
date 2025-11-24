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
    internal class UserRole:Action
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int RoleId { get; set; }
        private string _sql = "";
        private int _rowEffectd;
        DataGridViewRow DGV=null;
        public override void Create(DataGridView dg)
        {
            try
            {
                if (User.IdUser == 0 || User.IdRole == 0)
                {
                    MessageBox.Show("User or Role ID not found. Please check before creating UserRole.");
                    return;
                }

                this.CreateBy= LogIn.IdUserLogIn;
                this._sql = @"INSERT INTO tblUserRole( UserId,RoleId, CreateBy, CreateAt, UpdateBy, UpdateAt)
                         VALUES ( @UserId,@RoleId, @CreateBy, @CreateAt, @UpdateBy, @UpdateAt);";

                Databesc.Cmd = new SqlCommand(this._sql, Databesc.Con);
                Databesc.Cmd.Parameters.AddWithValue("@UserId", this.UserId);
                Databesc.Cmd.Parameters.AddWithValue("@RoleId", this.RoleId);
                Databesc.Cmd.Parameters.AddWithValue("@CreateAt", this.CreateAt);
                Databesc.Cmd.Parameters.AddWithValue("@CreateBy", this.CreateBy);
                Databesc.Cmd.Parameters.AddWithValue("@UpdateAt", this.UpdateAt);
                Databesc.Cmd.Parameters.AddWithValue("@UpdateBy", this.UpdateBy);
                

                this._rowEffectd = Databesc.Cmd.ExecuteNonQuery();

                if (this._rowEffectd == 1)
                {
                    
                    this.GetData(dg);
                    
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Create User Role Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        public override void GetData(DataGridView dg)
        {
            try
            {
                
                this._sql = "select *from tblUserRole;";
                Databesc.Cmd = new SqlCommand(this._sql, Databesc.Con);
                Databesc.Cmd.ExecuteNonQuery();
                Databesc.da = new SqlDataAdapter(Databesc.Cmd);
                Databesc.tbl = new DataTable();
                Databesc.da.Fill(Databesc.tbl);
                dg.Rows.Clear();
                foreach (DataRow r in Databesc.tbl.Rows)
                {
                    this.Id = int.Parse(r["Id"].ToString());
                    this.UserId = int.Parse(r["UserId"].ToString());
                    this.RoleId = int.Parse(r["RoleId"].ToString());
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

                    object[] row = {
                        this.Id,
                        this.UserId,
                        this.RoleId,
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
                MessageBox.Show("Error GetDara Role:" + ex.Message);

            }
        }
        public override void Delete(DataGridView dg)
        {
            try
            {
                if (dg.Rows.Count == 0) { return; }
                var click = MessageBox.Show("Do you want to delete User Role ?", "Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (click != DialogResult.Yes) { return; }
                this.DGV = new DataGridViewRow();
                this.DGV = dg.SelectedRows[0];
                this.Id = int.Parse(this.DGV.Cells[0].Value.ToString());    
                this._sql = "delete from tblUserRole where Id=@Id";
                Databesc.Cmd = new SqlCommand(this._sql,Databesc.Con);
                Databesc.Cmd.Parameters.AddWithValue("@Id", this.Id);
                this._rowEffectd =Databesc.Cmd.ExecuteNonQuery();
                if(this._rowEffectd == 1)
                {
                    MessageBox.Show("Delete User Role Successfuly");
                    dg.Rows.Remove(this.DGV);
                }


            }
            catch (Exception ex) 
            {
                MessageBox.Show("Error Delete Role :"+ex.Message);
            }
            
        }
        public void TerasferDataToControl(DataGridView dg,ComboBox comboBoxUserId,ComboBox comboBoxRoleId)
        {
            this.DGV = new DataGridViewRow();
            this.DGV= dg.SelectedRows[0];
            comboBoxUserId.Text = this.DGV.Cells[1].Value.ToString();
            comboBoxRoleId.Text = this.DGV.Cells[2].Value.ToString();
        }
        public override void Update(DataGridView dg)
        {
            try
            {
                this.UpdateBy =LogIn.IdUserLogIn;
                this._sql = "UPDATE tblUserRole SET RoleId = @RoleId WHERE UserId = @UserId;";
                Databesc.Cmd= new SqlCommand(this._sql,Databesc.Con);
                Databesc.Cmd.Parameters.AddWithValue("@UserId", this.UserId);
                Databesc.Cmd.Parameters.AddWithValue("@RoleId", this.RoleId);
                this._rowEffectd = Databesc.Cmd.ExecuteNonQuery();
                if(this._rowEffectd == 1 )
                {
                    MessageBox.Show("Update User SuccessFuly");
                    this.GetData(dg);
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Update UserRole" + ex.Message);
            }
        }
        public override void Search(DataGridView dg)
        {
            try
            {
                this._sql = "SELECT * FROM tblUserRole WHERE Id=@Id;";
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
                    this.UserId = int.Parse(r["UserId"].ToString());
                    this.RoleId = int.Parse(r["RoleId"].ToString());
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

                    object[] row = {
                        this.Id,
                        this.UserId,
                        this.RoleId,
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
                MessageBox.Show("Error Search UserRole :" + ex.Message);
            }

        }

    }
}
