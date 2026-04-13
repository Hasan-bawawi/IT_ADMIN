using Microsoft.Graph.Models.ExternalConnectors;
using Microsoft.Identity.Client;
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
    public partial class confirmation_status_ticket_helpdesk : System.Web.UI.Page
    {
        //string _SMTPPasswordHelpDesk = WebConfigurationManager.AppSettings["SMTPPasswordHelpDesk"];
        //string _SMTPHostHelpDesk = WebConfigurationManager.AppSettings["SMTPHostHelpDesk"];
        //string _SMTPCredentialHelpDesk = WebConfigurationManager.AppSettings["SMTPCredentialHelpDesk"];
        //int _SMTPPortHelpDesk = Convert.ToInt16(WebConfigurationManager.AppSettings["SMTPPortHelpDesk"]);
        //string _SMTPServerHelpDesk = WebConfigurationManager.AppSettings["SMTPServerHelpDesk"];

        string _clientId = WebConfigurationManager.AppSettings["clientId"];
        string _clientSecret = WebConfigurationManager.AppSettings["clientSecret"];
        string _tenantId = WebConfigurationManager.AppSettings["tenantId"];
        string ithelpdesk_endpoint = WebConfigurationManager.AppSettings["ithelpdesk_endpoint"];

        protected void Page_Load(object sender, EventArgs e)
        {
            string id = Request.QueryString["ticket_no"];
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            using (SqlConnection con = new SqlConnection(path))
            {
                SqlCommand sqlcomm = new SqlCommand();
                sqlcomm.CommandText = "sp_IT_STOCK_ITHelpdesk";
                sqlcomm.CommandType = CommandType.StoredProcedure;
                sqlcomm.Connection = con;
                sqlcomm.Parameters.AddWithValue("@StatementType", "View_Click_Confirm");
                sqlcomm.Parameters.AddWithValue("@ticket_no", id);
                con.Open();
                using (SqlDataReader rdr = sqlcomm.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        txtTicketNo.Value = rdr["ticket_no"].ToString();
                        txtDateReport.Value = rdr["date_report"].ToString();
                        txtReporter.Value = rdr["Reporter"].ToString();
                        txtPICHelpdesk.Value = rdr["PICHelpdesk"].ToString();
                        txtSubject.Value = rdr["subject"].ToString();
                        txtInquiry.Value = rdr["inquiry"].ToString();
                        txtCategory.Value = rdr["category"].ToString();
                        txtReply.Value = rdr["reply"].ToString();
                        txtStartDate.Value = rdr["date_start"].ToString();
                        txtDateClose.Value = rdr["date_close"].ToString();
                        txtStatusTicket.Value = rdr["status"].ToString();
                        txtAdmNote.Value = rdr["adm_note"].ToString();
                        hlbemailreporter.Value = rdr["Email"].ToString();
                        txtType.Value = rdr["type"].ToString();
                        txtPriority.Value = rdr["priority"].ToString();
                        Session.Add("cc_email", (string)(rdr.IsDBNull(19) ? null : rdr["cc_email"]));
                    }
                }
            }
        }

        private string PopulateBody(string itsupport, string ticketno, string reportdate, string reporter, string type, string priority, string status, string subject, string inquiry, string reply, string note, string closedate)
        {

            string body = string.Empty;
            using (StreamReader reader = new StreamReader(Server.MapPath("~/EmailTemplateITHelpdeskConfirmCloseTicket.html")))
            {
                body = reader.ReadToEnd();
            }
            body = body.Replace("{ITSUPPORT}", itsupport);
            body = body.Replace("{TicketNo}", ticketno);
            body = body.Replace("{ReportDate}", reportdate);
            body = body.Replace("{Reporter}", reporter);
            body = body.Replace("{Type}", type);
            body = body.Replace("{Priority}", priority);
            body = body.Replace("{Status}", status);
            body = body.Replace("{Subject}", subject);
            body = body.Replace("{Inquiry}", inquiry);
            body = body.Replace("{Reply}", reply);
            body = body.Replace("{Note}", note);
            body = body.Replace("{CloseDate}", closedate);
            return body;
        }

        private async Task SendEmail()
        {
            if (Session["cc_email"].ToString() == "" || Session["cc_email"].ToString() == "&nbsp;")
            {
                string body = this.PopulateBody
                (txtPICHelpdesk.Value, txtTicketNo.Value, txtDateReport.Value, txtReporter.Value,
                txtType.Value, txtPriority.Value, txtStatusTicket.Value, txtSubject.Value, txtInquiry.Value, txtReply.Value, txtAdmNote.Value, txtDateClose.Value);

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
                        var emailBody = new
                        {
                            message = new
                            {
                                subject = "[IT-HELPDESK] TICKET NO:" + txtTicketNo.Value,
                                body = new
                                {
                                    contentType = "HTML",
                                    content = body
                                },
                                //toRecipients = new[] { new { emailAddress = new { address = "sardi.evelina@id.yusen-logistics.com" } }, new { emailAddress = new { address = "rizal.syahputra@id.yusen-logistics.com" } } },
                                //ccRecipients = new[] { new { emailAddress = new { address = "YLID.ML.IT@id.yusen-logistics.com" } }, new { emailAddress = new { address = hlbEmailRequester.Value } } },
                                toRecipients = new[] { new { emailAddress = new { address = "YLID.ML.IT@id.yusen-logistics.com" } } },
                                ccRecipients = new[] { new { emailAddress = new { address = hlbemailreporter.Value } } }
                                //attachments = new[] { attachment }
                            },
                            saveToSentItems = true
                        };

                        var emailBodyJson = JsonConvert.SerializeObject(emailBody);
                        var content = new StringContent(emailBodyJson, Encoding.UTF8, "application/json");

                        //File.Delete(Server.MapPath("~/Prints/" + FileName));

                        // Send HTTP request to send email
                        var response = await httpClient.PostAsync(ithelpdesk_endpoint, content);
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
            else
            {
                string body = this.PopulateBody
                (txtPICHelpdesk.Value, txtTicketNo.Value, txtDateReport.Value, txtReporter.Value,
                txtType.Value, txtPriority.Value, txtStatusTicket.Value, txtSubject.Value, txtInquiry.Value, txtReply.Value, txtAdmNote.Value, txtDateClose.Value);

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
                        var emailBody = new
                        {
                            message = new
                            {
                                subject = "[IT-HELPDESK] TICKET NO:" + txtTicketNo.Value,
                                body = new
                                {
                                    contentType = "HTML",
                                    content = body
                                },
                                //toRecipients = new[] { new { emailAddress = new { address = "sardi.evelina@id.yusen-logistics.com" } }, new { emailAddress = new { address = "rizal.syahputra@id.yusen-logistics.com" } } },
                                //ccRecipients = new[] { new { emailAddress = new { address = "YLID.ML.IT@id.yusen-logistics.com" } }, new { emailAddress = new { address = hlbEmailRequester.Value } } },
                                toRecipients = new[] { new { emailAddress = new { address = "YLID.ML.IT@id.yusen-logistics.com" } } },
                                ccRecipients = new[] { new { emailAddress = new { address = hlbemailreporter.Value /*"widhi.kusuma@id.yusen-logistics.com"*/ } }, new { emailAddress = new { address = Session["cc_email"].ToString() /*"widhi.kusuma@id.yusen-logistics.com"*/ } } }
                                //attachments = new[] { attachment }
                            },
                            saveToSentItems = true
                        };

                        var emailBodyJson = JsonConvert.SerializeObject(emailBody);
                        var content = new StringContent(emailBodyJson, Encoding.UTF8, "application/json");

                        //File.Delete(Server.MapPath("~/Prints/" + FileName));

                        // Send HTTP request to send email
                        var response = await httpClient.PostAsync(ithelpdesk_endpoint, content);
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

        }

        //private void SendHtmlFormattedEmail(string recepientEmail, string subject, string body)
        //{

        //    using (MailMessage mm = new MailMessage(_SMTPHostHelpDesk, "YLID.ML.IT@id.yusen-logistics.com"))
        //    {
        //        if (Session["cc_email"].ToString() == "" || Session["cc_email"].ToString() == "&nbsp;")
        //        {
        //            mm.CC.Add(new MailAddress(hlbemailreporter.Value));
        //            mm.Subject = "[IT-HELPDESK] TICKET NO:" + txtTicketNo.Value;
        //            mm.Body = body;
        //            mm.IsBodyHtml = true;
        //            SmtpClient smtp = new SmtpClient();
        //            smtp.Host = _SMTPServerHelpDesk;
        //            NetworkCredential credential = new NetworkCredential();
        //            credential.UserName = _SMTPCredentialHelpDesk;
        //            credential.Password = _SMTPPasswordHelpDesk;
        //            smtp.UseDefaultCredentials = true;
        //            smtp.Credentials = credential;
        //            smtp.Port = _SMTPPortHelpDesk;
        //            smtp.EnableSsl = true;
        //            smtp.Send(mm);
        //        }
        //        else
        //        {
        //            mm.CC.Add(new MailAddress(hlbemailreporter.Value));
        //            mm.CC.Add(new MailAddress(Session["cc_email"].ToString()));
        //            mm.Subject = "[IT-HELPDESK] TICKET NO:" + txtTicketNo.Value;
        //            mm.Body = body;
        //            mm.IsBodyHtml = true;
        //            SmtpClient smtp = new SmtpClient();
        //            smtp.Host = _SMTPServerHelpDesk;
        //            NetworkCredential credential = new NetworkCredential();
        //            credential.UserName = _SMTPCredentialHelpDesk;
        //            credential.Password = _SMTPPasswordHelpDesk;
        //            smtp.UseDefaultCredentials = true;
        //            smtp.Credentials = credential;
        //            smtp.Port = _SMTPPortHelpDesk;
        //            smtp.EnableSsl = true;
        //            smtp.Send(mm);
        //        }

        //    }

        //}

        //protected void SendEmail()
        //{

        //    string body = this.PopulateBody
        //    (txtPICHelpdesk.Value, txtTicketNo.Value, txtDateReport.Value, txtReporter.Value,
        //    txtType.Value, txtPriority.Value, txtStatusTicket.Value, txtSubject.Value, txtInquiry.Value, txtReply.Value, txtAdmNote.Value, txtDateClose.Value);
        //    this.SendHtmlFormattedEmail("widhitech@gmail.com", "New article published!", body);

        //}

        protected async void btnCloseTicket_Click(object sender, EventArgs e)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_ITHelpdesk";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ConfirmationCloseTicket");
            sqlcomm.Parameters.AddWithValue("@ticket_no", txtTicketNo.Value);
            
            sqlcomm.ExecuteNonQuery();
            Con.Close();
            await SendEmail();
            Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "Func();", true);

        }
    }
}