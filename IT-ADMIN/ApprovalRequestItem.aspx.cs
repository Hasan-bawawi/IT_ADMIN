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
using ZXing;

namespace IT_ADMIN
{
    public partial class ApprovalRequestItem : System.Web.UI.Page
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
            BindDataTableRequestItemUser();
            hlbNIKApprover.Value = Session["nik"].ToString();
            if (!Page.IsPostBack)
            {
                BindDataTableRequestItemUser();
                BindDataTableRequestItemApproved();
                hlbNIKApprover.Value = Session["nik"].ToString();
                

            }
        }

        private void GenerateAndDisplayBarcode()
        {
            // Generate barcode

            string baseUrl = "http://172.19.160.3:8686/it-admin-system/document_validation.aspx";
            string id = txtTicketNo.Value; // Replace with the actual value for 'id'
            string nik = hlbNIKRequester.Value; // Replace with the actual value for 'name'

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


        private void GenerateAndDisplayBarcodeApproval()
        {
            // Generate barcode

            string baseUrl = "http://172.19.160.3:8686/it-admin-system/document_validation.aspx";
            string id = txtTicketNo.Value; // Replace with the actual value for 'id'
            string nik = hlbNIKApprover.Value; // Replace with the actual value for 'name'

            // Constructing the URL with parameters
            string data = $"{baseUrl}?id={Uri.EscapeDataString(id)}&nik={Uri.EscapeDataString(nik)}";

            System.Drawing.Image barcodeImage = GenerateBarcodeImageApproval(data);

            // Save the barcode image to a folder
            string folderPath = Server.MapPath("~/Barcode/ReqItem");
            SaveBarcodeImageApproval(barcodeImage, folderPath);

            // Display the barcode image on the page
            DisplayImageOnPageApproval(barcodeImage);
        }

        private void SaveBarcodeImageApproval(System.Drawing.Image barcodeImage, string folderPath)
        {
            // Create the folder if it doesn't exist
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            // Save the barcode image to the folder
            string fileName = "barcode_request_item_approval.png";  // You can customize the file name
            string filePath = Path.Combine(folderPath, fileName);
            barcodeImage.Save(filePath, System.Drawing.Imaging.ImageFormat.Png);
        }

        private System.Drawing.Image GenerateBarcodeImageApproval(string data)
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

        private void DisplayImageOnPageApproval(System.Drawing.Image barcodeImage)
        {
            // Save the barcode image to a MemoryStream
            using (MemoryStream stream = new MemoryStream())
            {
                barcodeImage.Save(stream, System.Drawing.Imaging.ImageFormat.Png);

                // Set the Image control's properties
                imgQRCode.ImageUrl = "data:image/png;base64," + Convert.ToBase64String(stream.ToArray());
            }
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
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewApproval");
            sqlcomm.Parameters.AddWithValue("@nik_approver", hlbNIKApprover.Value);
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableApprovalRequestItem.DataSource = dtb;
            TableApprovalRequestItem.DataBind();

            TableApprovalRequestItem.UseAccessibleHeader = true;
            TableApprovalRequestItem.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();


        }

        protected void BindDataTableRequestItemApproved()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_RequestItem";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewApproved");
            sqlcomm.Parameters.AddWithValue("@nik_approver", hlbNIKApprover.Value);
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableApprove.DataSource = dtb;
            TableApprove.DataBind();

            TableApprove.UseAccessibleHeader = true;
            TableApprove.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();


        }

        protected void TableApprovalRequestItem_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableApprovalRequestItem_SelectedIndexChanged(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlApproveRequestItem').modal();", true);
            txtTicketNo.Value = TableApprovalRequestItem.SelectedRow.Cells[1].Text.ToString();
            hlbNIKRequester.Value = TableApprovalRequestItem.SelectedRow.Cells[2].Text.ToString();
            txtRequester.Value = TableApprovalRequestItem.SelectedRow.Cells[3].Text.ToString();
           // txtItemCode.Value = TableApprovalRequestItem.SelectedRow.Cells[12].Text.ToString();
            txtNamaBarang.Value = TableApprovalRequestItem.SelectedRow.Cells[13].Text.ToString();
            //txtMerk.Value = TableApprovalRequestItem.SelectedRow.Cells[14].Text.ToString();
            txtCompName.Value = TableApprovalRequestItem.SelectedRow.Cells[7].Text.ToString();
            txtDescription.Value = TableApprovalRequestItem.SelectedRow.Cells[8].Text.ToString();
            txtJumlahItem.Value = TableApprovalRequestItem.SelectedRow.Cells[14].Text.ToString();
            txtRemaks.Value = TableApprovalRequestItem.SelectedRow.Cells[9].Text.ToString();
            txtApprover.Value = TableApprovalRequestItem.SelectedRow.Cells[6].Text.ToString();
            txtReqDate.Value = TableApprovalRequestItem.SelectedRow.Cells[10].Text.ToString();
            lblEmailItSupport.Text = TableApprovalRequestItem.SelectedRow.Cells[17].Text.ToString();
            txtSupportIT.Value = TableApprovalRequestItem.SelectedRow.Cells[16].Text.ToString();
            lblEmailRequester.Text = TableApprovalRequestItem.SelectedRow.Cells[4].Text.ToString();
            
            int a;
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            string query = "select Max(Cast(id as Int)) from ApprovalRequestItem";
            SqlCommand cmd = new SqlCommand(query, Con);
            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                string val = dr[0].ToString();
                if (val == "")
                {
                    txtNoApp.Value = "APRI-01";
                }
                else
                {
                    a = Convert.ToInt32(dr[0].ToString());
                    a = a + 1;
                    txtNoApp.Value = "APRI-0" + a.ToString();

                }
            }
        }

        protected void ddlApproval_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private string PopulateBody(string reqby, string status, string reqno, string approver, string reqdate, string item, string supportby)
        {

            string body = string.Empty;
            using (StreamReader reader = new StreamReader(Server.MapPath("~/EmailTemplateApprovalRequestItem.html")))
            {
                body = reader.ReadToEnd();
            }
            body = body.Replace("{REQUESTER}", reqby);
            body = body.Replace("{STATUS}", status);
            //body = body.Replace("{Tittle}", tittle);
            //body = body.Replace("{Branch}", branch);
            body = body.Replace("{ReqNo}", reqno);
            body = body.Replace("{ApproveBy}", approver);
            body = body.Replace("{ReqDate}", reqdate);
            body = body.Replace("{ItemName}", item);
            body = body.Replace("{ITSuport}", supportby);
            return body;
        }

        private async Task SendEmail()
        {
            string body = this.PopulateBody
            (txtRequester.Value, ddlApproval.SelectedItem.Text.ToString(), txtTicketNo.Value, txtApprover.Value, txtReqDate.Value, txtNamaBarang.Value, txtSupportIT.Value);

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
                    sqlcomm.CommandText = "sp_IT_STOCK_Attachment_ApprovalRequestItem";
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
                    GenerateAndDisplayBarcodeApproval();
                    ApproveRequestItem.ProcessingMode = ProcessingMode.Local;
                    ApproveRequestItem.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormApprovalRequestItem.rdlc");
                    ApproveRequestItem.LocalReport.EnableExternalImages = true;
                    ApproveRequestItem.LocalReport.DataSources.Clear();
                    ApproveRequestItem.LocalReport.DataSources.Add(new ReportDataSource("DataSetApprovalRequestItem", dtb));
                    ApproveRequestItem.LocalReport.EnableExternalImages = true;


                    ReportParameter[] param = new ReportParameter[]
                    {
                                new ReportParameter("Agreement", agreement),
                                new ReportParameter("Statement", statement)
                    };


                    ApproveRequestItem.LocalReport.SetParameters(param);


                    ApproveRequestItem.LocalReport.Refresh();

                    string FileName = "Request_Item_" + txtTicketNo.Value + ".pdf";
                    string extension;
                    string encoding;
                    string mimeType;
                    string[] streams;
                    Warning[] warnings;
                    Byte[] mybytes = ApproveRequestItem.LocalReport.Render("PDF", null,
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
                            toRecipients = new[] { new { emailAddress = new { address = lblEmailRequester.Text.Trim() } } },
                            ccRecipients = new[] { new { emailAddress = new { address = "ylid.ml.it@id.yusen-logistics.com" } } },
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
        //    sqlcomm.CommandText = "sp_IT_STOCK_Attachment_ApprovalRequestItem";
        //    sqlcomm.CommandType = CommandType.StoredProcedure;
        //    sqlcomm.Parameters.AddWithValue("@ticket_no", txtTicketNo.Value.Trim());

        //    sqlcomm.Connection = Con;
        //    DataTable dtb = new DataTable();
        //    SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

        //    sda.Fill(dtb);
        //    ApproveRequestItem.ProcessingMode = ProcessingMode.Local;
        //    ApproveRequestItem.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormApprovalRequestItem.rdlc");
        //    ApproveRequestItem.LocalReport.DataSources.Clear();
        //    ApproveRequestItem.LocalReport.DataSources.Add(new ReportDataSource("DataSetApprovalRequestItem", dtb));
        //    ApproveRequestItem.LocalReport.Refresh();

        //    string FileName = "Request_Item_" + txtTicketNo.Value + ".pdf";
        //    string extension;
        //    string encoding;
        //    string mimeType;
        //    string[] streams;
        //    Warning[] warnings;
        //    Byte[] mybytes = ApproveRequestItem.LocalReport.Render("PDF", null,
        //                  out extension, out encoding,
        //                  out mimeType, out streams, out warnings);
        //    using (FileStream fs = File.Create(Server.MapPath("~/Prints/" + FileName)))
        //    {
        //        fs.Write(mybytes, 0, mybytes.Length);
        //    }
        //    using (MailMessage mm = new MailMessage(_SMTPHost, lblEmailRequester.Text.Trim()))
        //    {
        //        mm.CC.Add(new MailAddress("ylid.ml.it@id.yusen-logistics.com"));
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
        //    (txtRequester.Value, ddlApproval.SelectedItem.Text.ToString(), txtTicketNo.Value, txtApprover.Value, txtReqDate.Value, txtNamaBarang.Value, txtSupportIT.Value);
        //    this.SendHtmlFormattedEmail("widhitech@gmail.com", "New article published!", body);

        //}

        protected async void btnSave_Click(object sender, EventArgs e)
        {
            if (ddlApproval.SelectedItem.Text.ToString() == "Select Approval" || txtAppDate.Value == "")
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "CheckApproval();", true);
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
                sqlcomm.Parameters.AddWithValue("@StatementType", "SaveApproval");
                sqlcomm.Parameters.AddWithValue("@id", Convert.ToInt32(hlbID.Value == "" ? "0" : hlbID.Value));
                sqlcomm.Parameters.AddWithValue("@kode_approve", txtNoApp.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@ticket_no", txtTicketNo.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@status_approve", ddlApproval.SelectedItem.Text.ToString());
                sqlcomm.Parameters.AddWithValue("@tgl_approve", txtAppDate.Value.Trim());


                sqlcomm.ExecuteNonQuery();
                await SendEmail();
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
                BindDataTableRequestItemUser();
            }
            
        }

        protected void TableApprove_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableApprove_SelectedIndexChanged(object sender, EventArgs e)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Attachment_RequestItemFinish";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Parameters.AddWithValue("@ticket_no", TableApprove.SelectedRow.Cells[1].Text);


            sqlcomm.Connection = Con;
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);

            dtb.Columns.Add("Lang", typeof(string));
            string lang = "ID";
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


            ReportViewerRequestItem.ProcessingMode = ProcessingMode.Local;
            ReportViewerRequestItem.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormRequestItemFinish.rdlc");
            ReportViewerRequestItem.LocalReport.DataSources.Clear();
            ReportViewerRequestItem.LocalReport.DataSources.Add(new ReportDataSource("DataSetRequestItemFinish", dtb));
            ReportViewerRequestItem.LocalReport.EnableExternalImages = true;


            ReportParameter[] param = new ReportParameter[]
            {
                   new ReportParameter("Agreement", agreement),
                   new ReportParameter("Statement", statement)
            };


            ReportViewerRequestItem.LocalReport.SetParameters(param);


            ReportViewerRequestItem.LocalReport.Refresh();

            string FileName = "Request_Item_" + TableApprove.SelectedRow.Cells[1].Text + ".pdf";
            string extension;
            string encoding;
            string mimeType;
            string[] streams;
            Warning[] warnings;
            Byte[] mybytes = ReportViewerRequestItem.LocalReport.Render("PDF", null,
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