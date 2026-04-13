using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Vml;
using Microsoft.Reporting.WebForms;
using Org.BouncyCastle.Asn1.Cmp;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Security.Cryptography;
using System.Web;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace IT_ADMIN
{
    public partial class purchase_order : System.Web.UI.Page
    {
        string _SMTPPassword = WebConfigurationManager.AppSettings["SMTPPassword"];
        string _SMTPHost = WebConfigurationManager.AppSettings["SMTPHost"];
        string _SMTPCredential = WebConfigurationManager.AppSettings["SMTPCredential"];
        int _SMTPPort = Convert.ToInt16(WebConfigurationManager.AppSettings["SMTPPort"]);
        string _SMTPServer = WebConfigurationManager.AppSettings["SMTPServer"];

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                GetDataPurchaseOrder();
            }
        }

        protected void GetDataPurchaseOrder()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_PurchaseOrder";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewPurchaseOrder");
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TablePurchaseOrder.DataSource = dtb;
            TablePurchaseOrder.DataBind();

            TablePurchaseOrder.Columns[1].Visible = false;
            TablePurchaseOrder.Columns[3].Visible = false;
            TablePurchaseOrder.Columns[15].Visible = false;
            TablePurchaseOrder.Columns[16].Visible = false;
            TablePurchaseOrder.Columns[17].Visible = false;
            TablePurchaseOrder.Columns[18].Visible = false;
            TablePurchaseOrder.Columns[19].Visible = false;
            TablePurchaseOrder.Columns[20].Visible = false;

            TablePurchaseOrder.UseAccessibleHeader = true;
            TablePurchaseOrder.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();
        }

        protected void btnNewPOStandart_Click(object sender, EventArgs e)
        {
            Response.Redirect("create_purchase_order_standart.aspx");
        }

        protected void btnNewPORingisho_Click(object sender, EventArgs e)
        {
            
        }

        protected void TablePurchaseOrder_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TablePurchaseOrder_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }

        protected void TablePurchaseOrder_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void btnEdit_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;
            GetDataPurchaseOrder();

            if (row.Cells[2].Text == "")
            {
                Response.Redirect("edit_detail_purchase_order.aspx?po_number=" + 0);
            }
            else
            {
                Response.Redirect("edit_detail_purchase_order.aspx?po_number=" + (row.Cells[2].Text));
            }
        }

        protected void btnView_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;
            GetDataPurchaseOrder();

            if (row.Cells[2].Text == "")
            {
                Response.Redirect("view_detail_purchase_order.aspx?po_number=" + 0);
            }
            else
            {
                Response.Redirect("view_detail_purchase_order.aspx?po_number=" + (row.Cells[2].Text));
            }
        }
    }
}