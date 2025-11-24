using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using System.Data;
namespace POS_System_C_III_Midter.Models
{
    internal class Product:Action
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public long Barcode { get; set; }
        public double SellPrice { get; set; }
        public double UnitInStock { get; set; }
        public string Photo { get;set; }
        public int CategoryId { get; set; }
        private string _sql;
        private int _rowEffectd;
        DataGridViewRow DGV=null;
        public static string PhatPhoto;
        public override void Create(DataGridView dg)
        {
            try
            {
                this._sql = "insert into tblProduct(Name,Barcode,SellPrice,UnitInStock,Photo,CategoryId,CreateBy,CreateAt,UpdateBy,UpdateAt) " +
                "values(@Name,@Barcode,@SellPrice,@UnitInStock,@Photo,@CategoryId,@CreateBy,@CreateAt,@UpdateBy,@UpdateAt);";
                Databesc.Cmd = new SqlCommand(this._sql,Databesc.Con);
                Databesc.Cmd.Parameters.AddWithValue("@Name", this.Name);
                Databesc.Cmd.Parameters.AddWithValue("@Barcode", this.Barcode);
                Databesc.Cmd.Parameters.AddWithValue("@SellPrice", this.SellPrice);
                Databesc.Cmd.Parameters.AddWithValue("@UnitInStock", this.UnitInStock);
                Databesc.Cmd.Parameters.AddWithValue("@Photo", this.Photo);
                Databesc.Cmd.Parameters.AddWithValue("@CategoryId", this.CategoryId);
                Databesc.Cmd.Parameters.AddWithValue("@CreateBy", this.CreateBy);
                Databesc.Cmd.Parameters.AddWithValue("@CreateAt", this.CreateAt);
                Databesc.Cmd.Parameters.AddWithValue("@UpdateBy", this.UpdateBy);
                Databesc.Cmd.Parameters.AddWithValue("@UpdateAt", this.UpdateAt);
                this._rowEffectd = Databesc.Cmd.ExecuteNonQuery();
                if (this._rowEffectd == 1)
                {
                    MessageBox.Show("Create Product Successfuly");
                    this.GetData(dg);

                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Create Product:" + ex.Message);
            }

        }
        public override void GetData(DataGridView dg)
        {
            try
            {

                this._sql = "select*from tblProduct;";
                Databesc.Cmd = new SqlCommand(this._sql,Databesc.Con);
                Databesc.Cmd.ExecuteNonQuery();
                Databesc.da = new SqlDataAdapter(Databesc.Cmd);
                Databesc.tbl = new DataTable(); 
                Databesc.da.Fill(Databesc.tbl);
                dg.Rows.Clear();
                foreach(DataRow r in Databesc.tbl.Rows)
                {
                    this.Id = Convert.ToInt32(r["Id"].ToString());
                    this.Name= r["Name"].ToString();
                    this.Barcode =long.Parse(r["Barcode"].ToString());
                    this.SellPrice = Convert.ToDouble(r["SellPrice"].ToString());
                    this.UnitInStock = int.Parse(r["UnitInStock"].ToString());
                    this.Photo = r["Photo"].ToString();
                    this.CategoryId= int.Parse(r["CategoryId"].ToString()) ;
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
                    object[] Row =
                    {
                        this.Id,
                        this.Name,
                        this.Barcode,
                        this.SellPrice,
                        this.UnitInStock,
                        this.Photo,
                        this.CategoryId,
                        this.CreateBy,
                        this.CreateAt.ToString("yyyy-MM-dd ,HH:mm"),
                        this.UpdateAt.ToString("yyyy-MM-dd"),
                        this.UpdateBy

                    };
                    dg.Rows.Add(Row);





                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error GetData Product:" + ex.Message);
            }
        }
        public override void Delete(DataGridView dg)
        {
            try
            {
                if (dg.Rows.Count == 0) return;
                var click = MessageBox.Show("Do you want to Delete ?", "Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (click != DialogResult.Yes) return;
                this.DGV = new DataGridViewRow();
                this.DGV = dg.SelectedRows[0];
                this.Id = int.Parse(this.DGV.Cells[0].Value.ToString());
                this._sql = "delete from tblProduct where Id=@Id";
                Databesc.Cmd = new SqlCommand(this._sql,Databesc.Con);
                Databesc.Cmd.Parameters.AddWithValue("@Id", this.Id);
                this._rowEffectd = Databesc.Cmd.ExecuteNonQuery();
                if(this._rowEffectd == 1)
                {
                    MessageBox.Show("Delete Product Successfuly");
                    dg.Rows.Remove(this.DGV);

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error delete Product:" + ex.Message);
            }
        }
        public void STrsnSferDataToControl(DataGridView dg,TextBox textBoxName,TextBox textBoxBarCode,
            TextBox textBoxSellPrice,TextBox textBoxUnitInStock,PictureBox pictureBoxPhoto,ComboBox comboBoxCategoryId)
        {
            try
            {
                if (dg.Rows.Count == 0) return;
                this.DGV =new DataGridViewRow();
                this.DGV = dg.SelectedRows[0];

                this._sql = "SELECT Id, CategoryName FROM tblCategory";
                Databesc.Cmd = new SqlCommand(this._sql, Databesc.Con);
                Databesc.da = new SqlDataAdapter(Databesc.Cmd);
                DataTable tblCategory = new DataTable();
                Databesc.da.Fill(tblCategory);
                comboBoxCategoryId.DataSource = tblCategory;
                comboBoxCategoryId.DisplayMember = "CategoryName";
                comboBoxCategoryId.ValueMember = "Id";

                Product product = new Product();
                textBoxName.Text = this.DGV.Cells [1].Value.ToString();
                textBoxBarCode.Text = this.DGV.Cells[2].Value.ToString();
                textBoxSellPrice.Text = this.DGV.Cells[3].Value.ToString();
                textBoxUnitInStock.Text = this.DGV.Cells[4].Value.ToString();
                var imagePath = this.DGV.Cells[5].Value?.ToString();
                if (!string.IsNullOrEmpty(imagePath))
                {
                    pictureBoxPhoto.ImageLocation = imagePath;
                }
                else
                {
                    pictureBoxPhoto.Image = null;
                }
                comboBoxCategoryId.SelectedValue = Convert.ToInt32(this.DGV.Cells[6].Value.ToString());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error STrsnSferDataToControl Product:" + ex.Message);
            }
        }
        public override void Update(DataGridView dg)
        {
            try
            {

                if (dg.Rows.Count == 0) return;

                this.DGV = dg.SelectedRows[0];
                this.Id = int.Parse(this.DGV.Cells[0].Value.ToString());
                this._sql = "UPDATE tblProduct SET Name=@Name, Barcode=@Barcode, SellPrice=@SellPrice, " +
                            "UnitInStock=@UnitInStock, Photo=@Photo, CategoryId=@CategoryId WHERE Id=@Id;";
                Databesc.Cmd = new SqlCommand(this._sql, Databesc.Con);
                Databesc.Cmd.Parameters.AddWithValue("@Id", this.Id);
                Databesc.Cmd.Parameters.AddWithValue("@Name", this.Name);
                Databesc.Cmd.Parameters.AddWithValue("@Barcode", this.Barcode);
                Databesc.Cmd.Parameters.AddWithValue("@SellPrice", this.SellPrice);
                Databesc.Cmd.Parameters.AddWithValue("@UnitInStock", this.UnitInStock);
                Databesc.Cmd.Parameters.AddWithValue("@Photo",string.IsNullOrEmpty(this.Photo) ? (object)DBNull.Value : this.Photo);

                Databesc.Cmd.Parameters.AddWithValue("@CategoryId", this.CategoryId);
                this._rowEffectd =Databesc.Cmd.ExecuteNonQuery();
                if(this._rowEffectd == 1)
                {
                    MessageBox.Show("Update Product Successfuly");
                    this.GetData(dg);
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Update Product:" + ex.Message);
            }
        }
        public override void Search(DataGridView dg)
        {
            try
            {
                this._sql = "SELECT * FROM tblProduct WHERE Name LIKE '%' + @Name + '%';";
                Databesc.Cmd = new SqlCommand(this._sql, Databesc.Con);
                Databesc.Cmd.Parameters.AddWithValue("@Name", this.Name);
                Databesc.Cmd.ExecuteNonQuery();
                Databesc.da = new SqlDataAdapter(Databesc.Cmd);
                Databesc.tbl = new DataTable();
                Databesc.da.Fill(Databesc.tbl);
                dg.Rows.Clear();
                foreach (DataRow r in Databesc.tbl.Rows)
                {
                    this.Id = Convert.ToInt32(r["Id"].ToString());
                    this.Name = r["Name"].ToString();
                    this.Barcode = long.Parse(r["Barcode"].ToString());
                    this.SellPrice = Convert.ToDouble(r["SellPrice"].ToString());
                    this.UnitInStock = int.Parse(r["UnitInStock"].ToString());
                    this.Photo = r["Photo"].ToString();
                    this.CategoryId = int.Parse(r["CategoryId"].ToString());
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
                    object[] Row =
                    {
                        this.Id,
                        this.Name,
                        this.Barcode,
                        this.SellPrice,
                        this.UnitInStock,
                        this.Photo,
                        this.CategoryId,
                        this.CreateBy,
                        this.CreateAt.ToString("yyyy-MM-dd ,HH:mm"),
                       this.UpdateAt.ToString("yyyy-MM-dd"),
                        this.UpdateBy

                    };
                    dg.Rows.Add(Row);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Search Product:" + ex.Message);
            }
        }

    }
}
