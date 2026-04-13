using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IT_ADMIN
{
    public partial class it_guidance : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["level_user"].ToString() == "USER")
            {
                Response.Write("<script>alert('Access Denied!!, Administrator Only!'),window.location.href = 'Login.aspx';</script>");
            }

            GetDataListGuidance();
        }

        protected void GetDataListGuidance()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Guidance_View";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Parameters.AddWithValue("@StatementType", "View");
            sqlcomm.Connection = Con;
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableITGuidance.DataSource = dtb;
            TableITGuidance.DataBind();

            TableITGuidance.UseAccessibleHeader = true;
            TableITGuidance.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();

        }

        protected void TableITGuidance_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }

        protected void TableITGuidance_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableITGuidance_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void btnView_Click(object sender, EventArgs e)
        {
            //LinkButton btn = (LinkButton)sender;
            //GridViewRow row = (GridViewRow)btn.NamingContainer;
            //GetDataListGuidance();
            //if (row.Cells[2].Text == "")
            //{
            //    Response.Redirect("view_guidance.aspx?kode_guidance=" + 0);
            //}
            //else
            //{
            //    Response.Redirect("view_guidance.aspx?kode_guidance=" + (row.Cells[2].Text));
            //}
        }

        protected void btnCreate_Click(object sender, EventArgs e)
        {
            Response.Redirect("it_guidance_create.aspx");
        }
    }
}