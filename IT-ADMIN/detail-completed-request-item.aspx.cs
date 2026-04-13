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
    public partial class detail_completed_request_item : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            lblNamaBranch.Text = Session["nama_branch"].ToString();
            GetTableRequestItemComplete();
        }

        protected void GetTableRequestItemComplete()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Dashboard";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "Detail_CompleteRequestItem");
            sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableCompleteRequestItem.DataSource = dtb;
            TableCompleteRequestItem.DataBind();

            TableCompleteRequestItem.UseAccessibleHeader = true;
            TableCompleteRequestItem.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();
        }

        protected void TableCompleteRequestItem_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            //if (e.Row.RowType == DataControlRowType.DataRow)
            //{
            //    string ticketno = TableCompleteRequestItem.DataKeys[e.Row.RowIndex].Value.ToString();
            //    GridView TableDetail = (GridView)e.Row.FindControl("TableDetail");

            //    string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            //    SqlConnection Con = new SqlConnection(path);
            //    Con.Open();
            //    SqlCommand sqlcomm = new SqlCommand();
            //    sqlcomm.CommandText = "sp_IT_STOCK_Dashboard";
            //    sqlcomm.CommandType = CommandType.StoredProcedure;
            //    sqlcomm.Connection = Con;
            //    sqlcomm.Parameters.AddWithValue("@StatementType", "Detail_ViewCompleteRequestItem");
            //    //sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);
            //    sqlcomm.Parameters.AddWithValue("@ticket_no", ticketno);
            //    DataTable dtb = new DataTable();
            //    SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            //    sda.Fill(dtb);
            //    ViewState["myViewState"] = dtb;
            //    TableDetail.DataSource = dtb;
            //    TableDetail.DataBind();
            //}
        }

        protected void TableCompleteRequestItem_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableCompleteRequestItem_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        
    }
}