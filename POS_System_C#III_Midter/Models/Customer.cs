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
    internal class Customer:Action
    {
        public int Id { get; set; }
        public string CustomerName { get; set; }
        public string Gender { get; set; }
        public string Address{ get; set; }
        public string Tell { get; set; }
        public string Photo { get; set; }
        public string Email { get; set; }
        private string _sql;
        private int _rowEffectd;
        public static string PhatPhoto;
        DataGridViewRow DGV=null;
        public override void Create(DataGridView dg)
        {
            try
            {
                this._sql = "insert into tblCustomer(CustomerName,Gender,Tell,Address,Email,Photo) " +
                "values(@CustomerName,@Gender,@Tell,@Address,@Email,@Photo);";
                Databesc.Cmd = new SqlCommand(this._sql, Databesc.Con);
                Databesc.Cmd.Parameters.AddWithValue("@CustomerName", this.CustomerName);
                Databesc.Cmd.Parameters.AddWithValue("@Gender", this.Gender);
                Databesc.Cmd.Parameters.AddWithValue("@Tell", this.Tell);
                Databesc.Cmd.Parameters.AddWithValue("@Address", this.Address);
                Databesc.Cmd.Parameters.AddWithValue("@Email", this.Email);
                Databesc.Cmd.Parameters.AddWithValue("@Photo", this.Photo);
                this._rowEffectd = Databesc.Cmd.ExecuteNonQuery();
                if (this._rowEffectd == 1)
                {
                    MessageBox.Show("Create Customer Successfuly");
                    this.GetData(dg);

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Create Customer:" + ex.Message);
            }
        }
        public override void GetData(DataGridView dg)
        {
            try
            {
                this._sql = "select *from tblCustomer;";
                Databesc.Cmd = new SqlCommand(this._sql, Databesc.Con);
                Databesc.Cmd.ExecuteNonQuery();
                Databesc.da = new SqlDataAdapter(Databesc.Cmd);
                Databesc.tbl = new DataTable();
                Databesc.da.Fill(Databesc.tbl);
                dg.Rows.Clear();
                foreach (DataRow r in Databesc.tbl.Rows)
                {
                    this.Id = int.Parse(r["Id"].ToString());
                    this.CustomerName = r["CustomerName"].ToString();
                    this.Gender = r["Gender"].ToString();
                    this.Tell = r["Tell"].ToString();
                    this.Address = r["Address"].ToString();
                    this.Email = r["Email"].ToString();
                    this.Photo = r["Photo"].ToString();
                    object[] row =
                {
                        this.Id,
                        this.CustomerName,
                        this.Gender,
                        this.Tell,
                        this.Address,
                        this.Email,
                        this.Photo,
                    };
                    dg.Rows.Add(row);
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Create Customer:" + ex.Message);
            }
        }
        public override void Delete(DataGridView dg)
        {
            try
            {
                if (dg.Rows.Count == 0) { return; }
                var click = MessageBox.Show("Do you want to Delete User?", " Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (click != DialogResult.Yes) { return; }
                this.DGV = new DataGridViewRow();
                this.DGV = dg.SelectedRows[0];
                this.Id = int.Parse(this.DGV.Cells[0].Value.ToString());
                this._sql = "delete from tblCustomer where Id=@Id";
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
                MessageBox.Show("Error Delete Customer:" + ex.Message);
            }
        }
        public void TranSferDataToControl(DataGridView dg,TextBox textBoxCustomerName,RadioButton radioButtonMale,
            RadioButton radioButtonFemale,TextBox textBoxTell,TextBox textBoxAddress,TextBox textBoxEmail,PictureBox pictureBoxPhoto)
        {
            try
            {
                if (dg.Rows.Count == 0) { return; }
                this.DGV = new DataGridViewRow();
                this.DGV = dg.SelectedRows[0];
                textBoxCustomerName.Text= this.DGV.Cells[1].Value.ToString();
                string gender = this.DGV.Cells[2].Value.ToString();

                if (gender == "Male" || gender == "1")
                {
                    radioButtonMale.Checked = true;
                    radioButtonFemale.Checked = false;
                }
                else
                {
                    radioButtonMale.Checked = false;
                    radioButtonFemale.Checked = true;
                }
                textBoxTell.Text = this.DGV.Cells[3].Value.ToString();
                textBoxAddress.Text = this.DGV.Cells[4].Value.ToString();
                textBoxEmail.Text = this.DGV.Cells[5].Value.ToString();
                var myimage = this.DGV.Cells[5].Value?.ToString();
                var imagePath = this.DGV.Cells[6].Value?.ToString();
                if (!string.IsNullOrEmpty(imagePath))
                {
                    pictureBoxPhoto.ImageLocation = imagePath;
                }
                else
                {
                    pictureBoxPhoto.Image = null;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error TranSferDataToControl Customer:" + ex.Message);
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
                this._sql = "UPDATE tblCustomer SET CustomerName = @CustomerName,Gender = @Gender,Tell = @Tell, Email = @Email,Address = @Address,Photo = @Photo WHERE Id = @Id;";
                Databesc.Cmd = new SqlCommand(this._sql, Databesc.Con);
                Databesc.Cmd.Parameters.AddWithValue("@Id", this.Id);
                Databesc.Cmd.Parameters.AddWithValue("@CustomerName", this.CustomerName);
                Databesc.Cmd.Parameters.AddWithValue("@Gender", this.Gender);
                Databesc.Cmd.Parameters.AddWithValue("@Tell", this.Tell);
                Databesc.Cmd.Parameters.AddWithValue("@Address", this.Address);
                Databesc.Cmd.Parameters.AddWithValue("@Email", this.Email);
                Databesc.Cmd.Parameters.AddWithValue("@Photo", string.IsNullOrEmpty(this.Photo) ? (object)DBNull.Value : this.Photo);
                this._rowEffectd = Databesc.Cmd.ExecuteNonQuery();
                if (this._rowEffectd == 1)
                {
                    MessageBox.Show("Update User SuccessFuly");
                    this.GetData(dg);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Update Customer:" + ex.Message);
            }
        }
        public override void Search(DataGridView dg)
        {
            try
            {
                this._sql = "select *from tblCustomer where CustomerName like '%' + @CustomerName + '%';";
                Databesc.Cmd = new SqlCommand(this._sql, Databesc.Con);
                Databesc.Cmd.Parameters.AddWithValue("@CustomerName", this.CustomerName);
                Databesc.Cmd.ExecuteNonQuery();
                Databesc.da = new SqlDataAdapter(Databesc.Cmd);
                Databesc.tbl = new DataTable();
                Databesc.da.Fill(Databesc.tbl);
                dg.Rows.Clear();
                foreach (DataRow r in Databesc.tbl.Rows)
                {
                    this.Id = int.Parse(r["Id"].ToString());
                    this.CustomerName = r["CustomerName"].ToString();
                    this.Gender = r["Gender"].ToString();
                    this.Tell = r["Tell"].ToString();
                    this.Address = r["Address"].ToString();
                    this.Email = r["Email"].ToString();
                    this.Photo = r["Photo"].ToString();
                    object[] row =
                {
                        this.Id,
                        this.CustomerName,
                        this.Gender,
                        this.Tell,
                        this.Address,
                        this.Email,
                        this.Photo,
                    };
                    dg.Rows.Add(row);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Search Customer:" + ex.Message);
            }
        }
        
    }
    
}
