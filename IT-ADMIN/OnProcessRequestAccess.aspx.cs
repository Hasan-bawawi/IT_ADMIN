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
using static Microsoft.Exchange.WebServices.Data.SearchFilter;
using DocuSign.eSign.Model;

namespace IT_ADMIN
{
    public partial class OnProcessRequestAccess : System.Web.UI.Page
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
            //hlbniksystemowner.Value = Session["nik"].ToString();

            if (Session["level_user"].ToString() == "USER")
            {
                Response.Write("<script>alert('Access Denied!!, Administrator Only!'),window.location.href = 'Login.aspx';</script>");
            }

            if (!this.IsPostBack)
            {
                GetTableUserAccess();
                //btnCancel.Attributes.Add("onclick", "javascript:return DeleteConfirm()");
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
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewStatusAll");
            //sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableStatusUserRequestAcces.DataSource = dtb;
            TableStatusUserRequestAcces.DataBind();

            TableStatusUserRequestAcces.UseAccessibleHeader = true;
            TableStatusUserRequestAcces.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();
        }

        protected void TableStatusUserRequestAcces_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }

        protected void TableStatusUserRequestAcces_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        private string PopulateBody(string reqby, string reqno, string reqdate, string supportby, string description)
        {

            string body = string.Empty;
            using (StreamReader reader = new StreamReader(Server.MapPath("~/EmailTemplateRequestAccessFinish.html")))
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

        private async Task SendEmail()
        {
            string body = this.PopulateBody
            (txtRequester.Value, txtNoTicket.Value, txtDateOfFilling.Value, txtSystemOwner.Value, txtNote.Value);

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
                    sqlcomm.CommandText = "sp_IT_STOCK_Attachment_RequestAccessFinished";
                    sqlcomm.CommandType = CommandType.StoredProcedure;
                    sqlcomm.Parameters.AddWithValue("@ticket_no", txtNoTicket.Value.Trim());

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

                    FinishRequestAccess.ProcessingMode = ProcessingMode.Local;
                    FinishRequestAccess.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormRequestAccessFinish.rdlc");
                    FinishRequestAccess.LocalReport.DataSources.Clear();
                    FinishRequestAccess.LocalReport.DataSources.Add(new ReportDataSource("DataSetRequestAccessFinished", dtb));
                    FinishRequestAccess.LocalReport.Refresh();

                    string FileName = "Request_Access_" + txtNoTicket.Value + ".pdf";
                    string extension;
                    string encoding;
                    string mimeType;
                    string[] streams;
                    Warning[] warnings;
                    Byte[] mybytes = FinishRequestAccess.LocalReport.Render("PDF", null,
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
                            subject = "REQUEST ACCESS : " + txtNoTicket.Value,
                            body = new
                            {
                                contentType = "HTML",
                                content = body
                            },
                            toRecipients = new[] { new { emailAddress = new { address = "ylid.ml.it@id.yusen-logistics.com" } } },
                            ccRecipients = new[] { new { emailAddress = new { address = hlbemailrequester.Value.Trim() } }, new { emailAddress = new { address = hlbemailapprover.Value.Trim() } } },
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

        private async Task SendEmailCCHR()
        {
            string body = this.PopulateBody
            (txtRequester.Value, txtNoTicket.Value, txtDateOfFilling.Value, txtSystemOwner.Value, txtNote.Value);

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
                    sqlcomm.CommandText = "sp_IT_STOCK_Attachment_RequestAccessFinished";
                    sqlcomm.CommandType = CommandType.StoredProcedure;
                    sqlcomm.Parameters.AddWithValue("@ticket_no", txtNoTicket.Value.Trim());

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

                    FinishRequestAccess.ProcessingMode = ProcessingMode.Local;
                    FinishRequestAccess.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormRequestAccessFinish.rdlc");
                    FinishRequestAccess.LocalReport.DataSources.Clear();
                    FinishRequestAccess.LocalReport.DataSources.Add(new ReportDataSource("DataSetRequestAccessFinished", dtb));
                    FinishRequestAccess.LocalReport.Refresh();

                    string FileName = "Request_Access_" + txtNoTicket.Value + ".pdf";
                    string extension;
                    string encoding;
                    string mimeType;
                    string[] streams;
                    Warning[] warnings;
                    Byte[] mybytes = FinishRequestAccess.LocalReport.Render("PDF", null,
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
                            subject = "REQUEST ACCESS : " + txtNoTicket.Value,
                            body = new
                            {
                                contentType = "HTML",
                                content = body
                            },
                            toRecipients = new[] { new { emailAddress = new { address = "ylid.ml.it@id.yusen-logistics.com" } } },
                            ccRecipients = new[] { new { emailAddress = new { address = "ylid.ml.hr@id.yusen-logistics.com" } }, new { emailAddress = new { address = hlbemailrequester.Value.Trim() } }, new { emailAddress = new { address = hlbemailapprover.Value.Trim() } } },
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
        //    sqlcomm.CommandText = "sp_IT_STOCK_Attachment_RequestAccessFinished";
        //    sqlcomm.CommandType = CommandType.StoredProcedure;
        //    sqlcomm.Parameters.AddWithValue("@ticket_no", txtNoTicket.Value.Trim());

        //    sqlcomm.Connection = Con;
        //    DataTable dtb = new DataTable();
        //    SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

        //    sda.Fill(dtb);
        //    FinishRequestAccess.ProcessingMode = ProcessingMode.Local;
        //    FinishRequestAccess.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormRequestAccessFinish.rdlc");
        //    FinishRequestAccess.LocalReport.DataSources.Clear();
        //    FinishRequestAccess.LocalReport.DataSources.Add(new ReportDataSource("DataSetRequestAccessFinished", dtb));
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

        //private void SendHtmlFormattedEmailCCHR(string recepientEmail, string subject, string body)
        //{
        //    string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
        //    SqlConnection Con = new SqlConnection(path);
        //    Con.Open();
        //    SqlCommand sqlcomm = new SqlCommand();
        //    sqlcomm.CommandText = "sp_IT_STOCK_Attachment_RequestAccessFinished";
        //    sqlcomm.CommandType = CommandType.StoredProcedure;
        //    sqlcomm.Parameters.AddWithValue("@ticket_no", txtNoTicket.Value.Trim());

        //    sqlcomm.Connection = Con;
        //    DataTable dtb = new DataTable();
        //    SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

        //    sda.Fill(dtb);
        //    FinishRequestAccess.ProcessingMode = ProcessingMode.Local;
        //    FinishRequestAccess.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormRequestAccessFinish.rdlc");
        //    FinishRequestAccess.LocalReport.DataSources.Clear();
        //    FinishRequestAccess.LocalReport.DataSources.Add(new ReportDataSource("DataSetRequestAccessFinished", dtb));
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
        //        mm.CC.Add(new MailAddress("ylid.ml.hr@id.yusen-logistics.com"));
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

        //protected void SendEmail()
        //{

        //    string body = this.PopulateBody
        //    (txtRequester.Value, txtNoTicket.Value, txtDateOfFilling.Value, txtSystemOwner.Value, txtNote.Value);
        //    this.SendHtmlFormattedEmail("widhitech@gmail.com", "New article published!", body);

        //}
        //protected void SendEmailCCHR()
        //{

        //    string body = this.PopulateBody
        //    (txtRequester.Value, txtNoTicket.Value, txtDateOfFilling.Value, txtSystemOwner.Value, txtNote.Value);
        //    this.SendHtmlFormattedEmailCCHR("widhitech@gmail.com", "New article published!", body);

        //}


        protected void TableStatusUserRequestAcces_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        protected void btfinish_Click(object sender, EventArgs e)
        {

        }

        protected async void btnSave_Click(object sender, EventArgs e)
        {
            
            if (hlbreqType.Value == "DELETE")
            {

                string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                SqlConnection Con = new SqlConnection(path);
                Con.Open();
                SqlCommand sqlcomm = new SqlCommand();
                sqlcomm.CommandText = "sp_IT_STOCK_RequestAccess";
                sqlcomm.CommandType = CommandType.StoredProcedure;
                sqlcomm.Connection = Con;
                sqlcomm.Parameters.AddWithValue("@StatementType", "SaveFinished");
                sqlcomm.Parameters.AddWithValue("@ticket_no", txtNoTicket.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@status_request", "Complete");
                sqlcomm.Parameters.AddWithValue("@note", txtNote.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@nik_system_owner", hlbniksystemowner.Value.Trim());
                sqlcomm.ExecuteNonQuery();
                await SendEmailCCHR();
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
                GetTableUserAccess();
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
                sqlcomm.Parameters.AddWithValue("@StatementType", "SaveFinished");
                sqlcomm.Parameters.AddWithValue("@ticket_no", txtNoTicket.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@status_request", "Complete");
                sqlcomm.Parameters.AddWithValue("@note", txtNote.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@nik_system_owner", hlbniksystemowner.Value.Trim());
                sqlcomm.ExecuteNonQuery();
                await SendEmail();
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
                GetTableUserAccess();
            }
        }

        protected void GetITSupport()
        {

            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Employees";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewITDevelopSystem");
            //sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Value);
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableITSupport.DataSource = dtb;
            TableITSupport.DataBind();

            TableITSupport.UseAccessibleHeader = true;
            TableITSupport.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();
        }

        protected void btnEditSystemOwner_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlITSupport').modal();", true);
            GetITSupport();
            GetTableUserAccess();
        }

        protected void TableITSupport_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }

        protected void TableITSupport_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableITSupport_SelectedIndexChanged(object sender, EventArgs e)
        {
            GetTableUserAccess();
            txtSystemOwner.Value = TableITSupport.SelectedRow.Cells[1].Text.ToString();
            hlbniksystemowner.Value = TableITSupport.SelectedRow.Cells[2].Text.ToString();
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlProcessRequestAccess').modal();", true);
        }

        protected void btnView_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;
            if (row.Cells[12].Text.ToString()=="YES" && row.Cells[16].Text.ToString() == "Not Complete" && row.Cells[17].Text.ToString() == "APPROVE")
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlConfirmYunas').modal();", true);
                txtNoTicket.Value = row.Cells[2].Text.ToString();
                txtDateOfFilling.Value = row.Cells[7].Text.ToString();
                txtRequester.Value = row.Cells[3].Text.ToString();
                hlbnamesuperior.Value = row.Cells[4].Text.ToString();
                txtNote.Value = row.Cells[11].Text.ToString();
                txtSystemOwner.Value = row.Cells[5].Text.ToString();
                hlbemailrequester.Value = row.Cells[20].Text.ToString();
                hlbemailapprover.Value = row.Cells[21].Text.ToString();
                hlbemailappyunas.Value = row.Cells[19].Text.ToString();
                hlbnameyunasapp.Value = row.Cells[6].Text.ToString();

                GetTableUserAccess();
            }
            else
            {
                GetTableUserAccess();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlProcessRequestAccess').modal();", true);
                hlbreqType.Value = row.Cells[8].Text.ToString();
                txtNoTicket.Value = row.Cells[2].Text.ToString();
                hlbemailrequester.Value = row.Cells[20].Text.ToString();
                hlbemailapprover.Value = row.Cells[21].Text.ToString();
                txtRequester.Value = row.Cells[3].Text.ToString();
                txtDateOfFilling.Value = row.Cells[7].Text.ToString();
                txtNote.Value = row.Cells[11].Text.ToString();
                txtSystemOwner.Value = row.Cells[5].Text.ToString();
                hlbniksystemowner.Value = row.Cells[23].Text.ToString();
            }
            
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;
            GetTableUserAccess();

            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_RequestAccess";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "CancelForm");
            sqlcomm.Parameters.AddWithValue("@ticket_no", row.Cells[2].Text);

            sqlcomm.ExecuteNonQuery();
            Con.Close();
            Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncDelete();", true);
        }

        #region SendEmailReminder
        private string PopulateBodyYunas(string reqby, string reqno, string reqdate, string approveby, string description, string appyunas)
        {

            string body = string.Empty;
            using (StreamReader reader = new StreamReader(Server.MapPath("~/EmailApprovalTemplateRequestAccessYunasReminder.html")))
            {
                body = reader.ReadToEnd();
            }
            body = body.Replace("{REQUESTER}", reqby);
            body = body.Replace("{ReqNo}", reqno);
            //body = body.Replace("{STATUS}", status);
            body = body.Replace("{ReqDate}", reqdate);
            body = body.Replace("{APPROVER}", approveby);
            body = body.Replace("{DESCRIPTION}", description);
            body = body.Replace("{APPYUNAS}", appyunas);
            return body;
        }

        private async Task SendEmailYunasReq()
        {
            string body = this.PopulateBodyYunas
            (txtRequester.Value, txtNoTicket.Value, txtDateOfFilling.Value, hlbnamesuperior.Value, txtNote.Value, hlbnameyunasapp.Value);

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
                    sqlcomm.CommandText = "sp_IT_STOCK_Approval_RequestAccess";
                    sqlcomm.CommandType = CommandType.StoredProcedure;
                    sqlcomm.Parameters.AddWithValue("@ticket_no", txtNoTicket.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@menu", "Onprocessreq");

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


                    FinishRequestAccess.ProcessingMode = ProcessingMode.Local;
                    FinishRequestAccess.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormApprovalRequestAccess.rdlc");
                    FinishRequestAccess.LocalReport.DataSources.Clear();
                    FinishRequestAccess.LocalReport.DataSources.Add(new ReportDataSource("DataSetApprovalRequestAccess", dtb));
                    FinishRequestAccess.LocalReport.Refresh();

                    string FileName = "Request_Access_" + txtNoTicket.Value + ".pdf";
                    string extension;
                    string encoding;
                    string mimeType;
                    string[] streams;
                    Warning[] warnings;
                    Byte[] mybytes = FinishRequestAccess.LocalReport.Render("PDF", null,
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
                            subject = "REMINDER FOR REQUEST ACCESS : " + txtNoTicket.Value,
                            body = new
                            {
                                contentType = "HTML",
                                content = body
                            },
                            toRecipients = new[] { new { emailAddress = new { address = hlbemailappyunas.Value.Trim() } } },
                            ccRecipients = new[] { new { emailAddress = new { address = "ylid.ml.it@id.yusen-logistics.com" } }, new { emailAddress = new { address = hlbemailrequester.Value } } },
                            //toRecipients = new[] { new { emailAddress = new { address = "widhi.kusuma@id.yusen-logistics.com" } } },
                            //ccRecipients = new[] { new { emailAddress = new { address = "widhi.kusuma@id.yusen-logistics.com" } }, new { emailAddress = new { address = hlbemailrequester.Value } } },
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
                        Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSendReminder();", true);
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
        #endregion

        protected async void btnSend_Click(object sender, EventArgs e)
        {
            await SendEmailYunasReq();
            Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSendReminder();", true);
            GetTableUserAccess();
        }

        //protected void btnCancel_Click(object sender, EventArgs e)
        //{
        //    foreach (GridViewRow grow in TableStatusUserRequestAcces.Rows)
        //    {
        //        //Searching CheckBox("chkSelect") in an individual row of Grid  
        //        CheckBox chkdel = (CheckBox)grow.FindControl("chkSelect");
        //        //If CheckBox is checked than delete the record with particular empid  
        //        if (chkdel.Checked)
        //        {
        //            int ticketno = Convert.ToInt32(grow.Cells[2].Text);
        //            DeleteRecord(ticketno);
        //        }
        //    }
        //    //Displaying the Data in GridView  
        //    GetTableUserAccess();
        //    Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncDelete();", true);
        //}

    }
}