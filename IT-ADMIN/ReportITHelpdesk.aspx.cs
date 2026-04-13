using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IT_ADMIN
{
    public partial class ReportITHelpdesk : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            lblNamaBranch.Value = Session["nama_branch"].ToString();
        }

        protected void TableReportITHelpdesk_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableReportITHelpdesk_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void btnCheck_Click(object sender, EventArgs e)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Report_ITHelpdesk";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            //sqlcomm.Parameters.AddWithValue("@StatementType", "ViewReport");
            //sqlcomm.Parameters.AddWithValue("@nama_branch", ddlBranch.SelectedItem.Text.ToString());
            sqlcomm.Parameters.AddWithValue("@DateFrom", txtDateFrom.Value + " 00:00:00.000");
            sqlcomm.Parameters.AddWithValue("@DateTo", txtDateTo.Value + " 23:59:59.000");
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableReportITHelpdesk.DataSource = dtb;
            TableReportITHelpdesk.DataBind();

            TableReportITHelpdesk.UseAccessibleHeader = true;
            TableReportITHelpdesk.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();
        }

        protected void btnGenerateReport_Click(object sender, EventArgs e)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Report_ITHelpdesk";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            
            //sqlcomm.Parameters.AddWithValue("@nama_branch", ddlBranch.SelectedItem.Text.ToString());
            sqlcomm.Parameters.AddWithValue("@DateFrom", txtDateFrom.Value + " 00:00:00.000");
            sqlcomm.Parameters.AddWithValue("@DateTo", txtDateTo.Value + " 23:59:59.000");

            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);
            using (DataTable dt = new DataTable())
            {
                //string sFileName = "JobListExport-" + System.DateTime.Now.Date + ".xlsx";
                //sFileName = sFileName.Replace("/", "");
                sda.Fill(dt);
                using (XLWorkbook wb = new XLWorkbook())
                {
                    wb.Worksheets.Add(dt, "Report_IT_Helpdesk");
                    Response.Clear();
                    Response.Buffer = true;
                    Response.Charset = "";
                    //Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    //Response.AddHeader("content-disposition", "attachment; filename=JoblistExport.xlsx");
                    Response.ClearContent();
                    Response.AppendHeader("content-disposition", "attachment; filename=Report_IT_Helpdesk.xlsx");
                    Response.ContentType = "application/excel";
                    using (MemoryStream MyMemoryStream = new MemoryStream())
                    {
                        wb.SaveAs(MyMemoryStream);
                        MyMemoryStream.WriteTo(Response.OutputStream);
                        Response.Flush();
                        Response.End();
                    }
                }
            }
        }
    }
}