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
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Configuration;
using Newtonsoft.Json;
using Microsoft.Exchange.WebServices.Data;
using Microsoft.Identity.Client;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Text;

namespace IT_ADMIN
{
    public partial class auto_confirm_closed_helpdesk : System.Web.UI.Page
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

        }

        protected async void btnSubmit_Click(object sender, EventArgs e)
        {
            await CheckAutoClosedDate30Day();
            Response.Redirect("AutoClosePage.aspx");
        }

        protected void btnClose_Click(object sender, EventArgs e)
        {

        }

        protected void GetDataAutoClosedDate30Day()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_ITHelpdesk";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewAutoConfirmClose");
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableAutoConfirmClosed.DataSource = dtb;
            TableAutoConfirmClosed.DataBind();

            TableAutoConfirmClosed.UseAccessibleHeader = true;
            TableAutoConfirmClosed.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();
        }

        protected void TotalAutoConfirmCloseDate()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_ITHelpdesk";
            sqlcomm.CommandType = CommandType.StoredProcedure;

            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "TotalAutoConfirmClose");
            SqlDataReader dr = null;
            dr = sqlcomm.ExecuteReader();

            if (dr.Read())
            {
                Session.Add("TotalAutoConfirm", (Int32)dr["TotalAutoConfirm"]);
            }
            else
            {
            }
        }

        private string PopulateBody(string DateUpdate, string TotalAutoConfirm)
        {

            string body = string.Empty;
            using (StreamReader reader = new StreamReader(Server.MapPath("~/EmailTempleteAutoConfirmClosedTicket.html")))
            {
                body = reader.ReadToEnd();
            }
            body = body.Replace("{TOTAL}", TotalAutoConfirm);
            body = body.Replace("{Date}", DateUpdate);
            
            return body;
        }

        private async System.Threading.Tasks.Task CheckAutoClosedDate30Day()
        {
            TotalAutoConfirmCloseDate();
            string TotalAutoConfirm = Session["TotalAutoConfirm"].ToString();
            string DateUpdate = DateTime.Now.ToString();

            string body = this.PopulateBody
            (DateUpdate, TotalAutoConfirm);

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
                            subject = "[IT-HELPDESK] - AUTO CONFIRMATION CLOSED TICKET",
                            body = new
                            {
                                contentType = "HTML",
                                content = body
                            },
                            //toRecipients = new[] { new { emailAddress = new { address = "sardi.evelina@id.yusen-logistics.com" } }, new { emailAddress = new { address = "rizal.syahputra@id.yusen-logistics.com" } } },
                            //ccRecipients = new[] { new { emailAddress = new { address = "YLID.ML.IT@id.yusen-logistics.com" } }, new { emailAddress = new { address = hlbEmailRequester.Value } } },
                            toRecipients = new[] { new { emailAddress = new { address = "YLID.ML.IT@id.yusen-logistics.com" /*"widhi.kusuma@id.yusen-logistics.com"*/ } } }
                            //ccRecipients = new[] { new { emailAddress = new { address = hlbemailreporter.Value } } }
                            //attachments = new[] { attachment }
                        },
                        saveToSentItems = true
                    };

                    var emailBodyJson = JsonConvert.SerializeObject(emailBody);
                    var content = new StringContent(emailBodyJson, Encoding.UTF8, "application/json");

                    GetDataAutoClosedDate30Day();
                    foreach (GridViewRow grow in TableAutoConfirmClosed.Rows)
                    {
                        string ticket_no = grow.Cells[0].Text.Trim();
                        string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                        SqlConnection Con = new SqlConnection(path);
                        Con.Open();
                        SqlCommand sqlcomm = new SqlCommand();
                        sqlcomm.CommandText = "sp_IT_STOCK_ITHelpdesk";
                        sqlcomm.CommandType = CommandType.StoredProcedure;
                        sqlcomm.Connection = Con;
                        sqlcomm.Parameters.AddWithValue("@StatementType", "AutoConfirmClose");
                        sqlcomm.Parameters.AddWithValue("@ticket_no", ticket_no);

                        sqlcomm.ExecuteNonQuery();
                        Con.Close();
                    }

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

        //protected void CheckAutoClosedDate30Day()
        //{
        //    TotalAutoConfirmCloseDate();
        //    string TotalAutoConfirm = Session["TotalAutoConfirm"].ToString();
        //    string DateUpdate = DateTime.Now.ToString();

        //    string email = "ylid.ml.it@id.yusen-logistics.com";
        //    StreamReader reader = new StreamReader(Server.MapPath("~/EmailTempleteAutoConfirmClosedTicket.html"));
        //    string readFile = reader.ReadToEnd();
        //    string myString = readFile;
        //    myString = myString.Replace("{TOTAL}", TotalAutoConfirm);
        //    myString = myString.Replace("{Date}", DateUpdate);
        //    string from = _SMTPHostHelpDesk;
        //    string to = email;
        //    MailMessage Msg = new MailMessage(from, to);
        //    Msg.Subject = "[IT-HELPDESK] - AUTO CONFIRMATION CLOSED TICKET";
        //    Msg.Body = myString;
        //    Msg.IsBodyHtml = true;
        //    SmtpClient smtp = new SmtpClient();
        //    smtp.Host = smtp.Host = _SMTPServerHelpDesk;
        //    NetworkCredential credential = new NetworkCredential();
        //    credential.UserName = _SMTPCredentialHelpDesk;
        //    credential.Password = _SMTPPasswordHelpDesk;
        //    smtp.UseDefaultCredentials = true;
        //    smtp.Credentials = credential;
        //    smtp.Port = _SMTPPortHelpDesk;
        //    smtp.EnableSsl = true;
        //    smtp.Send(Msg);
        //    reader.Dispose();

        //    GetDataAutoClosedDate30Day();
        //    foreach (GridViewRow grow in TableAutoConfirmClosed.Rows)
        //    {
        //        string ticket_no = grow.Cells[0].Text.Trim();
        //        string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
        //        SqlConnection Con = new SqlConnection(path);
        //        Con.Open();
        //        SqlCommand sqlcomm = new SqlCommand();
        //        sqlcomm.CommandText = "sp_IT_STOCK_ITHelpdesk";
        //        sqlcomm.CommandType = CommandType.StoredProcedure;
        //        sqlcomm.Connection = Con;
        //        sqlcomm.Parameters.AddWithValue("@StatementType", "AutoConfirmClose");
        //        sqlcomm.Parameters.AddWithValue("@ticket_no", ticket_no);

        //        sqlcomm.ExecuteNonQuery();
        //        Con.Close();
        //    }
        //}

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