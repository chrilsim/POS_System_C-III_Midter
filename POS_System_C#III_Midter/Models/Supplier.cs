using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Data;

namespace POS_System_C_III_Midter.Models
{
    internal class Supplier:Action
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string  Tell { get; set; }
        private string _sql;
        private int _rowEffect;
        DataGridViewRow DGV=null;

        public override void Create(DataGridView dg)
        {
            try
            {
                this._sql = "INSERT INTO tblSupplier(Name, Tell,Address, CreateBy, CreateAt, UpdateBy, UpdateAt) " +
                    "VALUES (@Name, @Tell, @Address, @CreateBy, @CreateAt, @UpdateBy, @UpdateAt);";
                Databesc.Cmd =new SqlCommand(this._sql,Databesc.Con);
                Databesc.Cmd.Parameters.AddWithValue("@Name", this.Name);
                Databesc.Cmd.Parameters.AddWithValue("@Tell", this.Tell);
                Databesc.Cmd.Parameters.AddWithValue("@Address", this.Address);
                Databesc.Cmd.Parameters.AddWithValue("@CreateBy", this.CreateBy);
                Databesc.Cmd.Parameters.AddWithValue("@CreateAt", this.CreateAt);
                Databesc.Cmd.Parameters.AddWithValue("@UpdateBy", this.UpdateBy);
                Databesc.Cmd.Parameters.AddWithValue("@UpdateAt", this.UpdateAt);
                this._rowEffect=Databesc.Cmd.ExecuteNonQuery();
                if(this._rowEffect == 1)
                {
                    MessageBox.Show("Create Supplier Successfuly ");
                    this.GetData(dg);

                }

            }
            catch(Exception ex)
            {
                MessageBox.Show("Error Create Supplier"+ ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        public override void GetData(DataGridView dg)
        {
            try
            {
                this._sql = "select *from tblSupplier;";
                Databesc.Cmd = new SqlCommand(this._sql, Databesc.Con);
                Databesc.Cmd.ExecuteNonQuery();
                Databesc.da = new SqlDataAdapter(Databesc.Cmd);
                Databesc.tbl = new DataTable();
                Databesc.da.Fill(Databesc.tbl);
                dg.Rows.Clear();
                foreach (DataRow row in Databesc.tbl.Rows )
                {
                    this.Id= int.Parse(row["Id"].ToString());
                    this.Name = row["Name"].ToString();
                    this.Tell = row["Tell"].ToString();
                    this.Address = row["address"].ToString();
                    this.CreateBy = int.Parse(row["CreateBy"].ToString());
                    if (row["CreateAt"] != DBNull.Value)
                    {
                        this.CreateAt = Convert.ToDateTime(row["CreateAt"]);
                    }
                    this.UpdateBy = int.Parse(row["UpdateBy"].ToString());
                    if (row["UpdateAt"] != DBNull.Value)
                    {
                        this.UpdateAt = Convert.ToDateTime(row["UpdateAt"]);
                    }
                    object[] Row =
                    {
                        this.Id,
                        this.Name,
                        this.Tell,
                        this.Address,
                        this.CreateBy,
                        this.CreateAt.ToString("yyyy-MM-dd"),
                        this.UpdateBy,
                        this.UpdateAt.ToString("yyyy-MM-dd")
                    };
                    dg.Rows.Add(Row);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error GetData User:" + ex.Message);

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
                this._sql = "delete from tblSupplier where Id=@Id";
                Databesc.Cmd = new SqlCommand(this._sql, Databesc.Con);
                Databesc.Cmd.Parameters.AddWithValue("@Id", this.Id);
                this._rowEffect = Databesc.Cmd.ExecuteNonQuery();
                if (this._rowEffect == 1)
                {
                    MessageBox.Show("Delete User Successfuly");
                    dg.Rows.Remove(this.DGV);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Delete User:" + ex.Message);

            }
        }
        public void TraanSferDataToControl(DataGridView dg,TextBox textBoxName,TextBox textBoxTell,RichTextBox richTextBoxAddress)
        {
            try
            {
                User user = new User();
                if (dg.Rows.Count == 0) { return; }
                this.DGV = new DataGridViewRow();
                this.DGV = dg.SelectedRows[0];
                textBoxName.Text = this.DGV.Cells[1].Value.ToString();
                textBoxTell.Text = this.DGV.Cells[2].Value.ToString();
                richTextBoxAddress.Text = this.DGV.Cells[3].Value.ToString();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Delete User:" + ex.Message);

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
                this._sql = "UPDATE tblSupplier SET  Name = @Name,Tell = @Tell,Address = @Address ,UpdateBy=@UpdateBy, UpdateAt=@UpdateAt WHERE Id = @Id;";
                Databesc.Cmd = new SqlCommand(this._sql, Databesc.Con);
                Databesc.Cmd.Parameters.AddWithValue("@Id", this.Id);
                Databesc.Cmd.Parameters.AddWithValue("@Name", this.Name);
                Databesc.Cmd.Parameters.AddWithValue("@Tell", this.Tell);
                Databesc.Cmd.Parameters.AddWithValue("@Address", this.Address);
                Databesc.Cmd.Parameters.AddWithValue("@UpdateBy", this.UpdateBy);
                Databesc.Cmd.Parameters.AddWithValue("@UpdateAt", this.UpdateAt);
                this._rowEffect = Databesc.Cmd.ExecuteNonQuery();
                if (this._rowEffect == 1)
                {
                    MessageBox.Show("Update Supplier SuccessFuly");
                    this.GetData(dg);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Delete User:" + ex.Message);

            }
        }
        public override void Search(DataGridView dg)
        {
            try
            {
                this._sql = "SELECT * FROM tblSupplier WHERE Name LIKE '%' + @Name + '%';";
                Databesc.Cmd = new SqlCommand(this._sql, Databesc.Con);
                Databesc.Cmd.Parameters.AddWithValue("Name", this.Name);
                Databesc.Cmd.ExecuteNonQuery();
                Databesc.da = new SqlDataAdapter(Databesc.Cmd);
                Databesc.tbl = new DataTable();
                Databesc.da.Fill(Databesc.tbl);
                dg.Rows.Clear();
                foreach (DataRow row in Databesc.tbl.Rows)
                {
                    this.Id = int.Parse(row["Id"].ToString());
                    this.Name = row["Name"].ToString();
                    this.Tell = row["Tell"].ToString();
                    this.Address = row["address"].ToString();
                    this.CreateBy = int.Parse(row["CreateBy"].ToString());
                    if (row["CreateAt"] != DBNull.Value)
                    {
                        this.CreateAt = Convert.ToDateTime(row["CreateAt"]);
                    }
                    this.UpdateBy = int.Parse(row["UpdateBy"].ToString());
                    if (row["UpdateAt"] != DBNull.Value)
                    {
                        this.UpdateAt = Convert.ToDateTime(row["UpdateAt"]);
                    }
                    object[] Row =
                    {
                        this.Id,
                        this.Name,
                        this.Tell,
                        this.Address,
                        this.CreateBy,
                        this.CreateAt.ToString("yyyy-MM-dd"),
                        this.UpdateBy,
                       this.UpdateAt.ToString("yyyy-MM-dd")
                    };
                    dg.Rows.Add(Row);

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Delete User:" + ex.Message);

            }
        }

    }
}
