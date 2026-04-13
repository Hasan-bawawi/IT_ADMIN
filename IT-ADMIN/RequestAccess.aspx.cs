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
    public partial class RequestAccess : System.Web.UI.Page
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
            txtFilingDate.Value = DateTime.Now.ToString();
            
            lblNamaBranch.Value = Session["nama_branch"].ToString();
            hlbnikrequester.Value = Session["nik"].ToString();
            txtRequester.Value = Session["fullname"].ToString();
            txtSection.Value = Session["section"].ToString();
            txtDivision.Value = Session["division"].ToString();
            txtEmail.Value = Session["email_karyawan"].ToString();
            hlbTittle.Value = Session["tittle"].ToString();

            GetTableUserAccess();
            GetApprover();
            GetITSupport();
            GetYunasApp();

            if (!Page.IsPostBack)
            {
                //BindDataTableBarang();
                //int a;
                //string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                //SqlConnection Con = new SqlConnection(path);
                //Con.Open();
                //string query = "select Max(Cast(id as Int)) from RequestUserAccess";
                //SqlCommand cmd = new SqlCommand(query, Con);
                //SqlDataReader dr = cmd.ExecuteReader();
                //if (dr.Read())
                //{
                //    string val = dr[0].ToString();
                //    if (val == "")
                //    {
                //        txtTicketNo.Value = "REQACC-01";
                //    }
                //    else
                //    {
                //        a = Convert.ToInt32(dr[0].ToString());
                //        a = a + 1;
                //        txtTicketNo.Value = "REQACC-0" + a.ToString();
                //    }
                //}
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
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewToUser");
            sqlcomm.Parameters.AddWithValue("@nik_user_request", hlbnikrequester.Value.Trim());
            sqlcomm.Connection = Con;

            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableUserRequestAcces.DataSource = dtb;
            TableUserRequestAcces.DataBind();

            TableUserRequestAcces.UseAccessibleHeader = true;
            TableUserRequestAcces.HeaderRow.TableSection = TableRowSection.TableHeader;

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
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewApproverReqaccess");
            sqlcomm.Parameters.AddWithValue("@typereq", ddlRequestType.SelectedItem.Text.ToString());
            sqlcomm.Parameters.AddWithValue("@division", txtDivision.Value.ToString());
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableApprover.DataSource = dtb;
            TableApprover.DataBind();

            TableApprover.UseAccessibleHeader = true;
            TableApprover.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();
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
            //sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Value);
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

        protected void GetYunasApp()
        {

            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Employees";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewApproverYunas");
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableYunasApprover.DataSource = dtb;
            TableYunasApprover.DataBind();

            TableYunasApprover.UseAccessibleHeader = true;
            TableYunasApprover.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();
        }


        protected void ddlRequestType_SelectedIndexChanged(object sender, EventArgs e)
        {

            bool isYunasChecked = chkYunas.Items[0].Selected;

            if (ddlRequestType.SelectedItem.Text == "CREATE" && isYunasChecked)
            {
                lblGuidanceCreate.Visible = true; 
                lblGuidanceDelete.Visible = false;
                yunasapp.Visible = true;
            }
            else if (ddlRequestType.SelectedItem.Text == "CREATE" && !isYunasChecked)
            {
                lblGuidanceCreate.Visible = true;
                lblGuidanceDelete.Visible = false;
                yunasapp.Visible = false;

            }
            else if (ddlRequestType.SelectedItem.Text == "DELETE")
            {

                lblGuidanceCreate.Visible = false;
                lblGuidanceDelete.Visible = true;
                yunasapp.Visible = false;

            }
            else
            {
                lblGuidanceCreate.Visible = false;
                lblGuidanceDelete.Visible = true;

            }

        }

        private string PopulateBody(string reqby, string reqno, string approver, string reqdate, string supportby, string description)
        {

            string body = string.Empty;
            using (StreamReader reader = new StreamReader(Server.MapPath("~/EmailTemplateRequestAccess.html")))
            {
                body = reader.ReadToEnd();
            }
            body = body.Replace("{ReqBy}", reqby);
            //body = body.Replace("{Section}", section);
            //body = body.Replace("{Tittle}", tittle);
            //body = body.Replace("{Branch}", branch);
            body = body.Replace("{ReqNo}", reqno);
            body = body.Replace("{APPROVER}", approver);
            body = body.Replace("{ReqDate}", reqdate);
            body = body.Replace("{ITSuport}", supportby);
            body = body.Replace("{DESCRIPTION}", description);
            return body;
        }

        private async Task SendEmail()
        {
            string body = this.PopulateBody
            (txtRequester.Value, txtTicketNo.Value, txtSuperior.Value, txtFilingDate.Value, txtSystemOwner.Value, txtNote.Value);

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
                    sqlcomm.CommandText = "sp_IT_STOCK_Attachment_RequestAccess";
                    sqlcomm.CommandType = CommandType.StoredProcedure;
                    sqlcomm.Parameters.AddWithValue("@ticket_no", txtTicketNo.Value.Trim());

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

                    ViewRequestAccess.ProcessingMode = ProcessingMode.Local;
                    ViewRequestAccess.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormRequestAccess.rdlc");
                    ViewRequestAccess.LocalReport.DataSources.Clear();
                    ViewRequestAccess.LocalReport.DataSources.Add(new ReportDataSource("DataSetReqUserAccess", dtb));
                    ViewRequestAccess.LocalReport.Refresh();

                    string FileName = "Request_Access_" + txtTicketNo.Value + ".pdf";
                    string extension;
                    string encoding;
                    string mimeType;
                    string[] streams;
                    Warning[] warnings;
                    Byte[] mybytes = ViewRequestAccess.LocalReport.Render("PDF", null,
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
                            subject = "REQUEST ACCESS : " + txtTicketNo.Value,
                            body = new
                            {
                                contentType = "HTML",
                                content = body
                            },
                            toRecipients = new[] { new { emailAddress = new { address = hlbemailapprover.Value.Trim() } }, new { emailAddress = new { address = hlbemailitsupport.Value } } },
                            ccRecipients = new[] { new { emailAddress = new { address = txtEmail.Value } }, new { emailAddress = new { address = "ylid.ml.it@id.yusen-logistics.com" } } },
                            attachments = new[] { attachment }
                            //toRecipients = new[] { new { emailAddress = new { address = "hasan.bawawi@id.yusen-logistics.com" } } },
                            //ccRecipients = new[] { new { emailAddress = new { address = "hasan.bawawi@id.yusen-logistics.com" } } },
                            //attachments = new[] { attachment }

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
        //    sqlcomm.CommandText = "sp_IT_STOCK_Attachment_RequestAccess";
        //    sqlcomm.CommandType = CommandType.StoredProcedure;
        //    sqlcomm.Parameters.AddWithValue("@ticket_no", txtTicketNo.Value.Trim());

        //    sqlcomm.Connection = Con;
        //    DataTable dtb = new DataTable();
        //    SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

        //    sda.Fill(dtb);
        //    ViewRequestAccess.ProcessingMode = ProcessingMode.Local;
        //    ViewRequestAccess.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormRequestAccess.rdlc");
        //    ViewRequestAccess.LocalReport.DataSources.Clear();
        //    ViewRequestAccess.LocalReport.DataSources.Add(new ReportDataSource("DataSetReqUserAccess", dtb));
        //    ViewRequestAccess.LocalReport.Refresh();

        //    string FileName = "Request_Access_" + txtTicketNo.Value + ".pdf";
        //    string extension;
        //    string encoding;
        //    string mimeType;
        //    string[] streams;
        //    Warning[] warnings;
        //    Byte[] mybytes = ViewRequestAccess.LocalReport.Render("PDF", null,
        //                  out extension, out encoding,
        //                  out mimeType, out streams, out warnings);
        //    using (FileStream fs = File.Create(Server.MapPath("~/Prints/" + FileName)))
        //    {
        //        fs.Write(mybytes, 0, mybytes.Length);
        //    }
        //    using (MailMessage mm = new MailMessage(_SMTPHost, hlbemailapprover.Value.Trim()))
        //    {
        //        mm.CC.Add(new MailAddress("ylid.ml.it@id.yusen-logistics.com"));
        //        mm.CC.Add(new MailAddress(txtEmail.Value));
        //        mm.Subject = "REQUEST ACCESS : " + txtTicketNo.Value;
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
        //    (txtRequester.Value, txtTicketNo.Value, txtSuperior.Value, txtFilingDate.Value, txtSystemOwner.Value,txtNote.Value);
        //    this.SendHtmlFormattedEmail("widhitech@gmail.com", "New article published!", body);

        //}

        private string PopulateBodyCancel(string reqby, string reqno, string approver, string reqdate, string supportby, string description)
        {

            string body = string.Empty;
            using (StreamReader reader = new StreamReader(Server.MapPath("~/EmailTemplateRequestAccessCancel.html")))
            {
                body = reader.ReadToEnd();
            }
            body = body.Replace("{ReqBy}", reqby);
            //body = body.Replace("{Section}", section);
            //body = body.Replace("{Tittle}", tittle);
            //body = body.Replace("{Branch}", branch);
            body = body.Replace("{ReqNo}", reqno);
            body = body.Replace("{APPROVER}", approver);
            body = body.Replace("{ReqDate}", reqdate);
            body = body.Replace("{ITSuport}", supportby);
            body = body.Replace("{DESCRIPTION}", description);
            return body;
        }

        private async Task SendEmailCancel()
        {
            string body = this.PopulateBodyCancel
            (hlbRequester.Value, hlbTicketNo.Value, hlbSuperior.Value, hlbFillingDate.Value, hlbSystemOwner.Value, hlbNote.Value);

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
                            subject = "REQUEST ACCESS : " + hlbTicketNo.Value,
                            body = new
                            {
                                contentType = "HTML",
                                content = body
                            },
                            toRecipients = new[] { new { emailAddress = new { address = txtEmail.Value.Trim() } } },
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

        //protected void SendEmailCancel()
        //{
        //    using (MailMessage mm = new MailMessage(_SMTPHost, txtEmail.Value))
        //    {

        //        mm.CC.Add(new MailAddress("ylid.ml.it@id.yusen-logistics.com"));
        //        mm.Subject = "REQUEST ACCESS : " + hlbID.Value;
        //        mm.Body = "<hr />" + "***This is a system generated email and you don’t need to reply this email***" + "<hr />"
        //            + "<br />" + "Dear" + "&nbsp;" + txtRequester.Value + "," +
        //            "<br /><br />" + "Your Request Form is has been CANCEL" + "," + "&nbsp;" + "please check on system." +
        //            "<br />" + "Click below URL : <a href='http://172.19.160.3:8686/it-admin-system/RequestAccess.aspx'>Link to YLID IT Admin System</a>" +
        //             "<br /><br />" + "Detail Request Form :" +
        //             "<br />" + "Ticket No.: " + hlbID.Value +
        //             "<br />" + "Request By: " + txtRequester.Value +
        //             "<br /><br />" +
        //             "Best Regards," + "<br /><br />" + "IT Dept"
        //             + "<br /><br />" + "PT Yusen Logistics Indonesia"
        //             + "<br />" + "Temas Building, Lantai 3A"
        //             + "<br />" + "Jln. Yos Sudarso, Kav. 33, Sunter Jaya"
        //             + "<br />" + "Jakarta Utara, DKI Jakarta, 14350, Indonesia";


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

        protected async void btnSave_Click(object sender, EventArgs e)
        {
            int selectedYunas = 0;
            for (int j = 0; j <= chkYunas.Items.Count - 1; j++)
            {
                if (chkYunas.Items[j].Selected)
                {
                    selectedYunas += Convert.ToInt32(chkYunas.Items[j].Value);
                }
            }

            
            int count = 0;
            if (ckEmail.Checked)
            {
                count++;
            }
            if (ckFFIS.Checked)
            {
                count++;
            }
            if (ckNetworkAccess.Checked)
            {
                count++;
            }

            //txtYunas.Value = selectedYunas.ToString();
            //txtTotOther.Value = count.ToString();

            int TotalCheckList;
            TotalCheckList = selectedYunas + count;
            hlbTotalCheckList.Value = TotalCheckList.ToString();


            var note = txtNote.Value.Replace("<", "").Replace(">", "").Trim();

            //DateTime filingDate = DateTime.ParseExact(txtFilingDate.Value, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);

            //DateTime filingDate = new DateTime(2025, 3, 14);

            DateTime filingDate = GlobalHelper.ParseFlexibleDate(txtFilingDate.Value);


            if (txtSuperior.Value == "" || txtSystemOwner.Value == "")
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "CheckOwnerSuperior();", true);
            }
            else if (ckEmail.Checked== false && ckFFIS.Checked == false && ckNetworkAccess.Checked == false && chkYunas.Items[0].Selected == false)
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "CheckTypeOfAccess();", true);
            }
            else if(txtRequester.Value == txtSuperior.Value && (hlbTittle.Value == "STAFF" || hlbTittle.Value == "ASSISTANT SUPERVISOR" || hlbTittle.Value == "SUPERVISOR"
                || hlbTittle.Value == "SENIOR SUPERVISOR" || hlbTittle.Value == "ASSISTANT MANAGER" || hlbTittle.Value == "MANAGER" || hlbTittle.Value == "SENIOR MANAGER"))
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "CheckSameApprovalAndRequester();", true);
            }
            else
            {
                string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                SqlConnection Con = new SqlConnection(path);
                Con.Open();
                SqlCommand sqlcomm = new SqlCommand();
                sqlcomm.CommandText = "sp_IT_STOCK_RequestAccess";
                sqlcomm.CommandType = CommandType.StoredProcedure;
                sqlcomm.Connection = Con;
                sqlcomm.Parameters.AddWithValue("@StatementType", "SaveRequestAccess");
                sqlcomm.Parameters.AddWithValue("@id", Convert.ToInt32(hlbID.Value == "" ? "0" : hlbID.Value));
                sqlcomm.Parameters.AddWithValue("@ticket_no", /*txtTicketNo.Value.Trim()*/ "");
                sqlcomm.Parameters.AddWithValue("@nik_user_request", hlbnikrequester.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@nik_approver", hlbnikapprover.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@nik_system_owner", hlbnikitsupport.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@nik_yunas_system", hlbnikappyunas.Value.Trim());
                //sqlcomm.Parameters.AddWithValue("@filing_date", txtFilingDate.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@filing_date", filingDate);
                sqlcomm.Parameters.AddWithValue("@request_type", ddlRequestType.SelectedItem.Text.ToString());
                sqlcomm.Parameters.AddWithValue("@level_user", ddlLevelUser.SelectedItem.Text.ToString());
                sqlcomm.Parameters.AddWithValue("@phase_usage", ddlPhase.SelectedItem.Text.ToString());
                sqlcomm.Parameters.AddWithValue("@note", /*HttpUtility.HtmlEncode(note.Trim())*/ note.Trim());
                sqlcomm.Parameters.AddWithValue("@status_request", "Not Complete");
                sqlcomm.Parameters.AddWithValue("@status_approve", "NOT YET");
                sqlcomm.Parameters.AddWithValue("@yunas", chkYunas.Items[0].Selected);
                sqlcomm.Parameters.AddWithValue("@email", ckEmail.Checked);
                sqlcomm.Parameters.AddWithValue("@ffis", ckFFIS.Checked);
                sqlcomm.Parameters.AddWithValue("@network_access", ckNetworkAccess.Checked);
                sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Value);
                //sqlcomm.Parameters.AddWithValue("@date_execution_email", SqlDateTime.Null);
                //sqlcomm.Parameters.AddWithValue("@date_execution_yunas", SqlDateTime.Null);
                //sqlcomm.Parameters.AddWithValue("@date_execution_ffis", SqlDateTime.Null);
                //sqlcomm.Parameters.AddWithValue("@date_execution_network", SqlDateTime.Null);
                sqlcomm.Parameters.AddWithValue("@login_email", "-");
                sqlcomm.Parameters.AddWithValue("@login_yunas", "-");
                sqlcomm.Parameters.AddWithValue("@login_ffis", "-");
                sqlcomm.Parameters.AddWithValue("@login_network", "-");
                sqlcomm.Parameters.AddWithValue("@status_execution", "NOT YET");
                sqlcomm.Parameters.AddWithValue("@total_execution", hlbTotalCheckList.Value);
                //sqlcomm.ExecuteNonQuery();


                object resultTicketNo = sqlcomm.ExecuteScalar();

                if (resultTicketNo != null)
                {
                    Con.Close();
                    txtTicketNo.Value = resultTicketNo.ToString(); // Set nilai ticket_no ke textbox
                    await SendEmail();
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
                    GetTableUserAccess();
                }

                //Con.Close();
             
                
            }

            
        }

        protected void ddlLevelUser_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (ddlLevelUser.SelectedItem.Text.ToString()== "Trainee User")
            //{
            //    divDeclaration.Visible = true;
            //    txtDeclaration.Value = "responsible for all irregularities trainee user.";
            //}
            //else
            //{
            //    divDeclaration.Visible = false;
            //}
        }

        protected void ddlPhase_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

       
        protected void btnSystemOwner_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlITSupport').modal();", true);
            GetITSupport();
        }

        protected void TableApprover_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            
        }

        protected void TableApprover_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableApprover_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtSuperior.Value = TableApprover.SelectedRow.Cells[2].Text.ToString();
            hlbemailapprover.Value = TableApprover.SelectedRow.Cells[8].Text.ToString();
            hlbnikapprover.Value = TableApprover.SelectedRow.Cells[3].Text.ToString();
        }

        protected void TableITSupport_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }

        protected void TableITSupport_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableITSupport_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtSystemOwner.Value = TableITSupport.SelectedRow.Cells[1].Text.ToString();
            hlbnikitsupport.Value = TableITSupport.SelectedRow.Cells[2].Text.ToString();
            hlbemailitsupport.Value = TableITSupport.SelectedRow.Cells[5].Text.ToString();

        }

        protected void TableUserRequestAcces_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableUserRequestAcces_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        protected void TableUserRequestAcces_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            
        }

        protected void btnYunasApprover_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlYunasApp').modal();", true);
            GetYunasApp();
        }



        protected void btnsuperior_Click(object sender, EventArgs e)
        {

            //string selectedText = ddlRequestType.SelectedItem.Text;

            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlApprover').modal();", true);       
            GetApprover();



        }

        protected void chkYunas_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            for (int j = 0; j <= chkYunas.Items.Count - 1; j++)
            {
                if (chkYunas.Items[j].Selected && ddlRequestType.SelectedItem.Text != "DELETE")
                {
                    yunasapp.Visible = true;

                }
                else
                {
                    yunasapp.Visible = false;
                }
            }

        }

        protected void TableYunasApprover_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }

        protected void TableYunasApprover_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableYunasApprover_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtApproverYunas.Value = TableYunasApprover.SelectedRow.Cells[1].Text.ToString();
            hlbnikappyunas.Value = TableYunasApprover.SelectedRow.Cells[2].Text.ToString();
        }

        protected async void btnCancel_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;

            hlbID.Value = row.Cells[1].Text;
            hlbTicketNo.Value = row.Cells[1].Text;
            hlbStatusItem.Value = row.Cells[16].Text.ToString();
            hlbRequester.Value = row.Cells[2].Text.ToString();
            hlbSuperior.Value = row.Cells[3].Text.ToString();
            hlbFillingDate.Value = row.Cells[6].Text.ToString();
            hlbSystemOwner.Value = row.Cells[4].Text.ToString();
            hlbNote.Value = row.Cells[10].Text.ToString();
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
                sqlcomm.CommandText = "sp_IT_STOCK_RequestAccess";
                sqlcomm.CommandType = CommandType.StoredProcedure;
                sqlcomm.Connection = Con;
                sqlcomm.Parameters.AddWithValue("@StatementType", "CancelRequest");
                sqlcomm.Parameters.AddWithValue("@ticket_no", row.Cells[1].Text);
                sqlcomm.Parameters.AddWithValue("@status_request", "CANCEL");
                sqlcomm.Parameters.AddWithValue("@status_approve", "CANCEL");

                sqlcomm.ExecuteNonQuery();
                Con.Close();
                await SendEmailCancel();
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncCancel();", true);
                GetTableUserAccess();
            }
        }
    }
}