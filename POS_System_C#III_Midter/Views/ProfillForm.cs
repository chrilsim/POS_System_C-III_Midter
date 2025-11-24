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
using System.Windows.Forms.DataVisualization.Charting;

namespace POS_System_C_III_Midter.Views
{
    public partial class ProfillForm : Form
    {
        public ProfillForm()
        {
            
            InitializeComponent();
            labelUserName.Text = LogIn.NameUser;
            textBoxName.Text = LogIn.NameUser;
            textBoxPassword.Text = LogIn.PasswordUser;
            textBoxEmail.Text = LogIn.EmailUser;
            if (LogIn.GenderUser == "Male")
            {
                radioButtonMale.Checked = true;

            }
            else
            {
                radioButtonFemale.Checked = false;
            }
            if(LogIn.StatusUser== "True")
            {
               radioButtonTrue.Checked = true;
            }
            else
            {
                radioButtonFalse.Checked = false;
            }

        }

        private void ProfillForm_Load(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void checkBoxShowpassword_CheckedChanged(object sender, EventArgs e)
        {
            if(checkBoxShowpassword.Checked)
            {
                textBoxPassword.UseSystemPasswordChar = true;
            }
            else
            {
                textBoxPassword.UseSystemPasswordChar=false;
            }
        }
        private string _sql = "";
        private int _rowEffectd;
        private void ButtonSave_Click(object sender, EventArgs e)
        {
            try
            {
                User user = new User();
                user.Id = LogIn.IdUserLogIn;
                user.UserName = textBoxName.Text.Trim();
                if (radioButtonMale.Checked)
                {
                    user.Gender = "Male";
                }
                else
                {
                    user.Gender = "Female";
                }
                if (radioButtonTrue.Checked)
                {
                    user.Status = "True";
                }
                else
                {
                    user.Status = "Fale";
                }
                user.Password = textBoxPassword.Text.Trim();
                user.Email = textBoxEmail.Text.Trim();
                user.UpdateBy = LogIn.IdUserLogIn;
                user.UpdateAt = DateTime.Now;

                this._sql = "UPDATE tblUser SET  UserName = @UserName,Gender=@Gender,  UpdateBy=@UpdateBy, UpdateAt = @UpdateAt,Password = @Password,  Email = @Email,Status = @Status WHERE Id = @Id;";
                Databesc.Cmd = new SqlCommand(this._sql, Databesc.Con);
                Databesc.Cmd.Parameters.AddWithValue("@Id", user.Id);
                Databesc.Cmd.Parameters.AddWithValue("@UserName", user.UserName);
                Databesc.Cmd.Parameters.AddWithValue("@Gender", user.Gender);
                Databesc.Cmd.Parameters.AddWithValue("@Password", user.Password);
                Databesc.Cmd.Parameters.AddWithValue("@Email", user.Email);
                Databesc.Cmd.Parameters.AddWithValue("@Status", user.Status);
                Databesc.Cmd.Parameters.AddWithValue("@UpdateBy", user.UpdateBy);
                Databesc.Cmd.Parameters.AddWithValue("@UpdateAt", user.UpdateAt);

                this._rowEffectd = Databesc.Cmd.ExecuteNonQuery();
                if (this._rowEffectd == 1)
                {
                    MessageBox.Show("Update Profile User SuccessFuly");

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Update Profile:" + ex.Message);
            }
        }
        private void rjButton4_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            if(openFileDialog.ShowDialog() == DialogResult.OK)
            {
                Buttonimg.Image= Image.FromFile(openFileDialog.FileName);
            }
        }
    }
}
