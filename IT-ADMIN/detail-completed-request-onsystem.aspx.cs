using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IT_ADMIN
{
    public partial class detail_completed_request_onsystem : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            lblNamaBranch.Text = Session["nama_branch"].ToString();
            GetTableRequestOnSystemComplete();
        }

        protected void GetTableRequestOnSystemComplete()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Dashboard";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "Detail_CompleteRequestDevSystem");
           // sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableCompleteRequestOnSystem.DataSource = dtb;
            TableCompleteRequestOnSystem.DataBind();

            TableCompleteRequestOnSystem.UseAccessibleHeader = true;
            TableCompleteRequestOnSystem.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();
        }

        protected void TableCompleteRequestOnSystem_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }

        protected void TableCompleteRequestOnSystem_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableCompleteRequestOnSystem_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}