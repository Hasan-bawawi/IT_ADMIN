using Microsoft.Identity.Client;
using Microsoft.Reporting.WebForms;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Net.Mail;
using System.Text;
using System.Web;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Threading.Tasks;

namespace IT_ADMIN
{
    public partial class ApprovalRequestDevSystem : System.Web.UI.Page
    {
        //string _SMTPPassword = WebConfigurationManager.AppSettings["SMTPPassword"];
        //string _SMTPHost = WebConfigurationManager.AppSettings["SMTPHost"];
        //string _SMTPCredential = WebConfigurationManager.AppSettings["SMTPCredential"];
        //int _SMTPPort = Convert.ToInt16(WebConfigurationManager.AppSettings["SMTPPort"]);
        //string _SMTPServer = WebConfigurationManager.AppSettings["SMTPServer"];

        string _clientId = WebConfigurationManager.AppSettings["clientId"];
        string _clientSecret = WebConfigurationManager.AppSettings["clientSecret"];
        string _tenantId = WebConfigurationManager.AppSettings["tenantId"];
        string itsystem_endpoint = WebConfigurationManager.AppSettings["itsystem_endpoint"];

        public class FileAttachment
        {
            [JsonProperty("@odata.type")]
            public string Type { get; set; }

            public string Name { get; set; }
            public string ContentBytes { get; set; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(Convert.ToString(Session["nik"])))
            {
                Response.Redirect("Login.aspx?url=" + Server.UrlEncode(Request.Url.AbsoluteUri));
            }
            GetTableUserReqSystem();
            GetTableUserReqSystemApproved();
            lblNamaBranch.Text = Session["nama_branch"].ToString();
            hblNIK.Value = Session["nik"].ToString();
            lblEmail.Text = Session["email_karyawan"].ToString();
            lblLvlUser.Text = Session["level_user"].ToString();
            lblname.Text = Session["fullname"].ToString();
            if (!Page.IsPostBack)
            {
                GetTableUserReqSystem();
                GetTableUserReqSystemApproved();
                lblNamaBranch.Text = Session["nama_branch"].ToString();
                hblNIK.Value = Session["nik"].ToString();
                lblEmail.Text = Session["email_karyawan"].ToString();
                lblLvlUser.Text = Session["level_user"].ToString();
            }
        }

        protected void GetTableUserReqSystem()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_RequestDevelopSystem";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewApproval");
            sqlcomm.Parameters.AddWithValue("@nik_approver", hblNIK.Value.Trim());
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableApprovalRequestDevSystem.DataSource = dtb;
            TableApprovalRequestDevSystem.DataBind();

            TableApprovalRequestDevSystem.UseAccessibleHeader = true;
            TableApprovalRequestDevSystem.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();
        }

        protected void GetTableUserReqSystemApproved()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_RequestDevelopSystem";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewApproved");
            sqlcomm.Parameters.AddWithValue("@nik_approver", hblNIK.Value.Trim());
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableApproved.DataSource = dtb;
            TableApproved.DataBind();

            TableApproved.UseAccessibleHeader = true;
            TableApproved.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();
        }

        private string PopulateBody(string reqby, string reqno, string reqdate, string status, string appby, string startdate, string targetdate)
        {

            string body = string.Empty;
            using (StreamReader reader = new StreamReader(Server.MapPath("~/EmailTemplateApprovalRequestDevSystem.html")))
            {
                body = reader.ReadToEnd();
            }
            body = body.Replace("{ReqBy}", reqby);
            body = body.Replace("{ReqNo}", reqno);
            //body = body.Replace("{APPROVER}", approver);
            body = body.Replace("{ReqDate}", reqdate);
            body = body.Replace("{STATUS}", status);
            body = body.Replace("{APPROVER}", appby);
            body = body.Replace("{StartDate}", startdate);
            body = body.Replace("{TargetDate}", targetdate);

            return body;
        }

        private async Task SendEmail()
        {
            string body = this.PopulateBody
            (txtRequester.Value, txtReqNo.Value, txtReqDate.Value, ddlApproval.SelectedItem.Text.ToString(), txtApprover.Value, txtStartDate.Value, txtTarget.Value);

            try
            {
                // Konfigurasi autentikasi
                var authority = $"https://login.microsoftonline.com/{_tenantId}";
                var scopes = new[] { "https://graph.microsoft.com/.default" };

                var confidentialClientApplication = ConfidentialClientApplicationBuilder
                    .Create(_clientId)
                    .WithClientSecret(_clientSecret)
                    .WithAuthority(authority)
                    .Build();

                // Mendapatkan token akses
                var authResult = await confidentialClientApplication.AcquireTokenForClient(scopes).ExecuteAsync();
                var accessToken = authResult.AccessToken;

                // Create HttpClient with Authorization Header
                using (var httpClient = new HttpClient())
                {
                    httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

                    // Read HTML content from file
                    string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                    SqlConnection Con = new SqlConnection(path);
                    Con.Open();
                    SqlCommand sqlcomm = new SqlCommand();
                    sqlcomm.CommandText = "sp_IT_STOCK_Attachment_ApproveReqDevSystem";
                    sqlcomm.CommandType = CommandType.StoredProcedure;
                    sqlcomm.Parameters.AddWithValue("@request_no", txtReqNo.Value.Trim());

                    sqlcomm.Connection = Con;
                    DataTable dtb = new DataTable();
                    SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

                    sda.Fill(dtb);
                    ApproveDevSystem.ProcessingMode = ProcessingMode.Local;
                    ApproveDevSystem.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormApproveReqDevSystem.rdlc");
                    ApproveDevSystem.LocalReport.DataSources.Clear();
                    ApproveDevSystem.LocalReport.DataSources.Add(new ReportDataSource("DataSetApprovalDevelopSystem", dtb));
                    ApproveDevSystem.LocalReport.Refresh();

                    string FileName = "RequestOnSystem_" + txtReqNo.Value + ".pdf";
                    string extension;
                    string encoding;
                    string mimeType;
                    string[] streams;
                    Warning[] warnings;
                    Byte[] mybytes = ApproveDevSystem.LocalReport.Render("PDF", null,
                                  out extension, out encoding,
                                  out mimeType, out streams, out warnings);
                    using (FileStream fs = File.Create(Server.MapPath("~/Prints/" + FileName)))
                    {
                        fs.Write(mybytes, 0, mybytes.Length);
                    }

                    var attachmentBytes = File.ReadAllBytes(Server.MapPath("~/Prints/" + FileName));
                    var attachmentBase64 = Convert.ToBase64String(attachmentBytes);

                    var attachment = new FileAttachment
                    {
                        Type = "#microsoft.graph.fileAttachment",
                        Name = FileName,
                        ContentBytes = attachmentBase64
                    };

                    // Create email content with HTML body
                    var emailBody = new
                    {
                        message = new
                        {
                            subject = "REQUEST ON SYSTEM : " + txtReqNo.Value,
                            body = new
                            {
                                contentType = "HTML",
                                content = body
                            },
                            toRecipients = new[] { new { emailAddress = new { address = hlbEmailRequester.Value.Trim() } } },
                            ccRecipients = new[] { new { emailAddress = new { address = hlbEmailSuperior.Value } }, new { emailAddress = new { address = "ylid.ml.it@id.yusen-logistics.com" } } },
                            attachments = new[] { attachment }
                        },
                        saveToSentItems = true
                    };

                    var emailBodyJson = JsonConvert.SerializeObject(emailBody);
                    var content = new StringContent(emailBodyJson, Encoding.UTF8, "application/json");

                    File.Delete(Server.MapPath("~/Prints/" + FileName));

                    // Send HTTP request to send email
                    var response = await httpClient.PostAsync(itsystem_endpoint, content);
                    var responseContent = await response.Content.ReadAsStringAsync();

                    // Handle response
                    if (response.IsSuccessStatusCode)
                    {
                        // Assuming 'FuncSave()' and 'FailedSend()' are JavaScript functions on the client side
                        Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
                    }
                    else
                    {
                        Response.Write(responseContent.ToString());
                        Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FailedSend();", true);
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle exceptions
                Response.Write(ex.ToString());
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FailedSend();", true);
            }
        }

        //private void SendHtmlFormattedEmail(string recepientEmail, string subject, string body)
        //{
        //    string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
        //    SqlConnection Con = new SqlConnection(path);
        //    Con.Open();
        //    SqlCommand sqlcomm = new SqlCommand();
        //    sqlcomm.CommandText = "sp_IT_STOCK_Attachment_ApproveReqDevSystem";
        //    sqlcomm.CommandType = CommandType.StoredProcedure;
        //    sqlcomm.Parameters.AddWithValue("@request_no", txtReqNo.Value.Trim());

        //    sqlcomm.Connection = Con;
        //    DataTable dtb = new DataTable();
        //    SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

        //    sda.Fill(dtb);
        //    ApproveDevSystem.ProcessingMode = ProcessingMode.Local;
        //    ApproveDevSystem.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormApproveReqDevSystem.rdlc");
        //    ApproveDevSystem.LocalReport.DataSources.Clear();
        //    ApproveDevSystem.LocalReport.DataSources.Add(new ReportDataSource("DataSetApprovalDevelopSystem", dtb));
        //    ApproveDevSystem.LocalReport.Refresh();

        //    string FileName = "RequestOnSystem_" + txtReqNo.Value + ".pdf";
        //    string extension;
        //    string encoding;
        //    string mimeType;
        //    string[] streams;
        //    Warning[] warnings;
        //    Byte[] mybytes = ApproveDevSystem.LocalReport.Render("PDF", null,
        //                  out extension, out encoding,
        //                  out mimeType, out streams, out warnings);
        //    using (FileStream fs = File.Create(Server.MapPath("~/Prints/" + FileName)))
        //    {
        //        fs.Write(mybytes, 0, mybytes.Length);
        //    }
        //    using (MailMessage mm = new MailMessage(_SMTPHost, hlbEmailRequester.Value.Trim()))
        //    {
        //        mm.CC.Add(new MailAddress("ylid.ml.it@id.yusen-logistics.com"));
        //        mm.CC.Add(new MailAddress(hlbEmailSuperior.Value.Trim()));
        //        mm.Subject = "REQUEST ON SYSTEM : " + txtReqNo.Value;
        //        mm.Attachments.Add(new Attachment(Server.MapPath("~/Prints/" + FileName)));
        //        mm.Body = body;
        //        mm.IsBodyHtml = true;
        //        SmtpClient smtp = new SmtpClient();
        //        smtp.Host = _SMTPServer;
        //        NetworkCredential credential = new NetworkCredential();
        //        credential.UserName = _SMTPCredential;
        //        credential.Password = _SMTPPassword;
        //        smtp.UseDefaultCredentials = true;
        //        smtp.Credentials = credential;
        //        smtp.Port = _SMTPPort;
        //        smtp.EnableSsl = true;
        //        smtp.Send(mm);
        //    }
        //    File.Delete(Server.MapPath("~/Prints/" + FileName));
        //}

        //protected void SendEmail()
        //{

        //    string body = this.PopulateBody
        //    (txtRequester.Value, txtReqNo.Value, txtReqDate.Value, ddlApproval.SelectedItem.Text.ToString(), txtApprover.Value, txtStartDate.Value, txtTarget.Value);
        //    this.SendHtmlFormattedEmail("widhitech@gmail.com", "New article published!", body);

        //}



        protected void TableApprovalRequestDevSystem_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableApprovalRequestDevSystem_SelectedIndexChanged(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlApproveReqDevSys').modal();", true);
            txtReqNo.Value = TableApprovalRequestDevSystem.SelectedRow.Cells[1].Text.ToString();
            txtRequester.Value = TableApprovalRequestDevSystem.SelectedRow.Cells[2].Text.ToString();
            txtApprover.Value = TableApprovalRequestDevSystem.SelectedRow.Cells[4].Text.ToString();
            txtReqDate.Value = TableApprovalRequestDevSystem.SelectedRow.Cells[8].Text.ToString();
            txtStartDate.Value = TableApprovalRequestDevSystem.SelectedRow.Cells[9].Text.ToString();
            txtTarget.Value = TableApprovalRequestDevSystem.SelectedRow.Cells[10].Text.ToString();
            hlbEmailRequester.Value = TableApprovalRequestDevSystem.SelectedRow.Cells[20].Text.ToString();
            hlbEmailSuperior.Value = TableApprovalRequestDevSystem.SelectedRow.Cells[22].Text.ToString();
            btnSave.Enabled = true;
            txtApproveDate.Disabled = false;
            
            ddlApproval.Enabled = true;
            int a;
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            string query = "select Max(Cast(id as Int)) from ApprovalRequestSystem";
            SqlCommand cmd = new SqlCommand(query, Con);
            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                string val = dr[0].ToString();
                if (val == "")
                {
                    txtNoApp.Value = "APRSYS-01";
                }
                else
                {
                    a = Convert.ToInt32(dr[0].ToString());
                    a = a + 1;
                    txtNoApp.Value = "APRSYS-0" + a.ToString();

                }
            }
        }

        protected void ddlApproval_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected async void btnSave_Click(object sender, EventArgs e)
        {
            if (ddlApproval.SelectedItem.Text.ToString() == "Select Approval" || txtApproveDate.Value == "")
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "CheckApproval();", true);
            }
            else
            {
                string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                SqlConnection Con = new SqlConnection(path);
                Con.Open();
                SqlCommand sqlcomm = new SqlCommand();
                sqlcomm.CommandText = "sp_IT_STOCK_RequestDevelopSystem";
                sqlcomm.CommandType = CommandType.StoredProcedure;
                sqlcomm.Connection = Con;
                sqlcomm.Parameters.AddWithValue("@StatementType", "SaveApproval");
                sqlcomm.Parameters.AddWithValue("@id", Convert.ToInt32(hlbID.Value == "" ? "0" : hlbID.Value));
                sqlcomm.Parameters.AddWithValue("@kode_approve", txtNoApp.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@request_no", txtReqNo.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@status_approve_it", ddlApproval.SelectedItem.Text.ToString());
                sqlcomm.Parameters.AddWithValue("@tgl_approve", txtApproveDate.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@status", "On Progress");
                //sqlcomm.Parameters.AddWithValue("@target_date", txtTarget.Value.Trim());

                sqlcomm.ExecuteNonQuery();
                await SendEmail();
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
            }
            
        }

        protected void TableApproved_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableApproved_SelectedIndexChanged(object sender, EventArgs e)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Attachment_ReqDevSystemFinish";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Parameters.AddWithValue("@request_no", TableApproved.SelectedRow.Cells[1].Text);

            sqlcomm.Connection = Con;
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ReportViewerRequestOnSystem.ProcessingMode = ProcessingMode.Local;
            ReportViewerRequestOnSystem.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormReqDevelopSystemFinish.rdlc");
            ReportViewerRequestOnSystem.LocalReport.DataSources.Clear();
            ReportViewerRequestOnSystem.LocalReport.DataSources.Add(new ReportDataSource("DataSetReqDevelopSystemFinish", dtb));
            ReportViewerRequestOnSystem.LocalReport.Refresh();

            string FileName = "RequestOnSystem_" + TableApproved.SelectedRow.Cells[1].Text + ".pdf";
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
    }
}