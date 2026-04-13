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
    public partial class detail_need_approve_request_onsystem : System.Web.UI.Page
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
            lblNamaBranch.Text = Session["nama_branch"].ToString();
            GetTableRequestOnSystemNeedApprove();
        }

        protected void GetTableRequestOnSystemNeedApprove()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Dashboard";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "Detail_NeedApproveRequestDevSystem");
           // sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableNeedApproveRequestOnSystem.DataSource = dtb;
            TableNeedApproveRequestOnSystem.DataBind();

            TableNeedApproveRequestOnSystem.UseAccessibleHeader = true;
            TableNeedApproveRequestOnSystem.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();
        }

        protected void TableNeedApproveRequestOnSystem_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }

        protected void TableNeedApproveRequestOnSystem_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableNeedApproveRequestOnSystem_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        #region SendEmailReminder
        private string PopulateBodyReminderEmailNeedApproveReqOnSystem(string reqby, string reqno, string approver, string reqdate, string subjects, string supportby, string startdate, string targetdate)
        {

            string body = string.Empty;
            using (StreamReader reader = new StreamReader(Server.MapPath("~/EmailTempleteReminderNeedApproveReqOnSystem.html")))
            {
                body = reader.ReadToEnd();
            }
            body = body.Replace("{ReqBy}", reqby);
            body = body.Replace("{ReqNo}", reqno);
            body = body.Replace("{APPROVER}", approver);
            body = body.Replace("{ReqDate}", reqdate);
            body = body.Replace("{Subject}", subjects);
            body = body.Replace("{ITSupport}", supportby);
            body = body.Replace("{StartDate}", startdate);
            body = body.Replace("{TargetDate}", targetdate);

            return body;
        }

        private async Task SendEmailReminderEmailNeedApproveReqOnSystem()
        {
            string body = this.PopulateBodyReminderEmailNeedApproveReqOnSystem
            (txtRequester.Value, txtNota.Value, txtApprover.Value, txtReqDate.Value, txtSubject.Value, txtDevelop.Value, txtStartDate.Value, txtTarget.Value);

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
                    sqlcomm.CommandText = "sp_IT_STOCK_Attachment_ReqDevSystem";
                    sqlcomm.CommandType = CommandType.StoredProcedure;
                    sqlcomm.Parameters.AddWithValue("@request_no", txtNota.Value.Trim());

                    sqlcomm.Connection = Con;
                    DataTable dtb = new DataTable();
                    SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

                    sda.Fill(dtb);
                    FinishDevSystem.ProcessingMode = ProcessingMode.Local;
                    FinishDevSystem.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormReqDevSystem.rdlc");
                    FinishDevSystem.LocalReport.DataSources.Clear();
                    FinishDevSystem.LocalReport.DataSources.Add(new ReportDataSource("DataSetDevelopSystem", dtb));
                    FinishDevSystem.LocalReport.Refresh();

                    string FileName = "RequestOnSystem_" + txtNota.Value + ".pdf";
                    string extension;
                    string encoding;
                    string mimeType;
                    string[] streams;
                    Warning[] warnings;
                    Byte[] mybytes = FinishDevSystem.LocalReport.Render("PDF", null,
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
                            subject = "REMINDER FOR REQUEST ON SYSTEM : " + txtNota.Value,
                            body = new
                            {
                                contentType = "HTML",
                                content = body
                            },
                            toRecipients = new[] { new { emailAddress = new { address = txtEmailApprover.Value.Trim() } } },
                            ccRecipients = new[] { new { emailAddress = new { address = txtEmailRequester.Value } }, new { emailAddress = new { address = "ylid.ml.it@id.yusen-logistics.com" } } },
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
                        Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "Func();", true);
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

        //private void SendHtmlFormattedEmailReminderEmailNeedApproveReqOnSystem(string recepientEmail, string subject, string body)
        //{
        //    string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
        //    SqlConnection Con = new SqlConnection(path);
        //    Con.Open();
        //    SqlCommand sqlcomm = new SqlCommand();
        //    sqlcomm.CommandText = "sp_IT_STOCK_Attachment_ReqDevSystem";
        //    sqlcomm.CommandType = CommandType.StoredProcedure;
        //    sqlcomm.Parameters.AddWithValue("@request_no", txtNota.Value.Trim());

        //    sqlcomm.Connection = Con;
        //    DataTable dtb = new DataTable();
        //    SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

        //    sda.Fill(dtb);
        //    FinishDevSystem.ProcessingMode = ProcessingMode.Local;
        //    FinishDevSystem.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormReqDevSystem.rdlc");
        //    FinishDevSystem.LocalReport.DataSources.Clear();
        //    FinishDevSystem.LocalReport.DataSources.Add(new ReportDataSource("DataSetDevelopSystem", dtb));
        //    FinishDevSystem.LocalReport.Refresh();

        //    string FileName = "RequestOnSystem_" + txtNota.Value + ".pdf";
        //    string extension;
        //    string encoding;
        //    string mimeType;
        //    string[] streams;
        //    Warning[] warnings;
        //    Byte[] mybytes = FinishDevSystem.LocalReport.Render("PDF", null,
        //                  out extension, out encoding,
        //                  out mimeType, out streams, out warnings);
        //    using (FileStream fs = File.Create(Server.MapPath("~/Prints/" + FileName)))
        //    {
        //        fs.Write(mybytes, 0, mybytes.Length);
        //    }
        //    using (MailMessage mm = new MailMessage(_SMTPHost, txtEmailApprover.Value.Trim()))
        //    {
        //        mm.CC.Add(new MailAddress("ylid.ml.it@id.yusen-logistics.com"));
        //        mm.CC.Add(new MailAddress(txtEmailRequester.Value.Trim()));
        //        mm.Subject = "REMINDER FOR REQUEST ON SYSTEM : " + txtNota.Value;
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

        //protected void SendEmailReminderEmailNeedApproveReqOnSystem()
        //{

        //    string body = this.PopulateBodyReminderEmailNeedApproveReqOnSystem
        //    (txtRequester.Value, txtNota.Value, txtApprover.Value, txtReqDate.Value, txtSubject.Value, txtDevelop.Value, txtStartDate.Value, txtTarget.Value);
        //    this.SendHtmlFormattedEmailReminderEmailNeedApproveReqOnSystem("widhitech@gmail.com", "New article published!", body);

        //}
        #endregion

        protected async void btnSendReminder_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;

            txtNota.Value = row.Cells[1].Text.ToString();
            txtReqDate.Value = row.Cells[9].Text.ToString();
            txtRequester.Value = row.Cells[2].Text.ToString();
            txtApprover.Value = row.Cells[3].Text.ToString();
            txtSubject.Value = row.Cells[7].Text.ToString();
            txtDevelop.Value = row.Cells[4].Text.ToString();
            txtStartDate.Value = row.Cells[10].Text.ToString();
            txtTarget.Value = row.Cells[11].Text.ToString();
            txtEmailApprover.Value = row.Cells[6].Text.ToString();
            txtEmailRequester.Value = row.Cells[5].Text.ToString();

            await SendEmailReminderEmailNeedApproveReqOnSystem();
            Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "Func();", true);
        }
    }
}