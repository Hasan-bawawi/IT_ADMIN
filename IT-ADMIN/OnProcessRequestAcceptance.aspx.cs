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
    public partial class OnProcessRequestAcceptance : System.Web.UI.Page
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
            lblNamaBranch.Value = Session["nama_branch"].ToString();
            hlbnikreceived.Value = Session["nik"].ToString();
            hlbEmailreceivedr.Value = Session["email_karyawan"].ToString();
            //txtRequester.Value = Session["fullname"].ToString();
            //txt.Value = Session["section"].ToString();
            hlbTittle.Value = Session["tittle"].ToString();
            hlbBranch.Value = Session["nama_branch"].ToString();
            if (!this.IsPostBack)
            {
                BindDataTableRequestAcceptanceDeclarationUser();
                BindDataTableHistoryRequestAcceptanceDeclarationUser();
            }
            
           
        }

        protected void BindDataTableRequestAcceptanceDeclarationUser()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_RequestAcceptanceDeclaration";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewOnProccess");
            sqlcomm.Parameters.AddWithValue("@nik_received", hlbnikreceived.Value.Trim());
            sqlcomm.Connection = Con;
            
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableFormAcceptance.DataSource = dtb;
            TableFormAcceptance.DataBind();

            TableFormAcceptance.UseAccessibleHeader = true;
            TableFormAcceptance.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();


        }

        protected void BindDataTableHistoryRequestAcceptanceDeclarationUser()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_RequestAcceptanceDeclaration";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewHistoryAcceptance");
            sqlcomm.Parameters.AddWithValue("@nik_received", hlbnikreceived.Value.Trim());
            sqlcomm.Connection = Con;

            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableHistoryFormAcceptance.DataSource = dtb;
            TableHistoryFormAcceptance.DataBind();

            TableHistoryFormAcceptance.UseAccessibleHeader = true;
            TableHistoryFormAcceptance.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();


        }

        private string PopulateBody(string APPROVER, string ReceivedDate, string ReqNo, string UserReceived, string ItemName, string GivenBy, string Acknowledgedby)
        {

            string body = string.Empty;
            using (StreamReader reader = new StreamReader(Server.MapPath("~/EmailTempleteFinishProcessRequestAcceptance.html")))
            {
                body = reader.ReadToEnd();
            }
            body = body.Replace("{APPROVER}", APPROVER);
            body = body.Replace("{ReceivedDate}", ReceivedDate);
            body = body.Replace("{ReqNo}", ReqNo);
            body = body.Replace("{UserReceived}", UserReceived);
            body = body.Replace("{ItemName}", ItemName);
            body = body.Replace("{GivenBy}", GivenBy);
            body = body.Replace("{Acknowledgedby}", Acknowledgedby);
            return body;
        }

        private async Task SendEmail()
        {
            string body = this.PopulateBody
            (hlbApproveBy.Value, hlbReceivedDate.Value, hlbFormNo.Value, hlbReceivedBy.Value, hlbItem.Value, hlbGivenby.Value, hlbApproveBy.Value);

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
                    sqlcomm.CommandText = "sp_IT_STOCK_Attachment_RequestAcceptanceDeclarationFinish";
                    sqlcomm.CommandType = CommandType.StoredProcedure;
                    sqlcomm.Parameters.AddWithValue("@form_no", hlbFormNo.Value.Trim());

                    sqlcomm.Connection = Con;
                    DataTable dtb = new DataTable();
                    SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

                    sda.Fill(dtb);
                    ReportViewerOnProcessAcceptanceDeclaration.ProcessingMode = ProcessingMode.Local;
                    ReportViewerOnProcessAcceptanceDeclaration.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormAcceptanceDeclarationFinish.rdlc");
                    ReportViewerOnProcessAcceptanceDeclaration.LocalReport.DataSources.Clear();
                    ReportViewerOnProcessAcceptanceDeclaration.LocalReport.DataSources.Add(new ReportDataSource("DataSetAcceptanceDeclarationFinish", dtb));
                    ReportViewerOnProcessAcceptanceDeclaration.LocalReport.Refresh();

                    string FileName = "Request_Acceptance_" + hlbFormNo.Value + ".pdf";
                    string extension;
                    string encoding;
                    string mimeType;
                    string[] streams;
                    Warning[] warnings;
                    Byte[] mybytes = ReportViewerOnProcessAcceptanceDeclaration.LocalReport.Render("PDF", null,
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
                            subject = "REQUEST ACCEPTANCE : " + hlbFormNo.Value,
                            body = new
                            {
                                contentType = "HTML",
                                content = body
                            },
                            toRecipients = new[] { new { emailAddress = new { address = hlbemailapprover.Value.Trim() } } },
                            ccRecipients = new[] { new { emailAddress = new { address = hlbEmailreceivedr.Value } }, new { emailAddress = new { address = "ylid.ml.it@id.yusen-logistics.com" } } },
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
        //    sqlcomm.CommandText = "sp_IT_STOCK_Attachment_RequestAcceptanceDeclarationFinish";
        //    sqlcomm.CommandType = CommandType.StoredProcedure;
        //    sqlcomm.Parameters.AddWithValue("@form_no", hlbFormNo.Value.Trim());

        //    sqlcomm.Connection = Con;
        //    DataTable dtb = new DataTable();
        //    SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

        //    sda.Fill(dtb);
        //    ReportViewerOnProcessAcceptanceDeclaration.ProcessingMode = ProcessingMode.Local;
        //    ReportViewerOnProcessAcceptanceDeclaration.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormAcceptanceDeclarationFinish.rdlc");
        //    ReportViewerOnProcessAcceptanceDeclaration.LocalReport.DataSources.Clear();
        //    ReportViewerOnProcessAcceptanceDeclaration.LocalReport.DataSources.Add(new ReportDataSource("DataSetAcceptanceDeclarationFinish", dtb));
        //    ReportViewerOnProcessAcceptanceDeclaration.LocalReport.Refresh();

        //    string FileName = "Request_Acceptance_" + hlbFormNo.Value + ".pdf";
        //    string extension;
        //    string encoding;
        //    string mimeType;
        //    string[] streams;
        //    Warning[] warnings;
        //    Byte[] mybytes = ReportViewerOnProcessAcceptanceDeclaration.LocalReport.Render("PDF", null,
        //                  out extension, out encoding,
        //                  out mimeType, out streams, out warnings);
        //    using (FileStream fs = File.Create(Server.MapPath("~/Prints/" + FileName)))
        //    {
        //        fs.Write(mybytes, 0, mybytes.Length);
        //    }
        //    using (MailMessage mm = new MailMessage(_SMTPHost, hlbemailapprover.Value.Trim()))
        //    {

        //        mm.CC.Add(new MailAddress("ylid.ml.it@id.yusen-logistics.com"));
        //        mm.CC.Add(new MailAddress(hlbEmailreceivedr.Value));
        //        mm.Subject = "REQUEST ACCEPTANCE : " + hlbFormNo.Value;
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
        //    (hlbApproveBy.Value, hlbReceivedDate.Value, hlbFormNo.Value, hlbReceivedBy.Value, hlbItem.Value, hlbGivenby.Value, hlbApproveBy.Value);
        //    this.SendHtmlFormattedEmail("widhitech@gmail.com", "New article published!", body);

        //}

        protected void btnSave_Click(object sender, EventArgs e)
        {
            
        }

        protected void TableFormAcceptance_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableFormAcceptance_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        protected void TableFormAcceptance_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            //if (e.Row.RowType == DataControlRowType.DataRow)
            //{
            //    //1. this will work:
            //    //e.Row.Cells[0].ToolTip = "AsdfasdfadsfA";

            //    //2. this will work too:
            //    e.Row.Cells[0].Attributes.Add("title", "Click to View");

            //}
        }

       

        protected void TableHistoryFormAcceptance_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableHistoryFormAcceptance_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }

        protected void TableHistoryFormAcceptance_SelectedIndexChanged(object sender, EventArgs e)
        {
            //string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            //SqlConnection Con = new SqlConnection(path);
            //Con.Open();
            //SqlCommand sqlcomm = new SqlCommand();
            //sqlcomm.CommandText = "[sp_IT_STOCK_Attachment_ReturnRequestAcceptanceDeclaration]";
            //sqlcomm.CommandType = CommandType.StoredProcedure;
            //sqlcomm.Parameters.AddWithValue("@form_no", TableHistoryFormAcceptance.SelectedRow.Cells[1].Text);

            //sqlcomm.Connection = Con;
            //DataTable dtb = new DataTable();
            //SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            //sda.Fill(dtb);
            //ReportViewerOnProcessAcceptanceDeclaration.ProcessingMode = ProcessingMode.Local;
            //ReportViewerOnProcessAcceptanceDeclaration.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormReturnRequestAcceptanceDeclaration.rdlc");
            //ReportViewerOnProcessAcceptanceDeclaration.LocalReport.DataSources.Clear();
            //ReportViewerOnProcessAcceptanceDeclaration.LocalReport.DataSources.Add(new ReportDataSource("DataSetReturnRequestAcceptanceDelaration", dtb));
            //ReportViewerOnProcessAcceptanceDeclaration.LocalReport.Refresh();

            //string FileName = "Request_Acceptance_" + TableHistoryFormAcceptance.SelectedRow.Cells[1].Text + ".pdf";
            //string extension;
            //string encoding;
            //string mimeType;
            //string[] streams;
            //Warning[] warnings;
            //Byte[] mybytes = ReportViewerOnProcessAcceptanceDeclaration.LocalReport.Render("PDF", null,
            //              out extension, out encoding,
            //              out mimeType, out streams, out warnings);
            ////using (FileStream fs = File.Create(Server.MapPath("~/Prints/" + FileName)))
            ////{
            ////    fs.Write(mybytes, 0, mybytes.Length);
            ////}
            //Response.Buffer = true;
            //Response.Clear();
            //Response.ContentType = mimeType;
            //Response.AddHeader("content-disposition", "attachment; filename=" + FileName);
            //Response.BinaryWrite(mybytes); // create the file
            //Response.Flush();
        }

        protected async void btnSignForm_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;

            hlbFormNo.Value = row.Cells[1].Text.ToString();
            hlbEmailreceivedr.Value = row.Cells[23].Text.ToString();
            hlbemailapprover.Value = row.Cells[24].Text.ToString();
            hlbApproveBy.Value = row.Cells[6].Text.ToString();
            hlbReceivedBy.Value = row.Cells[4].Text.ToString();
            hlbGivenby.Value = row.Cells[8].Text.ToString();
            hlbReceivedDate.Value = row.Cells[2].Text.ToString();
            hlbItem.Value = row.Cells[10].Text.ToString();
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_RequestAcceptanceDeclaration";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "UpdateStatusAcceptance");
            sqlcomm.Parameters.AddWithValue("@form_no", hlbFormNo.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@status", "On Proccess");

            sqlcomm.ExecuteNonQuery();
            Con.Close();
            await SendEmail();
            Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
            BindDataTableRequestAcceptanceDeclarationUser();
            BindDataTableHistoryRequestAcceptanceDeclarationUser();
        }
    }
}