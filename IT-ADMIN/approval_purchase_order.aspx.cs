using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IT_ADMIN
{
    public partial class approval_purchase_order : System.Web.UI.Page
    {
        string _SMTPPassword = WebConfigurationManager.AppSettings["SMTPPassword"];
        string _SMTPHost = WebConfigurationManager.AppSettings["SMTPHost"];
        string _SMTPCredential = WebConfigurationManager.AppSettings["SMTPCredential"];
        int _SMTPPort = Convert.ToInt16(WebConfigurationManager.AppSettings["SMTPPort"]);
        string _SMTPServer = WebConfigurationManager.AppSettings["SMTPServer"];

        protected void Page_Load(object sender, EventArgs e)
        {
            hblNIK.Value = Session["nik"].ToString();
            if (!Page.IsPostBack && hblNIK.Value == /*"880123"*/ "890141")
            {
                divManager.Visible = true;
                divGM.Visible = false;
                divBOD.Visible = false;
                GetTablePONeedApproveManager();
                GetTablePOHasBeenApproveManager();
            }
            else if (!Page.IsPostBack && hblNIK.Value == "890556")
            {
                divManager.Visible = false;
                divGM.Visible = true;
                divBOD.Visible = false;
                GetTablePONeedApproveGM();
            }
            else if (!Page.IsPostBack && hblNIK.Value == "880713")
            {
                divManager.Visible = false;
                divGM.Visible = false;
                divBOD.Visible = true;
                GetTablePONeedApproveBOD();
            }
            else
            {
                divManager.Visible = false;
                divGM.Visible = false;
                divBOD.Visible = false;
            }
        }

        protected void GetTablePONeedApproveManager()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_PurchaseOrder";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewPurchaseOrderNeddApproveManager");
            sqlcomm.Parameters.AddWithValue("@po_checked_by", Session["nik"].ToString());
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TablePONeddApproveManager.DataSource = dtb;
            TablePONeddApproveManager.DataBind();

            TablePONeddApproveManager.Columns[1].Visible = false;
            TablePONeddApproveManager.Columns[3].Visible = false;

            TablePONeddApproveManager.UseAccessibleHeader = true;
            TablePONeddApproveManager.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();
        }

        protected void GetTablePOHasBeenApproveManager()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_PurchaseOrder";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewPurchaseOrderHasBeenApproveManager");
            sqlcomm.Parameters.AddWithValue("@po_checked_by", Session["nik"].ToString());
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TablePOApprovedByManager.DataSource = dtb;
            TablePOApprovedByManager.DataBind();

            TablePOApprovedByManager.Columns[1].Visible = false;
            TablePOApprovedByManager.Columns[3].Visible = false;

            TablePOApprovedByManager.UseAccessibleHeader = true;
            TablePOApprovedByManager.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();
        }

        protected void GetTablePONeedApproveGM()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_PurchaseOrder";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewPurchaseOrderNeddApproveGM");
            sqlcomm.Parameters.AddWithValue("@po_approved_by", Session["nik"].ToString());
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TablePONeddApproveGM.DataSource = dtb;
            TablePONeddApproveGM.DataBind();

            TablePONeddApproveGM.Columns[1].Visible = false;
            TablePONeddApproveGM.Columns[3].Visible = false;

            TablePONeddApproveGM.UseAccessibleHeader = true;
            TablePONeddApproveGM.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();
        }

        protected void GetTablePONeedApproveBOD()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_PurchaseOrder";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewPurchaseOrderNeddApproveBOD");
            sqlcomm.Parameters.AddWithValue("@authorized_by", Session["nik"].ToString());
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TablePONeddApproveBOD.DataSource = dtb;
            TablePONeddApproveBOD.DataBind();

            TablePONeddApproveBOD.Columns[1].Visible = false;
            TablePONeddApproveBOD.Columns[3].Visible = false;

            TablePONeddApproveBOD.UseAccessibleHeader = true;
            TablePONeddApproveBOD.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();
        }

        protected void TablePONeddApproveManager_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void btnView_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;
            GetTablePONeedApproveManager();

            if (row.Cells[1].Text == "")
            {
                Response.Redirect("detail_purchase_order.aspx?po_number=" + 0);
            }
            else
            {
                Response.Redirect("detail_purchase_order.aspx?po_number=" + (row.Cells[2].Text));
            }
        }

        protected void TablePONeddApproveGM_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void btnViewGM_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;
            GetTablePONeedApproveGM();

            if (row.Cells[1].Text == "")
            {
                Response.Redirect("detail_purchase_order.aspx?po_number=" + 0);
            }
            else
            {
                Response.Redirect("detail_purchase_order.aspx?po_number=" + (row.Cells[2].Text));
            }
        }

        protected void TablePONeddApproveBOD_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void btnViewBOD_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;
            GetTablePONeedApproveBOD();

            if (row.Cells[1].Text == "")
            {
                Response.Redirect("detail_purchase_order.aspx?po_number=" + 0);
            }
            else
            {
                Response.Redirect("detail_purchase_order.aspx?po_number=" + (row.Cells[2].Text));
            }
        }

        protected void TablePOApprovedByManager_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void btnChangeApprovalManager_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;

            if (row.Cells[12].Text== "Manager Approved")
            {
                if (row.Cells[1].Text == "")
                {
                    Response.Redirect("detail_purchase_order.aspx?po_number=" + 0);
                }
                else
                {
                    Response.Redirect("detail_purchase_order.aspx?po_number=" + (row.Cells[2].Text));
                }
            }
            else
            {
                txtStatusApproval.InnerText = row.Cells[12].Text;
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "CannotChangeApproval();", true);
            }
        }
    }
}