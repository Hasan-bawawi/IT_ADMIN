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
    public partial class approval_requisition_form : System.Web.UI.Page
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
            lblEmail.Text = Session["email_karyawan"].ToString();

            if (!Page.IsPostBack && hblNIK.Value== /*"880123"*/ "890141" /*"891277"*/)
            {
                divAll.Visible = true;
                divITManager.Visible = true;
                divGM.Visible = false;
                GetDataTablePurchaseITManager();
                GetDataTablePurchase();
            }
            else if (!Page.IsPostBack && hblNIK.Value == "890725")
            {
                divAll.Visible = true;
                divITManager.Visible = false;
                divGM.Visible = false;
                GetDataTablePurchase();
            }
            else if (!Page.IsPostBack && hblNIK.Value == "890556" )
            {
                divAll.Visible = false;
                divITManager.Visible = false;
                divGM.Visible = true;
                GetDataTablePurchaseGM();
            }
            else
            {
                divAll.Visible = false;
                divITManager.Visible = false;
                divGM.Visible = false;
            }
        }

        protected void GetDataTablePurchase()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Purchase";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "Approval_ViewNeedApprove");
            sqlcomm.Parameters.AddWithValue("@nik_approver", hblNIK.Value.Trim());
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableApprovalPurchase.DataSource = dtb;
            TableApprovalPurchase.DataBind();
            TableApprovalPurchase.UseAccessibleHeader = true;
            TableApprovalPurchase.HeaderRow.TableSection = TableRowSection.TableHeader;
            Con.Close();


        }

        protected void GetDataTablePurchaseITManager()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Purchase";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "Approval_ViewNeedApproveITManagerFromSUB");
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableApprovalManagerPurchase.DataSource = dtb;
            TableApprovalManagerPurchase.DataBind();
            TableApprovalManagerPurchase.UseAccessibleHeader = true;
            TableApprovalManagerPurchase.HeaderRow.TableSection = TableRowSection.TableHeader;
            Con.Close();


        }

        protected void GetDataTablePurchaseGM()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Purchase";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "Approval_ViewNeedApproveGM");
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableApprovalGMPurchase.DataSource = dtb;
            TableApprovalGMPurchase.DataBind();
            TableApprovalGMPurchase.UseAccessibleHeader = true;
            TableApprovalGMPurchase.HeaderRow.TableSection = TableRowSection.TableHeader;
            Con.Close();

        }

        protected void ddlApproval_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }

        protected void TableApprovalPurchase_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableApprovalPurchase_SelectedIndexChanged(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlApprovePurchase').modal();", true);

            if (hblNIK.Value == "880123" /*"890141"*/ /*"891277"*/)
            {
                divAll.Visible = true;
                divITManager.Visible = true;
                divGM.Visible = false;
                GetDataTablePurchaseITManager();
                GetDataTablePurchase();
            }
            else if (hblNIK.Value == "890725")
            {
                divAll.Visible = true;
                divITManager.Visible = false;
                divGM.Visible = false;
                GetDataTablePurchase();
            }
            else if ( hblNIK.Value == "890556")
            {
                divAll.Visible = false;
                divITManager.Visible = false;
                divGM.Visible = true;
                GetDataTablePurchaseGM();
            }
            else
            {
                divAll.Visible = false;
                divITManager.Visible = false;
                divGM.Visible = false;
            }



            btnSubmit.Visible = false;
            btnSave.Visible = true;
            btnSaveGM.Visible = false;
            txtNota.Value = TableApprovalPurchase.SelectedRow.Cells[1].Text.ToString();
            txtApprover.Value = TableApprovalPurchase.SelectedRow.Cells[15].Text.ToString();
            txtReqDate.Value = TableApprovalPurchase.SelectedRow.Cells[9].Text.ToString();
            hblEmail.Value = TableApprovalPurchase.SelectedRow.Cells[16].Text.ToString();
            hlbRequester.Value = TableApprovalPurchase.SelectedRow.Cells[3].Text.ToString();
            int a;
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            string query = "select Max(Cast(id as Int)) from Approval";
            SqlCommand cmd = new SqlCommand(query, Con);
            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                string val = dr[0].ToString();
                if (val == "")
                {
                    txtNoApp.Value = "APPR-01";
                }
                else
                {
                    a = Convert.ToInt32(dr[0].ToString());
                    a = a + 1;
                    txtNoApp.Value = "APPR-0" + a.ToString();

                }
            }
        }

        private string PopulateBody(string reqby, string reqno, string approver, string reqdate, string status, string appdate)
        {

            string body = string.Empty;
            using (StreamReader reader = new StreamReader(Server.MapPath("~/EmailTempleteApprovalRequestPurchase.html")))
            {
                body = reader.ReadToEnd();
            }
            body = body.Replace("{REQUESTER}", reqby);
            //body = body.Replace("{Section}", section);
            //body = body.Replace("{Tittle}", tittle);
            //body = body.Replace("{Branch}", branch);
            body = body.Replace("{ReqNo}", reqno);
            body = body.Replace("{APPROVER}", approver);
            body = body.Replace("{ReqDate}", reqdate);
            body = body.Replace("{AppDate}", appdate);
            body = body.Replace("{STATUS}", status);
            return body;
        }

        private async Task SendEmail()
        {
            string body = this.PopulateBody
            (hlbRequester.Value, txtNota.Value, txtApprover.Value, txtReqDate.Value, ddlApproval.SelectedItem.Text.ToString() + " (IT MANAGER)", txtAppDate.Value);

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
                    sqlcomm.CommandText = "sp_IT_STOCK_Attachment_ApproveGMPurchase";
                    sqlcomm.CommandType = CommandType.StoredProcedure;
                    sqlcomm.Parameters.AddWithValue("@nota", txtNota.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@type", "MgrApprove");

                    sqlcomm.Connection = Con;
                    DataTable dtb = new DataTable();
                    SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

                    sda.Fill(dtb);
                    ApprovePurchase.ProcessingMode = ProcessingMode.Local;
                    ApprovePurchase.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormApproveMGR.rdlc");
                    ApprovePurchase.LocalReport.DataSources.Clear();
                    ApprovePurchase.LocalReport.DataSources.Add(new ReportDataSource("DataSetFullApprovalRequestPurchase", dtb));
                    ApprovePurchase.LocalReport.Refresh();

                    string FileName = "RequesitionForm_" + txtNota.Value + ".pdf";
                    string extension;
                    string encoding;
                    string mimeType;
                    string[] streams;
                    Warning[] warnings;
                    Byte[] mybytes = ApprovePurchase.LocalReport.Render("PDF", null,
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
                            subject = "REQUESITION FORM : " + txtNota.Value,
                            body = new
                            {
                                contentType = "HTML",
                                content = body
                            },
                            toRecipients = new[] { new { emailAddress = new { address = "anita.dewi@id.yusen-logistics.com" } } },
                            ccRecipients = new[] { new { emailAddress = new { address = "ylid.ml.it@id.yusen-logistics.com" } } },
                            //toRecipients = new[] { new { emailAddress = new { address = "widhi.kusuma@id.yusen-logistics.com" } } },
                            //ccRecipients = new[] { new { emailAddress = new { address = "widhi.kusuma@id.yusen-logistics.com" } } },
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
        //    sqlcomm.CommandText = "sp_IT_STOCK_Attachment_ApprovePurchase";
        //    sqlcomm.CommandType = CommandType.StoredProcedure;
        //    sqlcomm.Parameters.AddWithValue("@nota", txtNota.Value.Trim());

        //    sqlcomm.Connection = Con;
        //    DataTable dtb = new DataTable();
        //    SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

        //    sda.Fill(dtb);
        //    ApprovePurchase.ProcessingMode = ProcessingMode.Local;
        //    ApprovePurchase.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormApprovePurchase.rdlc");
        //    ApprovePurchase.LocalReport.DataSources.Clear();
        //    ApprovePurchase.LocalReport.DataSources.Add(new ReportDataSource("DataSetApprovalFormPurchase", dtb));
        //    ApprovePurchase.LocalReport.Refresh();

        //    string FileName = "RequesitionForm_" + txtNota.Value + ".pdf";
        //    string extension;
        //    string encoding;
        //    string mimeType;
        //    string[] streams;
        //    Warning[] warnings;
        //    Byte[] mybytes = ApprovePurchase.LocalReport.Render("PDF", null,
        //                  out extension, out encoding,
        //                  out mimeType, out streams, out warnings);
        //    using (FileStream fs = File.Create(Server.MapPath("~/Prints/" + FileName)))
        //    {
        //        fs.Write(mybytes, 0, mybytes.Length);
        //    }
        //    using (MailMessage mm = new MailMessage(_SMTPHost, "anita.dewi@id.yusen-logistics.com" /*"widhi.kusuma@id.yusen-logistics.com"*/))
        //    {
        //        mm.CC.Add(new MailAddress("ylid.ml.it@id.yusen-logistics.com"));
        //        mm.Subject = "REQUESITION FORM : " + txtNota.Value;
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
        //    (hlbRequester.Value, txtNota.Value, txtApprover.Value, txtReqDate.Value, ddlApproval.SelectedItem.Text.ToString() + " (IT MANAGER)", txtAppDate.Value);
        //    this.SendHtmlFormattedEmail("widhitech@gmail.com", "New article published!", body);

        //}

        private string PopulateBodyEmailToITManager(string reqby, string reqno, string approver, string reqdate, string status, string appdate)
        {

            string body = string.Empty;
            using (StreamReader reader = new StreamReader(Server.MapPath("~/EmailTempleteApprovalManagerRequestPurchase.html")))
            {
                body = reader.ReadToEnd();
            }
            body = body.Replace("{REQUESTER}", reqby);
            //body = body.Replace("{Section}", section);
            //body = body.Replace("{Tittle}", tittle);
            //body = body.Replace("{Branch}", branch);
            body = body.Replace("{ReqNo}", reqno);
            body = body.Replace("{APPROVER}", approver);
            body = body.Replace("{ReqDate}", reqdate);
            body = body.Replace("{AppDate}", appdate);
            body = body.Replace("{STATUS}", status);
            return body;
        }

        private async Task SendEmailToITManager()
        {
            string body = this.PopulateBodyEmailToITManager
            (hlbRequester.Value, txtNota.Value, txtApprover.Value, txtReqDate.Value, ddlApproval.SelectedItem.Text.ToString() + " (MANAGER)", txtAppDate.Value);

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
                    sqlcomm.CommandText = "sp_IT_STOCK_Attachment_ApproveManagerPurchase";
                    sqlcomm.CommandType = CommandType.StoredProcedure;
                    sqlcomm.Parameters.AddWithValue("@nota", txtNota.Value.Trim());

                    sqlcomm.Connection = Con;
                    DataTable dtb = new DataTable();
                    SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

                    sda.Fill(dtb);
                    ApprovePurchase.ProcessingMode = ProcessingMode.Local;
                    ApprovePurchase.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormApproveManagerPurchase.rdlc");
                    ApprovePurchase.LocalReport.DataSources.Clear();
                    ApprovePurchase.LocalReport.DataSources.Add(new ReportDataSource("DataSetApprovalManagerFormPurchase", dtb));
                    ApprovePurchase.LocalReport.Refresh();

                    string FileName = "RequesitionForm_" + txtNota.Value + ".pdf";
                    string extension;
                    string encoding;
                    string mimeType;
                    string[] streams;
                    Warning[] warnings;
                    Byte[] mybytes = ApprovePurchase.LocalReport.Render("PDF", null,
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
                            subject = "REQUESITION FORM : " + txtNota.Value,
                            body = new
                            {
                                contentType = "HTML",
                                content = body
                            },
                            toRecipients = new[] { new { emailAddress = new { address = "dudi.setiadi@id.yusen-logistics.com" } } },
                            //toRecipients = new[] { new { emailAddress = new { address = "ibnu.aldhila@id.yusen-logistics.com" } } },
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

        //private void SendHtmlFormattedEmailToITManager(string recepientEmail, string subject, string body)
        //{
        //    string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
        //    SqlConnection Con = new SqlConnection(path);
        //    Con.Open();
        //    SqlCommand sqlcomm = new SqlCommand();
        //    sqlcomm.CommandText = "sp_IT_STOCK_Attachment_ApproveManagerPurchase";
        //    sqlcomm.CommandType = CommandType.StoredProcedure;
        //    sqlcomm.Parameters.AddWithValue("@nota", txtNota.Value.Trim());

        //    sqlcomm.Connection = Con;
        //    DataTable dtb = new DataTable();
        //    SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

        //    sda.Fill(dtb);
        //    ApprovePurchase.ProcessingMode = ProcessingMode.Local;
        //    ApprovePurchase.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormApproveManagerPurchase.rdlc");
        //    ApprovePurchase.LocalReport.DataSources.Clear();
        //    ApprovePurchase.LocalReport.DataSources.Add(new ReportDataSource("DataSetApprovalManagerFormPurchase", dtb));
        //    ApprovePurchase.LocalReport.Refresh();

        //    string FileName = "RequesitionForm_" + txtNota.Value + ".pdf";
        //    string extension;
        //    string encoding;
        //    string mimeType;
        //    string[] streams;
        //    Warning[] warnings;
        //    Byte[] mybytes = ApprovePurchase.LocalReport.Render("PDF", null,
        //                  out extension, out encoding,
        //                  out mimeType, out streams, out warnings);
        //    using (FileStream fs = File.Create(Server.MapPath("~/Prints/" + FileName)))
        //    {
        //        fs.Write(mybytes, 0, mybytes.Length);
        //    }
        //    using (MailMessage mm = new MailMessage(_SMTPHost, "dudi.setiadi@id.yusen-logistics.com" /*"widhi.kusuma@id.yusen-logistics.com"*/))
        //    {
        //        mm.CC.Add(new MailAddress("ylid.ml.it@id.yusen-logistics.com"));
        //        mm.Subject = "REQUESITION FORM : " + txtNota.Value;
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

        //protected void SendEmailToITManager()
        //{

        //    string body = this.PopulateBodyEmailToITManager
        //    (hlbRequester.Value, txtNota.Value, txtApprover.Value, txtReqDate.Value, ddlApproval.SelectedItem.Text.ToString() + " (MANAGER)", txtAppDate.Value);
        //    this.SendHtmlFormattedEmailToITManager("widhitech@gmail.com", "New article published!", body);

        //}

        private string PopulateBodyEmailGM(string reqby, string reqno, string approver, string reqdate, string status, string appdate, string Statusapprve)
        {

            string body = string.Empty;
            using (StreamReader reader = new StreamReader(Server.MapPath("~/EmailTempleteFullApprovalRequestPurchase.html")))
            {
                body = reader.ReadToEnd();
            }
            body = body.Replace("{REQUESTER}", reqby);
            //body = body.Replace("{Section}", section);
            //body = body.Replace("{Tittle}", tittle);
            //body = body.Replace("{Branch}", branch);
            body = body.Replace("{ReqNo}", reqno);
            body = body.Replace("{APPROVER}", approver);
            body = body.Replace("{ReqDate}", reqdate);
            body = body.Replace("{AppDate}", appdate);
            body = body.Replace("{STATUS}", status);
            body = body.Replace("{STATUSAPPROVE}", Statusapprve);
            return body;
        }

        private async Task SendEmailGM()
        {
            string body = this.PopulateBodyEmailGM
            (hlbRequester.Value, txtNota.Value, txtApprover.Value, txtReqDate.Value, ddlApproval.SelectedItem.Text.ToString(), txtAppDate.Value, txtstatusApprv.Value);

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

                // Ambil status approval
                string statusApproval = txtstatusApprv.Value.ToString();

                // Default recipients
                var toRecipientsemail = new[]
                {
                    new { emailAddress = new { address = hblEmail.Value } }
                };

                var ccRecipientsemail = new List<object>
                {
                    new { emailAddress = new { address = "anita.dewi@id.yusen-logistics.com" } },
                    new { emailAddress = new { address = "ylid.ml.it@id.yusen-logistics.com" } }
                };

                // Jika status REJECT atau CANCEL, hapus Anita dari cc
                if (statusApproval == "REJECT" || statusApproval == "CANCEL")
                {
                    ccRecipientsemail = ccRecipientsemail
                        .Where(x => ((dynamic)x).emailAddress.address != "anita.dewi@id.yusen-logistics.com")
                        .ToList();
                }



                // Create HttpClient with Authorization Header
                using (var httpClient = new HttpClient())
                {
                    httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

                    // Read HTML content from file
                    string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                    SqlConnection Con = new SqlConnection(path);
                    Con.Open();
                    SqlCommand sqlcomm = new SqlCommand();
                    sqlcomm.CommandText = "sp_IT_STOCK_Attachment_ApproveGMPurchase";
                    sqlcomm.CommandType = CommandType.StoredProcedure;
                    sqlcomm.Parameters.AddWithValue("@nota", txtNota.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@type", txtstatusApprv.Value.Trim());

                    sqlcomm.Connection = Con;
                    DataTable dtb = new DataTable();
                    SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

                    sda.Fill(dtb);
                    ApprovePurchase.ProcessingMode = ProcessingMode.Local;
                    ApprovePurchase.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormFullApprovePurchase.rdlc");
                    ApprovePurchase.LocalReport.DataSources.Clear();
                    ApprovePurchase.LocalReport.DataSources.Add(new ReportDataSource("DataSetFullApprovalRequestPurchase", dtb));
                    ApprovePurchase.LocalReport.Refresh();

                    string FileName = "RequesitionForm_" + txtNota.Value + ".pdf";
                    string extension;
                    string encoding;
                    string mimeType;
                    string[] streams;
                    Warning[] warnings;
                    Byte[] mybytes = ApprovePurchase.LocalReport.Render("PDF", null,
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
                            subject = "REQUESITION FORM : " + txtNota.Value,
                            body = new
                            {
                                contentType = "HTML",
                                content = body
                            },

                           
                            toRecipients = /*new[] { new { emailAddress = new { address = hblEmail.Value } } }*/ toRecipientsemail,
                            ccRecipients = /*new[] { new { emailAddress = new { address = "anita.dewi@id.yusen-logistics.com" } }, new { emailAddress = new { address = "ylid.ml.it@id.yusen-logistics.com" } } }*/ ccRecipientsemail,
                            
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

        //private void SendHtmlFormattedEmailGM(string recepientEmail, string subject, string body)
        //{
        //    string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
        //    SqlConnection Con = new SqlConnection(path);
        //    Con.Open();
        //    SqlCommand sqlcomm = new SqlCommand();
        //    sqlcomm.CommandText = "sp_IT_STOCK_Attachment_ApproveGMPurchase";
        //    sqlcomm.CommandType = CommandType.StoredProcedure;
        //    sqlcomm.Parameters.AddWithValue("@nota", txtNota.Value.Trim());

        //    sqlcomm.Connection = Con;
        //    DataTable dtb = new DataTable();
        //    SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

        //    sda.Fill(dtb);
        //    ApprovePurchase.ProcessingMode = ProcessingMode.Local;
        //    ApprovePurchase.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormFullApprovePurchase.rdlc");
        //    ApprovePurchase.LocalReport.DataSources.Clear();
        //    ApprovePurchase.LocalReport.DataSources.Add(new ReportDataSource("DataSetFullApprovalRequestPurchase", dtb));
        //    ApprovePurchase.LocalReport.Refresh();

        //    string FileName = "RequesitionForm_" + txtNota.Value + ".pdf";
        //    string extension;
        //    string encoding;
        //    string mimeType;
        //    string[] streams;
        //    Warning[] warnings;
        //    Byte[] mybytes = ApprovePurchase.LocalReport.Render("PDF", null,
        //                  out extension, out encoding,
        //                  out mimeType, out streams, out warnings);
        //    using (FileStream fs = File.Create(Server.MapPath("~/Prints/" + FileName)))
        //    {
        //        fs.Write(mybytes, 0, mybytes.Length);
        //    }
        //    using (MailMessage mm = new MailMessage(_SMTPHost, hblEmail.Value /*"widhi.kusuma@id.yusen-logistics.com"*/))
        //    {
        //        mm.CC.Add(new MailAddress("ylid.ml.it@id.yusen-logistics.com"));
        //        mm.CC.Add(new MailAddress("anita.dewi@id.yusen-logistics.com"));
        //        mm.Subject = "REQUESITION FORM : " + txtNota.Value;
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

        //protected void SendEmailGM()
        //{

        //    string body = this.PopulateBodyEmailGM
        //    (hlbRequester.Value, txtNota.Value, txtApprover.Value, txtReqDate.Value, ddlApproval.SelectedItem.Text.ToString(), txtAppDate.Value);
        //    this.SendHtmlFormattedEmailGM("widhitech@gmail.com", "New article published!", body);

        //}

        private string PopulateBodyEmailToPurchasing(string reqby, string reqno, string approver, string reqdate, string status, string appdate)
        {

            string body = string.Empty;
            using (StreamReader reader = new StreamReader(Server.MapPath("~/EmailTempleteRequestCreatePurchaseOrder.html")))
            {
                body = reader.ReadToEnd();
            }
            body = body.Replace("{REQUESTER}", reqby);
            //body = body.Replace("{Section}", section);
            //body = body.Replace("{Tittle}", tittle);
            //body = body.Replace("{Branch}", branch);
            body = body.Replace("{ReqNo}", reqno);
            body = body.Replace("{APPROVER}", approver);
            body = body.Replace("{ReqDate}", reqdate);
            body = body.Replace("{AppDate}", appdate);
            body = body.Replace("{STATUS}", status);
            return body;
        }

        private async Task SendEmailToPurchasing()
        {
            string body = this.PopulateBodyEmailToPurchasing
            (hlbRequester.Value, txtNota.Value, txtApprover.Value, txtReqDate.Value, ddlApproval.SelectedItem.Text.ToString(), txtAppDate.Value);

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
                    sqlcomm.CommandText = "sp_IT_STOCK_Attachment_ApproveGMPurchase";
                    sqlcomm.CommandType = CommandType.StoredProcedure;
                    sqlcomm.Parameters.AddWithValue("@nota", txtNota.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@type", "APPROVEGM");

                    sqlcomm.Connection = Con;
                    DataTable dtb = new DataTable();
                    SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

                    sda.Fill(dtb);
                    ApprovePurchase.ProcessingMode = ProcessingMode.Local;
                    ApprovePurchase.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormFullApprovePurchase.rdlc");
                    ApprovePurchase.LocalReport.DataSources.Clear();
                    ApprovePurchase.LocalReport.DataSources.Add(new ReportDataSource("DataSetFullApprovalRequestPurchase", dtb));
                    ApprovePurchase.LocalReport.Refresh();

                    string FileName = "RequesitionForm_" + txtNota.Value + ".pdf";
                    string extension;
                    string encoding;
                    string mimeType;
                    string[] streams;
                    Warning[] warnings;
                    Byte[] mybytes = ApprovePurchase.LocalReport.Render("PDF", null,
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
                            subject = "REQUESITION FORM : " + txtNota.Value,
                            body = new
                            {
                                contentType = "HTML",
                                content = body
                            },
                            toRecipients = new[] { new { emailAddress = new { address = "sardi.evelina@id.yusen-logistics.com" /*"hasan.bawawi@id.yusen-logistics.com" */} } },
                            ccRecipients = new[] { new { emailAddress = new { address = hblEmail.Value } }, new { emailAddress = new { address = "rizal.syahputra@id.yusen-logistics.com" } }, new { emailAddress = new { address = "anita.dewi@id.yusen-logistics.com" } }, new { emailAddress = new { address = "ylid.ml.it@id.yusen-logistics.com" } } },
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

        //private void SendHtmlFormattedEmailToPurchasing(string recepientEmail, string subject, string body)
        //{
        //    string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
        //    SqlConnection Con = new SqlConnection(path);
        //    Con.Open();
        //    SqlCommand sqlcomm = new SqlCommand();
        //    sqlcomm.CommandText = "sp_IT_STOCK_Attachment_ApproveGMPurchase";
        //    sqlcomm.CommandType = CommandType.StoredProcedure;
        //    sqlcomm.Parameters.AddWithValue("@nota", txtNota.Value.Trim());

        //    sqlcomm.Connection = Con;
        //    DataTable dtb = new DataTable();
        //    SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

        //    sda.Fill(dtb);
        //    ApprovePurchase.ProcessingMode = ProcessingMode.Local;
        //    ApprovePurchase.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormFullApprovePurchase.rdlc");
        //    ApprovePurchase.LocalReport.DataSources.Clear();
        //    ApprovePurchase.LocalReport.DataSources.Add(new ReportDataSource("DataSetFullApprovalRequestPurchase", dtb));
        //    ApprovePurchase.LocalReport.Refresh();

        //    string FileName = "RequesitionForm_" + txtNota.Value + ".pdf";
        //    string extension;
        //    string encoding;
        //    string mimeType;
        //    string[] streams;
        //    Warning[] warnings;
        //    Byte[] mybytes = ApprovePurchase.LocalReport.Render("PDF", null,
        //                  out extension, out encoding,
        //                  out mimeType, out streams, out warnings);
        //    using (FileStream fs = File.Create(Server.MapPath("~/Prints/" + FileName)))
        //    {
        //        fs.Write(mybytes, 0, mybytes.Length);
        //    }
        //    using (MailMessage mm = new MailMessage(_SMTPHost, "sardi.evelina@id.yusen-logistics.com" /*"widhi.kusuma@id.yusen-logistics.com"*/))
        //    {
        //        mm.CC.Add(new MailAddress(hblEmail.Value));
        //        mm.CC.Add(new MailAddress("rizal.syahputra@id.yusen-logistics.com"));
        //        mm.CC.Add(new MailAddress("ylid.ml.it@id.yusen-logistics.com"));
        //        mm.CC.Add(new MailAddress("anita.dewi@id.yusen-logistics.com"));
        //        mm.Subject = "REQUESITION FORM : " + txtNota.Value;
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

                                //protected void SendEmailToPurchasing()
                                //{

                                //    string body = this.PopulateBodyEmailToPurchasing
                                //    (hlbRequester.Value, txtNota.Value, txtApprover.Value, txtReqDate.Value, ddlApproval.SelectedItem.Text.ToString(), txtAppDate.Value);
                                //    this.SendHtmlFormattedEmailToPurchasing("widhitech@gmail.com", "New article published!", body);

                                //}

        protected void ClearData()
        {
            txtNota.Value = "";
            txtAppDate.Value = "";
            txtReqDate.Value = "";
        }

        protected async void btnSave_Click(object sender, EventArgs e)
        {
            
            if (ddlApproval.SelectedItem.Text.ToString() == "Select Approval" || txtAppDate.Value == "")
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "CheckApproval();", true);
            }
            else
            {
                if (txtApprover.Value== "FX. TJ. CANTONO PARMADI")
                {
                    string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                    SqlConnection Con = new SqlConnection(path);
                    Con.Open();
                    SqlCommand sqlcomm = new SqlCommand();
                    sqlcomm.CommandText = "sp_IT_STOCK_Purchase";
                    sqlcomm.CommandType = CommandType.StoredProcedure;
                    sqlcomm.Connection = Con;
                    sqlcomm.Parameters.AddWithValue("@StatementType", "Approval_Save");
                    sqlcomm.Parameters.AddWithValue("@id", Convert.ToInt32(hlbID.Value == "" ? "0" : hlbID.Value));
                    sqlcomm.Parameters.AddWithValue("@kode_approve", txtNoApp.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@nota", txtNota.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@status", ddlApproval.SelectedItem.Text.ToString() + " (MANAGER)");
                    sqlcomm.Parameters.AddWithValue("@approve_date", txtAppDate.Value.Trim());

                    sqlcomm.ExecuteNonQuery();

                    if (ddlApproval.SelectedItem.Text.ToString() == "REJECT" || ddlApproval.SelectedItem.Text.ToString() == "CANCEL")
                    {   

                        txtstatusApprv.Value = ddlApproval.SelectedItem.Text.ToString();
                        await SendEmailGM();
                        Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncReject();", true);
                        GetDataTablePurchase();
                        //ClearData();
                        //Response.Redirect("ApprovalPurchase.aspx");
                    }
                    else
                    {
                        await SendEmailToITManager();
                        Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
                        GetDataTablePurchase();
                        //ClearData();
                        //Response.Redirect("ApprovalPurchase.aspx");
                    }
                    
                }
                else
                {
                    string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                    SqlConnection Con = new SqlConnection(path);
                    Con.Open();
                    SqlCommand sqlcomm = new SqlCommand();
                    sqlcomm.CommandText = "sp_IT_STOCK_Purchase";
                    sqlcomm.CommandType = CommandType.StoredProcedure;
                    sqlcomm.Connection = Con;
                    sqlcomm.Parameters.AddWithValue("@StatementType", "Approval_Save");
                    sqlcomm.Parameters.AddWithValue("@id", Convert.ToInt32(hlbID.Value == "" ? "0" : hlbID.Value));
                    sqlcomm.Parameters.AddWithValue("@kode_approve", txtNoApp.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@nota", txtNota.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@status", ddlApproval.SelectedItem.Text.ToString() + " (IT MANAGER)");
                    sqlcomm.Parameters.AddWithValue("@approve_date", txtAppDate.Value.Trim());

                    sqlcomm.ExecuteNonQuery();
                    if (ddlApproval.SelectedItem.Text.ToString() == "REJECT" || ddlApproval.SelectedItem.Text.ToString() == "CANCEL")
                    {
                        txtstatusApprv.Value = ddlApproval.SelectedItem.Text.ToString();
                        await SendEmailGM();
                        Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncReject();", true);
                        GetDataTablePurchase();
                        //ClearData();
                        //Response.Redirect("ApprovalPurchase.aspx");
                    }
                    else
                    {
                        await SendEmail();
                        Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
                        GetDataTablePurchase();
                        //ClearData();
                        //Response.Redirect("ApprovalPurchase.aspx");
                    }
                }
                
            }
            
            
        }

        protected void TableApprovalManagerPurchase_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableApprovalManagerPurchase_SelectedIndexChanged(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlApprovePurchase').modal();", true);
            btnSubmit.Visible = true;
            btnSave.Visible = false;
            btnSaveGM.Visible = false;
            txtNota.Value = TableApprovalManagerPurchase.SelectedRow.Cells[1].Text.ToString();
            txtApprover.Value = TableApprovalManagerPurchase.SelectedRow.Cells[15].Text.ToString();
            txtReqDate.Value = TableApprovalManagerPurchase.SelectedRow.Cells[9].Text.ToString();
            hblEmail.Value = TableApprovalManagerPurchase.SelectedRow.Cells[16].Text.ToString();
            hlbRequester.Value = TableApprovalManagerPurchase.SelectedRow.Cells[3].Text.ToString();
            int a;
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            string query = "select Max(Cast(id as Int)) from Approval";
            SqlCommand cmd = new SqlCommand(query, Con);
            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                string val = dr[0].ToString();
                if (val == "")
                {
                    txtNoApp.Value = "APPR-01";
                }
                else
                {
                    a = Convert.ToInt32(dr[0].ToString());
                    a = a + 1;
                    txtNoApp.Value = "APPR-0" + a.ToString();

                }
            }
        }

        protected async void btnSubmit_Click(object sender, EventArgs e)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Purchase";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "Approval_Save");
            sqlcomm.Parameters.AddWithValue("@id", Convert.ToInt32(hlbID.Value == "" ? "0" : hlbID.Value));
            sqlcomm.Parameters.AddWithValue("@kode_approve", txtNoApp.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@nota", txtNota.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@status", ddlApproval.SelectedItem.Text.ToString() + " (IT MANAGER)");
            sqlcomm.Parameters.AddWithValue("@approve_date", txtAppDate.Value.Trim());

            sqlcomm.ExecuteNonQuery();
            await SendEmail();
            Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
            GetDataTablePurchase();
            //ClearData();
            //Response.Redirect("ApprovalPurchase.aspx");
        }

        protected void TableApprovalGMPurchase_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableApprovalGMPurchase_SelectedIndexChanged(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlApprovePurchase').modal();", true);
            btnSubmit.Visible = false;
            btnSave.Visible = false;
            btnSaveGM.Visible = true;
            txtNota.Value = TableApprovalGMPurchase.SelectedRow.Cells[1].Text.ToString();
            txtApprover.Value = TableApprovalGMPurchase.SelectedRow.Cells[15].Text.ToString();
            txtReqDate.Value = TableApprovalGMPurchase.SelectedRow.Cells[9].Text.ToString();
            hblEmail.Value = TableApprovalGMPurchase.SelectedRow.Cells[16].Text.ToString();
            hlbRequester.Value = TableApprovalGMPurchase.SelectedRow.Cells[3].Text.ToString();
            int a;
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            string query = "select Max(Cast(id as Int)) from Approval";
            SqlCommand cmd = new SqlCommand(query, Con);
            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                string val = dr[0].ToString();
                if (val == "")
                {
                    txtNoApp.Value = "APPR-01";
                }
                else
                {
                    a = Convert.ToInt32(dr[0].ToString());
                    a = a + 1;
                    txtNoApp.Value = "APPR-0" + a.ToString();
                }
            }
        }

        protected async void btnSaveGM_Click(object sender, EventArgs e)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Purchase";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "Approval_Save");
            sqlcomm.Parameters.AddWithValue("@id", Convert.ToInt32(hlbID.Value == "" ? "0" : hlbID.Value));
            sqlcomm.Parameters.AddWithValue("@kode_approve", txtNoApp.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@nota", txtNota.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@status", ddlApproval.SelectedItem.Text.ToString());
            sqlcomm.Parameters.AddWithValue("@approve_date", txtAppDate.Value.Trim());

            sqlcomm.ExecuteNonQuery();

            txtstatusApprv.Value = ddlApproval.SelectedItem.Text.ToString();

            if (ddlApproval.SelectedItem.Text.ToString() == "REJECT" || ddlApproval.SelectedItem.Text.ToString() == "CANCEL")
            {
                await SendEmailGM();
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
                GetDataTablePurchase();
            }
            else
            {
                await SendEmailGM();
                await SendEmailToPurchasing();
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
                GetDataTablePurchase();
            }
            
            //ClearData();
            //Response.Redirect("ApprovalPurchase.aspx");
        }

        protected void btnClose_Click(object sender, EventArgs e)
        {
            Response.Redirect("approval_requisition_form.aspx");
        }
    }
}