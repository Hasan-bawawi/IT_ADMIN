using Castle.DynamicProxy.Generators.Emitters.SimpleAST;
using Microsoft.Identity.Client;
using Microsoft.Reporting.WebForms;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;
using ZXing;

namespace IT_ADMIN
{
    public partial class RequestItem : System.Web.UI.Page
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
            txtRequester.Value = Session["fullname"].ToString();
            txtDivision.Value = Session["division"].ToString();
            hlbTittle.Value = Session["tittle"].ToString();


            BindDataTableRequestItemUser();
            BindDataTableBarang();
            GetApprover();
            GetITSupport();
            

            if (!Page.IsPostBack)
            {
                GetNamaBarang();
                BindDataTableBarang();
                //int a;
                //string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                //SqlConnection Con = new SqlConnection(path);
                //Con.Open();
                //string query = "select Max(Cast(id as Int)) from RequestItem";
                //SqlCommand cmd = new SqlCommand(query, Con);
                //SqlDataReader dr = cmd.ExecuteReader();
                //if (dr.Read())
                //{
                //    string val = dr[0].ToString();
                //    if (val == "")
                //    {
                //        txtTicketNo.Value = "REQITEM-01";
                //    }
                //    else
                //    {
                //        a = Convert.ToInt32(dr[0].ToString());
                //        a = a + 1;
                //        txtTicketNo.Value = "REQITEM-0" + a.ToString();
                //    }
                //}

            }
        }

        private void GenerateAndDisplayBarcode()
        {
            // Generate barcode
            
            string baseUrl = "http://172.19.160.3:8686/it-admin-system/document_validation.aspx";
            string id = txtTicketNo.Value; // Replace with the actual value for 'id'
            string nik = hlbnikrequester.Value; // Replace with the actual value for 'name'

            // Constructing the URL with parameters
            string data = $"{baseUrl}?id={Uri.EscapeDataString(id)}&nik={Uri.EscapeDataString(nik)}";

            System.Drawing.Image barcodeImage = GenerateBarcodeImage(data);

            // Save the barcode image to a folder
            string folderPath = Server.MapPath("~/Barcode/ReqItem");
            SaveBarcodeImage(barcodeImage, folderPath);

            // Display the barcode image on the page
            DisplayImageOnPage(barcodeImage);
        }

        private void SaveBarcodeImage(System.Drawing.Image barcodeImage, string folderPath)
        {
            // Create the folder if it doesn't exist
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            // Save the barcode image to the folder
            string fileName = "barcode_request_item.png";  // You can customize the file name
            string filePath = Path.Combine(folderPath, fileName);
            barcodeImage.Save(filePath, System.Drawing.Imaging.ImageFormat.Png);
        }

        private System.Drawing.Image GenerateBarcodeImage(string data)
        {
            BarcodeWriter barcodeWriter = new BarcodeWriter();
            barcodeWriter.Format = BarcodeFormat.QR_CODE;
            barcodeWriter.Options = new ZXing.Common.EncodingOptions
            {
                Width = 100,
                Height = 100
            };

            return barcodeWriter.Write(data);
        }

        private void DisplayImageOnPage(System.Drawing.Image barcodeImage)
        {
            // Save the barcode image to a MemoryStream
            using (MemoryStream stream = new MemoryStream())
            {
                barcodeImage.Save(stream, System.Drawing.Imaging.ImageFormat.Png);

                // Set the Image control's properties
                imgQRCode.ImageUrl = "data:image/png;base64," + Convert.ToBase64String(stream.ToArray());
            }
        }

        protected void GetNamaBarang()
        {
            ddlNamaBarang.Items.Clear();
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);

            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_RequestItem";
            sqlcomm.CommandType = CommandType.StoredProcedure;

            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "AddItems");
            sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Value);
            SqlDataReader dr;


            try
            {
                ListItem newItem = new ListItem();
                newItem.Text = "<Select Item>";
                //newItem.Value = "0";
                ddlNamaBarang.Items.Add(newItem);

                Con.Open();
                dr = sqlcomm.ExecuteReader();

                while (dr.Read())
                {
                    newItem = new ListItem();
                    newItem.Text = dr["nama_barang"].ToString();
                   // newItem.Value = dr["id_kategori"].ToString();
                    ddlNamaBarang.Items.Add(newItem);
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

        protected void BindDataTableRequestItemUser()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_RequestItem";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewToUser");
            sqlcomm.Parameters.AddWithValue("@nik_requester", hlbnikrequester.Value);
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

        protected void GetApprover()
        {

            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Employees";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewApprover");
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
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewITSupport");
            sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Value);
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

        protected void ddlITSupport_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void btnITsupport_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlITSupport').modal();", true);
            GetITSupport();
        }

        protected void btnApp_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlApprover').modal();", true);
            GetApprover();
        }

        private string PopulateBodyCancel(string reqby, string reqno, string reqdate, string item, string supportby)
        {

            string body = string.Empty;
            using (StreamReader reader = new StreamReader(Server.MapPath("~/EmailTemplateCancel.html")))
            {
                body = reader.ReadToEnd();
            }
            body = body.Replace("{ReqBy}", reqby);
            //body = body.Replace("{Section}", section);
            //body = body.Replace("{Tittle}", tittle);
            //body = body.Replace("{Branch}", branch);
            body = body.Replace("{ReqNo}", reqno);
            //body = body.Replace("{APPROVER}", approver);
            body = body.Replace("{ReqDate}", reqdate);
            body = body.Replace("{ItemName}", item);
            body = body.Replace("{ITSuport}", supportby);
            return body;
        }

        private async Task SendEmailCancel()
        {
            string body = this.PopulateBodyCancel
            (txtRequester.Value, hlbID.Value, hlbreqdate.Value, hlbitem.Value, hlbitsupport.Value);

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
                            subject = "REQUEST ITEM : " + hlbID.Value,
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
        //        mm.Subject = "REQUEST ITEM : " + hlbID.Value;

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
        //    (txtRequester.Value, hlbID.Value, hlbreqdate.Value, hlbitem.Value, hlbitsupport.Value);
        //    this.SendHtmlFormattedEmailCancel("widhitech@gmail.com", "New article published!", body);

        //}

        private string PopulateBody(string reqby, string reqno, string approver, string reqdate, string item, string supportby)
        {

            string body = string.Empty;
            using (StreamReader reader = new StreamReader(Server.MapPath("~/EmailTemplateRequestItem.html")))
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
            body = body.Replace("{ItemName}", item);
            body = body.Replace("{ITSuport}", supportby);
            return body;
        }

        private async Task SendEmail()
        {
            string body = this.PopulateBody
            (txtRequester.Value, txtTicketNo.Value, txtApprover.Value, txtReqDate.Value, ddlNamaBarang.SelectedItem.Text.ToString(), txtITSupport.Value);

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
                    sqlcomm.CommandText = "sp_IT_STOCK_Attachment_RequestItem";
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

                    
                    GenerateAndDisplayBarcode();
                    ReportViewerRequestItem.ProcessingMode = ProcessingMode.Local;
                    ReportViewerRequestItem.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormRequestItem.rdlc");
                    ReportViewerRequestItem.LocalReport.EnableExternalImages = true;
                    ReportViewerRequestItem.LocalReport.DataSources.Clear();
                    ReportViewerRequestItem.LocalReport.DataSources.Add(new ReportDataSource("DataSetRequestItem", dtb));


                    ReportParameter[] param = new ReportParameter[]
                    {
                        new ReportParameter("Agreement", agreement),
                        new ReportParameter("Statement", statement)
                    };


                    ReportViewerRequestItem.LocalReport.SetParameters(param);

                    ReportViewerRequestItem.LocalReport.Refresh();

                    string FileName = "Request_Item_" + txtTicketNo.Value + ".pdf";
                    string extension;
                    string encoding;
                    string mimeType;
                    string[] streams;
                    Warning[] warnings;
                    Byte[] mybytes = ReportViewerRequestItem.LocalReport.Render("PDF", null,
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
                            toRecipients = new[] { new { emailAddress = new { address = hlbemailapprover.Value.Trim() } }, new { emailAddress = new { address = hlbitsupport.Value.Trim() } } },
                            ccRecipients = new[] { new { emailAddress = new { address = hlbEmailRequester.Value } }, new { emailAddress = new { address = "ylid.ml.it@id.yusen-logistics.com" } } },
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
        //    sqlcomm.CommandText = "sp_IT_STOCK_Attachment_RequestItem";
        //    sqlcomm.CommandType = CommandType.StoredProcedure;
        //    sqlcomm.Parameters.AddWithValue("@ticket_no", txtTicketNo.Value.Trim());

        //    sqlcomm.Connection = Con;
        //    DataTable dtb = new DataTable();
        //    SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

        //    sda.Fill(dtb);
        //    ReportViewerRequestItem.ProcessingMode = ProcessingMode.Local;
        //    ReportViewerRequestItem.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormRequestItem.rdlc");
        //    ReportViewerRequestItem.LocalReport.DataSources.Clear();
        //    ReportViewerRequestItem.LocalReport.DataSources.Add(new ReportDataSource("DataSetRequestItem", dtb));
        //    ReportViewerRequestItem.LocalReport.Refresh();

        //    string FileName = "Request_Item_" + txtTicketNo.Value + ".pdf";
        //    string extension;
        //    string encoding;
        //    string mimeType;
        //    string[] streams;
        //    Warning[] warnings;
        //    Byte[] mybytes = ReportViewerRequestItem.LocalReport.Render("PDF", null,
        //                  out extension, out encoding,
        //                  out mimeType, out streams, out warnings);
        //    using (FileStream fs = File.Create(Server.MapPath("~/Prints/" + FileName)))
        //    {
        //        fs.Write(mybytes, 0, mybytes.Length);
        //    }

        //    using (MailMessage mm = new MailMessage(_SMTPHost, hlbemailapprover.Value.Trim()))
        //    {

        //        mm.CC.Add(new MailAddress("ylid.ml.it@id.yusen-logistics.com"));
        //        mm.CC.Add(new MailAddress(hlbEmailRequester.Value));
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
        //    (txtRequester.Value, txtTicketNo.Value, txtApprover.Value, txtReqDate.Value, ddlNamaBarang.SelectedItem.Text.ToString(),txtITSupport.Value);
        //    this.SendHtmlFormattedEmail("widhitech@gmail.com", "New article published!", body);

        //}

        protected async void btnSave_Click(object sender, EventArgs e)
        {
            if (txtApprover.Value=="" || txtITSupport.Value == "")
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "CheckApproveSupport();", true);
            }
            else if (ddlNamaBarang.SelectedItem.Text.ToString() == "<Select Item>")
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "CheckItemSelect();", true);
            }
            else if (ddlDescription.SelectedItem.Text.ToString() == "Select Problem")
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "CheckProblem();", true);
            }
            else if (txtCompName.Value=="" || txtJumlahItem.Value=="" || txtRemaks.Value=="")
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "CheckEmpty();", true);
            }
            else if (txtRequester.Value == txtApprover.Value && (hlbTittle.Value == "STAFF" || hlbTittle.Value == "ASSISTANT SUPERVISOR" || hlbTittle.Value == "SUPERVISOR"
                || hlbTittle.Value == "SENIOR SUPERVISOR" || hlbTittle.Value == "ASSISTANT MANAGER" || hlbTittle.Value == "MANAGER" || hlbTittle.Value == "SENIOR MANAGER"))
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "CheckSameApprovalAndRequester();", true);
            }
            else
            {
                //DateTime Reqdate = DateTime.ParseExact(txtReqDate.Value, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                DateTime Reqdate = GlobalHelper.ParseFlexibleDate(txtReqDate.Value);

                var note = txtRemaks.Value.Replace("<", "").Replace(">", "").Trim();

                string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                SqlConnection Con = new SqlConnection(path);
                Con.Open();
                SqlCommand sqlcomm = new SqlCommand();
                sqlcomm.CommandText = "sp_IT_STOCK_RequestItem";
                sqlcomm.CommandType = CommandType.StoredProcedure;
                sqlcomm.Connection = Con;
                sqlcomm.Parameters.AddWithValue("@StatementType", "SaveReqItem");
                sqlcomm.Parameters.AddWithValue("@id", Convert.ToInt32(hlbID.Value == "" ? "0" : hlbID.Value));
                sqlcomm.Parameters.AddWithValue("@ticket_no", txtTicketNo.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@nik_requester", hlbnikrequester.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@nik_approver", hlbnikapprover.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@computer_name", txtCompName.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@request_description", ddlDescription.SelectedItem.Text.ToString());
                sqlcomm.Parameters.AddWithValue("@note", /*txtRemaks.Value.Trim()*/ /* HttpUtility.HtmlEncode(note.Trim())*/ note.Trim());
                sqlcomm.Parameters.AddWithValue("@request_date", Reqdate);
                sqlcomm.Parameters.AddWithValue("@finish_date", SqlDateTime.Null);
                sqlcomm.Parameters.AddWithValue("@kode_barang", SqlChars.Null);
                sqlcomm.Parameters.AddWithValue("@jumlah_item", txtJumlahItem.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@nik_itsupport", hlbnikitsupport.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@status_req", "Not Complete");
                sqlcomm.Parameters.AddWithValue("@status_approve", "NOT YET");
                sqlcomm.Parameters.AddWithValue("@item", ddlNamaBarang.SelectedItem.Text.ToString());
                sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Value);
                sqlcomm.Parameters.AddWithValue("@status_item", "In Request");
                //sqlcomm.ExecuteNonQuery();

                object resultTicketNo = sqlcomm.ExecuteScalar();

                if (resultTicketNo != null)
                {
                    Con.Close();
                    txtTicketNo.Value = resultTicketNo.ToString(); // Set nilai ticket_no ke textbox
                    await SendEmail();
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
                    BindDataTableRequestItemUser();
                }

            }
                
            
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {

        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {

        }

        protected void TableRequestItem_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableRequestItem_SelectedIndexChanged(object sender, EventArgs e)
        {
            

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
            //txtNamaBarang.Value = TableBarang.SelectedRow.Cells[2].Text.ToString();
            //txtKodeBarang.Value = TableBarang.SelectedRow.Cells[1].Text.ToString();
            //txtMerk.Value = TableBarang.SelectedRow.Cells[4].Text.ToString();
            //txtTipe.Value = TableBarang.SelectedRow.Cells[5].Text.ToString();
            hlbJmlStock.Value = TableBarang.SelectedRow.Cells[6].Text.ToString();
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
            hlbitsupport.Value = TableITSupport.SelectedRow.Cells[5].Text.ToString();

        }

        protected void TableApprover_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }

        protected void TableApprover_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableApprover_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtApprover.Value = TableApprover.SelectedRow.Cells[2].Text.ToString();
            hlbemailapprover.Value = TableApprover.SelectedRow.Cells[8].Text.ToString();
            hlbnikapprover.Value = TableApprover.SelectedRow.Cells[3].Text.ToString();
        }

        protected void ddlDescription_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void ddlNamaBarang_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        //protected void btnItemNew_Click(object sender, EventArgs e)
        //{
        //    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlReqNewItem').modal();", true);
        //    int a;
        //    string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
        //    SqlConnection Con = new SqlConnection(path);
        //    Con.Open();
        //    string query = "select Max(Cast(id as Int)) from RequestNewItems";
        //    SqlCommand cmd = new SqlCommand(query, Con);
        //    SqlDataReader dr = cmd.ExecuteReader();
        //    if (dr.Read())
        //    {
        //        string val = dr[0].ToString();
        //        if (val == "")
        //        {
        //            hlbTicketNoReqNewItem.Value = "NEWITEM-01";
        //        }
        //        else
        //        {
        //            a = Convert.ToInt32(dr[0].ToString());
        //            a = a + 1;
        //            hlbTicketNoReqNewItem.Value = "NEWITEM-0" + a.ToString();
        //        }
        //    }
        //}

        protected async void btnSubmit_Click(object sender, EventArgs e)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_RequestNewItems";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "Save");
            sqlcomm.Parameters.AddWithValue("@ticket_no", hlbTicketNoReqNewItem.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@nik_requester", hlbnikrequester.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@item_request", txtItemName.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@quantity_request", txtQuantityReqNew.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@note", txtNote.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@status_request", "OPEN");
            sqlcomm.Parameters.AddWithValue("@request_date", txtReqDate.Value.Trim());

            sqlcomm.ExecuteNonQuery();
            Con.Close();
            await SendEmailRequestNewItem();
            Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSubmit();", true);
        }

        private string PopulateBodyReqNewItem(string reqby, string reqno, string reqdate, string item, string note, string status, string quantity)
        {

            string body = string.Empty;
            using (StreamReader reader = new StreamReader(Server.MapPath("~/EmailTemplateRequestNewItems.html")))
            {
                body = reader.ReadToEnd();
            }
            body = body.Replace("{ReqBy}", reqby);
            body = body.Replace("{ReqNo}", reqno);
            body = body.Replace("{NOTE}", note);
            body = body.Replace("{ReqDate}", reqdate);
            body = body.Replace("{ItemName}", item);
            body = body.Replace("{Status}", status);
            body = body.Replace("{Quantity}", quantity);
            return body;
        }

        private async Task SendEmailRequestNewItem()
        {
            string body = this.PopulateBodyReqNewItem
            (txtRequester.Value, hlbTicketNoReqNewItem.Value, txtReqDate.Value, txtItemName.Value, txtNote.Value, "OPEN", txtQuantityReqNew.Value);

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
                            subject = "[REQUEST NEW ITEM] TICKET NO:" + hlbTicketNoReqNewItem.Value,
                            body = new
                            {
                                contentType = "HTML",
                                content = body
                            },
                            toRecipients = new[] { new { emailAddress = new { address = "YLID.ML.IT@id.yusen-logistics.com" } } },
                            ccRecipients = new[] { new { emailAddress = new { address = hlbEmailRequester.Value } } }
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
                        Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSubmit();", true);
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

        //private void SendHtmlFormattedEmailReqNewItem(string recepientEmail, string subject, string body)
        //{
        //    using (MailMessage mm = new MailMessage(_SMTPHost, "YLID.ML.IT@id.yusen-logistics.com"))
        //    {
        //        mm.CC.Add(new MailAddress(hlbEmailRequester.Value));
        //        mm.Subject = "[REQUEST NEW ITEM] TICKET NO:" + hlbTicketNoReqNewItem.Value;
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

        //protected void SendEmailRequestNewItem()
        //{

        //    string body = this.PopulateBodyReqNewItem
        //    (txtRequester.Value, hlbTicketNoReqNewItem.Value, txtReqDate.Value, txtItemName.Value, txtNote.Value, "OPEN", txtQuantityReqNew.Value);
        //    this.SendHtmlFormattedEmailReqNewItem("widhitech@gmail.com", "New article published!", body);

        //}

        protected async void btnCancel_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;

            hlbStatusItem.Value = row.Cells[17].Text.ToString();
            hlbreqdate.Value = row.Cells[9].Text.ToString();
            hlbitem.Value = row.Cells[12].Text.ToString();
            hlbitsupport.Value = row.Cells[15].Text.ToString();
            hlbID.Value = row.Cells[1].Text;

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
                sqlcomm.CommandText = "sp_IT_STOCK_RequestItem";
                sqlcomm.CommandType = CommandType.StoredProcedure;
                sqlcomm.Connection = Con;
                sqlcomm.Parameters.AddWithValue("@StatementType", "UpdateStatus");
                sqlcomm.Parameters.AddWithValue("@ticket_no", row.Cells[1].Text);
                sqlcomm.Parameters.AddWithValue("@status_req", "CANCEL");
                sqlcomm.Parameters.AddWithValue("@status_approve", "CANCEL");
                sqlcomm.Parameters.AddWithValue("@status_item", "CANCEL");
                sqlcomm.ExecuteNonQuery();
                Con.Close();
                await SendEmailCancel();
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncCancel();", true);
                BindDataTableRequestItemUser();
            }
        }
    }
}