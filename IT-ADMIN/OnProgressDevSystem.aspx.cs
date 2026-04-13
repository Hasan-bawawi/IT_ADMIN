using Microsoft.Identity.Client;
using Microsoft.Reporting.WebForms;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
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
    public partial class OnProgressDevSystem : System.Web.UI.Page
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
            lblLvlUser.Text = Session["level_user"].ToString();
            if (string.IsNullOrEmpty(Convert.ToString(Session["nik"])))
            {
                Response.Redirect("Login.aspx?url=" + Server.UrlEncode(Request.Url.AbsoluteUri));
            }

            if (Session["level_user"].ToString() == "USER")
            {
                Response.Write("<script>alert('Access Denied!!, Administrator Only!'),window.location.href = 'Login.aspx';</script>");
            }


            GetTableStatusOnProgressReqSystemDev();
            if (!Page.IsPostBack)
            {
                lblNamaBranch.Text = Session["nama_branch"].ToString();
                GetTableStatusOnProgressReqSystemDev();
            }
        }

        protected void GetTableStatusOnProgressReqSystemDev()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_RequestDevelopSystem";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewOnProgress");
            //sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableProgressDevSystem.DataSource = dtb;
            TableProgressDevSystem.DataBind();

            TableProgressDevSystem.UseAccessibleHeader = true;
            TableProgressDevSystem.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();
        }

        protected void TableProgressDevSystem_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableProgressDevSystem_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }

        private string PopulateBody(string reqby, string reqno, string reqdate, string subjects, string supportby, string acknowledgeby, string itapproveby)
        {

            string body = string.Empty;
            using (StreamReader reader = new StreamReader(Server.MapPath("~/EmailTempleteRequestDevSystemOnProcess.html")))
            {
                body = reader.ReadToEnd();
            }
            body = body.Replace("{ReqBy}", reqby);
            body = body.Replace("{ReqNo}", reqno);
            body = body.Replace("{Superior}", acknowledgeby);
            body = body.Replace("{ReqDate}", reqdate);
            body = body.Replace("{Subject}", subjects);
            body = body.Replace("{ITSupport}", supportby);
            body = body.Replace("{ITApproval}", itapproveby);

            return body;
        }

        private async Task SendEmail()
        {
            string body = this.PopulateBody
            (txtRequester.Value, txtReqNo.Value, txtReqDate.Value, txtSubject.Value, txtDevelop.Value, txtApprover.Value, hlbITApproved.Value);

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
                    sqlcomm.CommandText = "sp_IT_STOCK_Attachment_DevelopProcessReqDevSystem";
                    sqlcomm.CommandType = CommandType.StoredProcedure;
                    sqlcomm.Parameters.AddWithValue("@request_no", txtReqNo.Value.Trim());

                    sqlcomm.Connection = Con;
                    DataTable dtb = new DataTable();
                    SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

                    sda.Fill(dtb);
                    FinishDevSystem.ProcessingMode = ProcessingMode.Local;
                    FinishDevSystem.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormDevelopProcessReqDevSystem.rdlc");
                    FinishDevSystem.LocalReport.DataSources.Clear();
                    FinishDevSystem.LocalReport.DataSources.Add(new ReportDataSource("DataSetDevelopProcessReqDevSystem", dtb));
                    FinishDevSystem.LocalReport.Refresh();

                    string FileName = "RequestOnSystem_" + txtReqNo.Value + ".pdf";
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
                            subject = "REQUEST ON SYSTEM : " + txtReqNo.Value,
                            body = new
                            {
                                contentType = "HTML",
                                content = body
                            },
                            toRecipients = new[] { new { emailAddress = new { address = "dudi.setiadi@id.yusen-logistics.com" } } },
                            ccRecipients = new[] { new { emailAddress = new { address = lblEmailRequester.Text.Trim() } }, new { emailAddress = new { address = lblEmailApprover.Text.Trim() } }, new { emailAddress = new { address = "ylid.ml.it@id.yusen-logistics.com" } } },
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

        //private void SendHtmlFormattedEmail(string recepientEmail, string subject, string body)
        //{
        //    string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
        //    SqlConnection Con = new SqlConnection(path);
        //    Con.Open();
        //    SqlCommand sqlcomm = new SqlCommand();
        //    sqlcomm.CommandText = "sp_IT_STOCK_Attachment_DevelopProcessReqDevSystem";
        //    sqlcomm.CommandType = CommandType.StoredProcedure;
        //    sqlcomm.Parameters.AddWithValue("@request_no", txtReqNo.Value.Trim());

        //    sqlcomm.Connection = Con;
        //    DataTable dtb = new DataTable();
        //    SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

        //    sda.Fill(dtb);
        //    FinishDevSystem.ProcessingMode = ProcessingMode.Local;
        //    FinishDevSystem.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormDevelopProcessReqDevSystem.rdlc");
        //    FinishDevSystem.LocalReport.DataSources.Clear();
        //    FinishDevSystem.LocalReport.DataSources.Add(new ReportDataSource("DataSetDevelopProcessReqDevSystem", dtb));
        //    FinishDevSystem.LocalReport.Refresh();

        //    string FileName = "RequestOnSystem_" + txtReqNo.Value + ".pdf";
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
        //    using (MailMessage mm = new MailMessage(_SMTPHost, "dudi.setiadi@id.yusen-logistics.com"))
        //    {
        //        mm.CC.Add(new MailAddress("ylid.ml.it@id.yusen-logistics.com"));
        //        mm.CC.Add(new MailAddress(lblEmailRequester.Text.Trim()));
        //        mm.CC.Add(new MailAddress(lblEmailApprover.Text.Trim()));
        //        mm.Subject = "REQUEST ON SYSTEM : " + txtReqNo.Value;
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
        //    (txtRequester.Value, txtReqNo.Value, txtReqDate.Value, txtSubject.Value, txtDevelop.Value, txtApprover.Value, hlbITApproved.Value);
        //    this.SendHtmlFormattedEmail("widhitech@gmail.com", "New article published!", body);

        //}

        private string PopulateBodyFinish(string reqby, string reqno, string reqdate, string finish, string golive)
        {

            string body = string.Empty;
            using (StreamReader reader = new StreamReader(Server.MapPath("~/EmailTempleteRequestDevSystemFinish.html")))
            {
                body = reader.ReadToEnd();
            }
            body = body.Replace("{ReqBy}", reqby);
            body = body.Replace("{ReqNo}", reqno);
            body = body.Replace("{ReqDate}", reqdate);
            body = body.Replace("{FinishDate}", finish);
            body = body.Replace("{LiveDate}", golive);
            

            return body;
        }

        private async Task SendEmailFinish()
        {
            string body = this.PopulateBodyFinish
            (txtRequester.Value, txtReqNo.Value, txtReqDate.Value, txtFinish.Value, txtGolive.Value);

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
                    GetFileAttachmentFromDataBase();
                    if (Session["attachment"].ToString() != "")
                    {
                        // Read HTML content from file
                        string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                        SqlConnection Con = new SqlConnection(path);
                        Con.Open();
                        SqlCommand sqlcomm = new SqlCommand();
                        sqlcomm.CommandText = "sp_IT_STOCK_Attachment_ReqDevSystemFinish";
                        sqlcomm.CommandType = CommandType.StoredProcedure;
                        sqlcomm.Parameters.AddWithValue("@request_no", txtReqNo.Value.Trim());

                        sqlcomm.Connection = Con;
                        DataTable dtb = new DataTable();
                        SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

                        sda.Fill(dtb);
                        FinishDevSystem.ProcessingMode = ProcessingMode.Local;
                        FinishDevSystem.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormReqDevelopSystemFinish.rdlc");
                        FinishDevSystem.LocalReport.DataSources.Clear();
                        FinishDevSystem.LocalReport.DataSources.Add(new ReportDataSource("DataSetReqDevelopSystemFinish", dtb));
                        FinishDevSystem.LocalReport.Refresh();

                        string FileName = "RequestOnSystem_" + txtReqNo.Value + ".pdf";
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

                        string FileName1 = Session["attachment"].ToString();
                        byte[] filePath = (byte[])Session["upload"];
                        File.WriteAllBytes(Server.MapPath("~/Prints/" + FileName1), filePath);

                        byte[] attachmentBytes1 = File.ReadAllBytes(Server.MapPath("~/Prints/" + FileName1));
                        var attachmentBase641 = Convert.ToBase64String(attachmentBytes1);
                        var attachment1 = new FileAttachment
                        {
                            Type = "#microsoft.graph.fileAttachment",
                            Name = FileName1,
                            ContentBytes = attachmentBase641
                        };

                        // Create email content with HTML body
                        var emailBody = new
                        {
                            message = new
                            {
                                subject = "REQUEST ON SYSTEM : " + txtReqNo.Value,
                                body = new
                                {
                                    contentType = "HTML",
                                    content = body
                                },
                                toRecipients = new[] { new { emailAddress = new { address = lblEmailRequester.Text.Trim() } } },
                                ccRecipients = new[] { new { emailAddress = new { address = lblEmailApprover.Text.Trim() } }, new { emailAddress = new { address = "ylid.ml.it@id.yusen-logistics.com" } } },
                                attachments = new[] { attachment, attachment1 }
                            },
                            saveToSentItems = true
                        };

                        var emailBodyJson = JsonConvert.SerializeObject(emailBody);
                        var content = new StringContent(emailBodyJson, Encoding.UTF8, "application/json");

                        File.Delete(Server.MapPath("~/Prints/" + FileName));
                        File.Delete(Server.MapPath("~/Prints/" + FileName1));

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
                    else
                    {
                        // Read HTML content from file
                        string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                        SqlConnection Con = new SqlConnection(path);
                        Con.Open();
                        SqlCommand sqlcomm = new SqlCommand();
                        sqlcomm.CommandText = "sp_IT_STOCK_Attachment_ReqDevSystemFinish";
                        sqlcomm.CommandType = CommandType.StoredProcedure;
                        sqlcomm.Parameters.AddWithValue("@request_no", txtReqNo.Value.Trim());

                        sqlcomm.Connection = Con;
                        DataTable dtb = new DataTable();
                        SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

                        sda.Fill(dtb);
                        FinishDevSystem.ProcessingMode = ProcessingMode.Local;
                        FinishDevSystem.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormReqDevelopSystemFinish.rdlc");
                        FinishDevSystem.LocalReport.DataSources.Clear();
                        FinishDevSystem.LocalReport.DataSources.Add(new ReportDataSource("DataSetReqDevelopSystemFinish", dtb));
                        FinishDevSystem.LocalReport.Refresh();

                        string FileName = "RequestOnSystem_" + txtReqNo.Value + ".pdf";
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
                                subject = "REQUEST ON SYSTEM : " + txtReqNo.Value,
                                body = new
                                {
                                    contentType = "HTML",
                                    content = body
                                },
                                toRecipients = new[] { new { emailAddress = new { address = lblEmailRequester.Text.Trim() } } },
                                ccRecipients = new[] { new { emailAddress = new { address = lblEmailApprover.Text.Trim() } }, new { emailAddress = new { address = "ylid.ml.it@id.yusen-logistics.com" } } },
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
            }
            catch (Exception ex)
            {
                // Handle exceptions
                Response.Write(ex.ToString());
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FailedSend();", true);
            }
        }

        //private void SendHtmlFormattedEmailFinish(string recepientEmail, string subject, string body)
        //{
        //    string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
        //    SqlConnection Con = new SqlConnection(path);
        //    Con.Open();
        //    SqlCommand sqlcomm = new SqlCommand();
        //    sqlcomm.CommandText = "sp_IT_STOCK_Attachment_ReqDevSystemFinish";
        //    sqlcomm.CommandType = CommandType.StoredProcedure;
        //    sqlcomm.Parameters.AddWithValue("@request_no", txtReqNo.Value.Trim());

        //    sqlcomm.Connection = Con;
        //    DataTable dtb = new DataTable();
        //    SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

        //    sda.Fill(dtb);
        //    FinishDevSystem.ProcessingMode = ProcessingMode.Local;
        //    FinishDevSystem.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormReqDevelopSystemFinish.rdlc");
        //    FinishDevSystem.LocalReport.DataSources.Clear();
        //    FinishDevSystem.LocalReport.DataSources.Add(new ReportDataSource("DataSetReqDevelopSystemFinish", dtb));
        //    FinishDevSystem.LocalReport.Refresh();

        //    string FileName = "RequestOnSystem_" + txtReqNo.Value + ".pdf";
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
        //    using (MailMessage mm = new MailMessage(_SMTPHost, lblEmailRequester.Text.Trim()))
        //    {
        //        mm.CC.Add(new MailAddress("ylid.ml.it@id.yusen-logistics.com"));
        //        mm.CC.Add(new MailAddress(lblEmailApprover.Text.Trim()));
        //        mm.Subject = "REQUEST ON SYSTEM : " + txtReqNo.Value;
        //        mm.Attachments.Add(new Attachment(Server.MapPath("~/Prints/" + FileName)));
        //        foreach (DataRow dr in GetFileAttachmentFromDataBase().Rows)
        //        {
        //            if (dr["attachment"].ToString() != "")
        //            {
        //                mm.Attachments.Add(new Attachment(new MemoryStream((byte[])dr["upload"]), dr["attachment"].ToString()));
        //            }

        //        }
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

        protected void GetFileAttachmentFromDataBase()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_RequestDevelopSystem";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewAll");
            sqlcomm.Parameters.AddWithValue("@request_no", txtReqNo.Value);

            SqlDataReader dr = null;
            dr = sqlcomm.ExecuteReader();

            if (dr.Read())
            {
                Session.Add("attachment", (string)dr["attachment"]);
                Session.Add("upload", (byte[])dr["upload"]);
            }
            else
            {

            }
        }

        //protected void SendEmailFinish()
        //{

        //    string body = this.PopulateBodyFinish
        //    (txtRequester.Value, txtReqNo.Value, txtReqDate.Value, txtFinish.Value, txtGolive.Value);
        //    this.SendHtmlFormattedEmailFinish("widhitech@gmail.com", "New article published!", body);

        //}

        
        protected async void btnSave_Click(object sender, EventArgs e)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_RequestDevelopSystem";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "UpdateOnProgress");
            sqlcomm.Parameters.AddWithValue("@request_no", txtReqNo.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@target_date", txtTarget.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@start_date", txtStartDate.Value.Trim());

            sqlcomm.ExecuteNonQuery();
            await SendEmail();
            Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
            GetTableStatusOnProgressReqSystemDev();
        }

        protected void TableProgressDevSystem_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            
        }

        protected async void btnUpdate_Click(object sender, EventArgs e)
        {
            string filePath = FileUpload1.PostedFile.FileName; // getting the file path of uploaded file  
            string filename1 = Path.GetFileName(filePath); // getting the file name of uploaded file  
            string ext = Path.GetExtension(filename1); // getting the file extension of uploaded file  
            string type = String.Empty;

            switch (ext.ToLower())
            {
                case ".pdf":
                    type = "application/pdf";
                    break;
                case ".xlsx":
                    type = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    break;
                case ".xls":
                    type = "application/vnd.ms-excel";
                    break;
                case ".docx":
                    type = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                    break;
                case ".doc":
                    type = "application/msword";
                    break;
                case ".jpg":
                case ".jpeg":
                    type = "image/jpeg";
                    break;
                case ".png":
                    type = "image/png";
                    break;
                default:
                    type = "application/octet-stream";
                    break;
            }

            if (hlbstatusITApprove.Value=="NOT YET" || hlbstatus.Value=="Finish")
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "CheckApproveSupport();", true);
            }
            else
            {
                string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                SqlConnection Con = new SqlConnection(path);
                Con.Open();
                Stream fs = FileUpload1.PostedFile.InputStream;
                BinaryReader br = new BinaryReader(fs); //reads the binary files  
                Byte[] bytes = br.ReadBytes((Int32)fs.Length); //counting the file length into bytes  
                SqlCommand sqlcomm = new SqlCommand();
                sqlcomm.CommandText = "sp_IT_STOCK_RequestDevelopSystem";
                sqlcomm.CommandType = CommandType.StoredProcedure;
                sqlcomm.Connection = Con;
                sqlcomm.Parameters.AddWithValue("@StatementType", "UpdateFinish");
                sqlcomm.Parameters.AddWithValue("@request_no", txtReqNo.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@finish_date", txtFinish.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@go_live", txtGolive.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@remaks", txtRemaks.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@status", "Finish");
                sqlcomm.Parameters.AddWithValue("@attachment", SqlDbType.VarChar).Value = filename1;
                sqlcomm.Parameters.AddWithValue("@format", SqlDbType.VarChar).Value = type;
                sqlcomm.Parameters.AddWithValue("@upload", SqlDbType.Binary).Value = bytes;

                sqlcomm.ExecuteNonQuery();
                await SendEmailFinish();
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
                GetTableStatusOnProgressReqSystemDev();
            }

            
        }

        protected void btnView_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;
            GetTableStatusOnProgressReqSystemDev();
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlOnprogressReqDevSys').modal();", true);
            txtReqNo.Value = row.Cells[1].Text.ToString();
            txtRequester.Value = row.Cells[2].Text.ToString();
            txtApprover.Value = row.Cells[3].Text.ToString();
            hlbITApproved.Value = row.Cells[4].Text.ToString();
            txtDevelop.Value = row.Cells[5].Text.ToString();
            txtReqDate.Value = row.Cells[8].Text.ToString();
            lbTargetDate.Text = row.Cells[10].Text.ToString();
            lbStartDate.Text = row.Cells[9].Text.ToString();
            lblEmailRequester.Text = row.Cells[20].Text.ToString();
            lblEmailApprover.Text = row.Cells[22].Text.ToString();
            txtSubject.Value = row.Cells[6].Text.ToString();
            txtDetailRequest.Value = row.Cells[7].Text.ToString();
            hlbstatus.Value = row.Cells[16].Text.ToString();
            hlbStatusApprove.Value = row.Cells[17].Text.ToString();
            hlbstatusITApprove.Value = row.Cells[18].Text.ToString();
            lblAttachment.Value = row.Cells[13].Text.ToString();


            if (lblAttachment.Value == "&nbsp;" || lblAttachment.Value == "")
            {

                Attachmentviewbtn.Visible = false;
            }
            else
            {
                Attachmentviewbtn.Visible = true;

            }

            if (lbStartDate.Text == "&nbsp;" || lbTargetDate.Text == "&nbsp;")
            {
                startdate.Visible = true;
                targetdate.Visible = true;
                savebtn.Visible = true;
                finishdate.Visible = false;
                golivedate.Visible = false;
                remaks.Visible = false;
                updatebtn.Visible = false;
                fileupload.Visible = false;
            }
            else
            {
                startdate.Visible = false;
                targetdate.Visible = false;
                savebtn.Visible = false;
                finishdate.Visible = true;
                golivedate.Visible = true;
                remaks.Visible = true;
                updatebtn.Visible = true;
                fileupload.Visible = true;
            }
        }
    }
}