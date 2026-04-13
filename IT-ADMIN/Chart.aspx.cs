using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IT_ADMIN
{
    public partial class Chart : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            
        }

        public static DataTable BindData()
        {
            DataTable dt = new DataTable();
            SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString);
            conn.Open();
            SqlCommand cmd = new SqlCommand("SELECT B.[nama_barang],DP.[jumlah_beli] FROM(DetailPurchase DP LEFT JOIN Barang B ON DP.kode_barang = B.kode_barang) WHERE year(DP.tanggal_beli)='2022'", conn);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);
            dt = ds.Tables[0];
            conn.Close();
            return dt;
        }
        [WebMethod]
        public static string GetBarData()
        {
            DataTable dt = BindData();
            dt.TableName = "Bar";
            string result;
            using (StringWriter sw = new StringWriter())
            {
                dt.WriteXml(sw);
                result = sw.ToString();
            }
            return result;
        }
    }
}