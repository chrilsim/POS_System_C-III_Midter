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
    public static class Databesc
    {
        public static SqlConnection Con = new SqlConnection
            (@"Data Source=DESKTOP-IGU3UET\SQLEXPRESS;Initial Catalog=SV25_SIM_POS_DB;User ID=sa;Password=12345@;Encrypt=False");
        public static SqlCommand Cmd = null;
        public static SqlDataAdapter da = null;
        public static DataTable tbl = null;
        public static void ConectionDB()
        {
            try
            {
                if (Con.State == System.Data.ConnectionState.Closed)
                {
                    Con.Open();
                    
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Connection Error" + ex.Message);
            }

        }
    }
}
