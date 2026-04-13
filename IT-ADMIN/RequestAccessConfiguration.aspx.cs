using DocumentFormat.OpenXml.Wordprocessing;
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
using System.Threading.Tasks;
using System.Web;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;

namespace IT_ADMIN
{
    public partial class RequestAccessConfiguration : System.Web.UI.Page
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
            txtReqDate.Value = DateTime.Now.ToString();
            lblNamaBranch.Value = Session["nama_branch"].ToString();
            hlbnikrequester.Value = Session["nik"].ToString();
            hlbEmailRequester.Value = Session["email_karyawan"].ToString();
            txtRequester.Value = Session["fullname"].ToString();
            txtDivision.Value = Session["division"].ToString();
            BindDataTableRequestAccessConfiguration();
            if (!Page.IsPostBack)
            {
                BindDataTableRequestAccessConfiguration();
                //int a;
                //string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                //SqlConnection Con = new SqlConnection(path);
                //Con.Open();
                //string query = "select Max(Cast(id as Int)) from RequestAccessConfiguration";
                //SqlCommand cmd = new SqlCommand(query, Con);
                //SqlDataReader dr = cmd.ExecuteReader();
                //if (dr.Read())
                //{
                //    string val = dr[0].ToString();
                //    if (val == "")
                //    {
                //        txtTicketNo.Value = "CONFIG-01";
                //    }
                //    else
                //    {
                //        a = Convert.ToInt32(dr[0].ToString());
                //        a = a + 1;
                //        txtTicketNo.Value = "CONFIG-0" + a.ToString();
                //    }
                //}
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
            sqlcomm.Parameters.AddWithValue("@StatementType", "View");
            
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableRequestAccessConfiguration.DataSource = dtb;
            TableRequestAccessConfiguration.DataBind();

            TableRequestAccessConfiguration.UseAccessibleHeader = true;
            TableRequestAccessConfiguration.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();


        }

        private DataTable GetFileAttachmentFromDataBase()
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
            using (SqlDataAdapter sda = new SqlDataAdapter(sqlcomm))
            {
                sqlcomm.Connection = Con;
                sda.SelectCommand = sqlcomm;
                using (DataTable dt = new DataTable())
                {
                    sda.Fill(dt);
                    return dt;
                }
            }
        }

        private string PopulateBody(string reqby, string reqno, string approver, string reqdate, string net_device, string det_device, string description)
        {

            string body = string.Empty;
            using (StreamReader reader = new StreamReader(Server.MapPath("~/EmailApprovalTemplateRequestAccessConfiguration.html")))
            {
                body = reader.ReadToEnd();
            }
            body = body.Replace("{REQUESTER}", reqby);
            //body = body.Replace("{Section}", section);
            //body = body.Replace("{Tittle}", tittle);
            body = body.Replace("{DESCRIPTION}", description);
            body = body.Replace("{ReqNo}", reqno);
            body = body.Replace("{APPROVER}", approver);
            body = body.Replace("{ReqDate}", reqdate);
            body = body.Replace("{NETWORK_DEVICE}", net_device);
            body = body.Replace("{DETAIL_DEVICE}", det_device);
            return body;
        }

        private async Task SendEmail()
        {
            string body = this.PopulateBody
            (txtRequester.Value, txtTicketNo.Value, ddlApprover.SelectedItem.Text.ToString(), txtReqDate.Value, ddlDeviceType.SelectedItem.Text.ToString(), txtDetailDevice.Value, txtDescription.Value);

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
                    sqlcomm.CommandText = "sp_IT_STOCK_Attachment_RequestAccessConfiguration";
                    sqlcomm.CommandType = CommandType.StoredProcedure;
                    sqlcomm.Parameters.AddWithValue("@ticket_no", txtTicketNo.Value.Trim());

                    sqlcomm.Connection = Con;
                    DataTable dtb = new DataTable();
                    SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

                    sda.Fill(dtb);
                    ReportViewerRequestAccessConfiguration.ProcessingMode = ProcessingMode.Local;
                    ReportViewerRequestAccessConfiguration.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormRequestAccessConfiguration.rdlc");
                    ReportViewerRequestAccessConfiguration.LocalReport.DataSources.Clear();
                    ReportViewerRequestAccessConfiguration.LocalReport.DataSources.Add(new ReportDataSource("DataSetRequestAccessConfiguration", dtb));
                    ReportViewerRequestAccessConfiguration.LocalReport.Refresh();

                    string FileName = "Form_Access_Configuration_" + txtTicketNo.Value + ".pdf";
                    string extension;
                    string encoding;
                    string mimeType;
                    string[] streams;
                    Warning[] warnings;
                    Byte[] mybytes = ReportViewerRequestAccessConfiguration.LocalReport.Render("PDF", null,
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

                    if (ddlApprover.SelectedItem.Text == "DUDY SETIADI")
                    {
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
                                toRecipients = new[] { new { emailAddress = new { address = "dudi.setiadi@id.yusen-logistics.com" } } },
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
                            Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "Func();", true);
                        }
                        else
                        {
                            Response.Write(responseContent.ToString());
                            Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FailedSend();", true);
                        }
                    }
                    else
                    {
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
                                toRecipients = new[] { new { emailAddress = new { address = "ibnu.aldhila@id.yusen-logistics.com" } } },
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
                            Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "Func();", true);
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
        //    sqlcomm.CommandText = "sp_IT_STOCK_Attachment_RequestAccessConfiguration";
        //    sqlcomm.CommandType = CommandType.StoredProcedure;
        //    sqlcomm.Parameters.AddWithValue("@ticket_no", txtTicketNo.Value.Trim());

        //    sqlcomm.Connection = Con;
        //    DataTable dtb = new DataTable();
        //    SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

        //    sda.Fill(dtb);
        //    ReportViewerRequestAccessConfiguration.ProcessingMode = ProcessingMode.Local;
        //    ReportViewerRequestAccessConfiguration.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormRequestAccessConfiguration.rdlc");
        //    ReportViewerRequestAccessConfiguration.LocalReport.DataSources.Clear();
        //    ReportViewerRequestAccessConfiguration.LocalReport.DataSources.Add(new ReportDataSource("DataSetRequestAccessConfiguration", dtb));
        //    ReportViewerRequestAccessConfiguration.LocalReport.Refresh();

        //    string FileName = "Form_Access_Configuration_" + txtTicketNo.Value + ".pdf";
        //    string extension;
        //    string encoding;
        //    string mimeType;
        //    string[] streams;
        //    Warning[] warnings;
        //    Byte[] mybytes = ReportViewerRequestAccessConfiguration.LocalReport.Render("PDF", null,
        //                  out extension, out encoding,
        //                  out mimeType, out streams, out warnings);
        //    using (FileStream fs = File.Create(Server.MapPath("~/Prints/" + FileName)))
        //    {
        //        fs.Write(mybytes, 0, mybytes.Length);
        //    }
        //    if(ddlApprover.SelectedItem.Text== "DUDY SETIADI")
        //    {

        //        using (MailMessage mm = new MailMessage(_SMTPHost, "dudi.setiadi@id.yusen-logistics.com"))
        //        {
        //            mm.CC.Add(new MailAddress("dudi.setiadi@id.yusen-logistics.com"));
        //            mm.CC.Add(new MailAddress("ylid.ml.it@id.yusen-logistics.com"));
        //            mm.Subject = "FORM ACCESS CONFIGURATION : " + txtTicketNo.Value;
        //            mm.Attachments.Add(new Attachment(Server.MapPath("~/Prints/" + FileName)));
        //            foreach (DataRow dr in GetFileAttachmentFromDataBase().Rows)
        //            {
        //                if (dr["AttachmentName"].ToString() != "")
        //                {
        //                    mm.Attachments.Add(new Attachment(new MemoryStream((byte[])dr["FileUpload"]), dr["AttachmentName"].ToString()));
        //                }
        //            }
        //            mm.Body = body;
        //            mm.IsBodyHtml = true;
        //            SmtpClient smtp = new SmtpClient();
        //            smtp.Host = _SMTPServer;
        //            NetworkCredential credential = new NetworkCredential();
        //            credential.UserName = _SMTPCredential;
        //            credential.Password = _SMTPPassword;
        //            smtp.UseDefaultCredentials = true;
        //            smtp.Credentials = credential;
        //            smtp.Port = _SMTPPort;
        //            smtp.EnableSsl = true;
        //            smtp.Send(mm);
        //        }
        //    }
        //    else
        //    {
        //        using (MailMessage mm = new MailMessage(_SMTPHost, "ibnu.aldhila@id.yusen-logistics.com" /*"widhi.kusuma@id.yusen-logistics.com"*/))
        //        {
        //            mm.CC.Add(new MailAddress("dudi.setiadi@id.yusen-logistics.com"));
        //            mm.CC.Add(new MailAddress("ylid.ml.it@id.yusen-logistics.com"));
        //            mm.Subject = "FORM ACCESS CONFIGURATION : " + txtTicketNo.Value;
        //            mm.Attachments.Add(new Attachment(Server.MapPath("~/Prints/" + FileName)));
        //            foreach (DataRow dr in GetFileAttachmentFromDataBase().Rows)
        //            {
        //                if (dr["AttachmentName"].ToString() != "")
        //                {
        //                    mm.Attachments.Add(new Attachment(new MemoryStream((byte[])dr["FileUpload"]), dr["AttachmentName"].ToString()));
        //                }
        //            }
        //            mm.Body = body;
        //            mm.IsBodyHtml = true;
        //            SmtpClient smtp = new SmtpClient();
        //            smtp.Host = _SMTPServer;
        //            NetworkCredential credential = new NetworkCredential();
        //            credential.UserName = _SMTPCredential;
        //            credential.Password = _SMTPPassword;
        //            smtp.UseDefaultCredentials = true;
        //            smtp.Credentials = credential;
        //            smtp.Port = _SMTPPort;
        //            smtp.EnableSsl = true;
        //            smtp.Send(mm);
        //        }
        //    }
        //    File.Delete(Server.MapPath("~/Prints/" + FileName));
        //}

        //protected void SendEmail()
        //{

        //    string body = this.PopulateBody
        //    (txtRequester.Value, txtTicketNo.Value, ddlApprover.SelectedItem.Text.ToString(), txtReqDate.Value, ddlDeviceType.SelectedItem.Text.ToString(), txtDetailDevice.Value, txtDescription.Value);
        //    this.SendHtmlFormattedEmail("widhitech@gmail.com", "New article published!", body);

        //}

        protected void ddlNetworkDevice_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void ddlConfigType_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void btnApp_Click(object sender, EventArgs e)
        {

        }

        protected async void btnSave_Click(object sender, EventArgs e)
        {

            //DateTime Reqdate = DateTime.ParseExact(txtReqDate.Value, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
            DateTime Reqdate = GlobalHelper.ParseFlexibleDate(txtReqDate.Value);

            //DateTime finishdate = DateTime.ParseExact(txtFinishPlanDate.Value, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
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
            sqlcomm.Parameters.AddWithValue("@StatementType", "Save");
            sqlcomm.Parameters.AddWithValue("@id", Convert.ToInt32(hlbID.Value == "" ? "0" : hlbID.Value));
            sqlcomm.Parameters.AddWithValue("@ticket_no", txtTicketNo.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@request_date", Reqdate);
            sqlcomm.Parameters.AddWithValue("@finish_plan_date", txtFinishPlanDate.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@nik_requester", hlbnikrequester.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@nik_approver", ddlApprover.SelectedItem.Value);
            sqlcomm.Parameters.AddWithValue("@type_device", ddlDeviceType.SelectedItem.Text.ToString());
            sqlcomm.Parameters.AddWithValue("@detail_device", txtDetailDevice.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@description", txtDescription.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@remaks", txtRemaks.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@location", ddlLocation.SelectedItem.Text.ToString());
            sqlcomm.Parameters.AddWithValue("@status_approve", "NOT YET");
            sqlcomm.Parameters.AddWithValue("@AttachmentName", SqlDbType.VarChar).Value = filename1;
            sqlcomm.Parameters.AddWithValue("@FileFormat", SqlDbType.VarChar).Value = type;
            sqlcomm.Parameters.AddWithValue("@FileUpload", SqlDbType.Binary).Value = bytes;
            sqlcomm.Parameters.AddWithValue("@status_config", "Need Approve");
            sqlcomm.Parameters.AddWithValue("@finish_actual_date", SqlDateTime.Null);
            sqlcomm.Parameters.AddWithValue("@result_config", "");

            //sqlcomm.ExecuteNonQuery();
            //Con.Close();
            //await SendEmail();
            //Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
            //BindDataTableRequestAccessConfiguration();

            object resultTicketNo = sqlcomm.ExecuteScalar();

            if (resultTicketNo != null)
            {
                Con.Close();
                txtTicketNo.Value = resultTicketNo.ToString(); // Set nilai ticket_no ke textbox
                await SendEmail();
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
                BindDataTableRequestAccessConfiguration();
            }

        }

        protected void ddlLocation_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void TableRequestAccessConfiguration_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableRequestAccessConfiguration_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void ddlDeviceType_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void ddlApprover_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}