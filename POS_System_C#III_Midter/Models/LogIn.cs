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
    internal class LogIn:Action
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public string Gender { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
        public string Status { get; set; }

        private string _sql = "";
        public static  string NameUser { get; set; }
        public static string PasswordUser { get; set; }
        public static string EmailUser { get; set; }
        public static string GenderUser { get; set; }
        public static int IdUserLogIn { get; set; }
        public static string StatusUser {  get; set; }
        public static string RoleName { get; set; }

        public void LogInUser(Form form)
        {
            try
            {
                Databesc.ConectionDB();

                this._sql = "select * from View_User " +
                    " WHERE UserName = @UserName AND Password = @Password ;";

                Databesc.Cmd = new SqlCommand(this._sql, Databesc.Con);
                Databesc.Cmd.Parameters.AddWithValue("@UserName", this.UserName);
                Databesc.Cmd.Parameters.AddWithValue("@Password", this.Password);

                Databesc.da = new SqlDataAdapter(Databesc.Cmd);
                Databesc.tbl = new DataTable();
                Databesc.da.Fill(Databesc.tbl);

                if (Databesc.tbl.Rows.Count > 0)
                {
                    IdUserLogIn = Convert.ToInt32(Databesc.tbl.Rows[0]["Id"]);
                    NameUser = Databesc.tbl.Rows[0]["UserName"].ToString();
                    GenderUser = Databesc.tbl.Rows[0]["Gender"].ToString();
                    PasswordUser = Databesc.tbl.Rows[0]["Password"].ToString();
                    EmailUser = Databesc.tbl.Rows[0]["Email"].ToString();
                    StatusUser = Databesc.tbl.Rows[0]["Status"].ToString();
                    RoleName = Databesc.tbl.Rows[0]["RoleName"].ToString();
                    form.Hide();
                    MainForm mainForm = new MainForm();
                    mainForm.Show();
                }
                else
                {
                    MessageBox.Show("Incorrect username or password.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Login : " + ex.Message);
            }
        }


        //public void LogInUser(Form form)
        //{
        //    try
        //    {
        //        Databesc.ConectionDB();

        //        this._sql = @"SELECT Id, UserName,Gender, Email, Password,Status FROM tblUser WHERE UserName = @UserName AND Password = @Password AND Status = 1;";
        //        Databesc.Cmd = new SqlCommand(this._sql,Databesc.Con);
        //        Databesc.Cmd.Parameters.AddWithValue("@UserName",this.UserName);
        //        Databesc.Cmd.Parameters.AddWithValue("@Password", this.Password);
        //        Databesc.da = new SqlDataAdapter(Databesc.Cmd);
        //        Databesc.tbl = new System.Data.DataTable();
        //        Databesc.da.Fill(Databesc.tbl);
        //        if(Databesc.tbl.Rows.Count > 0 )
        //        {
        //            IdUserLogIn = Convert.ToInt32(Databesc.tbl.Rows[0]["Id"]);
        //            NameUser = Databesc.tbl.Rows[0]["UserName"].ToString();
        //            GenderUser= Databesc.tbl.Rows[0]["Gender"].ToString() ;
        //            PasswordUser = Databesc.tbl.Rows[0]["Password"].ToString();
        //            EmailUser = Databesc.tbl.Rows[0]["Email"].ToString();
        //            StatusUser = Databesc.tbl.Rows[0]["Status"].ToString();
        //            this._sql = "select*from View_User;";

        //            form.Hide();
        //            MainForm mainForm = new MainForm();
                   
        //            mainForm.Show();
        //        }
        //        else
        //        {
        //            MessageBox.Show("Invalid username or password!", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        //        }
                
           

        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show("Error Log In :" + ex.Message);
        //    }
        //}








        //public void LogInUserGetIdUser(Form form)
        //{
        //    try
        //    {
        //        this._sql = "SELECT Id  FROM tblUser WHERE UserName = @UserName AND Password = @Password AND Status = 1;";
        //        Databesc.Cmd = new SqlCommand(this._sql, Databesc.Con);
        //        Databesc.Cmd.Parameters.AddWithValue("@UserName", this.UserName);
        //        Databesc.Cmd.Parameters.AddWithValue("@Password", this.Password);
        //        Databesc.da = new SqlDataAdapter(Databesc.Cmd);
        //        Databesc.tbl = new System.Data.DataTable();
        //        Databesc.da.Fill(Databesc.tbl);
        //        this._rowEffectd = Databesc.Cmd.ExecuteNonQuery();
        //        if (Databesc.tbl.Rows.Count > 0)
        //        {
        //            EmailUser = Databesc.tbl.Rows[4]["Email"].ToString();
        //            NameUser = this.UserName;
        //            PasswordUser = this.Password;
        //            EmailUser= this.Email;
        //            IdUserLogIn = Convert.ToInt32(Databesc.tbl.Rows[0]["Id"]);
        //            form.Hide();
        //            MainForm mainForm = new MainForm();
        //            mainForm.Show();
        //        }
        //        else
        //        {
        //            MessageBox.Show("Invalid Id", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        //        }



        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show("Error Log In :" + ex.Message);
        //    }
        //}
    }
}
