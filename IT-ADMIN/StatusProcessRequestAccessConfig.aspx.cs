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
    public partial class StatusProcessRequestAccessConfig : System.Web.UI.Page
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
            txtReqDate.Value = DateTime.Now.ToString();
            lblNamaBranch.Value = Session["nama_branch"].ToString();
            hlbnikrequester.Value = Session["nik"].ToString();
            hlbEmailRequester.Value = Session["email_karyawan"].ToString();
            
            if (!Page.IsPostBack)
            {
                BindDataTableRequestAccessConfiguration();
            }
        }
        protected void BindDataTableRequestAccessConfiguration()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_RequestAccessConfiguration";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewStatus");
            sqlcomm.Parameters.AddWithValue("@nik_requester", hlbnikrequester.Value);
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableStatusUserRequestAccesConfig.DataSource = dtb;
            TableStatusUserRequestAccesConfig.DataBind();

            TableStatusUserRequestAccesConfig.UseAccessibleHeader = true;
            TableStatusUserRequestAccesConfig.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();


        }

        protected void TableStatusUserRequestAccesConfig_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }

        protected void TableStatusUserRequestAccesConfig_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableStatusUserRequestAccesConfig_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private string PopulateBody(string reqby, string reqno, string approver, string reqdate, string net_device, string det_device, string det_result, string finishdate)
        {

            string body = string.Empty;
            using (StreamReader reader = new StreamReader(Server.MapPath("~/EmailTemplateRequestAccessConfigurationResult.html")))
            {
                body = reader.ReadToEnd();
            }
            body = body.Replace("{REQUESTER}", reqby);
            //body = body.Replace("{STATUS}", stat);
            body = body.Replace("{FINISH_ACTUAL_DATE}", finishdate);
            body = body.Replace("{RESULT}", det_result);
            body = body.Replace("{ReqNo}", reqno);
            body = body.Replace("{APPROVER}", approver);
            body = body.Replace("{ReqDate}", reqdate);
            body = body.Replace("{NETWORK_DEVICE}", net_device);
            body = body.Replace("{DETAIL_DEVICE}", det_device);
            return body;
        }

        protected void GetFileAttachmentFromDataBase()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_RequestAccessConfiguration";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewAll");
            sqlcomm.Parameters.AddWithValue("@ticket_no", txtTicketNo.Value);

            SqlDataReader dr = null;
            dr = sqlcomm.ExecuteReader();

            if (dr.Read())
            {
                Session.Add("AttachmentName", (string)dr["AttachmentName"]);
                Session.Add("FileUpload", (byte[])dr["FileUpload"]);
            }
            else
            {

            }
        }

        private async Task SendEmail()
        {
            string body = this.PopulateBody
            (hlbrequester.Value, txtTicketNo.Value, hlbapprover.Value, txtReqDate.Value, txtDeviceType.Value, txtDetailDevice.Value, txtResult.Value, txtFinishActualDate.Value);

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
                    if (Session["AttachmentName"].ToString() != "")
                    {
                        // Read HTML content from file
                        string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                        SqlConnection Con = new SqlConnection(path);
                        Con.Open();
                        SqlCommand sqlcomm = new SqlCommand();
                        sqlcomm.CommandText = "sp_IT_STOCK_Attachment_RequestAccessConfigurationFinish";
                        sqlcomm.CommandType = CommandType.StoredProcedure;
                        sqlcomm.Parameters.AddWithValue("@ticket_no", txtTicketNo.Value.Trim());

                        sqlcomm.Connection = Con;
                        DataTable dtb = new DataTable();
                        SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

                        sda.Fill(dtb);
                        ReportViewerStatusRequestAccessConfiguration.ProcessingMode = ProcessingMode.Local;
                        ReportViewerStatusRequestAccessConfiguration.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormStatusAccessConfigurationFinish.rdlc");
                        ReportViewerStatusRequestAccessConfiguration.LocalReport.DataSources.Clear();
                        ReportViewerStatusRequestAccessConfiguration.LocalReport.DataSources.Add(new ReportDataSource("DataSetStatusAccessConfigFinish", dtb));
                        ReportViewerStatusRequestAccessConfiguration.LocalReport.Refresh();

                        string FileName = "Form_Access_Configuration_" + txtTicketNo.Value + ".pdf";
                        string extension;
                        string encoding;
                        string mimeType;
                        string[] streams;
                        Warning[] warnings;
                        Byte[] mybytes = ReportViewerStatusRequestAccessConfiguration.LocalReport.Render("PDF", null,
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

                        string FileName1 = Session["AttachmentName"].ToString();
                        byte[] filePath = (byte[])Session["FileUpload"];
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
                                subject = "FORM ACCESS CONFIGURATION : " + txtTicketNo.Value,
                                body = new
                                {
                                    contentType = "HTML",
                                    content = body
                                },
                                toRecipients = new[] { new { emailAddress = new { address = hlbemailapprover.Value.Trim() } } },
                                ccRecipients = new[] { new { emailAddress = new { address = "dudi.setiadi@id.yusen-logistics.com" } }, new { emailAddress = new { address = "ylid.ml.it@id.yusen-logistics.com" } } },
                                attachments = new[] { attachment, attachment1 }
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
                    else
                    {
                        // Read HTML content from file
                        string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                        SqlConnection Con = new SqlConnection(path);
                        Con.Open();
                        SqlCommand sqlcomm = new SqlCommand();
                        sqlcomm.CommandText = "sp_IT_STOCK_Attachment_RequestAccessConfigurationFinish";
                        sqlcomm.CommandType = CommandType.StoredProcedure;
                        sqlcomm.Parameters.AddWithValue("@ticket_no", txtTicketNo.Value.Trim());

                        sqlcomm.Connection = Con;
                        DataTable dtb = new DataTable();
                        SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

                        sda.Fill(dtb);
                        ReportViewerStatusRequestAccessConfiguration.ProcessingMode = ProcessingMode.Local;
                        ReportViewerStatusRequestAccessConfiguration.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormStatusAccessConfigurationFinish.rdlc");
                        ReportViewerStatusRequestAccessConfiguration.LocalReport.DataSources.Clear();
                        ReportViewerStatusRequestAccessConfiguration.LocalReport.DataSources.Add(new ReportDataSource("DataSetStatusAccessConfigFinish", dtb));
                        ReportViewerStatusRequestAccessConfiguration.LocalReport.Refresh();

                        string FileName = "Form_Access_Configuration_" + txtTicketNo.Value + ".pdf";
                        string extension;
                        string encoding;
                        string mimeType;
                        string[] streams;
                        Warning[] warnings;
                        Byte[] mybytes = ReportViewerStatusRequestAccessConfiguration.LocalReport.Render("PDF", null,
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
                                subject = "FORM ACCESS CONFIGURATION : " + txtTicketNo.Value,
                                body = new
                                {
                                    contentType = "HTML",
                                    content = body
                                },
                                toRecipients = new[] { new { emailAddress = new { address = hlbemailapprover.Value.Trim() } } },
                                ccRecipients = new[] { new { emailAddress = new { address = "dudi.setiadi@id.yusen-logistics.com" } }, new { emailAddress = new { address = "ylid.ml.it@id.yusen-logistics.com" } } },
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

        //private void SendHtmlFormattedEmail(string recepientEmail, string subject, string body)
        //{
        //    string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
        //    SqlConnection Con = new SqlConnection(path);
        //    Con.Open();
        //    SqlCommand sqlcomm = new SqlCommand();
        //    sqlcomm.CommandText = "sp_IT_STOCK_Attachment_RequestAccessConfigurationFinish";
        //    sqlcomm.CommandType = CommandType.StoredProcedure;
        //    sqlcomm.Parameters.AddWithValue("@ticket_no", txtTicketNo.Value.Trim());

        //    sqlcomm.Connection = Con;
        //    DataTable dtb = new DataTable();
        //    SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

        //    sda.Fill(dtb);
        //    ReportViewerStatusRequestAccessConfiguration.ProcessingMode = ProcessingMode.Local;
        //    ReportViewerStatusRequestAccessConfiguration.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormStatusAccessConfigurationFinish.rdlc");
        //    ReportViewerStatusRequestAccessConfiguration.LocalReport.DataSources.Clear();
        //    ReportViewerStatusRequestAccessConfiguration.LocalReport.DataSources.Add(new ReportDataSource("DataSetStatusAccessConfigFinish", dtb));
        //    ReportViewerStatusRequestAccessConfiguration.LocalReport.Refresh();

        //    string FileName = "Form_Access_Configuration_" + txtTicketNo.Value + ".pdf";
        //    string extension;
        //    string encoding;
        //    string mimeType;
        //    string[] streams;
        //    Warning[] warnings;
        //    Byte[] mybytes = ReportViewerStatusRequestAccessConfiguration.LocalReport.Render("PDF", null,
        //                  out extension, out encoding,
        //                  out mimeType, out streams, out warnings);
        //    using (FileStream fs = File.Create(Server.MapPath("~/Prints/" + FileName)))
        //    {
        //        fs.Write(mybytes, 0, mybytes.Length);
        //    }

        //    using (MailMessage mm = new MailMessage(_SMTPHost, hlbemailapprover.Value))
        //    {

        //        mm.CC.Add(new MailAddress("dudi.setiadi@id.yusen-logistics.com"));
        //        mm.CC.Add(new MailAddress("ylid.ml.it@id.yusen-logistics.com"));
        //        mm.Subject = "FORM ACCESS CONFIGURATION : " + txtTicketNo.Value;
        //        mm.Attachments.Add(new Attachment(Server.MapPath("~/Prints/" + FileName)));
        //        foreach (DataRow dr in GetFileAttachmentFromDataBase().Rows)
        //        {
        //            if (dr["AttachmentName"].ToString() != "")
        //            {
        //                mm.Attachments.Add(new Attachment(new MemoryStream((byte[])dr["FileUpload"]), dr["AttachmentName"].ToString()));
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

        //protected void SendEmail()
        //{

        //    string body = this.PopulateBody
        //    (hlbrequester.Value,txtTicketNo.Value, hlbapprover.Value, txtReqDate.Value, txtDeviceType.Value, txtDetailDevice.Value, txtResult.Value, txtFinishActualDate.Value);
        //    this.SendHtmlFormattedEmail("widhitech@gmail.com", "New article published!", body);

        //}

        protected async void btnSave_Click(object sender, EventArgs e)
        {
            string filePath = FileUpload1.PostedFile.FileName; // getting the file path of uploaded file  
            string filename1 = Path.GetFileName(filePath); // getting the file name of uploaded file  
            string ext = Path.GetExtension(filename1); // getting the file extension of uploaded file  
            string type = "application/pdf";
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            Stream fs = FileUpload1.PostedFile.InputStream;
            BinaryReader br = new BinaryReader(fs); //reads the binary files  
            Byte[] bytes = br.ReadBytes((Int32)fs.Length); //counting the file length into bytes  
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_RequestAccessConfiguration";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "UpdateStatus");
            sqlcomm.Parameters.AddWithValue("@remaks", txtRemaks.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@status_config", "Finish");
            sqlcomm.Parameters.AddWithValue("@ticket_no", txtTicketNo.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@finish_actual_date", txtFinishActualDate.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@result_config", txtResult.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@AttachmentName", SqlDbType.VarChar).Value = filename1;
            sqlcomm.Parameters.AddWithValue("@FileFormat", SqlDbType.VarChar).Value = type;
            sqlcomm.Parameters.AddWithValue("@FileUpload", SqlDbType.Binary).Value = bytes;

            sqlcomm.ExecuteNonQuery();
            await SendEmail();
            Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
            BindDataTableRequestAccessConfiguration();
            
        }

        protected void btnEditRemaks_Click(object sender, EventArgs e)
        {
            txtRemaks.Disabled = false;
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlStatusAccessConfig').modal();", true);
            BindDataTableRequestAccessConfiguration();
        }

        protected void btnView_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;
            BindDataTableRequestAccessConfiguration();

            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlStatusAccessConfig').modal();", true);
            txtReqDate.Value = row.Cells[2].Text.ToString();
            txtTicketNo.Value = row.Cells[1].Text.ToString();
            txtFinishPlanDate.Value = row.Cells[3].Text.ToString();
            txtDeviceType.Value = row.Cells[6].Text.ToString();
            txtDetailDevice.Value = row.Cells[7].Text.ToString();
            txtLocation.Value = row.Cells[10].Text.ToString();
            txtDescription.Value = row.Cells[8].Text.ToString();
            txtRemaks.Value = row.Cells[9].Text.ToString();
            hlbemailapprover.Value = row.Cells[18].Text.ToString();
            hlbrequester.Value = row.Cells[4].Text.ToString();
            hlbapprover.Value = row.Cells[5].Text.ToString();
        }
    }
}