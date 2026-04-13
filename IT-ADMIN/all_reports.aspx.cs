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
    public partial class all_reports : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        #region RequestAccess
        protected void ddlBranch_ReqAccess_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void btnCheck_ReqAccess_Click(object sender, EventArgs e)
        {
            if (txtDateFrom_ReqAccess.Text == "" || txtDateTo_ReqAccess.Text == "" || ddlBranch_ReqAccess.SelectedItem.Text.ToString() == "Select Branch")
            {
                string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                SqlConnection Con = new SqlConnection(path);
                Con.Open();
                SqlCommand sqlcomm = new SqlCommand();
                sqlcomm.CommandText = "sp_IT_STOCK_Report";
                sqlcomm.CommandType = CommandType.StoredProcedure;

                sqlcomm.Connection = Con;
                sqlcomm.Parameters.AddWithValue("@StatementType", "View_RequestAccessALL");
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
            else
            {
                string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                SqlConnection Con = new SqlConnection(path);
                Con.Open();
                SqlCommand sqlcomm = new SqlCommand();
                sqlcomm.CommandText = "sp_IT_STOCK_Report";
                sqlcomm.CommandType = CommandType.StoredProcedure;

                sqlcomm.Connection = Con;
                sqlcomm.Parameters.AddWithValue("@StatementType", "View_RequestAccess");
                sqlcomm.Parameters.AddWithValue("@nama_branch", ddlBranch_ReqAccess.SelectedItem.Text.ToString());
                sqlcomm.Parameters.AddWithValue("@DateFrom", txtDateFrom_ReqAccess.Text + " 00:00:00.000");
                sqlcomm.Parameters.AddWithValue("@DateTo", txtDateTo_ReqAccess.Text + " 23:59:59.000");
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
        }

        protected void btnGenerateReportReqAccess_Click(object sender, EventArgs e)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Report";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "GenerateExcel_RequestAccess");
            sqlcomm.Parameters.AddWithValue("@nama_branch", ddlBranch_ReqAccess.SelectedItem.Text.ToString());
            sqlcomm.Parameters.AddWithValue("@DateFrom", txtDateFrom_ReqAccess.Text + " 00:00:00.000");
            sqlcomm.Parameters.AddWithValue("@DateTo", txtDateTo_ReqAccess.Text + " 23:59:59.000");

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

        protected void btnDownloadFormReqAccess_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;

            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Attachment_ExecutionRequestAccess";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Parameters.AddWithValue("@ticket_no", row.Cells[1].Text);

            sqlcomm.Connection = Con;
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);

            foreach (DataRow rowa in dtb.Rows)
            {
                if (rowa["note"] != DBNull.Value)
                {
                    rowa["note"] = HttpUtility.HtmlDecode(rowa["note"].ToString());
                }
            }


            ReportViewerRequestAccess.ProcessingMode = ProcessingMode.Local;
            ReportViewerRequestAccess.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormRequestAccessExecutionFinish.rdlc");
            ReportViewerRequestAccess.LocalReport.DataSources.Clear();
            ReportViewerRequestAccess.LocalReport.DataSources.Add(new ReportDataSource("DataSetReqUserAccessExecutionFinish", dtb));
            ReportViewerRequestAccess.LocalReport.Refresh();

            string FileName = "Request_Access_" + row.Cells[1].Text + ".pdf";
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

        #endregion

        #region RequestItem
        protected void ddlBranch_ReqItem_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void btnCheck_ReqItem_Click(object sender, EventArgs e)
        {
            if (txtDateFrom_ReqItem.Text == "" || txtDateTo_ReqItem.Text == "" || ddlBranch_ReqItem.SelectedItem.Text.ToString() == "Select Branch")
            {
                string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                SqlConnection Con = new SqlConnection(path);
                Con.Open();
                SqlCommand sqlcomm = new SqlCommand();
                sqlcomm.CommandText = "sp_IT_STOCK_Report";
                sqlcomm.CommandType = CommandType.StoredProcedure;
                sqlcomm.Connection = Con;
                sqlcomm.Parameters.AddWithValue("@StatementType", "View_RequestItemALL");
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
            else
            {
                string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                SqlConnection Con = new SqlConnection(path);
                Con.Open();
                SqlCommand sqlcomm = new SqlCommand();
                sqlcomm.CommandText = "sp_IT_STOCK_Report";
                sqlcomm.CommandType = CommandType.StoredProcedure;
                sqlcomm.Connection = Con;
                sqlcomm.Parameters.AddWithValue("@StatementType", "View_RequestItem");
                sqlcomm.Parameters.AddWithValue("@nama_branch", ddlBranch_ReqItem.SelectedItem.Text.ToString());
                sqlcomm.Parameters.AddWithValue("@DateFrom", txtDateFrom_ReqItem.Text + " 00:00:00.000");
                sqlcomm.Parameters.AddWithValue("@DateTo", txtDateTo_ReqItem.Text + " 23:59:59.000");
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
        }

        protected void btnGenerateReportReqItem_Click(object sender, EventArgs e)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Report";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "GenerateExcel_RequestItem");
            sqlcomm.Parameters.AddWithValue("@nama_branch", ddlBranch_ReqItem.SelectedItem.Text.ToString());
            sqlcomm.Parameters.AddWithValue("@DateFrom", txtDateFrom_ReqItem.Text + " 00:00:00.000");
            sqlcomm.Parameters.AddWithValue("@DateTo", txtDateTo_ReqItem.Text + " 23:59:59.000");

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

        protected void btnDownloadFormReqItem_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;

            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "[sp_IT_STOCK_Attachment_RequestItemFinish]";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Parameters.AddWithValue("@ticket_no", row.Cells[1].Text);

            sqlcomm.Connection = Con;
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);


            dtb.Columns.Add("Lang", typeof(string));
            string lang = "ID";
            foreach (DataRow rows in dtb.Rows)
            {
                rows["Lang"] = lang;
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

            string FileName = "Request_Item_" + row.Cells[1].Text + ".pdf";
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
        #endregion


    }
}