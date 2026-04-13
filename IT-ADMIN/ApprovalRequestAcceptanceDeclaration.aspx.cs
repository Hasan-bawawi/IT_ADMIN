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
    public partial class ApprovalRequestAcceptanceDeclaration : System.Web.UI.Page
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

            BindDataTableRequestAcceptanceDeclaration();
            BindDataTableListRequestAcceptanceDeclarationApproved();
            
            hlbNIKApprover.Value = Session["nik"].ToString();

            if (!Page.IsPostBack)
            {
                BindDataTableRequestAcceptanceDeclaration();
                BindDataTableListRequestAcceptanceDeclarationApproved();
                hlbNIKApprover.Value = Session["nik"].ToString();


            }
        }

        protected void BindDataTableRequestAcceptanceDeclaration()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_RequestAcceptanceDeclaration";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewToUser");
            sqlcomm.Parameters.AddWithValue("@nik_acknowledged", hlbNIKApprover.Value);
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableApprovalAcceptance.DataSource = dtb;
            TableApprovalAcceptance.DataBind();

            TableApprovalAcceptance.UseAccessibleHeader = true;
            TableApprovalAcceptance.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();


        }

        protected void BindDataTableListRequestAcceptanceDeclarationApproved()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_RequestAcceptanceDeclaration";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewApproved");  
            sqlcomm.Parameters.AddWithValue("@nik_acknowledged", hlbNIKApprover.Value);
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

        protected void TableApprovalAcceptance_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableApprovalAcceptance_SelectedIndexChanged(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlApproveRequestAcceptance').modal();", true);
            txtFormNo.Value = TableApprovalAcceptance.SelectedRow.Cells[1].Text.ToString();
            txtRequester.Value = TableApprovalAcceptance.SelectedRow.Cells[4].Text.ToString();
            txtNamaBarang.Value = TableApprovalAcceptance.SelectedRow.Cells[10].Text.ToString();
            txtCompName.Value = TableApprovalAcceptance.SelectedRow.Cells[9].Text.ToString();
            txtApprover.Value = TableApprovalAcceptance.SelectedRow.Cells[6].Text.ToString();
            txtReqDate.Value = TableApprovalAcceptance.SelectedRow.Cells[2].Text.ToString();
            txtSupportIT.Value = TableApprovalAcceptance.SelectedRow.Cells[8].Text.ToString();
            lblEmailItSupport.Text = TableApprovalAcceptance.SelectedRow.Cells[23].Text.ToString();
            lblEmailRequester.Text = TableApprovalAcceptance.SelectedRow.Cells[24].Text.ToString();

            int a;
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            string query = "select Max(Cast(id as Int)) from ApprovalAcceptanceDeclaration";
            SqlCommand cmd = new SqlCommand(query, Con);
            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                string val = dr[0].ToString();
                if (val == "")
                {
                    txtNoApp.Value = "ACDEC-01";
                }
                else
                {
                    a = Convert.ToInt32(dr[0].ToString());
                    a = a + 1;
                    txtNoApp.Value = "ACDEC-0" + a.ToString();

                }
            }
        }

        private string PopulateBody(string UserReceived, string formno, string reqdate, string item, string Acknowledgedby, string GivenBy, string status)
        {

            string body = string.Empty;
            using (StreamReader reader = new StreamReader(Server.MapPath("~/EmailTempleteApprovalRequestAcceptance.html")))
            {
                body = reader.ReadToEnd();
            }
            body = body.Replace("{UserReceived}", UserReceived);
            body = body.Replace("{FormNo}", formno);
            body = body.Replace("{ReceivedDate}", reqdate);
            body = body.Replace("{ItemName}", item);
            body = body.Replace("{Acknowledgedby}", Acknowledgedby);
            body = body.Replace("{GivenBy}", GivenBy);
            body = body.Replace("{STATUS}", status);
            return body;
        }

        private async Task SendEmail()
        {
            string body = this.PopulateBody
            (txtRequester.Value, txtFormNo.Value, txtReqDate.Value, txtNamaBarang.Value, txtApprover.Value, txtSupportIT.Value, ddlApproval.SelectedItem.Text.ToString());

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
                    ApproveRequestAcceptanceDeclaration.ProcessingMode = ProcessingMode.Local;
                    ApproveRequestAcceptanceDeclaration.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormApprovalAcceptanceDeclaration.rdlc");
                    ApproveRequestAcceptanceDeclaration.LocalReport.DataSources.Clear();
                    ApproveRequestAcceptanceDeclaration.LocalReport.DataSources.Add(new ReportDataSource("DataSetApprovalAcceptanceDeclaration", dtb));
                    ApproveRequestAcceptanceDeclaration.LocalReport.Refresh();

                    string FileName = "Request_Acceptance_" + txtFormNo.Value + ".pdf";
                    string extension;
                    string encoding;
                    string mimeType;
                    string[] streams;
                    Warning[] warnings;
                    Byte[] mybytes = ApproveRequestAcceptanceDeclaration.LocalReport.Render("PDF", null,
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
                            toRecipients = new[] { new { emailAddress = new { address = lblEmailItSupport.Text.Trim() } } },
                            ccRecipients = new[] { new { emailAddress = new { address = lblEmailRequester.Text } }, new { emailAddress = new { address = "ylid.ml.it@id.yusen-logistics.com" } } },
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
        //    sqlcomm.CommandText = "sp_IT_STOCK_Attachment_ApprovalRequestAcceptanceDeclaration";
        //    sqlcomm.CommandType = CommandType.StoredProcedure;
        //    sqlcomm.Parameters.AddWithValue("@form_no", txtFormNo.Value.Trim());

        //    sqlcomm.Connection = Con;
        //    DataTable dtb = new DataTable();
        //    SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

        //    sda.Fill(dtb);
        //    ApproveRequestAcceptanceDeclaration.ProcessingMode = ProcessingMode.Local;
        //    ApproveRequestAcceptanceDeclaration.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormApprovalAcceptanceDeclaration.rdlc");
        //    ApproveRequestAcceptanceDeclaration.LocalReport.DataSources.Clear();
        //    ApproveRequestAcceptanceDeclaration.LocalReport.DataSources.Add(new ReportDataSource("DataSetApprovalAcceptanceDeclaration", dtb));
        //    ApproveRequestAcceptanceDeclaration.LocalReport.Refresh();

        //    string FileName = "Request_Acceptance_" + txtFormNo.Value + ".pdf";
        //    string extension;
        //    string encoding;
        //    string mimeType;
        //    string[] streams;
        //    Warning[] warnings;
        //    Byte[] mybytes = ApproveRequestAcceptanceDeclaration.LocalReport.Render("PDF", null,
        //                  out extension, out encoding,
        //                  out mimeType, out streams, out warnings);
        //    using (FileStream fs = File.Create(Server.MapPath("~/Prints/" + FileName)))
        //    {
        //        fs.Write(mybytes, 0, mybytes.Length);
        //    }
        //    using (MailMessage mm = new MailMessage(_SMTPHost, lblEmailItSupport.Text.Trim()))
        //    {
        //        mm.CC.Add(new MailAddress("ylid.ml.it@id.yusen-logistics.com"));
        //        mm.CC.Add(new MailAddress(lblEmailRequester.Text.Trim()));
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
        //    (txtRequester.Value, txtFormNo.Value, txtReqDate.Value, txtNamaBarang.Value, txtApprover.Value, txtSupportIT.Value, ddlApproval.SelectedItem.Text.ToString());
        //    this.SendHtmlFormattedEmail("widhitech@gmail.com", "New article published!", body);

        //}

        protected async void btnSave_Click(object sender, EventArgs e)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_RequestAcceptanceDeclaration";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "SaveApproval");
            sqlcomm.Parameters.AddWithValue("@id", Convert.ToInt32(hlbID.Value == "" ? "0" : hlbID.Value));
            sqlcomm.Parameters.AddWithValue("@kode_aprove", txtNoApp.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@form_no", txtFormNo.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@status_approve", ddlApproval.SelectedItem.Text.ToString());
            sqlcomm.Parameters.AddWithValue("@tgl_approve", txtAppDate.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@status", "Complete");


            sqlcomm.ExecuteNonQuery();
            await SendEmail();
            Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
            BindDataTableRequestAcceptanceDeclaration();
        }

        protected void ddlApproval_SelectedIndexChanged(object sender, EventArgs e)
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
            sqlcomm.CommandText = "sp_IT_STOCK_Attachment_ApprovalRequestAcceptanceDeclaration";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Parameters.AddWithValue("@form_no", TableApproved.SelectedRow.Cells[1].Text);

            sqlcomm.Connection = Con;
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ReportViewerAcceptanceDeclaration.ProcessingMode = ProcessingMode.Local;
            ReportViewerAcceptanceDeclaration.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormApprovalAcceptanceDeclaration.rdlc");
            ReportViewerAcceptanceDeclaration.LocalReport.DataSources.Clear();
            ReportViewerAcceptanceDeclaration.LocalReport.DataSources.Add(new ReportDataSource("DataSetApprovalAcceptanceDeclaration", dtb));
            ReportViewerAcceptanceDeclaration.LocalReport.Refresh();

            string FileName = "Request_Acceptance_" + TableApproved.SelectedRow.Cells[1].Text + ".pdf";
            string extension;
            string encoding;
            string mimeType;
            string[] streams;
            Warning[] warnings;
            Byte[] mybytes = ReportViewerAcceptanceDeclaration.LocalReport.Render("PDF", null,
                          out extension, out encoding,
                          out mimeType, out streams, out warnings);
            //using (FileStream fs = File.Create(Server.MapPath("~/Prints/" + FileName)))
            //{
            //    fs.Write(mybytes, 0, mybytes.Length);
            //}
            Response.Buffer = true;
            Response.Clear();
            Response.ContentType = mimeType;
            Response.AddHeader("content-disposition", "attachment; filename=" + FileName);
            Response.BinaryWrite(mybytes); // create the file
            Response.Flush();
        }
    }
}