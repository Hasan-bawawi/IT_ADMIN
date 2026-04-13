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
    public partial class ApprovalRequestAccessYunasSystem : System.Web.UI.Page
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
            hlbnikappyunas.Value = Session["nik"].ToString();

            if (!this.IsPostBack)
            {
                GetTableUserAccess();
                GetTableUserAccessApproved();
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
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewYunasApprover");
            sqlcomm.Parameters.AddWithValue("@nik_yunas_system", hlbnikappyunas.Value.Trim());
            sqlcomm.Connection = Con;

            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableRequestAccesYunas.DataSource = dtb;
            TableRequestAccesYunas.DataBind();

            TableRequestAccesYunas.UseAccessibleHeader = true;
            TableRequestAccesYunas.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();
        }

        protected void GetTableUserAccessApproved()
        {

            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_RequestAccess";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewYunasApproved");
            sqlcomm.Parameters.AddWithValue("@nik_yunas_system", hlbnikappyunas.Value.Trim());
            sqlcomm.Connection = Con;

            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableApproved.DataSource = dtb;
            TableApproved.DataBind();

            TableApproved.UseAccessibleHeader = true;
            TableApproved.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();
        }

        protected void TableRequestAccesYunas_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }

        protected void TableRequestAccesYunas_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        private string PopulateBody(string reqby, string reqno, string approveryunas, string reqdate, string description)
        {

            string body = string.Empty;
            using (StreamReader reader = new StreamReader(Server.MapPath("~/EmailTempleteOnProcessRequestAccessYunas.html")))
            {
                body = reader.ReadToEnd();
            }
            body = body.Replace("{REQUESTER}", reqby);
            //body = body.Replace("{Section}", section);
            //body = body.Replace("{Tittle}", tittle);
            //body = body.Replace("{Branch}", branch);
            body = body.Replace("{ReqNo}", reqno);
            body = body.Replace("{APPROVERYUNAS}", approveryunas);
            body = body.Replace("{ReqDate}", reqdate);
            body = body.Replace("{DESCRIPTION}", description);
            return body;
        }

        private async Task SendEmail()
        {
            string body = this.PopulateBody
            (hlbnamerequester.Value, hlbticketno.Value, hlbnameyunassystem.Value, hlbrequestdate.Value, hlbnote.Value);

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
                    sqlcomm.CommandText = "sp_IT_STOCK_Attachment_RequestAccessYunas";
                    sqlcomm.CommandType = CommandType.StoredProcedure;
                    sqlcomm.Parameters.AddWithValue("@ticket_no", hlbticketno.Value.Trim());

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

                    ApproveYunasSystem.ProcessingMode = ProcessingMode.Local;
                    ApproveYunasSystem.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormApprovalRequestAccessYunas.rdlc");
                    ApproveYunasSystem.LocalReport.DataSources.Clear();
                    ApproveYunasSystem.LocalReport.DataSources.Add(new ReportDataSource("DataSetApprovalRequestAccessYunas", dtb));
                    ApproveYunasSystem.LocalReport.Refresh();

                    string FileName = "Request_Access_" + hlbticketno.Value + ".pdf";
                    string extension;
                    string encoding;
                    string mimeType;
                    string[] streams;
                    Warning[] warnings;
                    Byte[] mybytes = ApproveYunasSystem.LocalReport.Render("PDF", null,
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
                            subject = "REQUEST ACCESS : " + hlbticketno.Value,
                            body = new
                            {
                                contentType = "HTML",
                                content = body
                            },
                            toRecipients = new[] { new { emailAddress = new { address = hlbemailrequester.Value.Trim() } } },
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
        //    sqlcomm.CommandText = "sp_IT_STOCK_Attachment_RequestAccessYunas";
        //    sqlcomm.CommandType = CommandType.StoredProcedure;
        //    sqlcomm.Parameters.AddWithValue("@ticket_no", hlbticketno.Value.Trim());

        //    sqlcomm.Connection = Con;
        //    DataTable dtb = new DataTable();
        //    SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

        //    sda.Fill(dtb);
        //    ApproveYunasSystem.ProcessingMode = ProcessingMode.Local;
        //    ApproveYunasSystem.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormApprovalRequestAccessYunas.rdlc");
        //    ApproveYunasSystem.LocalReport.DataSources.Clear();
        //    ApproveYunasSystem.LocalReport.DataSources.Add(new ReportDataSource("DataSetApprovalRequestAccessYunas", dtb));
        //    ApproveYunasSystem.LocalReport.Refresh();

        //    string FileName = "Request_Access_" + hlbticketno.Value + ".pdf";
        //    string extension;
        //    string encoding;
        //    string mimeType;
        //    string[] streams;
        //    Warning[] warnings;
        //    Byte[] mybytes = ApproveYunasSystem.LocalReport.Render("PDF", null,
        //                  out extension, out encoding,
        //                  out mimeType, out streams, out warnings);
        //    using (FileStream fs = File.Create(Server.MapPath("~/Prints/" + FileName)))
        //    {
        //        fs.Write(mybytes, 0, mybytes.Length);
        //    }
        //    using (MailMessage mm = new MailMessage(_SMTPHost, hlbemailrequester.Value.Trim()))
        //    {
        //        mm.CC.Add(new MailAddress("ylid.ml.it@id.yusen-logistics.com"));
        //        mm.Subject = "REQUEST ACCESS : " + hlbticketno.Value;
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
        //    (hlbnamerequester.Value, hlbticketno.Value, hlbnameyunassystem.Value, hlbrequestdate.Value, hlbnote.Value);
        //    this.SendHtmlFormattedEmail("widhitech@gmail.com", "New article published!", body);

        //}

        //protected void SendEmail()
        //{
        //    string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
        //    SqlConnection Con = new SqlConnection(path);
        //    Con.Open();
        //    SqlCommand sqlcomm = new SqlCommand();
        //    sqlcomm.CommandText = "sp_IT_STOCK_Attachment_RequestAccessYunas";
        //    sqlcomm.CommandType = CommandType.StoredProcedure;
        //    sqlcomm.Parameters.AddWithValue("@ticket_no", hlbticketno.Value.Trim());

        //    sqlcomm.Connection = Con;
        //    DataTable dtb = new DataTable();
        //    SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

        //    sda.Fill(dtb);
        //    ApproveYunasSystem.ProcessingMode = ProcessingMode.Local;
        //    ApproveYunasSystem.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormApprovalRequestAccessYunas.rdlc");
        //    ApproveYunasSystem.LocalReport.DataSources.Clear();
        //    ApproveYunasSystem.LocalReport.DataSources.Add(new ReportDataSource("DataSetApprovalRequestAccessYunas", dtb));
        //    ApproveYunasSystem.LocalReport.Refresh();

        //    string FileName = "Request_Access_" + hlbticketno.Value + ".pdf";
        //    string extension;
        //    string encoding;
        //    string mimeType;
        //    string[] streams;
        //    Warning[] warnings;
        //    Byte[] mybytes = ApproveYunasSystem.LocalReport.Render("PDF", null,
        //                    out extension, out encoding,
        //                    out mimeType, out streams, out warnings);
        //    using (FileStream fs = File.Create(Server.MapPath("~/Prints/" + FileName)))
        //    {
        //        fs.Write(mybytes, 0, mybytes.Length);
        //    }
        //    using (MailMessage mm = new MailMessage("noreply.ylid@id.yusen-logistics.com", hlbemailrequester.Value))
        //    {

        //        mm.CC.Add(new MailAddress("ylid.ml.it@id.yusen-logistics.com"));
        //        mm.Subject = "REQUEST ACCESS : " + hlbticketno.Value;
        //        mm.Body = "<hr />" + "***This is a system generated email and you don’t need to reply this email***" + "<hr />"
        //             + "<br />" + "Dear" + "&nbsp;" + hlbnamerequester.Value + "," +
        //             "<br /><br />" + "Your Request Form for Yunas System is has been " +
        //             "&nbsp;" + "APPROVE" + "," + "&nbsp;" + "please check on system." +
        //             "<br />" + "Click below URL : <a href='http://172.19.160.4:8686/it-admin-system/Login.aspx'>Link to YLID IT Admin System</a>" +
        //              "<br /><br />" + "Detail Request Form :" +
        //             "<br />" + "Ticket No.: " + hlbticketno.Value +
        //             "<br />" + "Request Date: " + hlbrequestdate.Value +
        //             "<br />" + "System Owner By: " + hlbnamesystemowner.Value +
        //              "<br /><br />" + "**to the System Owner/IT Team, Please immediately process the request."
        //              + "<br />" + "Best Regards," + "<br /><br />" + "IT Dept"
        //              + "<br /><br />" + "PT Yusen Logistics Indonesia"
        //              + "<br />" + "Temas Building, Lantai 3A"
        //              + "<br />" + "Jln. Yos Sudarso, Kav. 33, Sunter Jaya"
        //              + "<br />" + "Jakarta Utara, DKI Jakarta, 14350, Indonesia";

        //        mm.Attachments.Add(new Attachment(Server.MapPath("~/Prints/" + FileName)));
        //        mm.IsBodyHtml = true;
        //        SmtpClient smtp = new SmtpClient();
        //        smtp.Host = "smtp.office365.com";
        //        NetworkCredential credential = new NetworkCredential();
        //        credential.UserName = "noreply.ylid@nykgroup.com";
        //        credential.Password = "WW62E3Zu";
        //        smtp.UseDefaultCredentials = true;
        //        smtp.Credentials = credential;
        //        smtp.Port = 587;
        //        smtp.EnableSsl = true;
        //        smtp.Send(mm);

        //    }
        //    File.Delete(Server.MapPath("~/Prints/" + FileName));

        //}

        protected async void TableRequestAccesYunas_SelectedIndexChanged(object sender, EventArgs e)
        {
            hlbticketno.Value = TableRequestAccesYunas.SelectedRow.Cells[1].Text.ToString();
            hlbemailrequester.Value = TableRequestAccesYunas.SelectedRow.Cells[19].Text.ToString();
            hlbnamerequester.Value = TableRequestAccesYunas.SelectedRow.Cells[2].Text.ToString();
            hlbrequestdate.Value = TableRequestAccesYunas.SelectedRow.Cells[6].Text.ToString();
            hlbnamesystemowner.Value = TableRequestAccesYunas.SelectedRow.Cells[4].Text.ToString();
            hlbnameyunassystem.Value = TableRequestAccesYunas.SelectedRow.Cells[5].Text.ToString();
            hlbnote.Value = TableRequestAccesYunas.SelectedRow.Cells[10].Text.ToString();
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_RequestAccess";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "SaveApproveYunas");
            sqlcomm.Parameters.AddWithValue("@ticket_no", hlbticketno.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@status_request", "On Process");
            sqlcomm.ExecuteNonQuery();
            await SendEmail();
            Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
        }

        protected void Unnamed_Click(object sender, EventArgs e)
        {

        }

        protected void TableApproved_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }

        protected void TableApproved_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableApproved_SelectedIndexChanged(object sender, EventArgs e)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Attachment_ExecutionRequestAccess";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Parameters.AddWithValue("@ticket_no", TableApproved.SelectedRow.Cells[1].Text);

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


            ReportViewerRequestAccess.ProcessingMode = ProcessingMode.Local;
            ReportViewerRequestAccess.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormRequestAccessExecutionFinish.rdlc");
            ReportViewerRequestAccess.LocalReport.DataSources.Clear();
            ReportViewerRequestAccess.LocalReport.DataSources.Add(new ReportDataSource("DataSetReqUserAccessExecutionFinish", dtb));
            ReportViewerRequestAccess.LocalReport.Refresh();

            string FileName = "Request_Access_" + TableApproved.SelectedRow.Cells[1].Text + ".pdf";
            string extension;
            string encoding;
            string mimeType;
            string[] streams;
            Warning[] warnings;
            Byte[] mybytes = ReportViewerRequestAccess.LocalReport.Render("PDF", null,
                            out extension, out encoding,
                            out mimeType, out streams, out warnings);
            Response.Buffer = true;
            Response.Clear();
            Response.ContentType = mimeType;
            Response.AddHeader("content-disposition", "attachment; filename=" + FileName);
            Response.BinaryWrite(mybytes); // create the file
            Response.Flush();
        }
    }
}