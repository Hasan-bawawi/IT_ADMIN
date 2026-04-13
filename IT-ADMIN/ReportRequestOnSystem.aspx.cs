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
    public partial class ReportRequestOnSystem : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            lblNamaBranch.Value = Session["nama_branch"].ToString();
           
        }


        protected void TableReportRequestOnSystem_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableReportRequestOnSystem_SelectedIndexChanged(object sender, EventArgs e)
        {
            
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
            sqlcomm.Parameters.AddWithValue("@StatementType", "GenerateExcel_RequestOnSystem");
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
                    wb.Worksheets.Add(dt, "Report_Request_OnSystem");
                    Response.Clear();
                    Response.Buffer = true;
                    Response.Charset = "";
                    //Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    //Response.AddHeader("content-disposition", "attachment; filename=JoblistExport.xlsx");
                    Response.ClearContent();
                    Response.AppendHeader("content-disposition", "attachment; filename=Report_Request_OnSystem.xlsx");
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


        protected void btnCheck_Click(object sender, EventArgs e)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Report";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "View_RequestOnSystem");
            sqlcomm.Parameters.AddWithValue("@nama_branch", ddlBranch.SelectedItem.Text.ToString());
            sqlcomm.Parameters.AddWithValue("@DateFrom", txtDateFrom.Value + " 00:00:00.000");
            sqlcomm.Parameters.AddWithValue("@DateTo", txtDateTo.Value + " 23:59:59.000");
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableReportRequestOnSystem.DataSource = dtb;
            TableReportRequestOnSystem.DataBind();

            TableReportRequestOnSystem.UseAccessibleHeader = true;
            TableReportRequestOnSystem.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();
        }

        protected void ddlBranch_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void DownloadForm_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;

            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Attachment_ReqDevSystemFinish";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Parameters.AddWithValue("@request_no", row.Cells[2].Text);

            sqlcomm.Connection = Con;
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ReportViewerRequestOnSystem.ProcessingMode = ProcessingMode.Local;
            ReportViewerRequestOnSystem.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormReqDevelopSystemFinish.rdlc");
            ReportViewerRequestOnSystem.LocalReport.DataSources.Clear();
            ReportViewerRequestOnSystem.LocalReport.DataSources.Add(new ReportDataSource("DataSetReqDevelopSystemFinish", dtb));
            ReportViewerRequestOnSystem.LocalReport.Refresh();

            string FileName = "RequestOnSystem_" + row.Cells[2].Text + ".pdf";
            string extension;
            string encoding;
            string mimeType;
            string[] streams;
            Warning[] warnings;
            Byte[] mybytes = ReportViewerRequestOnSystem.LocalReport.Render("PDF", null,
                          out extension, out encoding,
                          out mimeType, out streams, out warnings);
            Response.Buffer = true;
            Response.Clear();
            Response.ContentType = mimeType;
            Response.AddHeader("content-disposition", "attachment; filename=" + FileName);
            Response.BinaryWrite(mybytes); // create the file
            Response.Flush();

        }

        protected void DownloadTimeTable_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;

            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "[sp_IT_STOCK_GenerateExcel_DetailProjectTimeTable]";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Parameters.AddWithValue("@request_no", row.Cells[2].Text);

            sqlcomm.Connection = Con;
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ReportViewerDetailProjectTimeTable.ProcessingMode = ProcessingMode.Local;
            ReportViewerDetailProjectTimeTable.LocalReport.ReportPath = Server.MapPath("~/Prints/ReportProjectTimeTable.rdlc");
            ReportViewerDetailProjectTimeTable.LocalReport.DataSources.Clear();
            ReportViewerDetailProjectTimeTable.LocalReport.DataSources.Add(new ReportDataSource("DataSetGenerateDetailProjectTimeTable", dtb));
            ReportViewerDetailProjectTimeTable.LocalReport.Refresh();

            string FileName = "Project_Time_Table_" + row.Cells[2].Text + ".xlsx";
            string extension;
            string encoding;
            string mimeType;
            string[] streams;
            Warning[] warnings;
            string renderFormat = (FileName.EndsWith(".xlsx") ? "EXCELOPENXML" : "Excel");
            Byte[] mybytes = ReportViewerDetailProjectTimeTable.LocalReport.Render(renderFormat, null,
                          out extension, out encoding,
                          out mimeType, out streams, out warnings);
            Response.Buffer = true;
            Response.Clear();
            Response.ContentType = mimeType;
            Response.AddHeader("content-disposition", "attachment; filename=" + FileName);
            Response.BinaryWrite(mybytes); // create the file
            Response.Flush();

        }

        protected void TableReportRequestOnSystem_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }
    }
}