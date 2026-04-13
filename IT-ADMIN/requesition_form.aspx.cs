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
    public partial class requesition_form : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                GetTablePurchaseOnProcess();
            }
        }

        protected void GetTablePurchaseOnProcess()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Purchase";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "Detail_OnProcessPurchase");
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableRF.DataSource = dtb;
            TableRF.DataBind();

            TableRF.UseAccessibleHeader = true;
            TableRF.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();
        }

        protected void TableRF_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableRF_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }

        protected void TableRF_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void btnDetails_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;
            GetTablePurchaseOnProcess();

            if (row.Cells[1].Text == "")
            {
                Response.Redirect("detail_requesition_form.aspx?nota=" + 0);
            }
            else
            {
                Response.Redirect("detail_requesition_form.aspx?nota=" + (row.Cells[1].Text));
            }
        }
    }
}