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
    public partial class ReportRequestItem : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            lblNamaBranch.Value = Session["nama_branch"].ToString();
           
        }

        protected void TableReportRequestItem_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableReportRequestItem_SelectedIndexChanged(object sender, EventArgs e)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "[sp_IT_STOCK_Attachment_RequestItemFinish]";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Parameters.AddWithValue("@ticket_no", TableReportRequestItem.SelectedRow.Cells[1].Text);

            sqlcomm.Connection = Con;
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);

            dtb.Columns.Add("Lang", typeof(string));
            string lang = "ID";
            foreach (DataRow row in dtb.Rows)
            {
                row["Lang"] = lang;
            }

            string agreement = "";
            string statement = "";


            if (lang == "EN")
            {
                agreement = GetGlobalResourceObject("ReportText", "AgreementEN")?.ToString();
                statement = GetGlobalResourceObject("ReportText", "StatementEN")?.ToString();
            }
            else
            {
                agreement = GetGlobalResourceObject("ReportText", "AgreementID")?.ToString();
                statement = GetGlobalResourceObject("ReportText", "StatementID")?.ToString();

            }


            ReportViewerRequestItem.ProcessingMode = ProcessingMode.Local;
            ReportViewerRequestItem.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormRequestItemFinish.rdlc");
            ReportViewerRequestItem.LocalReport.DataSources.Clear();
            ReportViewerRequestItem.LocalReport.DataSources.Add(new ReportDataSource("DataSetRequestItemFinish", dtb));
            ReportViewerRequestItem.LocalReport.Refresh();

            string FileName = "Request_Item_" + TableReportRequestItem.SelectedRow.Cells[1].Text + ".pdf";
            string extension;
            string encoding;
            string mimeType;
            string[] streams;
            Warning[] warnings;
            Byte[] mybytes = ReportViewerRequestItem.LocalReport.Render("PDF", null,
                          out extension, out encoding,
                          out mimeType, out streams, out warnings);
            //using (FileStream fs = File.Create(Server.MapPath("~/Prints/" + FileName)))
            //{
            //    fs.Write(mybytes, 0, mybytes.Length);
            //}
            Response.Buffer = true;
            Response.Clear();
            Response.ContentType = mimeType;
            Response.AddHeader("content-disposition", "attachment; filename=" + FileName);
            Response.BinaryWrite(mybytes); // create the file
            Response.Flush();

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
            sqlcomm.Parameters.AddWithValue("@StatementType", "GenerateExcel_RequestItem");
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
                    wb.Worksheets.Add(dt, "Report_Request_Item");
                    Response.Clear();
                    Response.Buffer = true;
                    Response.Charset = "";
                    //Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    //Response.AddHeader("content-disposition", "attachment; filename=JoblistExport.xlsx");
                    Response.ClearContent();
                    Response.AppendHeader("content-disposition", "attachment; filename=Report_Request_Item.xlsx");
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
            sqlcomm.Parameters.AddWithValue("@StatementType", "View_RequestItem");
            sqlcomm.Parameters.AddWithValue("@nama_branch", ddlBranch.SelectedItem.Text.ToString());
            sqlcomm.Parameters.AddWithValue("@DateFrom", txtDateFrom.Value + " 00:00:00.000");
            sqlcomm.Parameters.AddWithValue("@DateTo", txtDateTo.Value + " 23:59:59.000");
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableReportRequestItem.DataSource = dtb;
            TableReportRequestItem.DataBind();

            TableReportRequestItem.UseAccessibleHeader = true;
            TableReportRequestItem.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();
        }

        protected void ddlBranch_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}