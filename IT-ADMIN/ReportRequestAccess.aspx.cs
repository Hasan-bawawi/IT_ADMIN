using ClosedXML.Excel;
using Microsoft.Reporting.WebForms;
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
    public partial class ReportRequestAccess : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            lblNamaBranch.Value = Session["nama_branch"].ToString();
        }

        protected void btnGenerateReport_Click(object sender, EventArgs e)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Report";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "GenerateExcel_RequestAccess");
            sqlcomm.Parameters.AddWithValue("@nama_branch", ddlBranch.SelectedItem.Text.ToString());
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
                    wb.Worksheets.Add(dt, "Report_Request_Access");
                    Response.Clear();
                    Response.Buffer = true;
                    Response.Charset = "";
                    //Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    //Response.AddHeader("content-disposition", "attachment; filename=JoblistExport.xlsx");
                    Response.ClearContent();
                    Response.AppendHeader("content-disposition", "attachment; filename=Report_Request_Access.xlsx");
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

        protected void TableReportRequestAccess_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableReportRequestAccess_SelectedIndexChanged(object sender, EventArgs e)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Attachment_ExecutionRequestAccess";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Parameters.AddWithValue("@ticket_no", TableReportRequestAccess.SelectedRow.Cells[1].Text);

            sqlcomm.Connection = Con;
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ReportViewerRequestAccess.ProcessingMode = ProcessingMode.Local;
            ReportViewerRequestAccess.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormRequestAccessExecutionFinish.rdlc");
            ReportViewerRequestAccess.LocalReport.DataSources.Clear();
            ReportViewerRequestAccess.LocalReport.DataSources.Add(new ReportDataSource("DataSetReqUserAccessExecutionFinish", dtb));
            ReportViewerRequestAccess.LocalReport.Refresh();

            string FileName = "Request_Access_" + TableReportRequestAccess.SelectedRow.Cells[1].Text + ".pdf";
            string extension;
            string encoding;
            string mimeType;
            string[] streams;
            Warning[] warnings;
            Byte[] mybytes = ReportViewerRequestAccess.LocalReport.Render("PDF", null,
                            out extension, out encoding,
                            out mimeType, out streams, out warnings);
            Response.Buffer = true;
            Response.Clear();
            Response.ContentType = mimeType;
            Response.AddHeader("content-disposition", "attachment; filename=" + FileName);
            Response.BinaryWrite(mybytes); // create the file
            Response.Flush();
        }

        protected void btnCheck_Click(object sender, EventArgs e)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Report";
            sqlcomm.CommandType = CommandType.StoredProcedure;

            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "View_RequestAccess");
            sqlcomm.Parameters.AddWithValue("@nama_branch", ddlBranch.SelectedItem.Text.ToString());
            sqlcomm.Parameters.AddWithValue("@DateFrom", txtDateFrom.Value + " 00:00:00.000");
            sqlcomm.Parameters.AddWithValue("@DateTo", txtDateTo.Value + " 23:59:59.000");
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableReportRequestAccess.DataSource = dtb;
            TableReportRequestAccess.DataBind();

            TableReportRequestAccess.UseAccessibleHeader = true;
            TableReportRequestAccess.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();
        }

        protected void ddlBranch_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}