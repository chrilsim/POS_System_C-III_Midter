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
    internal class User:Action
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public string Gender { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
        public string RoleName { get; set; }
        public string Status { get; set; }
        public static int IdUser;
        public static int IdRole;
        public static string rol_ename;
        private string _sql = "";
        private int _rowEffectd;
        DataGridViewRow DGV=null;
        public static bool refres= true;
        public void GetdataIdUser(int id)
        {
            this._sql = "SELECT TOP 1 Id FROM tblUser ORDER BY Id DESC";
            Databesc.Cmd = new SqlCommand(this._sql, Databesc.Con);
            Databesc.da = new SqlDataAdapter(Databesc.Cmd);
            Databesc.tbl = new DataTable();
            Databesc.da.Fill(Databesc.tbl);

            if (Databesc.tbl.Rows.Count > 0)
            {
                DataRow r = Databesc.tbl.Rows[0];
                User.IdUser = Convert.ToInt32(r["Id"]); 
            }
        }
        public void GetdtaIdRole(string roleName)
        {
            this._sql = "SELECT Id FROM tblRole WHERE RoleName = @RoleName";
            Databesc.Cmd = new SqlCommand(this._sql, Databesc.Con);
            Databesc.Cmd.Parameters.AddWithValue("@RoleName", roleName);
            Databesc.da = new SqlDataAdapter(Databesc.Cmd);
            Databesc.tbl = new DataTable();
            Databesc.da.Fill(Databesc.tbl);
            if (Databesc.tbl.Rows.Count > 0)
            {
                DataRow r = Databesc.tbl.Rows[0];
                User.IdRole = Convert.ToInt32(r["Id"]);
            }
        }
        public static string RoleNameToCombo;
        public void GetDataRole(ComboBox comboBoxRole)
        {
            try
            {
                this._sql = "SELECT * FROM tblRole;";
                Databesc.Cmd = new SqlCommand(this._sql, Databesc.Con);
                Databesc.da = new SqlDataAdapter(Databesc.Cmd);
                Databesc.tbl = new DataTable();
                Databesc.da.Fill(Databesc.tbl);

                comboBoxRole.Items.Clear();
                foreach (DataRow r in Databesc.tbl.Rows)
                {
                    comboBoxRole.Items.Add(r["RoleName"].ToString());
                }
                comboBoxRole.SelectedIndexChanged += (s, e) =>
                {
                    if (comboBoxRole.SelectedItem != null)
                    {
                        string selectedRoleName = comboBoxRole.SelectedItem.ToString();
                        GetdtaIdRole(selectedRoleName);
                    }
                };
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error GetDataRole: " + ex.Message);
            }
        }
        public override void Create(DataGridView dg)
        {
            try
            {
                this._sql =
                   "INSERT INTO tblUser(UserName, Gender, Password, Email, Status, CreateBy, CreateAt, UpdateBy, UpdateAt) " +
                "VALUES (@UserName, @Gender, @Password, @Email, @Status, @CreateBy, @CreateAt, @UpdateBy, @UpdateAt); " +
                "SELECT CAST(SCOPE_IDENTITY() AS INT);";

                    Databesc.Cmd = new SqlCommand(this._sql, Databesc.Con);
                    Databesc.Cmd.Parameters.AddWithValue("@UserName", this.UserName);
                    Databesc.Cmd.Parameters.AddWithValue("@Gender", this.Gender);
                    Databesc.Cmd.Parameters.AddWithValue("@Password", this.Password);
                    Databesc.Cmd.Parameters.AddWithValue("@Email", this.Email);
                    Databesc.Cmd.Parameters.AddWithValue("@Status", this.Status);
                    Databesc.Cmd.Parameters.AddWithValue("@CreateBy", this.CreateBy);
                    Databesc.Cmd.Parameters.AddWithValue("@CreateAt", this.CreateAt);
                    Databesc.Cmd.Parameters.AddWithValue("@UpdateBy", this.UpdateBy);
                    Databesc.Cmd.Parameters.AddWithValue("@UpdateAt", this.UpdateAt);
                    int newId = Convert.ToInt32(Databesc.Cmd.ExecuteScalar());
                    if (newId > 0)
                    {
                        MessageBox.Show("User Created Successfully");
                        this.GetdataIdUser(newId);
                        UserRole userRole = new UserRole();
                        userRole.UserId = User.IdUser; 
                        userRole.RoleId = User.IdRole;
                        userRole.Create(dg);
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
                this._sql = "SELECT * FROM View_User;";
                Databesc.Cmd = new SqlCommand(this._sql, Databesc.Con);
                Databesc.Cmd.ExecuteNonQuery();
                Databesc.da = new SqlDataAdapter(Databesc.Cmd);
                Databesc.tbl = new DataTable();
                Databesc.da.Fill(Databesc.tbl);
                dg.Rows.Clear();
                foreach (DataRow r in Databesc.tbl.Rows)
                {
                    this.Id = int.Parse(r["Id"].ToString());
                    this.UserName = r["UserName"].ToString();
                    this.Gender = r["Gender"].ToString();
                    this.Password = r["Password"].ToString();
                    this.Email = r["Email"].ToString();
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
                    this.RoleName = r["RoleName"].ToString();

                    object[] row = {
                        this.Id,
                        this.UserName,
                        this.Gender,
                        this.Password,
                        this.Email,
                        this.Status,
                        this.CreateBy,
                        this.CreateAt.ToString("yyyy-MM-dd"),
                        this.UpdateBy,
                        this.UpdateAt.ToString("yyyy-MM-dd"),
                        this.RoleName      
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
                var click=MessageBox.Show("Do you want to Delete User?"," Delete",MessageBoxButtons.YesNo,MessageBoxIcon.Question);
                if (click != DialogResult.Yes) { return; }
                this.DGV = new DataGridViewRow();
                this.DGV = dg.SelectedRows[0];
                this.Id= int.Parse(this.DGV.Cells[0].Value.ToString());

                this._sql = "DELETE FROM tblUserRole WHERE UserId = @UserId";
                Databesc.Cmd = new SqlCommand(this._sql, Databesc.Con);
                Databesc.Cmd.Parameters.AddWithValue("@UserId", this.Id);
                Databesc.Cmd.ExecuteNonQuery();

                this._sql = "delete from tblUser where Id=@Id";
                Databesc.Cmd = new SqlCommand(this._sql, Databesc.Con);
                Databesc.Cmd.Parameters.AddWithValue("@Id", this.Id);
                this._rowEffectd = Databesc.Cmd.ExecuteNonQuery();
                if (this._rowEffectd == 1)
                {
                    MessageBox.Show("Delete User Successfuly");
                    dg.Rows.Remove(this.DGV);
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show("Error Delete User:" + ex.Message); 
            }
        }
        public void TranSferDataToControl(DataGridView dg,TextBox txtUseName,ComboBox comboBoxGender,
            TextBox textBoxPassword,TextBox textBoxEmail,RadioButton radioButtonTrue,RadioButton radioButtonFalse ,ComboBox comboBoxUserRole)
        {
            try 
            {
                if (dg.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select a row!");
                    return;
                }
                this.DGV = new DataGridViewRow();
                this.DGV = dg.SelectedRows[0];
                this.Id = Convert.ToInt32(DGV.Cells[0].Value.ToString());
                this._sql = "SELECT * FROM View_User WHERE Id=@Id;";
                Databesc.Cmd = new SqlCommand(this._sql, Databesc.Con);
                Databesc.Cmd.Parameters.AddWithValue("@Id", this.Id);
                Databesc.da = new SqlDataAdapter(Databesc.Cmd);
                Databesc.tbl = new DataTable();
                Databesc.da.Fill(Databesc.tbl);
                if (Databesc.tbl.Rows.Count > 0)
                {
                    DataRow dr = Databesc.tbl.Rows[0];

                    txtUseName.Text = dr["UserName"].ToString();
                    comboBoxGender.Text = dr["Gender"].ToString();
                    textBoxPassword.Text = dr["Password"].ToString();
                    textBoxEmail.Text = dr["Email"].ToString();

                    string status = dr["Status"].ToString();

                    radioButtonTrue.Checked = (status == "True" || status == "1");
                    radioButtonFalse.Checked = !radioButtonTrue.Checked;

                    comboBoxUserRole.Text = dr["RoleName"].ToString();
                }                          
            }
            catch(Exception ex)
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
                this.DGV= dg.SelectedRows[0];
                this.Id= int.Parse(this.DGV.Cells[0].Value.ToString());
                this._sql = "UPDATE tblUser SET  UserName = @UserName,Gender=@Gender, CreateAt=@CreateAt, UpdateBy=@UpdateBy, UpdateAt = @UpdateAt,Password = @Password,  Email = @Email,Status = @Status WHERE Id = @Id;";
                Databesc.Cmd = new SqlCommand(this._sql, Databesc.Con);
                Databesc.Cmd.Parameters.AddWithValue("@Id", this.Id);
                Databesc.Cmd.Parameters.AddWithValue("@UserName", this.UserName);
                Databesc.Cmd.Parameters.AddWithValue("@Gender", this.Gender);
                Databesc.Cmd.Parameters.AddWithValue("@Password", this.Password);
                Databesc.Cmd.Parameters.AddWithValue("@Email", this.Email);
                Databesc.Cmd.Parameters.AddWithValue("@Status", this.Status);
                Databesc.Cmd.Parameters.AddWithValue("@CreateBy", this.CreateBy);
                Databesc.Cmd.Parameters.AddWithValue("@CreateAt", this.CreateAt);
                Databesc.Cmd.Parameters.AddWithValue("@UpdateBy", this.UpdateBy);
                Databesc.Cmd.Parameters.AddWithValue("@UpdateAt", this.UpdateAt);

                this._rowEffectd = Databesc.Cmd.ExecuteNonQuery();
                if (this._rowEffectd ==1 )
                {
                    UserRole userRole = new UserRole();
                    userRole.UserId = this.Id;
                    userRole.RoleId = User.IdRole;
                    userRole.Update(dg);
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
                this._sql = "select*from View_User WHERE UserName LIKE '%' + @UserName + '%';";
                Databesc.Cmd = new SqlCommand(this._sql, Databesc.Con);
                Databesc.Cmd.Parameters.AddWithValue("@UserName", this.UserName);
                Databesc.Cmd.ExecuteNonQuery();
                Databesc.da = new SqlDataAdapter(Databesc.Cmd);
                Databesc.tbl = new DataTable();
                Databesc.da.Fill(Databesc.tbl);
                dg.Rows.Clear();
                foreach (DataRow r in Databesc.tbl.Rows)
                {
                    this.Id = int.Parse(r["Id"].ToString());
                    this.UserName = r["UserName"].ToString();
                    this.Gender = r["Gender"].ToString();
                    this.Password = r["Password"].ToString();
                    this.Email = r["Email"].ToString();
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
                    this.RoleName = r["RoleName"].ToString();
                    object[] row = {
                        this.Id,
                        this.UserName,
                        this.Gender,
                        this.Password,
                        this.Email,
                        this.Status,
                        this.CreateBy,
                        this.CreateAt.ToString("yyyy-MM-dd"),
                        this.UpdateBy,
                       this.UpdateAt.ToString("yyyy-MM-dd"),
                       this.RoleName,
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
