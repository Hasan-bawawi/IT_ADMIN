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
using Microsoft.Exchange.WebServices.Data;

namespace IT_ADMIN
{
    public partial class ResponseHelpdesk : System.Web.UI.Page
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
            
            if (string.IsNullOrEmpty(Convert.ToString(Session["nik"])))
            {
                Response.Redirect("Login.aspx?url=" + Server.UrlEncode(Request.Url.AbsoluteUri));
            }

            if (Session["level_user"].ToString() == "USER")
            {
                Response.Write("<script>alert('Access Denied!!, Administrator Only!'),window.location.href = 'Login.aspx';</script>");
            }

            if (!Page.IsPostBack)
            {
                BindDataTableITHelpdesk();
                BindDataTableTicketNeedClosedByUser();
            }



        }

        protected void BindDataTableITHelpdesk()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_ITHelpdesk";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewToRespond");
            
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableITHelpdesk.DataSource = dtb;
            TableITHelpdesk.DataBind();

            TableITHelpdesk.UseAccessibleHeader = true;
            TableITHelpdesk.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();


        }

        protected void BindDataTableTicketNeedClosedByUser()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_ITHelpdesk";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewNeetClosedByUser");
            

            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableTicketTobeClosedByUser.DataSource = dtb;
            TableTicketTobeClosedByUser.DataBind();

            TableTicketTobeClosedByUser.UseAccessibleHeader = true;
            TableTicketTobeClosedByUser.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();


        }



        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            

        }

        protected void ddlCategory_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void TableITHelpdesk_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableITHelpdesk_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        protected void TableTicketTobeClosedByUser_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        private string PopulateBody(string itsupport, string ticketno, string reportdate, string reporter, string type, string priority, string status, string subject, string inquiry, string reply, string note, string closedate)
        {

            string body = string.Empty;
            using (StreamReader reader = new StreamReader(Server.MapPath("~/EmailTemplateReminderITHelpdeskToUser.html")))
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

        protected void GetFileAttachmentFromDataBase()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Attachment_ITHelpdesk";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@ticket_no", hlbTicketNo.Value);

            SqlDataReader dr = null;
            dr = sqlcomm.ExecuteReader();

            if (dr.Read())
            {
                Session.Add("atachment", (string)dr["atachment"]);
                Session.Add("FileUpload", (byte[])dr["FileUpload"]);
            }
            else
            {

            }
        }

        private async System.Threading.Tasks.Task SendEmail()
        {
            string body = this.PopulateBody
            (hlbPICHelpdesk.Value, hlbTicketNo.Value, hlbdate_report.Value, hlbReporter.Value, hlbtype.Value, hlbpriority.Value, hlbstatus.Value,
            hlbsubject.Value, hlbinquiry.Value, hlbreply.Value, hlbadm_note.Value, hlbdate_close.Value);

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
                            subject = "[IT-HELPDESK] TICKET NO:" + hlbTicketNo.Value,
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


            //private void SendHtmlFormattedEmail(string recepientEmail, string subject, string body)
            //{

            //    using (MailMessage mm = new MailMessage(_SMTPHostHelpDesk, "YLID.ML.IT@id.yusen-logistics.com"))
            //    {
            //        mm.CC.Add(new MailAddress(hlbemailreporter.Value));
            //        mm.Subject = "[IT-HELPDESK] TICKET NO:" + hlbTicketNo.Value;
            //        mm.Body = body;
            //        mm.IsBodyHtml = true;
            //        SmtpClient smtp = new SmtpClient();
            //        smtp.Host = _SMTPServerHelpDesk;
            //        NetworkCredential credential = new NetworkCredential();
            //        credential.UserName = _SMTPCredentialHelpDesk;
            //        credential.Password = _SMTPPasswordHelpDesk;
            //        smtp.UseDefaultCredentials = true;
            //        smtp.Credentials = credential;
            //        smtp.Port = _SMTPPortHelpDesk;
            //        smtp.EnableSsl = true;
            //        smtp.Send(mm);
            //    }

            //}

            //protected void SendEmail()
            //{



            //}

        protected void TableTicketTobeClosedByUser_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        protected void btnViewOpenTicket_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;
            BindDataTableITHelpdesk();
            BindDataTableTicketNeedClosedByUser();

            if (row.Cells[1].Text == "")
            {
                Response.Redirect("DetailTicketHelpdesk.aspx?ticket_no=" + 0);
            }
            else
            {
                Response.Redirect("DetailTicketHelpdesk.aspx?ticket_no=" + (row.Cells[1].Text));
            }
        }

        protected async void btnViewCloseTicket_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;
            BindDataTableITHelpdesk();
            BindDataTableTicketNeedClosedByUser();

            hlbemailreporter.Value = row.Cells[14].Text.ToString();
            hlbTicketNo.Value = row.Cells[1].Text.ToString();

            hlbPICHelpdesk.Value = row.Cells[4].Text.ToString();
            hlbdate_report.Value = row.Cells[10].Text.ToString();
            hlbReporter.Value = row.Cells[3].Text.ToString();
            hlbtype.Value = row.Cells[16].Text.ToString();
            hlbpriority.Value = row.Cells[17].Text.ToString();
            hlbstatus.Value = row.Cells[5].Text.ToString();
            hlbsubject.Value = row.Cells[8].Text.ToString();
            hlbinquiry.Value = row.Cells[13].Text.ToString();
            hlbreply.Value = row.Cells[14].Text.ToString();
            hlbadm_note.Value = row.Cells[18].Text.ToString();
            hlbdate_close.Value = row.Cells[12].Text.ToString();

            await SendEmail();

            Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "Func();", true);
        }
    }
}