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
    public partial class ExecutionRequestAccessForm : System.Web.UI.Page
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
            lblNamaBranch.Text = Session["nama_branch"].ToString();
            hlbniksystemowner.Value = Session["nik"].ToString();

            if (!this.IsPostBack)
            {
                GetTableUserAccess();
            }
        }


        protected void GetTableUserAccess()
        {

            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_RequestAccess";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewStatusFinished");
            //sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableUserRequestAcces.DataSource = dtb;
            TableUserRequestAcces.DataBind();

            TableUserRequestAcces.UseAccessibleHeader = true;
            TableUserRequestAcces.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();
        }

        protected void TableUserRequestAcces_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }

        protected void TableUserRequestAcces_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableUserRequestAcces_SelectedIndexChanged(object sender, EventArgs e)
        {
            

        }

        protected void btnemailnotyet_Click(object sender, EventArgs e)
        {
            GetTableUserAccess();
            btnSaveExEmail.Visible = true;
            login_name_email.Visible = true;
            password_email.Visible = true;
            date_of_filling_email.Visible = true;

            btnSaveExFFIS.Visible = false;
            password_ffis.Visible = false;
            login_name_ffis.Visible = false;
            date_of_filling_ffis.Visible = false;

            btnSaveExYunas.Visible = false;
            password_yunas.Visible = false;
            login_name_yunas.Visible = false;
            date_of_filling_yunas.Visible = false;

            btnSaveExNet.Visible = false;
            password_Network.Visible = false;
            login_name_net.Visible = false;
            date_of_filling_net.Visible = false;
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlProcessRequestAccess').modal();", true);
        }

        protected void btnffisnotyet_Click(object sender, EventArgs e)
        {
            GetTableUserAccess();
            btnSaveExFFIS.Visible = true;
            login_name_ffis.Visible = true;
            password_ffis.Visible = true;
            date_of_filling_ffis.Visible = true;

            btnSaveExEmail.Visible = false;
            password_email.Visible = false;
            login_name_email.Visible = false;
            date_of_filling_email.Visible = false;

            btnSaveExYunas.Visible = false;
            login_name_yunas.Visible = false;
            password_yunas.Visible = false;
            date_of_filling_yunas.Visible = false;

            btnSaveExNet.Visible = false;
            password_Network.Visible = false;
            login_name_net.Visible = false;
            date_of_filling_net.Visible = false;
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlProcessRequestAccess').modal();", true);
        }

        protected void btnyunasnotyet_Click(object sender, EventArgs e)
        {
            GetTableUserAccess();
            btnSaveExYunas.Visible = true;
            login_name_yunas.Visible = true;
            password_yunas.Visible = true;
            date_of_filling_yunas.Visible = true;

            btnSaveExFFIS.Visible = false;
            login_name_ffis.Visible = false;
            password_ffis.Visible = false;
            date_of_filling_ffis.Visible = false;

            btnSaveExEmail.Visible = false;
            login_name_email.Visible = false;
            password_email.Visible = false;
            date_of_filling_email.Visible = false;

            btnSaveExNet.Visible = false;
            login_name_net.Visible = false;
            password_Network.Visible = false;
            date_of_filling_net.Visible = false;
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlProcessRequestAccess').modal();", true);
        }

        protected void btnnetnotyet_Click(object sender, EventArgs e)
        {
            GetTableUserAccess();
            btnSaveExNet.Visible = true;
            login_name_net.Visible = true;
            password_Network.Visible = true;
            date_of_filling_net.Visible = true;

            btnSaveExYunas.Visible = false;
            login_name_yunas.Visible = false;
            password_yunas.Visible = false;
            date_of_filling_yunas.Visible = false;

            btnSaveExFFIS.Visible = false;
            login_name_ffis.Visible = false;
            password_ffis.Visible = false;
            date_of_filling_ffis.Visible = false;

            btnSaveExEmail.Visible = false;
            login_name_email.Visible = false;
            password_email.Visible = false;
            date_of_filling_email.Visible = false;
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlProcessRequestAccess').modal();", true);
        }

        private string PopulateBodyExecutionEmail(string reqby, string reqno, string reqdate, string DateExecution, string remaks, string loginname, string password)
        {

            string body = string.Empty;
            using (StreamReader reader = new StreamReader(Server.MapPath("~/EmailTemplateRequestAccessExecutionEmail.html")))
            {
                body = reader.ReadToEnd();
                
            }
            body = body.Replace("{ReqBy}", reqby);
            body = body.Replace("{ReqNo}", reqno);
            body = body.Replace("{ReqDate}", reqdate);
            body = body.Replace("{DateExecution}", DateExecution);
            body = body.Replace("{REMAKS}", remaks);
            body = body.Replace("{LoginName}", loginname);
            body = body.Replace("{PASSWORD}", password);
            return body;
        }

        private async Task SendEmailExecutionEmail()
        {
            string body = this.PopulateBodyExecutionEmail
            (txtRequester.Value, txtNoTicket.Value, txtDateOfFilling.Value, txtDateOfExecutionEmail.Value, txtRemaks.Value, txtLoginNameEmail.Value, txtPasswordEmail.Value);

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
                    
                    // Create email content with HTML body
                    var emailBody = new
                    {
                        message = new
                        {
                            subject = "REQUEST ACCESS : " + txtNoTicket.Value,
                            body = new
                            {
                                contentType = "HTML",
                                content = body
                            },
                            toRecipients = new[] { new { emailAddress = new { address = "ylid.ml.it@id.yusen-logistics.com" } } },
                            ccRecipients = new[] { new { emailAddress = new { address = "ylid.ml.hr@id.yusen-logistics.com" } }, new { emailAddress = new { address = hlbemailrequester.Value.Trim() } }, new { emailAddress = new { address = hlbemailapprover.Value.Trim() } } }
                        },
                        saveToSentItems = true
                    };

                    var emailBodyJson = JsonConvert.SerializeObject(emailBody);
                    var content = new StringContent(emailBodyJson, Encoding.UTF8, "application/json");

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

        //private void SendHtmlFormattedEmailExecutionEmail(string recepientEmail, string subject, string body)
        //{

        //    using (MailMessage mm = new MailMessage(_SMTPHost, "ylid.ml.it@id.yusen-logistics.com"))
        //    {
        //        mm.CC.Add(new MailAddress(hlbemailrequester.Value.Trim()));
        //        mm.CC.Add(new MailAddress(hlbemailapprover.Value.Trim()));

        //        mm.Subject = "REQUEST ACCESS : " + txtNoTicket.Value;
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

        //}

        //protected void SendEmailExecutionEmail()
        //{

        //    string body = this.PopulateBodyExecutionEmail
        //    (txtRequester.Value, txtNoTicket.Value, txtDateOfFilling.Value, txtDateOfExecutionEmail.Value, txtRemaks.Value, txtLoginNameEmail.Value, txtPasswordEmail.Value);
        //    this.SendHtmlFormattedEmailExecutionEmail("widhitech@gmail.com", "New article published!", body);

        //}

        private string PopulateBodyExecutionNet(string reqby, string reqno, string reqdate, string DateExecution, string remaks, string loginname, string password)
        {

            string body = string.Empty;
            using (StreamReader reader = new StreamReader(Server.MapPath("~/EmailTemplateRequestAccessExecutionNet.html")))
            {
                body = reader.ReadToEnd();

            }
            body = body.Replace("{ReqBy}", reqby);
            body = body.Replace("{ReqNo}", reqno);
            body = body.Replace("{ReqDate}", reqdate);
            body = body.Replace("{DateExecution}", DateExecution);
            body = body.Replace("{REMAKS}", remaks);
            body = body.Replace("{LoginName}", loginname);
            body = body.Replace("{PASSWORD}", password);
            return body;
        }

        private async Task SendEmailExecutionNet()
        {
            string body = this.PopulateBodyExecutionNet
            (txtRequester.Value, txtNoTicket.Value, txtDateOfFilling.Value, txtDateOfExecutionNetwork.Value, txtRemaks.Value, txtLoginNameNetwork.Value, txtPasswordNet.Value);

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

                    // Create email content with HTML body
                    var emailBody = new
                    {
                        message = new
                        {
                            subject = "REQUEST ACCESS : " + txtNoTicket.Value,
                            body = new
                            {
                                contentType = "HTML",
                                content = body
                            },
                            toRecipients = new[] { new { emailAddress = new { address = "ylid.ml.it@id.yusen-logistics.com" } } },
                            ccRecipients = new[] { new { emailAddress = new { address = hlbemailrequester.Value } }, new { emailAddress = new { address = hlbemailapprover.Value.Trim() } } }
                        },
                        saveToSentItems = true
                    };

                    var emailBodyJson = JsonConvert.SerializeObject(emailBody);
                    var content = new StringContent(emailBodyJson, Encoding.UTF8, "application/json");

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

        //private void SendHtmlFormattedEmailExecutionNet(string recepientEmail, string subject, string body)
        //{

        //    using (MailMessage mm = new MailMessage(_SMTPHost, "ylid.ml.it@id.yusen-logistics.com"))
        //    {
        //        mm.CC.Add(new MailAddress(hlbemailrequester.Value.Trim()));
        //        mm.CC.Add(new MailAddress(hlbemailapprover.Value.Trim()));

        //        mm.Subject = "REQUEST ACCESS : " + txtNoTicket.Value;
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

        //}

        //protected void SendEmailExecutionNet()
        //{

        //    string body = this.PopulateBodyExecutionNet
        //    (txtRequester.Value, txtNoTicket.Value, txtDateOfFilling.Value, txtDateOfExecutionNetwork.Value, txtRemaks.Value, txtLoginNameNetwork.Value, txtPasswordNet.Value);
        //    this.SendHtmlFormattedEmailExecutionNet("widhitech@gmail.com", "New article published!", body);

        //}

        private string PopulateBodyExecutionFFIS(string reqby, string reqno, string reqdate, string DateExecution, string remaks, string loginname, string password)
        {

            string body = string.Empty;
            using (StreamReader reader = new StreamReader(Server.MapPath("~/EmailTemplateRequestAccessExecutionFFIS.html")))
            {
                body = reader.ReadToEnd();

            }
            body = body.Replace("{ReqBy}", reqby);
            body = body.Replace("{ReqNo}", reqno);
            body = body.Replace("{ReqDate}", reqdate);
            body = body.Replace("{DateExecution}", DateExecution);
            body = body.Replace("{REMAKS}", remaks);
            body = body.Replace("{LoginName}", loginname);
            body = body.Replace("{PASSWORD}", password);
            return body;
        }

        private async Task SendEmailExecutionFFIS()
        {
            string body = this.PopulateBodyExecutionFFIS
            (txtRequester.Value, txtNoTicket.Value, txtDateOfFilling.Value, txtDateOfExecutionFFIS.Value, txtRemaks.Value, txtLoginNameFFIS.Value, txtPasswordFFIS.Value);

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

                    // Create email content with HTML body
                    var emailBody = new
                    {
                        message = new
                        {
                            subject = "REQUEST ACCESS : " + txtNoTicket.Value,
                            body = new
                            {
                                contentType = "HTML",
                                content = body
                            },
                            toRecipients = new[] { new { emailAddress = new { address = "ylid.ml.it@id.yusen-logistics.com" } } },
                            ccRecipients = new[] { new { emailAddress = new { address = hlbemailrequester.Value } }, new { emailAddress = new { address = hlbemailapprover.Value.Trim() } } }
                        },
                        saveToSentItems = true
                    };

                    var emailBodyJson = JsonConvert.SerializeObject(emailBody);
                    var content = new StringContent(emailBodyJson, Encoding.UTF8, "application/json");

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

        //private void SendHtmlFormattedEmailExecutionFFIS(string recepientEmail, string subject, string body)
        //{

        //    using (MailMessage mm = new MailMessage(_SMTPHost, "ylid.ml.it@id.yusen-logistics.com"))
        //    {
        //        mm.CC.Add(new MailAddress(hlbemailrequester.Value.Trim()));
        //        mm.CC.Add(new MailAddress(hlbemailapprover.Value.Trim()));

        //        mm.Subject = "REQUEST ACCESS : " + txtNoTicket.Value;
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

        //}

        //protected void SendEmailExecutionFFIS()
        //{

        //    string body = this.PopulateBodyExecutionFFIS
        //    (txtRequester.Value, txtNoTicket.Value, txtDateOfFilling.Value, txtDateOfExecutionFFIS.Value, txtRemaks.Value, txtLoginNameFFIS.Value, txtPasswordFFIS.Value);
        //    this.SendHtmlFormattedEmailExecutionFFIS("widhitech@gmail.com", "New article published!", body);

        //}

        private string PopulateBodyExecutionYunas(string reqby, string reqno, string reqdate, string DateExecution, string remaks, string loginname, string password)
        {

            string body = string.Empty;
            using (StreamReader reader = new StreamReader(Server.MapPath("~/EmailTemplateRequestAccessExecutionYunas.html")))
            {
                body = reader.ReadToEnd();

            }
            body = body.Replace("{ReqBy}", reqby);
            body = body.Replace("{ReqNo}", reqno);
            body = body.Replace("{ReqDate}", reqdate);
            body = body.Replace("{DateExecution}", DateExecution);
            body = body.Replace("{REMAKS}", remaks);
            body = body.Replace("{LoginName}", loginname);
            body = body.Replace("{PASSWORD}", password);
            return body;
        }

        private async Task SendEmailExecutionYunas()
        {
            string body = this.PopulateBodyExecutionYunas
            (txtRequester.Value, txtNoTicket.Value, txtDateOfFilling.Value, txtDateOfExecutionYunas.Value, txtRemaks.Value, txtLoginNameYunas.Value, txtPasswordYunas.Value);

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

                    // Create email content with HTML body
                    var emailBody = new
                    {
                        message = new
                        {
                            subject = "REQUEST ACCESS : " + txtNoTicket.Value,
                            body = new
                            {
                                contentType = "HTML",
                                content = body
                            },
                            toRecipients = new[] { new { emailAddress = new { address = "ylid.ml.it@id.yusen-logistics.com" } } },
                            ccRecipients = new[] { new { emailAddress = new { address = hlbemailrequester.Value } }, new { emailAddress = new { address = hlbemailapprover.Value.Trim() } } }
                        },
                        saveToSentItems = true
                    };

                    var emailBodyJson = JsonConvert.SerializeObject(emailBody);
                    var content = new StringContent(emailBodyJson, Encoding.UTF8, "application/json");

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

        //private void SendHtmlFormattedEmailExecutionYunas(string recepientEmail, string subject, string body)
        //{

        //    using (MailMessage mm = new MailMessage(_SMTPHost, "ylid.ml.it@id.yusen-logistics.com"))
        //    {
        //        mm.CC.Add(new MailAddress(hlbemailrequester.Value.Trim()));
        //        mm.CC.Add(new MailAddress(hlbemailapprover.Value.Trim()));

        //        mm.Subject = "REQUEST ACCESS : " + txtNoTicket.Value;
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

        //}

        //protected void SendEmailExecutionYunas()
        //{

        //    string body = this.PopulateBodyExecutionYunas
        //    (txtRequester.Value, txtNoTicket.Value, txtDateOfFilling.Value, txtDateOfExecutionYunas.Value, txtRemaks.Value, txtLoginNameYunas.Value, txtPasswordYunas.Value);
        //    this.SendHtmlFormattedEmailExecutionYunas("widhitech@gmail.com", "New article published!", body);

        //}

        private string PopulateBodyAllExecutionFinish(string reqby, string reqno, string reqdate, string supportby, string description)
        {

            string body = string.Empty;
            using (StreamReader reader = new StreamReader(Server.MapPath("~/EmailTemplateRequestAccessExecutionFinish.html")))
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

        private async Task SendEmailAllExecutionFinish()
        {
            string body = this.PopulateBodyAllExecutionFinish
            (txtRequester.Value, txtNoTicket.Value, txtDateOfFilling.Value, hlbnamesystemowner.Value, hlbDescription.Value);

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

                    // Create email content with HTML body
                    var emailBody = new
                    {
                        message = new
                        {
                            subject = "REQUEST ACCESS : " + txtNoTicket.Value,
                            body = new
                            {
                                contentType = "HTML",
                                content = body
                            },
                            toRecipients = new[] { new { emailAddress = new { address = "ylid.ml.it@id.yusen-logistics.com" } } },
                            ccRecipients = new[] { new { emailAddress = new { address = hlbemailrequester.Value } }, new { emailAddress = new { address = hlbemailapprover.Value.Trim() } } }
                        },
                        saveToSentItems = true
                    };

                    var emailBodyJson = JsonConvert.SerializeObject(emailBody);
                    var content = new StringContent(emailBodyJson, Encoding.UTF8, "application/json");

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
        //    sqlcomm.Parameters.AddWithValue("@ticket_no", txtNoTicket.Value.Trim());

        //    sqlcomm.Connection = Con;
        //    DataTable dtb = new DataTable();
        //    SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

        //    sda.Fill(dtb);
        //    FinishRequestAccess.ProcessingMode = ProcessingMode.Local;
        //    FinishRequestAccess.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormRequestAccessExecutionFinish.rdlc");
        //    FinishRequestAccess.LocalReport.DataSources.Clear();
        //    FinishRequestAccess.LocalReport.DataSources.Add(new ReportDataSource("DataSetReqUserAccessExecutionFinish", dtb));
        //    FinishRequestAccess.LocalReport.Refresh();

        //    string FileName = "Request_Access_" + txtNoTicket.Value + ".pdf";
        //    string extension;
        //    string encoding;
        //    string mimeType;
        //    string[] streams;
        //    Warning[] warnings;
        //    Byte[] mybytes = FinishRequestAccess.LocalReport.Render("PDF", null,
        //                  out extension, out encoding,
        //                  out mimeType, out streams, out warnings);
        //    using (FileStream fs = File.Create(Server.MapPath("~/Prints/" + FileName)))
        //    {
        //        fs.Write(mybytes, 0, mybytes.Length);
        //    }
        //    using (MailMessage mm = new MailMessage(_SMTPHost, "ylid.ml.it@id.yusen-logistics.com"))
        //    {
        //        mm.CC.Add(new MailAddress(hlbemailrequester.Value.Trim()));
        //        mm.CC.Add(new MailAddress(hlbemailapprover.Value.Trim()));
        //        //mm.CC.Add(new MailAddress("ylid.ml.it@id.yusen-logistics.com"));
        //        mm.Subject = "REQUEST ACCESS : " + txtNoTicket.Value;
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
        //    (txtRequester.Value, txtNoTicket.Value, txtDateOfFilling.Value, hlbnamesystemowner.Value, hlbDescription.Value);
        //    this.SendHtmlFormattedEmailAllExecutionFinish("widhitech@gmail.com", "New article published!", body);

        //}


        protected async void btnSaveExEmail_Click(object sender, EventArgs e)
        {
            Int32 total_execution;

            total_execution = Convert.ToInt32(hlbTotalExecution.Value);
            if (txtDateOfExecutionEmail.Value == "")
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FailedExecute();", true);
            }
            else
            {
                if (total_execution == 1)
                {
                    UpdateFinishAllExecution();
                    string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                    SqlConnection Con = new SqlConnection(path);
                    Con.Open();
                    SqlCommand sqlcomm = new SqlCommand();
                    sqlcomm.CommandText = "sp_IT_STOCK_RequestAccess";
                    sqlcomm.CommandType = CommandType.StoredProcedure;
                    sqlcomm.Connection = Con;
                    sqlcomm.Parameters.AddWithValue("@StatementType", "SaveExecuteEmail");
                    sqlcomm.Parameters.AddWithValue("@ticket_no", txtNoTicket.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@login_email", txtLoginNameEmail.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@date_execution_email", txtDateOfExecutionEmail.Value.Trim());

                    sqlcomm.ExecuteNonQuery();
                    await SendEmailExecutionEmail();
                    await SendEmailAllExecutionFinish();
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
                }
                else
                {
                    string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                    SqlConnection Con = new SqlConnection(path);
                    Con.Open();
                    SqlCommand sqlcomm = new SqlCommand();
                    sqlcomm.CommandText = "sp_IT_STOCK_RequestAccess";
                    sqlcomm.CommandType = CommandType.StoredProcedure;
                    sqlcomm.Connection = Con;
                    sqlcomm.Parameters.AddWithValue("@StatementType", "SaveExecuteEmail");
                    sqlcomm.Parameters.AddWithValue("@ticket_no", txtNoTicket.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@login_email", txtLoginNameEmail.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@date_execution_email", txtDateOfExecutionEmail.Value.Trim());

                    sqlcomm.ExecuteNonQuery();
                    await SendEmailExecutionEmail();
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
                }
            }
        }

        protected async void btnSaveExFFIS_Click(object sender, EventArgs e)
        {
            Int32 total_execution;

            total_execution = Convert.ToInt32(hlbTotalExecution.Value);

            if (txtDateOfExecutionFFIS.Value == "")
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FailedExecute();", true);
            }
            else
            {
                if (total_execution == 1)
                {
                    UpdateFinishAllExecution();
                    string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                    SqlConnection Con = new SqlConnection(path);
                    Con.Open();
                    SqlCommand sqlcomm = new SqlCommand();
                    sqlcomm.CommandText = "sp_IT_STOCK_RequestAccess";
                    sqlcomm.CommandType = CommandType.StoredProcedure;
                    sqlcomm.Connection = Con;
                    sqlcomm.Parameters.AddWithValue("@StatementType", "SaveExecuteFFIS");
                    sqlcomm.Parameters.AddWithValue("@ticket_no", txtNoTicket.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@login_ffis", txtLoginNameFFIS.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@date_execution_ffis", txtDateOfExecutionFFIS.Value.Trim());


                    sqlcomm.ExecuteNonQuery();
                    await SendEmailExecutionFFIS();
                    await SendEmailAllExecutionFinish();
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);

                }
                else
                {
                    string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                    SqlConnection Con = new SqlConnection(path);
                    Con.Open();
                    SqlCommand sqlcomm = new SqlCommand();
                    sqlcomm.CommandText = "sp_IT_STOCK_RequestAccess";
                    sqlcomm.CommandType = CommandType.StoredProcedure;
                    sqlcomm.Connection = Con;
                    sqlcomm.Parameters.AddWithValue("@StatementType", "SaveExecuteFFIS");
                    sqlcomm.Parameters.AddWithValue("@ticket_no", txtNoTicket.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@login_ffis", txtLoginNameFFIS.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@date_execution_ffis", txtDateOfExecutionFFIS.Value.Trim());

                    sqlcomm.ExecuteNonQuery();
                    await SendEmailExecutionFFIS();
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);

                }
            }
        }

        protected async void btnSaveExYunas_Click(object sender, EventArgs e)
        {
            Int32 total_execution;

            total_execution = Convert.ToInt32(hlbTotalExecution.Value);

            if (txtDateOfExecutionYunas.Value == "")
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FailedExecute();", true);
            }
            else
            {
                if (total_execution == 1)
                {
                    UpdateFinishAllExecution();
                    string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                    SqlConnection Con = new SqlConnection(path);
                    Con.Open();
                    SqlCommand sqlcomm = new SqlCommand();
                    sqlcomm.CommandText = "sp_IT_STOCK_RequestAccess";
                    sqlcomm.CommandType = CommandType.StoredProcedure;
                    sqlcomm.Connection = Con;
                    sqlcomm.Parameters.AddWithValue("@StatementType", "SaveExecuteYunas");
                    sqlcomm.Parameters.AddWithValue("@ticket_no", txtNoTicket.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@login_yunas", txtLoginNameYunas.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@date_execution_yunas", txtDateOfExecutionYunas.Value.Trim());


                    sqlcomm.ExecuteNonQuery();
                    await SendEmailExecutionYunas();
                    await SendEmailAllExecutionFinish();
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
                }
                else
                {
                    string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                    SqlConnection Con = new SqlConnection(path);
                    Con.Open();
                    SqlCommand sqlcomm = new SqlCommand();
                    sqlcomm.CommandText = "sp_IT_STOCK_RequestAccess";
                    sqlcomm.CommandType = CommandType.StoredProcedure;
                    sqlcomm.Connection = Con;
                    sqlcomm.Parameters.AddWithValue("@StatementType", "SaveExecuteYunas");
                    sqlcomm.Parameters.AddWithValue("@ticket_no", txtNoTicket.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@login_yunas", txtLoginNameYunas.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@date_execution_yunas", txtDateOfExecutionYunas.Value.Trim());

                    sqlcomm.ExecuteNonQuery();
                    await SendEmailExecutionYunas();
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
                }
            }
        }

        protected async void btnSaveExNet_Click(object sender, EventArgs e)
        {
            Int32 total_execution;

            total_execution = Convert.ToInt32(hlbTotalExecution.Value);
            if (txtDateOfExecutionNetwork.Value == "")
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FailedExecute();", true);
            }
            else
            {
                if (total_execution == 1)
                {
                    UpdateFinishAllExecution();
                    string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                    SqlConnection Con = new SqlConnection(path);
                    Con.Open();
                    SqlCommand sqlcomm = new SqlCommand();
                    sqlcomm.CommandText = "sp_IT_STOCK_RequestAccess";
                    sqlcomm.CommandType = CommandType.StoredProcedure;
                    sqlcomm.Connection = Con;
                    sqlcomm.Parameters.AddWithValue("@StatementType", "SaveExecuteNetwork");
                    sqlcomm.Parameters.AddWithValue("@ticket_no", txtNoTicket.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@login_network", txtLoginNameNetwork.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@date_execution_network", txtDateOfExecutionNetwork.Value.Trim());


                    sqlcomm.ExecuteNonQuery();
                    await SendEmailExecutionNet();
                    await SendEmailAllExecutionFinish();
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
                }
                else
                {
                    string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                    SqlConnection Con = new SqlConnection(path);
                    Con.Open();
                    SqlCommand sqlcomm = new SqlCommand();
                    sqlcomm.CommandText = "sp_IT_STOCK_RequestAccess";
                    sqlcomm.CommandType = CommandType.StoredProcedure;
                    sqlcomm.Connection = Con;
                    sqlcomm.Parameters.AddWithValue("@StatementType", "SaveExecuteNetwork");
                    sqlcomm.Parameters.AddWithValue("@ticket_no", txtNoTicket.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@login_network", txtLoginNameNetwork.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@date_execution_network", txtDateOfExecutionNetwork.Value.Trim());

                    sqlcomm.ExecuteNonQuery();
                    await SendEmailExecutionNet();
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
                }
            }
        }

        protected void btnClose_Click(object sender, EventArgs e)
        {
            Response.Redirect("ExecutionRequestAccessForm.aspx");
        }

        protected void UpdateFinishAllExecution()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_RequestAccess";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "SaveFinishedExecute");
            sqlcomm.Parameters.AddWithValue("@ticket_no", txtNoTicket.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@status_execution", "FINISHED");
           
            sqlcomm.ExecuteNonQuery();
            Con.Close();
        }

        protected void btnView_Click(object sender, EventArgs e)
        {
            GetTableUserAccess();

            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlProcessRequestAccess').modal();", true);
            LinkButton btn = (LinkButton)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;

            hlbTotalExecution.Value = row.Cells[27].Text.ToString();
            hlbemailrequester.Value = row.Cells[19].Text.ToString();
            hlbemailapprover.Value = row.Cells[20].Text.ToString();
            txtNoTicket.Value = row.Cells[1].Text.ToString();
            txtRequester.Value = row.Cells[2].Text.ToString();
            txtDateOfFilling.Value = row.Cells[6].Text.ToString();
            hlbnamesystemowner.Value = row.Cells[4].Text.ToString();
            hlbDescription.Value = row.Cells[10].Text.ToString();

            if (row.Cells[12].Text.ToString() == "YES" && row.Cells[23].Text.ToString() == "&nbsp;")
            {
                btnemailnotyet.Visible = true;
                emaildone.Visible = false;
            }
            else if (row.Cells[12].Text.ToString() == "NO" && row.Cells[23].Text.ToString() == "&nbsp;")
            {
                btnemailnotyet.Visible = false;
                emaildone.Visible = false;
            }
            else
            {
                btnemailnotyet.Visible = false;
                emaildone.Visible = true;
            }

            if (row.Cells[13].Text.ToString() == "YES" && row.Cells[25].Text.ToString() == "&nbsp;")
            {
                btnffisnotyet.Visible = true;
                ffisdone.Visible = false;
            }
            else if (row.Cells[13].Text.ToString() == "NO" && row.Cells[25].Text.ToString() == "&nbsp;")
            {
                btnffisnotyet.Visible = false;
                ffisdone.Visible = false;
            }
            else
            {
                btnffisnotyet.Visible = false;
                ffisdone.Visible = true;
            }

            if (row.Cells[11].Text.ToString() == "YES" && row.Cells[24].Text.ToString() == "&nbsp;")
            {
                btnyunasnotyet.Visible = true;
                yunasdone.Visible = false;
            }
            else if (row.Cells[11].Text.ToString() == "NO" && row.Cells[24].Text.ToString() == "&nbsp;")
            {
                btnyunasnotyet.Visible = false;
                yunasdone.Visible = false;
            }
            else
            {
                btnyunasnotyet.Visible = false;
                yunasdone.Visible = true;
            }

            if (row.Cells[14].Text.ToString() == "YES" && row.Cells[26].Text.ToString() == "&nbsp;")
            {
                btnnetnotyet.Visible = true;
                netdone.Visible = false;
            }
            else if (row.Cells[14].Text.ToString() == "NO" && row.Cells[26].Text.ToString() == "&nbsp;")
            {
                btnnetnotyet.Visible = false;
                netdone.Visible = false;
            }
            else
            {
                btnnetnotyet.Visible = false;
                netdone.Visible = true;
            }
        }
    }
}