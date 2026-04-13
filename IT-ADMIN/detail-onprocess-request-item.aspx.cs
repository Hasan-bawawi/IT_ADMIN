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
    public partial class detail_onprocess_request_item : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            lblNamaBranch.Text = Session["nama_branch"].ToString();
            GetTableRequestItemOnProcess();
        }

        protected void GetTableRequestItemOnProcess()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Dashboard";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "Detail_OnProcessRequestItem");
            sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableOnProcessRequestItem.DataSource = dtb;
            TableOnProcessRequestItem.DataBind();

            TableOnProcessRequestItem.UseAccessibleHeader = true;
            TableOnProcessRequestItem.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();
        }

        protected void TableOnProcessRequestItem_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }

        protected void TableOnProcessRequestItem_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableOnProcessRequestItem_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}