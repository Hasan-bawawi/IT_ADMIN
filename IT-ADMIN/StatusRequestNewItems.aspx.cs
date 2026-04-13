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
    public partial class StatusRequestNewItems : System.Web.UI.Page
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
            BindDataTableStatusNewItemRequest();
        }

        protected void BindDataTableStatusNewItemRequest()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_RequestNewItems";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "View");
            
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableStatusRequestNewItem.DataSource = dtb;
            TableStatusRequestNewItem.DataBind();

            TableStatusRequestNewItem.UseAccessibleHeader = true;
            TableStatusRequestNewItem.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();


        }

        protected async void Unnamed_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;
            hlbticketno.Value = row.Cells[1].Text;
            hlbnikrequester.Value = row.Cells[2].Text;
            hlbnamerequester.Value = row.Cells[3].Text;
            hlbemailrequester.Value = row.Cells[4].Text;
            hlbitemname.Value = row.Cells[5].Text;
            hlbquantity.Value = row.Cells[6].Text;
            hlbnote.Value = row.Cells[7].Text;
            hlbreqdate.Value = row.Cells[9].Text;
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_RequestNewItems";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "Update");
            sqlcomm.Parameters.AddWithValue("@ticket_no", hlbticketno.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@status_request", "CLOSED");

            sqlcomm.ExecuteNonQuery();
            Con.Close();
            await SendEmailRequestNewItem();
            BindDataTableStatusNewItemRequest();
            Page.ClientScript.RegisterStartupScript(this.GetType(), "CallMyFunction", "showSucces();", true);
        }

        private string PopulateBodyReqNewItem(string reqby, string reqno, string reqdate, string item, string note, string status, string quantity)
        {

            string body = string.Empty;
            using (StreamReader reader = new StreamReader(Server.MapPath("~/EmailTemplateStatusRequestNewItems.html")))
            {
                body = reader.ReadToEnd();
            }
            body = body.Replace("{ReqBy}", reqby);
            body = body.Replace("{ReqNo}", reqno);
            body = body.Replace("{NOTE}", note);
            body = body.Replace("{ReqDate}", reqdate);
            body = body.Replace("{ItemName}", item);
            body = body.Replace("{Status}", status);
            body = body.Replace("{Quantity}", quantity);
            return body;
        }

        private async Task SendEmailRequestNewItem()
        {
            string body = this.PopulateBodyReqNewItem
            (hlbnamerequester.Value, hlbticketno.Value, hlbreqdate.Value, hlbitemname.Value, hlbnote.Value, "CLOSED", hlbquantity.Value);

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

                    // Create email content with HTML body
                    var emailBody = new
                    {
                        message = new
                        {
                            subject = "[REQUEST NEW ITEM] TICKET NO:" + hlbticketno.Value,
                            body = new
                            {
                                contentType = "HTML",
                                content = body
                            },
                            toRecipients = new[] { new { emailAddress = new { address = hlbemailrequester.Value.Trim() } } },
                            ccRecipients = new[] { new { emailAddress = new { address = "ylid.ml.it@id.yusen-logistics.com" } } }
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
                        Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "showSucces();", true);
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

        //private void SendHtmlFormattedEmailReqNewItem(string recepientEmail, string subject, string body)
        //{
        //    using (MailMessage mm = new MailMessage(_SMTPHost, hlbemailrequester.Value))
        //    {
        //        mm.CC.Add(new MailAddress("YLID.ML.IT@id.yusen-logistics.com"));
        //        mm.Subject = "[REQUEST NEW ITEM] TICKET NO:" + hlbticketno.Value;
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

        //protected void SendEmailRequestNewItem()
        //{

        //    string body = this.PopulateBodyReqNewItem
        //    (hlbnamerequester.Value, hlbticketno.Value, hlbreqdate.Value, hlbitemname.Value, hlbnote.Value, "CLOSED", hlbquantity.Value);
        //    this.SendHtmlFormattedEmailReqNewItem("widhitech@gmail.com", "New article published!", body);

        //}

        protected void TableStatusRequestNewItem_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }

        protected void TableStatusRequestNewItem_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableStatusRequestNewItem_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        
    }
}