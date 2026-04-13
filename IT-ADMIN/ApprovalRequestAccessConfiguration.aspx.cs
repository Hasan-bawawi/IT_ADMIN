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
    public partial class ApprovalRequestAccessConfiguration : System.Web.UI.Page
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
            hblNIK.Value = Session["nik"].ToString();
            //lblEmail.Text = Session["email_karyawan"].ToString();
            GetDataTableAccessConfigNeedApprove();

            if (!Page.IsPostBack)
            {
                GetDataTableAccessConfigNeedApprove();
                hblNIK.Value = Session["nik"].ToString();
                lblEmail.Text = Session["email_karyawan"].ToString();

            }
        }

        protected void GetDataTableAccessConfigNeedApprove()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_RequestAccessConfiguration";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewNeedApprove");
            sqlcomm.Parameters.AddWithValue("@nik_approver", hblNIK.Value.Trim());
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableApprovalAccessConfiguration.DataSource = dtb;
            TableApprovalAccessConfiguration.DataBind();
            TableApprovalAccessConfiguration.UseAccessibleHeader = true;
            TableApprovalAccessConfiguration.HeaderRow.TableSection = TableRowSection.TableHeader;
            Con.Close();


        }

        protected void TableApprovalAccessConfiguration_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableApprovalAccessConfiguration_SelectedIndexChanged(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlApproveAccessConfig').modal();", true);
            txtReqDate.Value = TableApprovalAccessConfiguration.SelectedRow.Cells[2].Text.ToString();
            txtTicketNo.Value = TableApprovalAccessConfiguration.SelectedRow.Cells[1].Text.ToString();
            txtFinishPlanDate.Value = TableApprovalAccessConfiguration.SelectedRow.Cells[3].Text.ToString();
            txtRequester.Value = TableApprovalAccessConfiguration.SelectedRow.Cells[4].Text.ToString();
            txtApproveBy.Value = TableApprovalAccessConfiguration.SelectedRow.Cells[6].Text.ToString();
            txtDeviceType.Value = TableApprovalAccessConfiguration.SelectedRow.Cells[7].Text.ToString();
            txtDetailDevice.Value = TableApprovalAccessConfiguration.SelectedRow.Cells[8].Text.ToString();
            txtLocation.Value = TableApprovalAccessConfiguration.SelectedRow.Cells[11].Text.ToString();
            txtDescription.Value = TableApprovalAccessConfiguration.SelectedRow.Cells[9].Text.ToString();
            txtRemaks.Value = TableApprovalAccessConfiguration.SelectedRow.Cells[10].Text.ToString();
            hblEmail.Value = TableApprovalAccessConfiguration.SelectedRow.Cells[5].Text.ToString();

            int a;
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            string query = "select Max(Cast(id as Int)) from ApprovalRequestAccessConfiguration";
            SqlCommand cmd = new SqlCommand(query, Con);
            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                string val = dr[0].ToString();
                if (val == "")
                {
                    txtAppNo.Value = "APPCONFIG-01";
                }
                else
                {
                    a = Convert.ToInt32(dr[0].ToString());
                    a = a + 1;
                    txtAppNo.Value = "APPCONFIG-0" + a.ToString();

                }
            }
        }

        protected void ddlApproval_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private string PopulateBody(string reqby, string reqno, string approver, string reqdate, string net_device, string det_device, string description, string appdate, string stat)
        {

            string body = string.Empty;
            using (StreamReader reader = new StreamReader(Server.MapPath("~/EmailTemplateRequestAccessConfigurationDone.html")))
            {
                body = reader.ReadToEnd();
            }
            body = body.Replace("{REQUESTER}", reqby);
            body = body.Replace("{STATUS}", stat);
            body = body.Replace("{APPROVE_DATE}", appdate);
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
            (txtRequester.Value, txtTicketNo.Value, txtApproveBy.Value, txtReqDate.Value, txtDeviceType.Value, txtDetailDevice.Value, txtDescription.Value, txtAppDate.Value, ddlApproval.SelectedItem.Text.ToString());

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
                    sqlcomm.CommandText = "sp_IT_STOCK_Attachment_ApprovalRequestAccessConfiguration";
                    sqlcomm.CommandType = CommandType.StoredProcedure;
                    sqlcomm.Parameters.AddWithValue("@ticket_no", txtTicketNo.Value.Trim());

                    sqlcomm.Connection = Con;
                    DataTable dtb = new DataTable();
                    SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

                    sda.Fill(dtb);
                    ApproveAccessConfiguration.ProcessingMode = ProcessingMode.Local;
                    ApproveAccessConfiguration.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormApprovalRequestAccessConfiguration.rdlc");
                    ApproveAccessConfiguration.LocalReport.DataSources.Clear();
                    ApproveAccessConfiguration.LocalReport.DataSources.Add(new ReportDataSource("DataSetApprovalRequestAccessConfiguration", dtb));
                    ApproveAccessConfiguration.LocalReport.Refresh();

                    string FileName = "Form_Access_Configuration_" + txtTicketNo.Value + ".pdf";
                    string extension;
                    string encoding;
                    string mimeType;
                    string[] streams;
                    Warning[] warnings;
                    Byte[] mybytes = ApproveAccessConfiguration.LocalReport.Render("PDF", null,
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
                            toRecipients = new[] { new { emailAddress = new { address = hblEmail.Value.Trim() } } },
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
        //    sqlcomm.CommandText = "sp_IT_STOCK_Attachment_ApprovalRequestAccessConfiguration";
        //    sqlcomm.CommandType = CommandType.StoredProcedure;
        //    sqlcomm.Parameters.AddWithValue("@ticket_no", txtTicketNo.Value.Trim());

        //    sqlcomm.Connection = Con;
        //    DataTable dtb = new DataTable();
        //    SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

        //    sda.Fill(dtb);
        //    ApproveAccessConfiguration.ProcessingMode = ProcessingMode.Local;
        //    ApproveAccessConfiguration.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormApprovalRequestAccessConfiguration.rdlc");
        //    ApproveAccessConfiguration.LocalReport.DataSources.Clear();
        //    ApproveAccessConfiguration.LocalReport.DataSources.Add(new ReportDataSource("DataSetApprovalRequestAccessConfiguration", dtb));
        //    ApproveAccessConfiguration.LocalReport.Refresh();

        //    string FileName = "Form_Access_Configuration_" + txtTicketNo.Value + ".pdf";
        //    string extension;
        //    string encoding;
        //    string mimeType;
        //    string[] streams;
        //    Warning[] warnings;
        //    Byte[] mybytes = ApproveAccessConfiguration.LocalReport.Render("PDF", null,
        //                  out extension, out encoding,
        //                  out mimeType, out streams, out warnings);
        //    using (FileStream fs = File.Create(Server.MapPath("~/Prints/" + FileName)))
        //    {
        //        fs.Write(mybytes, 0, mybytes.Length);
        //    }

        //    using (MailMessage mm = new MailMessage(_SMTPHost, hblEmail.Value))
        //    {
        //        mm.CC.Add(new MailAddress("dudi.setiadi@id.yusen-logistics.com"));
        //        mm.CC.Add(new MailAddress("ylid.ml.it@id.yusen-logistics.com"));
        //        mm.Subject = "FORM ACCESS CONFIGURATION : " + txtTicketNo.Value;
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
        //    (txtRequester.Value, txtTicketNo.Value, txtApproveBy.Value, txtReqDate.Value, txtDeviceType.Value, txtDetailDevice.Value, txtDescription.Value, txtAppDate.Value,ddlApproval.SelectedItem.Text.ToString());
        //    this.SendHtmlFormattedEmail("widhitech@gmail.com", "New article published!", body);

        //}

        protected async void btnSave_Click(object sender, EventArgs e)
        {
            if (ddlApproval.SelectedItem.Text.ToString() == "Select Approval" || txtAppDate.Value == "")
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "CheckApproval();", true);
            }
            else if (ddlApproval.SelectedItem.Text.ToString() == "REJECT")
            {
                string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                SqlConnection Con = new SqlConnection(path);
                Con.Open();
                SqlCommand sqlcomm = new SqlCommand();
                sqlcomm.CommandText = "sp_IT_STOCK_RequestAccessConfiguration";
                sqlcomm.CommandType = CommandType.StoredProcedure;
                sqlcomm.Connection = Con;
                sqlcomm.Parameters.AddWithValue("@StatementType", "SaveApproval");
                sqlcomm.Parameters.AddWithValue("@id", Convert.ToInt32(hlbID.Value == "" ? "0" : hlbID.Value));
                sqlcomm.Parameters.AddWithValue("@kode_approve", txtAppNo.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@ticket_no", txtTicketNo.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@status_approve", ddlApproval.SelectedItem.Text.ToString());
                sqlcomm.Parameters.AddWithValue("@tgl_approve", txtAppDate.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@status_config", "REJECT/CANCEL");

                sqlcomm.ExecuteNonQuery();

                await SendEmail();
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
                GetDataTableAccessConfigNeedApprove();
            }
            else
            {
                string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                SqlConnection Con = new SqlConnection(path);
                Con.Open();
                SqlCommand sqlcomm = new SqlCommand();
                sqlcomm.CommandText = "sp_IT_STOCK_RequestAccessConfiguration";
                sqlcomm.CommandType = CommandType.StoredProcedure;
                sqlcomm.Connection = Con;
                sqlcomm.Parameters.AddWithValue("@StatementType", "SaveApproval");
                sqlcomm.Parameters.AddWithValue("@id", Convert.ToInt32(hlbID.Value == "" ? "0" : hlbID.Value));
                sqlcomm.Parameters.AddWithValue("@kode_approve", txtAppNo.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@ticket_no", txtTicketNo.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@status_approve", ddlApproval.SelectedItem.Text.ToString());
                sqlcomm.Parameters.AddWithValue("@tgl_approve", txtAppDate.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@status_config", "On Process");

                sqlcomm.ExecuteNonQuery();
               
                await SendEmail();
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
                GetDataTableAccessConfigNeedApprove();
            }
        }
    }
}