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
using System.Globalization;
using DocumentFormat.OpenXml.Spreadsheet;

namespace IT_ADMIN
{
    public partial class AcceptanceDecStatus : System.Web.UI.Page
    {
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

            //DisableFill();
            //btnUpdate.Enabled = false;
            //Save_.Visible = false; 
            //btnReceived.Enabled = false;
            //btnApp.Enabled = false;


            EditDeclaration.Visible = false;


            if (string.IsNullOrEmpty(Convert.ToString(Session["nik"])))
            {
                Response.Redirect("Login.aspx?url=" + Server.UrlEncode(Request.Url.AbsoluteUri));
            }
            txtReqDate.Value = DateTime.Now.ToString();
            lblNamaBranch.Value = Session["nama_branch"].ToString();
            hlbnikgiven.Value = Session["nik"].ToString();
            hlbemailgiven.Value = Session["email_karyawan"].ToString();
            txtGiven.Value = Session["fullname"].ToString();
            txtSection.Value = Session["section"].ToString();
            hlbTittle.Value = Session["tittle"].ToString();
            hlbBranch.Value = Session["nama_branch"].ToString();
            BindDataTableRequestAcceptanceDeclarationUser();
            GetApprover();
            GetUserAll();
            if (!Page.IsPostBack)
            {
                //int a;
                //string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                //SqlConnection Con = new SqlConnection(path);
                //Con.Open();
                //string query = "select Max(Cast(id as Int)) from AcceptanceDeclaration";
                //SqlCommand cmd = new SqlCommand(query, Con);
                //SqlDataReader dr = cmd.ExecuteReader();
                //if (dr.Read())
                //{
                //    string val = dr[0].ToString();
                //    if (val == "")
                //    {
                //        txtFormNo.Value = "ITACC-01";
                //    }
                //    else
                //    {
                //        a = Convert.ToInt32(dr[0].ToString());
                //        a = a + 1;
                //        txtFormNo.Value = "ITACC-0" + a.ToString();
                //    }
                //}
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
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewAll");
            sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Value);
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);

            foreach (DataRow row in dtb.Rows)
            {
                foreach (DataColumn col in dtb.Columns)
                {
                    if (col.DataType == typeof(string) && row[col] != DBNull.Value)
                    {
                        row[col] = HttpUtility.HtmlDecode(row[col].ToString());
                    }
                }
            }


            ViewState["myViewState"] = dtb;
            TableFormAcceptance.DataSource = dtb;
            TableFormAcceptance.DataBind();

            TableFormAcceptance.UseAccessibleHeader = true;
            TableFormAcceptance.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();

        }

        protected void GetApprover()
        {

            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Employees";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewApproverManagerUp");
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableAcknowledged.DataSource = dtb;
            TableAcknowledged.DataBind();

            TableAcknowledged.UseAccessibleHeader = true;
            TableAcknowledged.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();
        }

        protected void GetUserAll()
        {

            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Employees";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "GetUser_ReqAcceptanceDeclaration");
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableUserReceived.DataSource = dtb;
            TableUserReceived.DataBind();

            TableUserReceived.UseAccessibleHeader = true;
            TableUserReceived.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();
        }


        protected void ddlItem_SelectedIndexChanged(object sender, EventArgs e)
        {

        }



        protected void btnFilter_Click(object sender, EventArgs e)
        {

            string selectedBranch = ddlBranch.SelectedValue;
            string selectedStatus = ddlStatus.SelectedValue;

            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_RequestAcceptanceDeclaration";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@nama_branch", selectedBranch.ToString());
            sqlcomm.Parameters.AddWithValue("@statusindex", selectedStatus.ToString());
            sqlcomm.Parameters.AddWithValue("@StatementType", "FilterIndex");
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




        private string PopulateBody(string UserReceived, string formno, string reqdate, string item, string Acknowledgedby, string GivenBy)
        {

            string body = string.Empty;
            using (StreamReader reader = new StreamReader(Server.MapPath("~/EmailTempleteRequestAcceptance.html")))
            {
                body = reader.ReadToEnd();
            }
            body = body.Replace("{UserReceived}", UserReceived);
            body = body.Replace("{FormNo}", formno);
            body = body.Replace("{ReceivedDate}", reqdate);
            body = body.Replace("{ItemName}", item);
            body = body.Replace("{Acknowledgedby}", Acknowledgedby);
            body = body.Replace("{GivenBy}", GivenBy);
            return body;
        }

        private async Task SendEmail()
        {
            string body = this.PopulateBody
            (txtReceivedBy.Value, txtFormNo.Value, txtReqDate.Value, ddlItem.SelectedItem.Text.ToString(), txtApprover.Value, txtGiven.Value);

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
                    sqlcomm.CommandText = "sp_IT_STOCK_Attachment_RequestAcceptanceDeclaration";
                    sqlcomm.CommandType = CommandType.StoredProcedure;

                    sqlcomm.Parameters.AddWithValue("@form_no", txtFormNo.Value.Trim());
                    sqlcomm.Connection = Con;
                    DataTable dtb = new DataTable();
                    SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

                    sda.Fill(dtb);
                    ReportViewerAcceptanceDeclaration.ProcessingMode = ProcessingMode.Local;
                    ReportViewerAcceptanceDeclaration.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormAcceptanceDeclaration.rdlc");
                    ReportViewerAcceptanceDeclaration.LocalReport.DataSources.Clear();
                    ReportViewerAcceptanceDeclaration.LocalReport.DataSources.Add(new ReportDataSource("DataSetAcceptanceDeclarationForm", dtb));
                    ReportViewerAcceptanceDeclaration.LocalReport.Refresh();

                    string FileName = "Request_Acceptance_" + txtFormNo.Value + ".pdf";
                    string extension;
                    string encoding;
                    string mimeType;
                    string[] streams;
                    Warning[] warnings;
                    Byte[] mybytes = ReportViewerAcceptanceDeclaration.LocalReport.Render("PDF", null,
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
                            subject = "REQUEST ACCEPTANCE : " + txtFormNo.Value,
                            body = new
                            {
                                contentType = "HTML",
                                content = body
                            },
                            toRecipients = new[] { new { emailAddress = new { address = hlbEmailreceivedr.Value.Trim() } } },
                            ccRecipients = new[] { new { emailAddress = new { address = "ylid.ml.it@id.yusen-logistics.com" } } },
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
        //    sqlcomm.CommandText = "sp_IT_STOCK_Attachment_RequestAcceptanceDeclaration";
        //    sqlcomm.CommandType = CommandType.StoredProcedure;

        //    sqlcomm.Parameters.AddWithValue("@form_no", txtFormNo.Value.Trim());
        //    sqlcomm.Connection = Con;
        //    DataTable dtb = new DataTable();
        //    SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

        //    sda.Fill(dtb);
        //    ReportViewerAcceptanceDeclaration.ProcessingMode = ProcessingMode.Local;
        //    ReportViewerAcceptanceDeclaration.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormAcceptanceDeclaration.rdlc");
        //    ReportViewerAcceptanceDeclaration.LocalReport.DataSources.Clear();
        //    ReportViewerAcceptanceDeclaration.LocalReport.DataSources.Add(new ReportDataSource("DataSetAcceptanceDeclarationForm", dtb));
        //    ReportViewerAcceptanceDeclaration.LocalReport.Refresh();

        //    string FileName = "Request_Acceptance_" + txtFormNo.Value + ".pdf";
        //    string extension;
        //    string encoding;
        //    string mimeType;
        //    string[] streams;
        //    Warning[] warnings;
        //    Byte[] mybytes = ReportViewerAcceptanceDeclaration.LocalReport.Render("PDF", null,
        //                  out extension, out encoding,
        //                  out mimeType, out streams, out warnings);
        //    using (FileStream fs = File.Create(Server.MapPath("~/Prints/" + FileName)))
        //    {
        //        fs.Write(mybytes, 0, mybytes.Length);
        //    }
        //    using (MailMessage mm = new MailMessage(_SMTPHost, hlbEmailreceivedr.Value.Trim()))
        //    {
        //        mm.CC.Add(new MailAddress("ylid.ml.it@id.yusen-logistics.com"));
        //        mm.Subject = "REQUEST ACCEPTANCE : " + txtFormNo.Value;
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
        //    (txtReceivedBy.Value, txtFormNo.Value, txtReqDate.Value, ddlItem.SelectedItem.Text.ToString(), txtApprover.Value, txtGiven.Value);
        //    this.SendHtmlFormattedEmail("widhitech@gmail.com", "New article published!", body);

        //}

        private string PopulateBodyEditRemaks(string UserReceived, string formno, string reqdate, string item, string Acknowledgedby, string GivenBy)
        {

            string body = string.Empty;
            using (StreamReader reader = new StreamReader(Server.MapPath("~/EmailTempleteEditRemaksRequestAcceptance.html")))
            {
                body = reader.ReadToEnd();
            }
            body = body.Replace("{UserReceived}", UserReceived);
            body = body.Replace("{FormNo}", formno);
            body = body.Replace("{ReceivedDate}", reqdate);
            body = body.Replace("{ItemName}", item);
            body = body.Replace("{Acknowledgedby}", Acknowledgedby);
            body = body.Replace("{GivenBy}", GivenBy);
            return body;
        }

        private async Task SendEmailEditRemaks()
        {
            string body = this.PopulateBodyEditRemaks
            (txtReceivedBy.Value, txtFormNo.Value, txtReqDate.Value, ddlItem.SelectedItem.Text.ToString(), txtApprover.Value, hlbGivenBy.Value);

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
                    sqlcomm.CommandText = "sp_IT_STOCK_Attachment_ApprovalRequestAcceptanceDeclaration";
                    sqlcomm.CommandType = CommandType.StoredProcedure;

                    sqlcomm.Parameters.AddWithValue("@form_no", txtFormNo.Value.Trim());
                    sqlcomm.Connection = Con;
                    DataTable dtb = new DataTable();
                    SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

                    sda.Fill(dtb);
                    ReportViewerAcceptanceDeclaration.ProcessingMode = ProcessingMode.Local;
                    ReportViewerAcceptanceDeclaration.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormApprovalAcceptanceDeclaration.rdlc");
                    ReportViewerAcceptanceDeclaration.LocalReport.DataSources.Clear();
                    ReportViewerAcceptanceDeclaration.LocalReport.DataSources.Add(new ReportDataSource("DataSetApprovalAcceptanceDeclaration", dtb));
                    ReportViewerAcceptanceDeclaration.LocalReport.Refresh();

                    string FileName = "Request_Acceptance_" + txtFormNo.Value + ".pdf";
                    string extension;
                    string encoding;
                    string mimeType;
                    string[] streams;
                    Warning[] warnings;
                    Byte[] mybytes = ReportViewerAcceptanceDeclaration.LocalReport.Render("PDF", null,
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
                            subject = "REQUEST ACCEPTANCE : " + txtFormNo.Value,
                            body = new
                            {
                                contentType = "HTML",
                                content = body
                            },
                            toRecipients = new[] { new { emailAddress = new { address = hlbEmailreceivedr.Value.Trim() } } },
                            ccRecipients = new[] { new { emailAddress = new { address = "ylid.ml.it@id.yusen-logistics.com" } } },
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
                        Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncUpdate();", true);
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



        private string PopulateBodyReminderEmailSuperiorSignAcceptance(string APPROVER, string ReceivedDate, string ReqNo, string UserReceived, string ItemName, string GivenBy, string Acknowledgedby)
        {

            string body = string.Empty;
            using (StreamReader reader = new StreamReader(Server.MapPath("~/EmailTempleteReminderSuperiorSignAcceptanceDeclaration.html")))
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

        private async Task SendEmailReminderEmailSuperiorSignAcceptance()
        {
            string body = this.PopulateBodyReminderEmailSuperiorSignAcceptance
            (txtApprover.Value, txtReqDate.Value, txtFormNo.Value, txtReceivedBy.Value, ddlItem.SelectedItem.Text.ToString(), txtGiven.Value, txtApprover.Value);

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
                    sqlcomm.Parameters.AddWithValue("@form_no", txtFormNo.Value.Trim());

                    sqlcomm.Connection = Con;
                    DataTable dtb = new DataTable();
                    SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

                    sda.Fill(dtb);
                    ReportViewerAcceptanceDeclaration.ProcessingMode = ProcessingMode.Local;
                    ReportViewerAcceptanceDeclaration.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormAcceptanceDeclarationFinish.rdlc");
                    ReportViewerAcceptanceDeclaration.LocalReport.DataSources.Clear();
                    ReportViewerAcceptanceDeclaration.LocalReport.DataSources.Add(new ReportDataSource("DataSetAcceptanceDeclarationFinish", dtb));
                    ReportViewerAcceptanceDeclaration.LocalReport.Refresh();

                    string FileName = "Request_Acceptance_" + txtFormNo.Value + ".pdf";
                    string extension;
                    string encoding;
                    string mimeType;
                    string[] streams;
                    Warning[] warnings;
                    Byte[] mybytes = ReportViewerAcceptanceDeclaration.LocalReport.Render("PDF", null,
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
                            subject = "REMINDER FOR REQUEST ACCEPTANCE : " + txtFormNo.Value,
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


        //protected async void btnSave_Click(object sender, EventArgs e)
        //{

        //    //DateTime Reqdate = DateTime.ParseExact(txtReqDate.Value, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
        //    DateTime Reqdate = GlobalHelper.ParseFlexibleDate(txtReqDate.Value);
        //    string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
        //    SqlConnection Con = new SqlConnection(path);
        //    Con.Open();
        //    SqlCommand sqlcomm = new SqlCommand();
        //    sqlcomm.CommandText = "sp_IT_STOCK_RequestAcceptanceDeclaration";
        //    sqlcomm.CommandType = CommandType.StoredProcedure;
        //    sqlcomm.Connection = Con;
        //    sqlcomm.Parameters.AddWithValue("@StatementType", "Save");
        //    sqlcomm.Parameters.AddWithValue("@id", Convert.ToInt32(hlbID.Value == "" ? "0" : hlbID.Value));
        //    sqlcomm.Parameters.AddWithValue("@form_no", txtFormNo.Value.Trim());
        //    sqlcomm.Parameters.AddWithValue("@request_date", Reqdate);
        //    sqlcomm.Parameters.AddWithValue("@nik_received", hlbnikreceived.Value.Trim());
        //    sqlcomm.Parameters.AddWithValue("@nik_acknowledged", hlbnikapprover.Value.Trim());
        //    sqlcomm.Parameters.AddWithValue("@nik_itsupport", hlbnikgiven.Value.Trim());
        //    sqlcomm.Parameters.AddWithValue("@comp_name", txtCompName.Value.Trim());
        //    sqlcomm.Parameters.AddWithValue("@item", ddlItem.SelectedItem.Text.ToString());
        //    sqlcomm.Parameters.AddWithValue("@no_asset", txtNoAsset.Value.Trim());
        //    sqlcomm.Parameters.AddWithValue("@type_merk", txtType.Value.Trim());
        //    sqlcomm.Parameters.AddWithValue("@processor", txtProcessor.Value.Trim());
        //    sqlcomm.Parameters.AddWithValue("@memory", txtMemmory.Value.Trim());
        //    sqlcomm.Parameters.AddWithValue("@harddisk", txtHdd.Value.Trim());
        //    sqlcomm.Parameters.AddWithValue("@charger", ckCharger.Checked);
        //    sqlcomm.Parameters.AddWithValue("@bag", ckBag.Checked);
        //    sqlcomm.Parameters.AddWithValue("@mouse", ckMouse.Checked);
        //    sqlcomm.Parameters.AddWithValue("@headset", ckHeadset.Checked);
        //    sqlcomm.Parameters.AddWithValue("@remaks", txtRemaks.Value.Trim());
        //    sqlcomm.Parameters.AddWithValue("@status", "Not Complete");
        //    sqlcomm.Parameters.AddWithValue("@status_approve", "NOT YET");
        //    sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Value);
        //    //sqlcomm.Parameters.AddWithValue("@status_acceptance", "ACTIVE");
        //    sqlcomm.Parameters.AddWithValue("@intune", ckIntune.Checked);
        //    sqlcomm.Parameters.AddWithValue("@office_365", ckOffice365.Checked);
        //    sqlcomm.Parameters.AddWithValue("@other", ckOther.Checked);


        //    object resultTicketNo = sqlcomm.ExecuteScalar();

        //    if (resultTicketNo != null)
        //    {
        //        Con.Close();
        //        txtFormNo.Value = resultTicketNo.ToString(); // Set nilai ticket_no ke textbox
        //        await SendEmail();
        //        //Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
        //        //BindDataTableRequestAcceptanceDeclarationUser();
        //        DisableFill();
        //        //btnUpdate.Enabled = false;
        //        btnSave.Enabled = true;
        //        btnNew.Enabled = true;
        //    }


        //sqlcomm.ExecuteNonQuery();
        //Con.Close();
        //await SendEmail();
        //Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
        //BindDataTableRequestAcceptanceDeclarationUser();
        //DisableFill();
        //btnUpdate.Enabled = false;
        //btnSave.Enabled = true;
        //btnNew.Enabled = true;

        //}

        protected void btnApp_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlApprover').modal();", true);
            //EnableFill();
            EditDeclaration.Visible = true;
            TableEquipDec.Visible = false;
            Save_.Visible = true;
            btnReceived.Enabled = true;
            btnApp.Enabled = true;
            GetApprover();
        }

        protected void btnReceived_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlUserAll').modal();", true);
            //EnableFill();
            EditDeclaration.Visible = true;
            TableEquipDec.Visible = false;
            Save_.Visible = true;
            btnReceived.Enabled = true;
            btnApp.Enabled = true;
            GetUserAll();

        }

        protected void TableFormAcceptance_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableFormAcceptance_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void TableAcknowledged_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }

        protected void TableAcknowledged_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }



        protected void TableAcknowledged_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtApprover.Value = TableAcknowledged.SelectedRow.Cells[2].Text.ToString();
            hlbemailapprover.Value = TableAcknowledged.SelectedRow.Cells[8].Text.ToString();
            hlbnikapprover.Value = TableAcknowledged.SelectedRow.Cells[3].Text.ToString();
            //EnableFill();
            EditDeclaration.Visible = true;
            TableEquipDec.Visible = false;
            Save_.Visible = true;
            btnReceived.Enabled = true;
            btnApp.Enabled = true;
        }

        protected void TableFormAcceptance_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {

                int rowIndex = e.Row.RowIndex;

                TableCell statusCell = e.Row.Cells[6];

                string statusapprove = TableFormAcceptance.DataKeys[rowIndex]["status_approve"].ToString();
                string statusheader = TableFormAcceptance.DataKeys[rowIndex]["StatusAcceptanceheader"].ToString();
                string statusAcceptance = TableFormAcceptance.DataKeys[rowIndex]["status_acceptance"].ToString();

                LinkButton btnCancel = e.Row.FindControl("btnCancel") as LinkButton;
                LinkButton btnEdit = e.Row.FindControl("btnEdit") as LinkButton;
                LinkButton btnSendEmail = e.Row.FindControl("btnSendEmail") as LinkButton;
                LinkButton btnSendApprover = e.Row.FindControl("btnSendEmailApprover") as LinkButton;

                if (btnCancel != null) btnCancel.Visible = true;
                if (btnEdit != null) btnEdit.Visible = true;
                if (btnSendApprover != null) btnSendApprover.Visible = true;
                if (btnSendEmail !=null) btnSendEmail.Visible = true;

                if (statusheader == "CANCEL" || statusapprove == "CANCEL" || statusapprove == "REJECT")
                {
                    statusCell.Text = "Cancel";
                    btnCancel.Visible = false;
                    btnEdit.Visible = false;
                    btnSendEmail.Visible = false;
                    btnSendApprover.Visible = false;
                    statusCell.ControlStyle.Font.Bold = true;
                    statusCell.ControlStyle.ForeColor = System.Drawing.Color.Black;
                    statusCell.BackColor = System.Drawing.Color.Red;


                }
                else if (statusheader == "Not Complete" && statusapprove == "NOT YET")
                {
                    statusCell.Text = "Not Complete";
                    btnSendApprover.Visible = false;
                    statusCell.ControlStyle.Font.Bold = true;
                    statusCell.ControlStyle.ForeColor = System.Drawing.Color.Black;
                    statusCell.BackColor = System.Drawing.ColorTranslator.FromHtml("#a0a0a0");

                }
                else if (statusheader == "On Proccess" && statusapprove == "NOT YET")
                {

                    statusCell.Text = "Need Apporve";
                    btnSendEmail.Visible = false;
                    statusCell.ControlStyle.Font.Bold = true;
                    statusCell.ControlStyle.ForeColor = System.Drawing.Color.Black;
                    statusCell.BackColor = System.Drawing.Color.Orange;

                }
                else if (statusheader == "Complete" && statusAcceptance == "RETURN")
                {
                    statusCell.Text = "RETURN";
                    btnCancel.Visible = false;
                    btnEdit.Visible = false;
                    btnSendEmail.Visible = false;
                    btnSendApprover.Visible = false;
                    statusCell.ControlStyle.Font.Bold = true;
                    statusCell.ControlStyle.ForeColor = System.Drawing.Color.Black;
                    statusCell.BackColor = System.Drawing.Color.DarkRed;

                }
                else if (statusheader == "Complete" && statusAcceptance == "ACTIVE")
                {
                    statusCell.Text = "Complete";
                    btnCancel.Visible = false; 
                    btnSendEmail.Visible = false;
                    btnSendApprover.Visible = false;    
                    statusCell.ControlStyle.Font.Bold = true;
                    statusCell.ControlStyle.ForeColor = System.Drawing.Color.Black;
                    statusCell.BackColor = System.Drawing.Color.LightBlue;

                }



                //1. this will work:
                //e.Row.Cells[0].ToolTip = "AsdfasdfadsfA";

                //2. this will work too:
                //e.Row.Cells[0].Attributes.Add("title", "Click to Cancel");

            }
        }


        protected void TableUserReceived_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }

        protected void TableUserReceived_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableUserReceived_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtReceivedBy.Value = TableUserReceived.SelectedRow.Cells[1].Text.ToString();
            hlbnikreceived.Value = TableUserReceived.SelectedRow.Cells[2].Text.ToString();
            hlbEmailreceivedr.Value = TableUserReceived.SelectedRow.Cells[5].Text.ToString();
            //EnableFill();
            EditDeclaration.Visible = true;
            TableEquipDec.Visible = false;
            Save_.Visible = true;
            btnReceived.Enabled = true;
            btnApp.Enabled = true;
        }

        //protected void DisableFill()
        //{
        //    txtCompName.Disabled = true;
        //    txtNoAsset.Disabled = true;
        //    txtType.Disabled = true;
        //    txtProcessor.Disabled = true;
        //    txtMemmory.Disabled = true;
        //    txtHdd.Disabled = true;
        //    txtRemaks.Disabled = true;
        //}

        //protected void EnableFill()
        //{
        //    txtCompName.Disabled = false;
        //    txtNoAsset.Disabled = false;
        //    txtType.Disabled = false;
        //    txtProcessor.Disabled = false;
        //    txtMemmory.Disabled = false;
        //    txtHdd.Disabled = false;
        //    txtRemaks.Disabled = false;
        //}

        //protected void btnNew_Click(object sender, EventArgs e)
        //{
        //    //EnableFill();
        //    //btnUpdate.Enabled = false;
        //    Save_.Visible = true;

        //    //btnSave.Enabled = true;

        //    //AddNew_.Visible = false;

        //    btnReceived.Enabled = true;
        //    btnApp.Enabled = true;
        //}

        protected async void btnUpdate_Click(object sender, EventArgs e)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_RequestAcceptanceDeclaration";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "UpdateRemaksAcceptance");
            sqlcomm.Parameters.AddWithValue("@form_no", txtFormNo.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@bag",ckBag.Checked);
            sqlcomm.Parameters.AddWithValue("@charger", ckCharger.Checked);
            sqlcomm.Parameters.AddWithValue("@mouse", ckMouse.Checked);
            sqlcomm.Parameters.AddWithValue("@headset", ckHeadset.Checked); 
            sqlcomm.Parameters.AddWithValue("@remaks", txtRemaks.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@intune", ckIntune.Checked);
            sqlcomm.Parameters.AddWithValue("@office_365", ckOffice365.Checked);
            sqlcomm.Parameters.AddWithValue("@other", ckOther.Checked);

            sqlcomm.ExecuteNonQuery();
            Con.Close();
            await SendEmailEditRemaks();

            Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncUpdate();", true);
            //BindDataTableRequestAcceptanceDeclarationUser();

            //DisableFill();
            //btnUpdate.Enabled = false;
            //btnSave.Enabled = true;
            //btnNew.Enabled = true;


        }



        protected async void btnSendEmail_Click(object sender, EventArgs e)
        {

            LinkButton btn = (LinkButton)sender;
            string commandName = btn.CommandName;
            GridViewRow row = (GridViewRow)btn.NamingContainer;
            int rowIndex = row.RowIndex;

            txtReceivedBy.Value = row.Cells[3].Text.ToString();
            txtFormNo.Value = row.Cells[1].Text.ToString();
            txtReqDate.Value = row.Cells[2].Text.ToString();
            ddlItem.SelectedItem.Text = row.Cells[8].Text.ToString();
            txtApprover.Value = row.Cells[4].Text.ToString();
            txtGiven.Value = row.Cells[5].Text.ToString();
            txtReceivedBy.Value = row.Cells[3].Text.ToString();
            hlbEmailreceivedr.Value = /*row.Cells[24].Text.ToString();*/ TableFormAcceptance.DataKeys[row.RowIndex].Values["EmailRequester"].ToString();
            hlbemailapprover.Value = /*row.Cells[25].Text.ToString();*/ TableFormAcceptance.DataKeys[row.RowIndex].Values["EmailApprover"].ToString();



            if (commandName == "DefaultEmail")
            {
                await SendEmail();

            }
            else if (commandName == "ApproverEmail")
            {
                
                await SendEmailReminderEmailSuperiorSignAcceptance();

            }


            BindDataTableRequestAcceptanceDeclarationUser();

        }





        protected void btnEdit_Click(object sender, EventArgs e)
        {
            
            
            EditDeclaration.Visible = true;
            TableEquipDec.Visible = false;
            txtCompName.Disabled = true;
            txtNoAsset.Disabled = true;
            txtType.Disabled = true;
            txtProcessor.Disabled = true;
            txtMemmory.Disabled = true;
            txtHdd.Disabled = true;
            txtRemaks.Disabled = false;
            //btnUpdate.Enabled = true;
            //btnSave.Enabled = false;
            //btnNew.Enabled = false;

            btnReceived.Enabled = false;
            btnApp.Enabled = false;

            LinkButton btn = (LinkButton)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;



            txtFormNo.Value = row.Cells[1].Text.ToString();
            txtReqDate.Value = row.Cells[2].Text.ToString();
            hlbnikreceived.Value = /*row.Cells[4].Text.ToString();*/ TableFormAcceptance.DataKeys[row.RowIndex].Values["nik_received"].ToString();
            hlbnikapprover.Value =/* row.Cells[6].Text.ToString();*/ TableFormAcceptance.DataKeys[row.RowIndex].Values["nik_acknowledged"].ToString();
            hlbnikgiven.Value =/* row.Cells[8].Text.ToString();*/ TableFormAcceptance.DataKeys[row.RowIndex].Values["nik_itsupport"].ToString();
            txtCompName.Value = row.Cells[7].Text.ToString();
            ddlItem.SelectedItem.Text = row.Cells[8].Text.ToString();
            ddlItem.SelectedItem.Value = row.Cells[8].Text.ToString();
            txtNoAsset.Value = row.Cells[9].Text.ToString();
            txtType.Value = row.Cells[10].Text.ToString();
            txtProcessor.Value = row.Cells[11].Text.ToString();
            txtMemmory.Value = row.Cells[12].Text.ToString();
            txtHdd.Value = row.Cells[13].Text.ToString();
            //ckCharger.Checked = (bool)DataBinder.Eval(row.DataItem, "charger");
            //ckCharger.Checked = Convert.ToBoolean(row.Cells[14].Text.ToString());
            //ckBag.Checked =/* Convert.ToBoolean(row.Cells[15].Text.ToString());*/ (bool)DataBinder.Eval(row.DataItem, "bag");
            //ckMouse.Checked = /*Convert.ToBoolean(row.Cells[16].Text.ToString());*/ (bool)DataBinder.Eval(row.DataItem, "mouse");
            txtRemaks.Value = row.Cells[18].Text.ToString();
            txtApprover.Value = row.Cells[4].Text.ToString();
            txtGiven.Value = row.Cells[5].Text.ToString();
            hlbGivenBy.Value = row.Cells[5].Text.ToString();
            txtReceivedBy.Value = row.Cells[3].Text.ToString();
            ckCharger.Checked = Convert.ToBoolean(TableFormAcceptance.DataKeys[row.RowIndex].Values["charger"]);
            ckBag.Checked = Convert.ToBoolean(TableFormAcceptance.DataKeys[row.RowIndex].Values["bag"]);
            ckMouse.Checked = Convert.ToBoolean(TableFormAcceptance.DataKeys[row.RowIndex].Values["mouse"]);
            ckIntune.Checked = Convert.ToBoolean(TableFormAcceptance.DataKeys[row.RowIndex].Values["intune"]);
            ckOffice365.Checked = Convert.ToBoolean(TableFormAcceptance.DataKeys[row.RowIndex].Values["office_365"]);
            ckOther.Checked = Convert.ToBoolean(TableFormAcceptance.DataKeys[row.RowIndex].Values["other"]);
            hlbEmailreceivedr.Value = /*row.Cells[24].Text.ToString();*/ TableFormAcceptance.DataKeys[row.RowIndex].Values["EmailRequester"].ToString();
            ckHeadset.Checked = Convert.ToBoolean(TableFormAcceptance.DataKeys[row.RowIndex].Values["headset"]);

            //ckIntune.Checked = /*Convert.ToBoolean(row.Cells[20].Text.ToString());*/ (bool)DataBinder.Eval(row.DataItem, "intune");
            //ckOffice365.Checked = /*Convert.ToBoolean(row.Cells[21].Text.ToString());*/ (bool)DataBinder.Eval(row.DataItem, "office_365");
            //ckOther.Checked = /*Convert.ToBoolean(row.Cells[22].Text.ToString());*/ (bool)DataBinder.Eval(row.DataItem, "other");

        }

        private string PopulateBodyCancel(string reqby, string reqno, string reqdate, string supportby, string description)
        {

            string body = string.Empty;
            using (StreamReader reader = new StreamReader(Server.MapPath("~/EmailTemplateRequestAcceptanceCancel.html")))
            {
                body = reader.ReadToEnd();
            }
            body = body.Replace("{ReqBy}", reqby);
            //body = body.Replace("{Section}", section);
            //body = body.Replace("{Tittle}", tittle);
            //body = body.Replace("{Branch}", branch);
            body = body.Replace("{ReqNo}", reqno);
            //body = body.Replace("{APPROVER}", approver);
            body = body.Replace("{ReqDate}", reqdate);
            body = body.Replace("{ITSuport}", supportby);
            body = body.Replace("{DESCRIPTION}", description);
            return body;
        }

        private async Task SendEmailCancel()
        {
            string body = this.PopulateBodyCancel
            (hlbRequester.Value, hlbTicketNo.Value, hlbFillingDate.Value, hlbSystemOwner.Value, hlbNote.Value);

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
                            subject = "REQUEST ACCEPTANCE : " + hlbTicketNo.Value,
                            body = new
                            {
                                contentType = "HTML",
                                content = body
                            },
                            toRecipients = new[] { new { emailAddress = new { address = hlbEmail.Value.Trim() } } },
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
                        Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncUpdate();", true);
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


        protected void btnback_Click(object sender, EventArgs e)
        {
            Response.Redirect("AcceptanceDecStatus.aspx");

        }


        protected async void btnCancel_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;

            hlbTicketNo.Value = row.Cells[1].Text;
            hlbRequester.Value = row.Cells[3].Text.ToString();
            hlbSystemOwner.Value = row.Cells[5].Text.ToString();
            hlbNote.Value = row.Cells[18].Text.ToString();
            hlbEmail.Value = /*row.Cells[24].Text.ToString();*/ TableFormAcceptance.DataKeys[row.RowIndex].Values["EmailRequester"].ToString();

            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_RequestAcceptanceDeclaration";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "CancelAcceptance");
            sqlcomm.Parameters.AddWithValue("@form_no", row.Cells[1].Text.ToString());

            sqlcomm.ExecuteNonQuery();
            Con.Close();
            await SendEmailCancel();
            //using (MailMessage mm = new MailMessage(_SMTPHost, row.Cells[24].Text.ToString()))
            //{

            //    mm.CC.Add(new MailAddress("ylid.ml.it@id.yusen-logistics.com"));
            //    mm.Subject = "REQUEST ACCEPTANCE : " + row.Cells[2].Text.ToString();
            //    mm.Body = "<hr />" + "***This is a system generated email and you don’t need to reply this email***" + "<hr />"
            //        + "<br />" + "Dear" + "&nbsp;" + row.Cells[5].Text.ToString() + "," +
            //        "<br /><br />" + "Your Request Form is has been CANCEL" + "," + "&nbsp;" + "please check on system." +
            //        "<br />" + "Click below URL : <a href='http:/http://172.19.160.3:8686/it-admin-system'>Link to YLID IT Admin System</a>" +
            //         "<br /><br />" + "Detail Request Form :" +
            //         "<br />" + "Ticket No.: " + row.Cells[2].Text.ToString() +
            //         "<br /><br />" +
            //         "Best Regards," + "<br /><br />" + "IT Dept"
            //         + "<br /><br />" + "PT Yusen Logistics Indonesia"
            //         + "<br />" + "Temas Building, Lantai 3A"
            //         + "<br />" + "Jln. Yos Sudarso, Kav. 33, Sunter Jaya"
            //         + "<br />" + "Jakarta Utara, DKI Jakarta, 14350, Indonesia";


            //    mm.IsBodyHtml = true;
            //    SmtpClient smtp = new SmtpClient();
            //    smtp.Host = _SMTPServer;
            //    NetworkCredential credential = new NetworkCredential();
            //    credential.UserName = _SMTPCredential;
            //    credential.Password = _SMTPPassword;
            //    smtp.UseDefaultCredentials = true;
            //    smtp.Credentials = credential;
            //    smtp.Port = _SMTPPort;
            //    smtp.EnableSsl = true;
            //    smtp.Send(mm);

            //}
            Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncUpdate();", true);
            //BindDataTableRequestAcceptanceDeclarationUser();

            //DisableFill();
            //btnUpdate.Enabled = false;
            //btnSave.Enabled = true;
            //btnNew.Enabled = true;
        }
    }
}