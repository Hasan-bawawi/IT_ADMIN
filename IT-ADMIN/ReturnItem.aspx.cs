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
    public partial class ReturnItem : System.Web.UI.Page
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
            lblNamaBranch.Value = Session["nama_branch"].ToString();
            txtReciept.Value = Session["fullname"].ToString();
            txtNikReciept.Value = Session["nik"].ToString();
            txtEmailReciept.Value = Session["email_karyawan"].ToString();
            btnCreateAcceptance.Visible = false;
            //btnCreateRequestItemForm.Visible = false;
            if (!Page.IsPostBack)
            {
                BindDataTableBarang();
            }
        }

       
        protected void BindDataTableRequestItemUser()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_ReturnItem";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewUserRequestItem");
            sqlcomm.Parameters.AddWithValue("@nik", txtNIK.Value);
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableRequestItem.DataSource = dtb;
            TableRequestItem.DataBind();

            TableRequestItem.UseAccessibleHeader = true;
            TableRequestItem.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();


        }

        protected void BindDataTableRequestAcceptanceDeclarationUser()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_ReturnItem";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewUserAcceptanceDeclaration");
            sqlcomm.Parameters.AddWithValue("@nik", txtNIK.Value.Trim());
            sqlcomm.Connection = Con;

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

        protected void TableRequestItem_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableRequestItem_SelectedIndexChanged(object sender, EventArgs e)
        {
            

        }

        protected void TableFormAcceptance_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableFormAcceptance_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }

        protected void TableFormAcceptance_SelectedIndexChanged(object sender, EventArgs e)
        {
            

        }

        protected void btnCheck_Click(object sender, EventArgs e)
        {
            
            if (ddlReqType.SelectedItem.Text.ToString() == "Request Item Form")
            {
                BindDataTableRequestItemUser();
                TableFormAcceptance.Visible = false;
                TableRequestItem.Visible = true;
                btnCreateAcceptance.Visible = false;
                //btnCreateRequestItemForm.Visible = true;
            }
            else if (ddlReqType.SelectedItem.Text.ToString() == "Acceptance Declaration Form")
            {
                BindDataTableRequestAcceptanceDeclarationUser();
                TableRequestItem.Visible = false;
                TableFormAcceptance.Visible = true;
                btnCreateAcceptance.Visible = true;
                //btnCreateRequestItemForm.Visible = false;
            }
            else
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "CallMyFunction", "showError();", true);
                TableRequestItem.Visible = false;
                TableFormAcceptance.Visible = false;
                btnCreateAcceptance.Visible = false;
                //btnCreateRequestItemForm.Visible = false;

            }
        }

        protected void ddlReqType_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void btnReceipBy_Click(object sender, EventArgs e)
        {

        }

        protected void ddlRecipientBy_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected async void btnSaveYes_Click(object sender, EventArgs e)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_ReturnItem";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "SaveReturnReqItem");
            sqlcomm.Parameters.AddWithValue("@id", Convert.ToInt32(hlbID.Value == "" ? "0" : hlbID.Value));
            sqlcomm.Parameters.AddWithValue("@form_no", txtTicketNo.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@kode_return", txtReturnNo.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@type_request", ddlReqType.SelectedItem.Text.ToString());
            //sqlcomm.Parameters.AddWithValue("@tgl_return", hlbReturnDate.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@remaks", txtRemaks.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@nik_recipient", txtNikReciept.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@nik_giver", txtNikGiven.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Value);
            sqlcomm.Parameters.AddWithValue("@status_item", "RETURN");
            sqlcomm.Parameters.AddWithValue("@jumlah", txtQuantiy.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@kode_barang", txtKodeBarang.Value.Trim());
            sqlcomm.ExecuteNonQuery();
            Con.Close();
            await SendEmail();
            Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
            BindDataTableRequestItemUser();
        }

        private string PopulateBody(string reqby, string reqno, string approver, string reqdate, string item, string supportby)
        {

            string body = string.Empty;
            using (StreamReader reader = new StreamReader(Server.MapPath("~/EmailTemplateReturnRequestItem.html")))
            {
                body = reader.ReadToEnd();
            }
            body = body.Replace("{ReqBy}", reqby);
            body = body.Replace("{ReqNo}", reqno);
            body = body.Replace("{APPROVER}", approver);
            body = body.Replace("{ReqDate}", reqdate);
            body = body.Replace("{ItemName}", item);
            body = body.Replace("{ITSuport}", supportby);
            return body;
        }

        private async Task SendEmail()
        {
            string body = this.PopulateBody
            (txtGiven.Value, txtTicketNo.Value, txtApprovedBy.Value, txtReqDate.Value, txtItem.Value, txtReciept.Value);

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
                    sqlcomm.CommandText = "sp_IT_STOCK_Attachment_ReturnRequestItem";
                    sqlcomm.CommandType = CommandType.StoredProcedure;
                    sqlcomm.Parameters.AddWithValue("@ticket_no", txtTicketNo.Value.Trim());

                    sqlcomm.Connection = Con;
                    DataTable dtb = new DataTable();
                    SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

                    sda.Fill(dtb);



                    dtb.Columns.Add("Lang", typeof(string));
                    string lang = hdnLang.Value == "EN" ? "EN" : "ID";
                    foreach (DataRow row in dtb.Rows)
                    {
                        row["Lang"] = lang;
                    }

                    string agreement = "";
                    string statement = "";


                    if (lang == "EN")
                    {
                        agreement = GetGlobalResourceObject("ReportText", "AgreementEN")?.ToString();
                        statement = GetGlobalResourceObject("ReportText", "StatementEN")?.ToString();
                    }
                    else
                    {
                        agreement = GetGlobalResourceObject("ReportText", "AgreementID")?.ToString();
                        statement = GetGlobalResourceObject("ReportText", "StatementID")?.ToString();

                    }



                    ReportViewerRequestReturnItem.ProcessingMode = ProcessingMode.Local;
                    ReportViewerRequestReturnItem.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormReturnRequestItem.rdlc");
                    ReportViewerRequestReturnItem.LocalReport.DataSources.Clear();
                    ReportViewerRequestReturnItem.LocalReport.DataSources.Add(new ReportDataSource("DataSetReturnRequestItem", dtb));

                    ReportParameter[] param = new ReportParameter[]
                    {
                                new ReportParameter("Agreement", agreement),
                                new ReportParameter("Statement", statement)
                    };


                    ReportViewerRequestReturnItem.LocalReport.SetParameters(param);


                    ReportViewerRequestReturnItem.LocalReport.Refresh();

                    string FileName = "Request_Item_" + txtTicketNo.Value + ".pdf";
                    string extension;
                    string encoding;
                    string mimeType;
                    string[] streams;
                    Warning[] warnings;
                    Byte[] mybytes = ReportViewerRequestReturnItem.LocalReport.Render("PDF", null,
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
                            subject = "REQUEST ITEM : " + txtTicketNo.Value,
                            body = new
                            {
                                contentType = "HTML",
                                content = body
                            },
                            toRecipients = new[] { new { emailAddress = new { address = txtEmailGiven.Value.Trim() } } },
                            ccRecipients = new[] { new { emailAddress = new { address = txtEmailApprover.Value } }, new { emailAddress = new { address = "ylid.ml.it@id.yusen-logistics.com" } } },
                            //toRecipients = new[] { new { emailAddress = new { address = "hasan.bawawi@id.yusen-logistics.com" } } },
                            //ccRecipients = new[] { new { emailAddress = new { address = "hasan.bawawi@id.yusen-logistics.com" } } },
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
        //    sqlcomm.CommandText = "sp_IT_STOCK_Attachment_ReturnRequestItem";
        //    sqlcomm.CommandType = CommandType.StoredProcedure;
        //    sqlcomm.Parameters.AddWithValue("@ticket_no", txtTicketNo.Value.Trim());

        //    sqlcomm.Connection = Con;
        //    DataTable dtb = new DataTable();
        //    SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

        //    sda.Fill(dtb);
        //    ReportViewerRequestReturnItem.ProcessingMode = ProcessingMode.Local;
        //    ReportViewerRequestReturnItem.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormReturnRequestItem.rdlc");
        //    ReportViewerRequestReturnItem.LocalReport.DataSources.Clear();
        //    ReportViewerRequestReturnItem.LocalReport.DataSources.Add(new ReportDataSource("DataSetReturnRequestItem", dtb));
        //    ReportViewerRequestReturnItem.LocalReport.Refresh();

        //    string FileName = "Request_Item_" + txtTicketNo.Value + ".pdf";
        //    string extension;
        //    string encoding;
        //    string mimeType;
        //    string[] streams;
        //    Warning[] warnings;
        //    Byte[] mybytes = ReportViewerRequestReturnItem.LocalReport.Render("PDF", null,
        //                  out extension, out encoding,
        //                  out mimeType, out streams, out warnings);
        //    using (FileStream fs = File.Create(Server.MapPath("~/Prints/" + FileName)))
        //    {
        //        fs.Write(mybytes, 0, mybytes.Length);
        //    }

        //    using (MailMessage mm = new MailMessage(_SMTPHost, txtEmailGiven.Value.Trim()))
        //    {

        //        mm.CC.Add(new MailAddress("ylid.ml.it@id.yusen-logistics.com"));
        //        mm.CC.Add(new MailAddress(txtEmailApprover.Value));
        //        mm.Subject = "REQUEST ITEM : " + txtTicketNo.Value;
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
        //    (txtGiven.Value, txtTicketNo.Value, txtApprovedBy.Value, txtReqDate.Value, txtItem.Value, txtReciept.Value);
        //    this.SendHtmlFormattedEmail("widhitech@gmail.com", "New article published!", body);

        //}

        protected async void btnSaveAcceptance_Click(object sender, EventArgs e)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_ReturnItem";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "SaveReturnReqAcceptance");
            sqlcomm.Parameters.AddWithValue("@id", Convert.ToInt32(hlbID.Value == "" ? "0" : hlbID.Value));
            sqlcomm.Parameters.AddWithValue("@form_no", txtTicketNoAcceptance.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@kode_return", txtReturnNoAcceptance.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@type_request", ddlReqType.SelectedItem.Text.ToString());
            //sqlcomm.Parameters.AddWithValue("@tgl_return", hlbReturnDateAcceptance.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@remaks", txtRemaksAcceptance.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@nik_recipient", txtNikReciept.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@nik_giver", txtNikGivenAcceptance.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Value);
            sqlcomm.Parameters.AddWithValue("@status_acceptance", "RETURN");
           
            sqlcomm.ExecuteNonQuery();
            Con.Close();
            await SendEmailAcceptanceReturn();
            Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
            BindDataTableRequestAcceptanceDeclarationUser();
        }

        private string PopulateBodyAcceptanceReturn(string reqby, string reqno, string approver, string reqdate, string item, string supportby)
        {

            string body = string.Empty;
            using (StreamReader reader = new StreamReader(Server.MapPath("~/EmailTemplateReturnRequestAcceptanceDeclaration.html")))
            {
                body = reader.ReadToEnd();
            }
            body = body.Replace("{ReqBy}", reqby);
            body = body.Replace("{ReqNo}", reqno);
            body = body.Replace("{APPROVER}", approver);
            body = body.Replace("{ReqDate}", reqdate);
            body = body.Replace("{ItemName}", item);
            body = body.Replace("{ITSuport}", supportby);
            return body;
        }

        private async Task SendEmailAcceptanceReturn()
        {
            string body = this.PopulateBodyAcceptanceReturn
            (txtGivenAcceptance.Value, txtTicketNoAcceptance.Value, txtApprovedByAcceptance.Value, txtReqDate.Value, txtItemAcceptance.Value, txtReciept.Value);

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
                    sqlcomm.CommandText = "sp_IT_STOCK_Attachment_ReturnRequestAcceptanceDeclaration";
                    sqlcomm.CommandType = CommandType.StoredProcedure;
                    sqlcomm.Parameters.AddWithValue("@form_no", txtTicketNoAcceptance.Value.Trim());

                    sqlcomm.Connection = Con;
                    DataTable dtb = new DataTable();
                    SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

                    sda.Fill(dtb);
                    ReportViewerRequestReturnItem.ProcessingMode = ProcessingMode.Local;
                    ReportViewerRequestReturnItem.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormReturnRequestAcceptanceDeclaration.rdlc");
                    ReportViewerRequestReturnItem.LocalReport.DataSources.Clear();
                    ReportViewerRequestReturnItem.LocalReport.DataSources.Add(new ReportDataSource("DataSetReturnRequestAcceptanceDelaration", dtb));
                    ReportViewerRequestReturnItem.LocalReport.Refresh();

                    string FileName = "Request_Acceptance_" + txtTicketNoAcceptance.Value + ".pdf";
                    string extension;
                    string encoding;
                    string mimeType;
                    string[] streams;
                    Warning[] warnings;
                    Byte[] mybytes = ReportViewerRequestReturnItem.LocalReport.Render("PDF", null,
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
                            subject = "REQUEST ACCEPTANCE : " + txtTicketNoAcceptance.Value,
                            body = new
                            {
                                contentType = "HTML",
                                content = body
                            },
                            toRecipients = new[] { new { emailAddress = new { address = txtEmailGivenAcceptance.Value.Trim() } } },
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

        //private void SendHtmlFormattedEmailAcceptanceReturn(string recepientEmail, string subject, string body)
        //{
        //    string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
        //    SqlConnection Con = new SqlConnection(path);
        //    Con.Open();
        //    SqlCommand sqlcomm = new SqlCommand();
        //    sqlcomm.CommandText = "sp_IT_STOCK_Attachment_ReturnRequestAcceptanceDeclaration";
        //    sqlcomm.CommandType = CommandType.StoredProcedure;
        //    sqlcomm.Parameters.AddWithValue("@form_no", txtTicketNoAcceptance.Value.Trim());

        //    sqlcomm.Connection = Con;
        //    DataTable dtb = new DataTable();
        //    SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

        //    sda.Fill(dtb);
        //    ReportViewerRequestReturnItem.ProcessingMode = ProcessingMode.Local;
        //    ReportViewerRequestReturnItem.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormReturnRequestAcceptanceDeclaration.rdlc");
        //    ReportViewerRequestReturnItem.LocalReport.DataSources.Clear();
        //    ReportViewerRequestReturnItem.LocalReport.DataSources.Add(new ReportDataSource("DataSetReturnRequestAcceptanceDelaration", dtb));
        //    ReportViewerRequestReturnItem.LocalReport.Refresh();

        //    string FileName = "Request_Acceptance_" + txtTicketNoAcceptance.Value + ".pdf";
        //    string extension;
        //    string encoding;
        //    string mimeType;
        //    string[] streams;
        //    Warning[] warnings;
        //    Byte[] mybytes = ReportViewerRequestReturnItem.LocalReport.Render("PDF", null,
        //                  out extension, out encoding,
        //                  out mimeType, out streams, out warnings);
        //    using (FileStream fs = File.Create(Server.MapPath("~/Prints/" + FileName)))
        //    {
        //        fs.Write(mybytes, 0, mybytes.Length);
        //    }

        //    using (MailMessage mm = new MailMessage(_SMTPHost, txtEmailGivenAcceptance.Value.Trim()))
        //    {

        //        mm.CC.Add(new MailAddress("ylid.ml.it@id.yusen-logistics.com"));
        //        //mm.CC.Add(new MailAddress(txtEmailApproverAcceptance.Value));
        //        mm.Subject = "REQUEST ACCEPTANCE : " + txtTicketNoAcceptance.Value;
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

        //protected void SendEmailAcceptanceReturn()
        //{

        //    string body = this.PopulateBodyAcceptanceReturn
        //    (txtGivenAcceptance.Value, txtTicketNoAcceptance.Value, txtApprovedByAcceptance.Value, txtReqDate.Value, txtItemAcceptance.Value, txtReciept.Value);
        //    this.SendHtmlFormattedEmailAcceptanceReturn("widhitech@gmail.com", "New article published!", body);

        //}

        protected void btnReturn_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;

            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlReturnReqItem').modal();", true);
            txtTicketNo.Value = row.Cells[1].Text.ToString();
            txtReqType.Value = ddlReqType.SelectedItem.Text.ToString();
            txtGiven.Value = row.Cells[3].Text.ToString();
            txtApprovedBy.Value = row.Cells[6].Text.ToString();
            txtNikGiven.Value = row.Cells[2].Text.ToString();
            txtEmailGiven.Value = row.Cells[4].Text.ToString();
            txtEmailApprover.Value = row.Cells[7].Text.ToString();
            txtKodeBarang.Value = row.Cells[13].Text.ToString();
            txtItem.Value = row.Cells[14].Text.ToString();
            txtQuantiy.Value = row.Cells[15].Text.ToString();
            txtReqDate.Value = row.Cells[11].Text.ToString();
            //hlbReturnDate.Value = DateTime.Now.ToString();

            int a;
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            string query = "select Max(Cast(id as Int)) from RequestReturn";
            SqlCommand cmd = new SqlCommand(query, Con);
            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                string val = dr[0].ToString();
                if (val == "")
                {
                    txtReturnNo.Value = "RETURN-01";
                }
                else
                {
                    a = Convert.ToInt32(dr[0].ToString());
                    a = a + 1;
                    txtReturnNo.Value = "RETURN-0" + a.ToString();
                }
            }

            TableRequestItem.UseAccessibleHeader = true;
            TableRequestItem.HeaderRow.TableSection = TableRowSection.TableHeader;

        }

        protected void btnReturnAcceptance_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;

            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlReturnReqAcceptance').modal();", true);
            txtQuantityAcceptance.Disabled = false;
            txtTicketNoAcceptance.Value = row.Cells[1].Text.ToString();
            txtReqTypeAcceptance.Value = ddlReqType.SelectedItem.Text.ToString();
            //txtGivenAcceptance.Value = row.Cells[4].Text.ToString();
            txtGivenAcceptance.Value = Server.HtmlDecode(row.Cells[4].Text);
            txtQuantityAcceptance.Value = "0";

            txtApprovedByAcceptance.Value = row.Cells[6].Text.ToString();
            txtNikGivenAcceptance.Value = row.Cells[3].Text.ToString();
            txtEmailGivenAcceptance.Value = row.Cells[24].Text.ToString();
            txtItemAcceptance.Value = row.Cells[10].Text.ToString();
            txtReqDateAcceptance.Value = row.Cells[2].Text.ToString();
            //hlbReturnDateAcceptance.Value = DateTime.Now.ToString();

            int a;
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            string query = "select Max(Cast(id as Int)) from RequestReturn";
            SqlCommand cmd = new SqlCommand(query, Con);
            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                string val = dr[0].ToString();
                if (val == "")
                {
                    txtReturnNoAcceptance.Value = "RETURN-01";
                }
                else
                {
                    a = Convert.ToInt32(dr[0].ToString());
                    a = a + 1;
                    txtReturnNoAcceptance.Value = "RETURN-0" + a.ToString();
                }
            }
        }

        protected void btnSubmitAcceptance_Click(object sender, EventArgs e)
        {
            if (txtReqDateCreateAcceptance.Value=="" || txtNikRecivied.Value=="" || ddlBranch.SelectedItem.Text.ToString()== "Select Branch" || ddlItem.SelectedItem.Text.ToString()== "Select Item" ||
                txtCompName.Value=="" || txtNoAsset.Value == "" || txtType.Value == "" || txtProcessor.Value == "" || txtMemmory.Value == "" || txtHdd.Value == "" || txtRemaksCreateAcceptance.Value == ""
                || ddlAcknowledge.SelectedItem.Text.ToString()== "<Select PIC>" || ddlGivenBy.SelectedItem.Text.ToString()== "<Select PIC>")
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "CheckEmpty();", true);
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlAddNewAcceptance').modal();", true);
            }
            else
            {
                string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                SqlConnection Con = new SqlConnection(path);
                Con.Open();
                SqlCommand sqlcomm = new SqlCommand();
                sqlcomm.CommandText = "sp_IT_STOCK_RequestAcceptanceDeclaration";
                sqlcomm.CommandType = CommandType.StoredProcedure;
                sqlcomm.Connection = Con;
                sqlcomm.Parameters.AddWithValue("@StatementType", "Save");
                sqlcomm.Parameters.AddWithValue("@id", Convert.ToInt32(hlbID.Value == "" ? "0" : hlbID.Value));
                sqlcomm.Parameters.AddWithValue("@form_no", txtFormNo.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@request_date", txtReqDateCreateAcceptance.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@nik_received", txtNikRecivied.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@nik_acknowledged", hlbnikapprover.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@nik_itsupport", hlbnikgiven.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@comp_name", txtCompName.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@item", ddlItem.SelectedItem.Text.ToString());
                sqlcomm.Parameters.AddWithValue("@no_asset", txtNoAsset.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@type_merk", txtType.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@processor", txtProcessor.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@memory", txtMemmory.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@harddisk", txtHdd.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@charger", ckCharger.Checked);
                sqlcomm.Parameters.AddWithValue("@bag", ckBag.Checked);
                sqlcomm.Parameters.AddWithValue("@mouse", ckMouse.Checked);
                sqlcomm.Parameters.AddWithValue("@headset", ckheadset.Checked);
                sqlcomm.Parameters.AddWithValue("@remaks", txtRemaksCreateAcceptance.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@status", "Complete");
                sqlcomm.Parameters.AddWithValue("@status_approve", "APPROVE");
                sqlcomm.Parameters.AddWithValue("@nama_branch", ddlBranch.SelectedItem.Text.ToString());
                sqlcomm.Parameters.AddWithValue("@intune", ckIntune.Checked);
                sqlcomm.Parameters.AddWithValue("@office_365", ckOffice365.Checked);
                sqlcomm.Parameters.AddWithValue("@other", ckOther.Checked);
                sqlcomm.ExecuteNonQuery();
                Con.Close();

                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "Func();", true);
                BindDataTableRequestAcceptanceDeclarationUser();
            }
            
        }

        protected void ddlAcknowledge_SelectedIndexChanged(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlAddNewAcceptance').modal();", true);
            hlbnikapprover.Value = ddlAcknowledge.SelectedItem.Value;
            BindDataTableRequestAcceptanceDeclarationUser();
        }

        protected void ddlGivenBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlAddNewAcceptance').modal();", true);
            hlbnikgiven.Value = ddlGivenBy.SelectedItem.Value;
            BindDataTableRequestAcceptanceDeclarationUser();
        }

        
        protected void GetDataPICGiver()
        {
            ddlGivenBy.Items.Clear();
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);

            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Employees";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewITDevelopSystem");


            SqlDataReader dr;


            try
            {
                ListItem newItem = new ListItem();
                newItem.Text = "<Select PIC>";
                newItem.Value = "0";
                ddlGivenBy.Items.Add(newItem);

                Con.Open();
                dr = sqlcomm.ExecuteReader();

                while (dr.Read())
                {
                    newItem = new ListItem();
                    newItem.Text = dr["fullname"].ToString();
                    newItem.Value = dr["nik"].ToString();
                    ddlGivenBy.Items.Add(newItem);
                }
                dr.Close();
            }
            catch (Exception err)
            {
                //TODO
            }
            finally
            {
                Con.Close();
            }
        }

        protected void GetDataAcknowledged()
        {
            ddlAcknowledge.Items.Clear();
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);

            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Employees";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewApproverManagerUp");


            SqlDataReader dr;


            try
            {
                ListItem newItem = new ListItem();
                newItem.Text = "<Select PIC>";
                newItem.Value = "0";
                ddlAcknowledge.Items.Add(newItem);

                Con.Open();
                dr = sqlcomm.ExecuteReader();

                while (dr.Read())
                {
                    newItem = new ListItem();
                    newItem.Text = dr["fullname"].ToString();
                    newItem.Value = dr["nik"].ToString();
                    ddlAcknowledge.Items.Add(newItem);
                }
                dr.Close();
            }
            catch (Exception err)
            {
                //TODO
            }
            finally
            {
                Con.Close();
            }
        }

        protected void btnNewAcceptance_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlAddNewAcceptance').modal();", true);
            GetDataPICGiver();
            GetDataAcknowledged();

            int a;
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            string query = "select Max(Cast(id as Int)) from AcceptanceDeclaration";
            SqlCommand cmd = new SqlCommand(query, Con);
            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                string val = dr[0].ToString();
                if (val == "")
                {
                    txtFormNo.Value = "ITACC-01";
                }
                else
                {
                    a = Convert.ToInt32(dr[0].ToString());
                    a = a + 1;
                    txtFormNo.Value = "ITACC-0" + a.ToString();
                }
            }
        }

        protected void ddlBranch_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void ddlItem_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void btnSubmitReqItem_Click(object sender, EventArgs e)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_RequestItem";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "SaveReqItem");
            sqlcomm.Parameters.AddWithValue("@id", Convert.ToInt32(hlbID.Value == "" ? "0" : hlbID.Value));
            sqlcomm.Parameters.AddWithValue("@ticket_no", txtTicketNoReqItem.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@nik_requester", ddlRequester.SelectedValue);
            sqlcomm.Parameters.AddWithValue("@nik_approver", ddlApproved.SelectedValue);
            sqlcomm.Parameters.AddWithValue("@computer_name", txtCompNameReqItem.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@request_description", ddlDescription.SelectedItem.Text.ToString());
            sqlcomm.Parameters.AddWithValue("@note", txtNoteReqItem.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@request_date", txtReqDateReqItem.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@finish_date", txtFinishDate.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@kode_barang", hlbkodebarang.Value);
            sqlcomm.Parameters.AddWithValue("@jumlah_item", txtJumlahItem.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@nik_itsupport", ddlITSupport.SelectedValue);
            sqlcomm.Parameters.AddWithValue("@status_req", "Complete");
            sqlcomm.Parameters.AddWithValue("@status_approve", "APPROVE");
            sqlcomm.Parameters.AddWithValue("@item", txtNamaBarang.Value.ToString());
            sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Value);
            sqlcomm.Parameters.AddWithValue("@status_item", "OUT");
            sqlcomm.ExecuteNonQuery();
            Con.Close();
            Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSubmit();", true);
            BindDataTableRequestItemUser();
        }

        protected void ddlDescription_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void BindDataTableBarang()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_RequestItem";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewStock");
            sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Value);
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableBarang.DataSource = dtb;
            TableBarang.DataBind();

            TableBarang.UseAccessibleHeader = true;
            TableBarang.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();


        }

        protected void btnItemNew_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlBarang').modal();", true);
            BindDataTableBarang();
            BindDataTableRequestItemUser();
        }

        protected void ddlApproved_SelectedIndexChanged(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlAddNewReqItem').modal();", true);
            BindDataTableRequestItemUser();
        }

        protected void ddlITSupport_SelectedIndexChanged(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlAddNewReqItem').modal();", true);
            BindDataTableRequestItemUser();
        }

        protected void ddlRequester_SelectedIndexChanged(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlAddNewReqItem').modal();", true);
            BindDataTableRequestItemUser();
        }

        protected void GetDataITSupport()
        {
            ddlITSupport.Items.Clear();
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);

            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Employees";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewITDevelopSystem");


            SqlDataReader dr;


            try
            {
                ListItem newItem = new ListItem();
                newItem.Text = "<Select PIC>";
                newItem.Value = "0";
                ddlITSupport.Items.Add(newItem);

                Con.Open();
                dr = sqlcomm.ExecuteReader();

                while (dr.Read())
                {
                    newItem = new ListItem();
                    newItem.Text = dr["fullname"].ToString();
                    newItem.Value = dr["nik"].ToString();
                    ddlITSupport.Items.Add(newItem);
                }
                dr.Close();
            }
            catch (Exception err)
            {
                //TODO
            }
            finally
            {
                Con.Close();
            }
        }

        protected void GetDataApprover()
        {
            ddlApproved.Items.Clear();
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);

            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Employees";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewApprover");


            SqlDataReader dr;


            try
            {
                ListItem newItem = new ListItem();
                newItem.Text = "<Select PIC>";
                newItem.Value = "0";
                ddlApproved.Items.Add(newItem);

                Con.Open();
                dr = sqlcomm.ExecuteReader();

                while (dr.Read())
                {
                    newItem = new ListItem();
                    newItem.Text = dr["fullname"].ToString();
                    newItem.Value = dr["nik"].ToString();
                    ddlApproved.Items.Add(newItem);
                }
                dr.Close();
            }
            catch (Exception err)
            {
                //TODO
            }
            finally
            {
                Con.Close();
            }
        }

        protected void GetDataEmployees()
        {
            ddlRequester.Items.Clear();
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);

            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Employees";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewEmployees");


            SqlDataReader dr;


            try
            {
                ListItem newItem = new ListItem();
                newItem.Text = "<Select PIC>";
                newItem.Value = "0";
                ddlRequester.Items.Add(newItem);

                Con.Open();
                dr = sqlcomm.ExecuteReader();

                while (dr.Read())
                {
                    newItem = new ListItem();
                    newItem.Text = dr["fullname"].ToString();
                    newItem.Value = dr["nik"].ToString();
                    ddlRequester.Items.Add(newItem);
                }
                dr.Close();
            }
            catch (Exception err)
            {
                //TODO
            }
            finally
            {
                Con.Close();
            }
        }

        protected void btnNewReqItem_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlAddNewReqItem').modal();", true);
            GetDataApprover();
            GetDataITSupport();
            GetDataEmployees();
            BindDataTableRequestItemUser();
            int a;
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            string query = "select Max(Cast(id as Int)) from RequestItem";
            SqlCommand cmd = new SqlCommand(query, Con);
            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                string val = dr[0].ToString();
                if (val == "")
                {
                    txtTicketNoReqItem.Value = "REQITEM-01";
                }
                else
                {
                    a = Convert.ToInt32(dr[0].ToString());
                    a = a + 1;
                    txtTicketNoReqItem.Value = "REQITEM-0" + a.ToString();
                }
            }
        }

        protected void TableBarang_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                //change it according your cell number or find element
                Int32 stok;
                stok = Convert.ToInt32(e.Row.Cells[6].Text.ToString());
                TableCell statusCell = e.Row.Cells[7];
                if (stok > 5)
                {
                    // e.Row.BackColor = System.Drawing.Color.White;
                    statusCell.Text = "Aman";
                    statusCell.ControlStyle.Font.Bold = true;
                    statusCell.BackColor = System.Drawing.Color.White;
                }
                else if (stok <= 2 && stok != 0)
                {
                    // e.Row.Cells[5].BackColor = System.Drawing.Color.Red;
                    statusCell.Text = "Kurang";
                    statusCell.ControlStyle.Font.Bold = true;

                    statusCell.BackColor = System.Drawing.Color.Yellow;
                }
                else if (stok == 0)
                {
                    // e.Row.Cells[5].BackColor = System.Drawing.Color.Red;
                    statusCell.Text = "Habis";
                    statusCell.ControlStyle.Font.Bold = true;
                    statusCell.ControlStyle.ForeColor = System.Drawing.Color.White;
                    statusCell.BackColor = System.Drawing.Color.Red;
                }
                else
                {
                    // e.Row.Cells[5].BackColor = System.Drawing.Color.Yellow;
                    statusCell.Text = "Cukup";
                    statusCell.ControlStyle.Font.Bold = true;
                    statusCell.ControlStyle.ForeColor = System.Drawing.Color.White;
                    statusCell.BackColor = System.Drawing.Color.Green;
                }
            }
        }

        protected void TableBarang_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableBarang_SelectedIndexChanged(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlAddNewReqItem').modal();", true);
            BindDataTableRequestItemUser();
            hlbkodebarang.Value = TableBarang.SelectedRow.Cells[1].Text.ToString();
            txtNamaBarang.Value = TableBarang.SelectedRow.Cells[2].Text.ToString();
        }

        protected void btnCloseModalNewAcceptance_Click(object sender, EventArgs e)
        {
            BindDataTableRequestAcceptanceDeclarationUser();
        }

        protected void btnCloseModalNewReqItem_Click(object sender, EventArgs e)
        {
            BindDataTableRequestItemUser();
        }

        protected void btnCloseModalTableItem_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlAddNewReqItem').modal();", true);
            BindDataTableRequestItemUser();
        }
    }
}