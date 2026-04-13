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
using System.Globalization;

namespace IT_ADMIN
{
    public partial class RequestDevSystem : System.Web.UI.Page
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
            GetITSupport();
            GetTableUserReqSystem();
            GetSuperior();
            txtReqDate.Value = DateTime.Now.ToString();
            hlbEmailRequester.Value = Session["email_karyawan"].ToString();
            btnSave.Enabled = true;
           
            lblNamaBranch.Text = Session["nama_branch"].ToString();
            hblNIK.Value = Session["nik"].ToString();
            txtFullname.Value = Session["fullname"].ToString();
            txtTitle.Value = Session["tittle"].ToString();
            txtSection.Value = Session["section"].ToString();
            lblLvlUser.Text = Session["level_user"].ToString();
            hlbTittle.Value = Session["tittle"].ToString();

            //if (lblLvlUser.Text == "ADMIN")
            //{
            //    GetTableUserReqSystemAll();
            //    TableReqDevSystemAll.Visible = true;
            //    TableReqDevSystemUser.Visible = false;
            //}
            //else
            //{

            //    TableReqDevSystemAll.Visible = false;
            //    TableReqDevSystemUser.Visible = true;
            //}

            if (!Page.IsPostBack)
            {
                GetITSupport();
                GetTableUserReqSystem();
                GetSuperior();
                //if (lblLvlUser.Text == "ADMIN")
                //{
                //    GetTableUserReqSystemAll();
                //    TableReqDevSystemAll.Visible = true;
                //    TableReqDevSystemUser.Visible = false;
                //}
                //else
                //{

                //    TableReqDevSystemAll.Visible = false;
                //    TableReqDevSystemUser.Visible = true;
                //}

                //int a;
                //string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                //SqlConnection Con = new SqlConnection(path);
                //Con.Open();
                //string query = "select Max(Cast(id as Int)) from RequestDevelopSystem";
                //SqlCommand cmd = new SqlCommand(query, Con);
                //SqlDataReader dr = cmd.ExecuteReader();
                //if (dr.Read())
                //{
                //    string val = dr[0].ToString();
                //    if (val == "")
                //    {
                //        txtReqNo.Value = "REQDEV-01";
                //    }
                //    else
                //    {
                //        a = Convert.ToInt32(dr[0].ToString());
                //        a = a + 1;
                //        txtReqNo.Value = "REQDEV-0" + a.ToString();
                //    }
                //}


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
            //sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);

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

        protected void GetSuperior()
        {

            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Employees";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewSuperiorAGM_UP");
            //sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);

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

        //protected void GetAllTable()
        //{
        //    if (lblLvlUser.Text == "ADMIN")
        //    {
        //        GetTableUserReqSystemAll();
        //        TableReqDevSystemAll.Visible = true;
        //        TableReqDevSystemUser.Visible = false;
        //    }
        //    else
        //    {
        //        GetTableUserReqSystem();
        //        TableReqDevSystemAll.Visible = false;
        //        TableReqDevSystemUser.Visible = true;
        //    }
        //}

        //protected void GetTableUserReqSystemAll()
        //{
        //    string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
        //    SqlConnection Con = new SqlConnection(path);
        //    Con.Open();
        //    SqlCommand sqlcomm = new SqlCommand();
        //    sqlcomm.CommandText = "sp_IT_STOCK_RequestDevelopSystem_ViewAll";
        //    sqlcomm.CommandType = CommandType.StoredProcedure;
        //    sqlcomm.Connection = Con;

        //    DataTable dtb = new DataTable();
        //    SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

        //    sda.Fill(dtb);
        //    ViewState["myViewState"] = dtb;
        //    TableReqDevSystemAll.DataSource = dtb;
        //    TableReqDevSystemAll.DataBind();

        //    TableReqDevSystemAll.UseAccessibleHeader = true;
        //    TableReqDevSystemAll.HeaderRow.TableSection = TableRowSection.TableHeader;

        //    Con.Close();
        //}

        protected void GetTableUserReqSystem()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_RequestDevelopSystem";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewUser");
            sqlcomm.Parameters.AddWithValue("@nik_requester", hblNIK.Value.Trim());
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableReqDevSystemUser.DataSource = dtb;
            TableReqDevSystemUser.DataBind();

            TableReqDevSystemUser.UseAccessibleHeader = true;
            TableReqDevSystemUser.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();
        }

        private string PopulateBody(string reqby, string reqno, string reqdate, string subjects, string supportby, string acknowledgeby, string itapproveby)
        {

            string body = string.Empty;
            using (StreamReader reader = new StreamReader(Server.MapPath("~/EmailTempleteRequestDevSystem.html")))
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
            (txtFullname.Value, txtReqNo.Value, txtReqDate.Value, txtSubject.Value, txtITSupport.Value, txtSuperior.Value, txtAppIT.Value);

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
                    sqlcomm.CommandText = "sp_IT_STOCK_Attachment_ReqDevSystem";
                    sqlcomm.CommandType = CommandType.StoredProcedure;
                    sqlcomm.Parameters.AddWithValue("@request_no", txtReqNo.Value.Trim());

                    sqlcomm.Connection = Con;
                    DataTable dtb = new DataTable();
                    SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

                    sda.Fill(dtb);
                    ReportViewerReqDevSys.ProcessingMode = ProcessingMode.Local;
                    ReportViewerReqDevSys.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormReqDevSystem.rdlc");
                    ReportViewerReqDevSys.LocalReport.DataSources.Clear();
                    ReportViewerReqDevSys.LocalReport.DataSources.Add(new ReportDataSource("DataSetDevelopSystem", dtb));
                    ReportViewerReqDevSys.LocalReport.Refresh();

                    string FileName = "RequestOnSystem_" + txtReqNo.Value + ".pdf";
                    string extension;
                    string encoding;
                    string mimeType;
                    string[] streams;
                    Warning[] warnings;
                    Byte[] mybytes = ReportViewerReqDevSys.LocalReport.Render("PDF", null,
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
                            toRecipients = new[] { new { emailAddress = new { address = hlbEmailSuperior.Value.Trim() } } , new { emailAddress = new { address = hlbEmailitsupport.Value.Trim() } } },
                            ccRecipients = new[] { new { emailAddress = new { address = hlbEmailRequester.Value } }, new { emailAddress = new { address = "ylid.ml.it@id.yusen-logistics.com" } } },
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
        //    sqlcomm.CommandText = "sp_IT_STOCK_Attachment_ReqDevSystem";
        //    sqlcomm.CommandType = CommandType.StoredProcedure;
        //    sqlcomm.Parameters.AddWithValue("@request_no", txtReqNo.Value.Trim());

        //    sqlcomm.Connection = Con;
        //    DataTable dtb = new DataTable();
        //    SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

        //    sda.Fill(dtb);
        //    ReportViewerReqDevSys.ProcessingMode = ProcessingMode.Local;
        //    ReportViewerReqDevSys.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormReqDevSystem.rdlc");
        //    ReportViewerReqDevSys.LocalReport.DataSources.Clear();
        //    ReportViewerReqDevSys.LocalReport.DataSources.Add(new ReportDataSource("DataSetDevelopSystem", dtb));
        //    ReportViewerReqDevSys.LocalReport.Refresh();

        //    string FileName = "RequestOnSystem_" + txtReqNo.Value + ".pdf";
        //    string extension;
        //    string encoding;
        //    string mimeType;
        //    string[] streams;
        //    Warning[] warnings;
        //    Byte[] mybytes = ReportViewerReqDevSys.LocalReport.Render("PDF", null,
        //                  out extension, out encoding,
        //                  out mimeType, out streams, out warnings);
        //    using (FileStream fs = File.Create(Server.MapPath("~/Prints/" + FileName)))
        //    {
        //        fs.Write(mybytes, 0, mybytes.Length);
        //    }
        //    using (MailMessage mm = new MailMessage(_SMTPHost, hlbEmailSuperior.Value.Trim()))
        //    {
        //        mm.CC.Add(new MailAddress("ylid.ml.it@id.yusen-logistics.com"));
        //        mm.CC.Add(new MailAddress(hlbEmailRequester.Value.Trim()));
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
        //    (txtFullname.Value, txtReqNo.Value, txtReqDate.Value, txtSubject.Value, txtITSupport.Value,txtSuperior.Value,txtAppIT.Value);
        //    this.SendHtmlFormattedEmail("widhitech@gmail.com", "New article published!", body);

        //}

        private string PopulateBodyCancel(string reqby, string reqno, string reqdate, string subjects, string supportby)
        {

            string body = string.Empty;
            using (StreamReader reader = new StreamReader(Server.MapPath("~/EmailTemplateReqDevSystemCancel.html")))
            {
                body = reader.ReadToEnd();
            }
            body = body.Replace("{ReqBy}", reqby);
            body = body.Replace("{ReqNo}", reqno);
            //body = body.Replace("{APPROVER}", approver);
            body = body.Replace("{ReqDate}", reqdate);
            body = body.Replace("{Subject}", subjects);
            body = body.Replace("{ITSupport}", supportby);
            return body;
        }

        private async Task SendEmailCancel()
        {
            string body = this.PopulateBodyCancel
            (txtFullname.Value, hlbID.Value, hlbReqDate.Value, hlbSubject.Value, hlbDevelop.Value);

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
                            subject = "REQUEST ON SYSTEM : " + hlbID.Value,
                            body = new
                            {
                                contentType = "HTML",
                                content = body
                            },
                            toRecipients = new[] { new { emailAddress = new { address = hlbEmailRequester.Value.Trim() } } },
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
                        Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncCancel();", true);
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

        //private void SendHtmlFormattedEmailCancel(string recepientEmail, string subject, string body)
        //{

        //    using (MailMessage mm = new MailMessage(_SMTPHost, hlbEmailRequester.Value.Trim()))
        //    {
        //        mm.CC.Add(new MailAddress("ylid.ml.it@id.yusen-logistics.com"));
        //        mm.Subject = "REQUEST ON SYSTEM : " + hlbID.Value;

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

        //protected void SendEmailCancel()
        //{

        //    string body = this.PopulateBodyCancel
        //    (txtFullname.Value, hlbID.Value, hlbReqDate.Value, hlbSubject.Value, hlbDevelop.Value);
        //    this.SendHtmlFormattedEmailCancel("widhitech@gmail.com", "New article published!", body);

        //}

        protected async void btnSave_Click(object sender, EventArgs e)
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


            if (txtSuperior.Value == "")
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "CheckSuperior();", true);
            }
            else if (txtITSupport.Value=="")
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "CheckITSuport();", true);
            }
            else if (txtFullname.Value == txtSuperior.Value && (hlbTittle.Value == "STAFF" || hlbTittle.Value == "ASSISTANT SUPERVISOR" || hlbTittle.Value == "SUPERVISOR"
                || hlbTittle.Value == "SENIOR SUPERVISOR" || hlbTittle.Value == "ASSISTANT MANAGER" || hlbTittle.Value == "MANAGER" || hlbTittle.Value == "SENIOR MANAGER"))
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "CheckSameApprovalAndRequester();", true);
            }
            else
            {
                //try
                //{
                //    switch (ext) // this switch code validate the files which allow to upload only PDF file   
                //    {
                //        case ".pdf":
                //            type = "application/pdf";
                //            break;
                //    }
                //DateTime Reqdate = DateTime.ParseExact(txtReqDate.Value, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                DateTime Reqdate = GlobalHelper.ParseFlexibleDate(txtReqDate.Value);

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
                        sqlcomm.Parameters.AddWithValue("@StatementType", "Save");
                        sqlcomm.Parameters.AddWithValue("@id", Convert.ToInt32(hlbID.Value == "" ? "0" : hlbID.Value));
                        sqlcomm.Parameters.AddWithValue("@request_no", txtReqNo.Value.Trim());
                        sqlcomm.Parameters.AddWithValue("@nik_requester", hblNIK.Value.Trim());
                        sqlcomm.Parameters.AddWithValue("@nik_approver", "880123");
                        sqlcomm.Parameters.AddWithValue("@subject", txtSubject.Value.Trim());
                        sqlcomm.Parameters.AddWithValue("@detail_req", txtDetailReq.Value.Trim());
                        sqlcomm.Parameters.AddWithValue("@request_date", Reqdate);
                        sqlcomm.Parameters.AddWithValue("@target_date", SqlDateTime.Null);
                        sqlcomm.Parameters.AddWithValue("@finish_date", SqlDateTime.Null);
                        sqlcomm.Parameters.AddWithValue("@go_live", SqlDateTime.Null);
                        sqlcomm.Parameters.AddWithValue("@attachment", SqlDbType.VarChar).Value = filename1;
                        sqlcomm.Parameters.AddWithValue("@format", SqlDbType.VarChar).Value = type;
                        sqlcomm.Parameters.AddWithValue("@status", "Scheduled");
                        sqlcomm.Parameters.AddWithValue("@status_approve", "NOT YET");
                        sqlcomm.Parameters.AddWithValue("@upload", SqlDbType.Binary).Value = bytes;
                        sqlcomm.Parameters.AddWithValue("@remaks", "NULL");
                        sqlcomm.Parameters.AddWithValue("@nik_pic_develop", hlbnikitsupport.Value.Trim());
                        sqlcomm.Parameters.AddWithValue("@start_date", SqlDateTime.Null);
                        sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);
                        sqlcomm.Parameters.AddWithValue("@nik_superior", hlbNikSuperior.Value);
                        sqlcomm.Parameters.AddWithValue("@status_approve_it", "NOT YET");
                        //sqlcomm.ExecuteNonQuery();
                        //await SendEmail();
                        //// Response.Redirect("RequestDevSystem.aspx");
                        //Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
                        ////GetAllTable();
                        //GetTableUserReqSystem();

                        object resultTicketNo = sqlcomm.ExecuteScalar();

                        if (resultTicketNo != null)
                        {
                            Con.Close();
                            txtReqNo.Value = resultTicketNo.ToString(); // Set nilai ticket_no ke textbox
                            await SendEmail();
                            Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
                            GetTableUserReqSystem();
                        }



            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {

        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {

        }

        protected void TableReqDevSystemAll_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableReqDevSystemAll_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void TableReqDevSystemUser_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableReqDevSystemUser_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        protected void btnITPIC_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlITSupport').modal();", true);
            GetITSupport();
        }

        protected void TableITSupport_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }

        protected void TableITSupport_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableITSupport_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtITSupport.Value = TableITSupport.SelectedRow.Cells[1].Text.ToString();
            hlbnikitsupport.Value = TableITSupport.SelectedRow.Cells[2].Text.ToString();
            hlbEmailitsupport.Value = TableITSupport.SelectedRow.Cells[5].Text.ToString();

        }

        protected void btnSuperior_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlSuperior').modal();", true);
            GetSuperior();
        }

        protected void TableAcknowledged_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            
        }

        protected void TableAcknowledged_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableAcknowledged_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtSuperior.Value = TableAcknowledged.SelectedRow.Cells[1].Text.ToString();
            hlbNikSuperior.Value = TableAcknowledged.SelectedRow.Cells[2].Text.ToString();
            hlbEmailSuperior.Value = TableAcknowledged.SelectedRow.Cells[5].Text.ToString();
        }

        protected async void btnCancel_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;

            hlbID.Value = row.Cells[1].Text.ToString();
            hlbReqDate.Value = row.Cells[7].Text.ToString();
            hlbSubject.Value = row.Cells[5].Text.ToString(); 
            hlbDevelop.Value = row.Cells[4].Text.ToString(); 
            hlbStatusItem.Value = row.Cells[16].Text.ToString();
            if (hlbStatusItem.Value == "CANCEL" || hlbStatusItem.Value == "APPROVE" || hlbStatusItem.Value == "REJECT")
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FailedCancel();", true);
            }
            else
            {
                string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                SqlConnection Con = new SqlConnection(path);
                Con.Open();
                SqlCommand sqlcomm = new SqlCommand();
                sqlcomm.CommandText = "sp_IT_STOCK_RequestDevelopSystem_UpdateStatus";
                sqlcomm.CommandType = CommandType.StoredProcedure;
                sqlcomm.Connection = Con;
                sqlcomm.Parameters.AddWithValue("@request_no", row.Cells[1].Text.ToString());
                sqlcomm.Parameters.AddWithValue("@status", "CANCEL");
                sqlcomm.Parameters.AddWithValue("@status_approve", "CANCEL");

                sqlcomm.ExecuteNonQuery();
                Con.Close();
                await SendEmailCancel();
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncCancel();", true);
                GetTableUserReqSystem();
            }
        }
    }
}