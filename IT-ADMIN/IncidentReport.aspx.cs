using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IT_ADMIN
{
    public partial class IncidentReport : System.Web.UI.Page
    {
        //string _SMTPPassword = WebConfigurationManager.AppSettings["SMTPPassword"];
        //string _SMTPHost = WebConfigurationManager.AppSettings["SMTPHost"];
        //string _SMTPCredential = WebConfigurationManager.AppSettings["SMTPCredential"];
        //int _SMTPPort = Convert.ToInt16(WebConfigurationManager.AppSettings["SMTPPort"]);
        //string _SMTPServer = WebConfigurationManager.AppSettings["SMTPServer"];

        protected void Page_Load(object sender, EventArgs e)
        {
            txtReportDate.Value = DateTime.Now.ToString("M/d/yyyy");
            txtReportTime.Value= DateTime.Now.ToString("h:mm:ss tt");
            lblNamaBranch.Text = Session["nama_branch"].ToString();
            hlbnikreporter.Value = Session["nik"].ToString();
            txtReportBy.Value = Session["fullname"].ToString();
            txtDepartment.Value = Session["section"].ToString();
            txtEmail.Value = Session["email_karyawan"].ToString();
            txtLocation.Value = Session["nama_branch"].ToString();

            if (!Page.IsPostBack)
            {
                GetTableIncidentReport();
                int a;
                string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                SqlConnection Con = new SqlConnection(path);
                Con.Open();
                string query = "select Max(Cast(id as Int)) from IncidentReport";
                SqlCommand cmd = new SqlCommand(query, Con);
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    string val = dr[0].ToString();
                    if (val == "")
                    {
                        txtReportNo.Value = "IR-1";
                    }
                    else
                    {
                        a = Convert.ToInt32(dr[0].ToString());
                        a = a + 1;
                        txtReportNo.Value = "IR-" + a.ToString();
                    }
                }
                
                
            }

        }

        protected void GetTableIncidentReport()
        {

            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_IncidentReport";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Parameters.AddWithValue("@StatementType", "View");
            //sqlcomm.Parameters.AddWithValue("@nik_reporter", hlbnikreporter.Value.Trim());
            sqlcomm.Connection = Con;

            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableHistoryReportIncident.DataSource = dtb;
            TableHistoryReportIncident.DataBind();

            TableHistoryReportIncident.UseAccessibleHeader = true;
            TableHistoryReportIncident.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            string filePathBefore = FileUpload1.PostedFile.FileName; // getting the file path of uploaded file  
            string filenameBefore = Path.GetFileName(filePathBefore); // getting the file name of uploaded file  
            string filePathAfter = FileUpload2.PostedFile.FileName; // getting the file path of uploaded file  
            string filenameAfter = Path.GetFileName(filePathAfter); // getting the file name of uploaded file  
            string extBefore = Path.GetExtension(filenameBefore); // getting the file extension of uploaded file  
            string extAfter = Path.GetExtension(filenameAfter); // getting the file extension of uploaded file
            string type = "application/pdf";
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            Stream fsbefore = FileUpload1.PostedFile.InputStream;
            Stream fsafter = FileUpload2.PostedFile.InputStream;

            BinaryReader brBefore = new BinaryReader(fsbefore); //reads the binary files  
            Byte[] bytesBefore = brBefore.ReadBytes((Int32)fsbefore.Length); //counting the file length into bytes
                                                                             
            BinaryReader brAfter = new BinaryReader(fsafter); //reads the binary files  
            Byte[] bytesAfter = brAfter.ReadBytes((Int32)fsafter.Length); //counting the file length into bytes

            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_IncidentReport";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "Save");
            sqlcomm.Parameters.AddWithValue("@id", Convert.ToInt32(hlbID.Value == "" ? "0" : hlbID.Value));
            sqlcomm.Parameters.AddWithValue("@report_no", txtReportNo.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@report_date", txtReportDate.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@report_time", txtReportTime.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@nik_reporter", hlbnikreporter.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@problem", txtProblem.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@problem_outcome", txtProblemOutcome.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@corrective_measures", txtCorrectiveMeasures.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@cm_attachment_before", SqlDbType.VarChar).Value = filenameBefore;
            sqlcomm.Parameters.AddWithValue("@FileUpload_before", SqlDbType.Binary).Value = bytesBefore;
            sqlcomm.Parameters.AddWithValue("@FileFormat_before", SqlDbType.VarChar).Value = type;
            sqlcomm.Parameters.AddWithValue("@cm_attachment_after", SqlDbType.VarChar).Value = filenameAfter;
            sqlcomm.Parameters.AddWithValue("@FileUpload_after", SqlDbType.Binary).Value = bytesAfter;
            sqlcomm.Parameters.AddWithValue("@FileFormat_after", SqlDbType.VarChar).Value = type;
            //sqlcomm.Parameters.AddWithValue("@accident", ckAccident.Checked);
            sqlcomm.Parameters.AddWithValue("@incident", ckIncident.Checked);
            sqlcomm.Parameters.AddWithValue("@near_miss", ckNearMiss.Checked);
            sqlcomm.Parameters.AddWithValue("@safety", ckSafety.Checked);
            sqlcomm.Parameters.AddWithValue("@other", ckOther.Checked);

            sqlcomm.ExecuteNonQuery();
            Con.Close();
            //SendEmail();
            Page.ClientScript.RegisterStartupScript(this.GetType(), "CallMyFunction", "showSucces();", true);
            GetTableIncidentReport();
        }

        protected void AttachmentBefore_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;

            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "[sp_IT_STOCK_IncidentReport]";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Parameters.AddWithValue("@report_no", row.Cells[3].Text);
            sqlcomm.Parameters.AddWithValue("@StatementType", "DownloadAttchment");
            sqlcomm.Connection = Con;
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            foreach (DataRow _dr in dtb.Rows)
            {
                if (_dr["cm_attachment_before"].ToString() != "")
                {
                    Response.Clear();
                    Response.Buffer = true;
                    Response.ContentType = _dr["FileFormat_before"].ToString();
                    Response.AddHeader("content-disposition", "attachment;filename=" + _dr["cm_attachment_before"].ToString()); // to open file prompt Box open or Save file  
                    Response.Charset = "";
                    Response.Cache.SetCacheability(HttpCacheability.NoCache);
                    if (_dr["FileUpload_before"] != null)
                    {
                        Response.BinaryWrite((byte[])_dr["FileUpload_before"]);
                    }
                }

                else
                {

                    Response.Write("<script>alert('Download Failed, Attachment Not Found!'),window.location.href = 'IncidentReport.aspx';</script>");
                    //Response.Redirect("ReportRequestAccessConfiguration.aspx");
                }

                Response.End();
            }
        }

        protected void AttachmentAfter_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;

            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "[sp_IT_STOCK_IncidentReport]";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Parameters.AddWithValue("@report_no", row.Cells[3].Text);
            sqlcomm.Parameters.AddWithValue("@StatementType", "DownloadAttchment");
            sqlcomm.Connection = Con;
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            foreach (DataRow _dr in dtb.Rows)
            {
                if (_dr["cm_attachment_after"].ToString() != "")
                {
                    Response.Clear();
                    Response.Buffer = true;
                    Response.ContentType = _dr["FileFormat_after"].ToString();
                    Response.AddHeader("content-disposition", "attachment;filename=" + _dr["cm_attachment_after"].ToString()); // to open file prompt Box open or Save file  
                    Response.Charset = "";
                    Response.Cache.SetCacheability(HttpCacheability.NoCache);
                    if (_dr["FileUpload_after"] != null)
                    {
                        Response.BinaryWrite((byte[])_dr["FileUpload_after"]);
                    }
                }

                else
                {

                    Response.Write("<script>alert('Download Failed, Attachment Not Found!'),window.location.href = 'IncidentReport.aspx';</script>");
                    //Response.Redirect("ReportRequestAccessConfiguration.aspx");
                }

                Response.End();
            }
        }

        protected void Form_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;

            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "[sp_IT_STOCK_Attachment_IncidentReport]";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Parameters.AddWithValue("@report_no", row.Cells[3].Text);

            sqlcomm.Connection = Con;
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ReportViewerIncidentReport.ProcessingMode = ProcessingMode.Local;
            ReportViewerIncidentReport.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormIncidentReport.rdlc");
            ReportViewerIncidentReport.LocalReport.DataSources.Clear();
            ReportViewerIncidentReport.LocalReport.DataSources.Add(new ReportDataSource("DataSetFormIncidentReport", dtb));
            ReportViewerIncidentReport.LocalReport.Refresh();

            string FileName = "Form_Incident_Report_" + row.Cells[3].Text + ".pdf";
            string extension;
            string encoding;
            string mimeType;
            string[] streams;
            Warning[] warnings;
            Byte[] mybytes = ReportViewerIncidentReport.LocalReport.Render("PDF", null,
                            out extension, out encoding,
                            out mimeType, out streams, out warnings);
            Response.Buffer = true;
            Response.Clear();
            Response.ContentType = mimeType;
            Response.AddHeader("content-disposition", "attachment; filename=" + FileName);
            Response.BinaryWrite(mybytes); // create the file
            Response.Flush();
        }

        protected void TableHistoryReportIncident_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }

        protected void TableHistoryReportIncident_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableHistoryReportIncident_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}