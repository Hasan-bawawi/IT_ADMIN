using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Web;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Identity.Client;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Text;

namespace IT_ADMIN
{
    public partial class confirmation_close_status_ticket_access : System.Web.UI.Page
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
            string id = Request.QueryString["ticket_no"];
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            using (SqlConnection con = new SqlConnection(path))
            {
                SqlCommand sqlcomm = new SqlCommand();
                sqlcomm.CommandText = "sp_IT_STOCK_Attachment_ExecutionRequestAccess";
                sqlcomm.CommandType = CommandType.StoredProcedure;
                sqlcomm.Connection = con;
                sqlcomm.Parameters.AddWithValue("@ticket_no", id);
                con.Open();
                using (SqlDataReader rdr = sqlcomm.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        txtTicketNo.Value = rdr["ticket_no"].ToString();
                        txtRequester.Value = rdr["RequestBy"].ToString();
                        hlbemailapprover.Value = rdr["EmailSuperior"].ToString();
                        hlbemailrequester.Value = rdr["EmailRequester"].ToString();
                        txtDateOfFilling.Value = rdr["filing_date"].ToString();
                        hlbnamesystemowner.Value = rdr["SystemOwner"].ToString();
                        hlbDescription.Value = rdr["note"].ToString();
                    }
                }
            }
            ConfirmClosed();
        }

        protected async void ConfirmClosed()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_RequestAccess";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "UpdateStatusTicket");
            sqlcomm.Parameters.AddWithValue("@ticket_no", txtTicketNo.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@status_execution", "FINISHED");
            sqlcomm.Parameters.AddWithValue("@status_ticket", "Closed");

            sqlcomm.ExecuteNonQuery();
            
            Con.Close();
            await SendEmailAllExecutionFinishAsync();
            Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSubmit();", true);
        }

        private string PopulateBodyAllExecutionFinish(string reqby, string reqno, string reqdate, string supportby, string description)
        {

            string body = string.Empty;
            using (StreamReader reader = new StreamReader(Server.MapPath("~/EmailTemplateRequestAccessTicketClosed.html")))
            {
                body = reader.ReadToEnd();
            }
            body = body.Replace("{ReqBy}", reqby);
            body = body.Replace("{ReqNo}", reqno);
            body = body.Replace("{ReqDate}", reqdate);
            body = body.Replace("{ITSuport}", supportby);
            body = body.Replace("{DESCRIPTION}", description);
            return body;
        }

        private async System.Threading.Tasks.Task SendEmailAllExecutionFinishAsync()
        {
            string body = this.PopulateBodyAllExecutionFinish
            (txtRequester.Value, txtTicketNo.Value, txtDateOfFilling.Value, hlbnamesystemowner.Value, hlbDescription.Value);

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
                    sqlcomm.CommandText = "sp_IT_STOCK_Attachment_ExecutionRequestAccess";
                    sqlcomm.CommandType = CommandType.StoredProcedure;
                    sqlcomm.Parameters.AddWithValue("@ticket_no", txtTicketNo.Value.Trim());

                    sqlcomm.Connection = Con;
                    DataTable dtb = new DataTable();
                    SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

                    sda.Fill(dtb);


                    foreach (DataRow row in dtb.Rows)
                    {
                        if (row["note"] != DBNull.Value)
                        {
                            row["note"] = HttpUtility.HtmlDecode(row["note"].ToString());
                        }
                    }


                    ReportViewerTicketAccess.ProcessingMode = ProcessingMode.Local;
                    ReportViewerTicketAccess.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormRequestAccessExecutionFinish.rdlc");
                    ReportViewerTicketAccess.LocalReport.DataSources.Clear();
                    ReportViewerTicketAccess.LocalReport.DataSources.Add(new ReportDataSource("DataSetReqUserAccessExecutionFinish", dtb));
                    ReportViewerTicketAccess.LocalReport.Refresh();

                    string FileName = "Request_Access_" + txtTicketNo.Value + ".pdf";
                    string extension;
                    string encoding;
                    string mimeType;
                    string[] streams;
                    Warning[] warnings;
                    Byte[] mybytes = ReportViewerTicketAccess.LocalReport.Render("PDF", null,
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
                            subject = "REQUEST ACCESS : " + txtTicketNo.Value,
                            body = new
                            {
                                contentType = "HTML",
                                content = body
                            },
                            toRecipients = new[] { new { emailAddress = new { address = hlbemailrequester.Value.Trim() } } },
                            ccRecipients = new[] { new { emailAddress = new { address = hlbemailapprover.Value.Trim() } }, new { emailAddress = new { address = "ylid.ml.it@id.yusen-logistics.com" } } },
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

        //private void SendHtmlFormattedEmailAllExecutionFinish(string recepientEmail, string subject, string body)
        //{
        //    string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
        //    SqlConnection Con = new SqlConnection(path);
        //    Con.Open();
        //    SqlCommand sqlcomm = new SqlCommand();
        //    sqlcomm.CommandText = "sp_IT_STOCK_Attachment_ExecutionRequestAccess";
        //    sqlcomm.CommandType = CommandType.StoredProcedure;
        //    sqlcomm.Parameters.AddWithValue("@ticket_no", txtTicketNo.Value.Trim());

        //    sqlcomm.Connection = Con;
        //    DataTable dtb = new DataTable();
        //    SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

        //    sda.Fill(dtb);
        //    ReportViewerTicketAccess.ProcessingMode = ProcessingMode.Local;
        //    ReportViewerTicketAccess.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormRequestAccessExecutionFinish.rdlc");
        //    ReportViewerTicketAccess.LocalReport.DataSources.Clear();
        //    ReportViewerTicketAccess.LocalReport.DataSources.Add(new ReportDataSource("DataSetReqUserAccessExecutionFinish", dtb));
        //    ReportViewerTicketAccess.LocalReport.Refresh();

        //    string FileName = "Request_Access_" + txtTicketNo.Value + ".pdf";
        //    string extension;
        //    string encoding;
        //    string mimeType;
        //    string[] streams;
        //    Warning[] warnings;
        //    Byte[] mybytes = ReportViewerTicketAccess.LocalReport.Render("PDF", null,
        //                  out extension, out encoding,
        //                  out mimeType, out streams, out warnings);
        //    using (FileStream fs = File.Create(Server.MapPath("~/Prints/" + FileName)))
        //    {
        //        fs.Write(mybytes, 0, mybytes.Length);
        //    }
        //    using (MailMessage mm = new MailMessage(_SMTPHost, hlbemailrequester.Value.Trim()))
        //    {
        //        //mm.CC.Add(new MailAddress(hlbemailrequester.Value.Trim()));
        //        mm.CC.Add(new MailAddress(hlbemailapprover.Value.Trim()));
        //        mm.CC.Add(new MailAddress("ylid.ml.it@id.yusen-logistics.com"));
        //        mm.Subject = "REQUEST ACCESS : " + txtTicketNo.Value;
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

        //protected void SendEmailAllExecutionFinish()
        //{

        //    string body = this.PopulateBodyAllExecutionFinish
        //    (txtRequester.Value, txtTicketNo.Value, txtDateOfFilling.Value, hlbnamesystemowner.Value, hlbDescription.Value);
        //    this.SendHtmlFormattedEmailAllExecutionFinish("widhitech@gmail.com", "New article published!", body);

        //}

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            
            
        }

        protected void btnClose_Click(object sender, EventArgs e)
        {

        }

        protected void TableAutoConfirmClosed_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }

        protected void TableAutoConfirmClosed_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableAutoConfirmClosed_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}