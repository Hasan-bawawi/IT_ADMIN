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
using Microsoft.Graph.Models.ExternalConnectors;


namespace IT_ADMIN
{
    public partial class ItemOut : System.Web.UI.Page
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

            if (Session["level_user"].ToString() == "USER")
            {
                Response.Write("<script>alert('Access Denied!!, Administrator Only!'),window.location.href = 'Login.aspx';</script>");
            }
            
            lblNamaBranch.Value = Session["nama_branch"].ToString();
            BindDataTableRequestItemOut();
            BindDataTableBarang();
            
            hlbnikitsupport.Value = Session["nik"].ToString();
            if (!Page.IsPostBack)
            {
                BindDataTableRequestItemOut();
                hlbnikitsupport.Value = Session["nik"].ToString();
                FldReqitem.Visible = false;

                //btnCancel.Attributes.Add("onclick", "javascript:return DeleteConfirm()");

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


        private void GenerateAndDisplayBarcodeApproval()
        {
            // Generate barcode

            string baseUrl = "http://172.19.160.3:8686/it-admin-system/document_validation.aspx";
            string id = txtTicketNo.Value; // Replace with the actual value for 'id'
            string nik = hlbnikapprover.Value; // Replace with the actual value for 'name'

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


        private void GenerateAndDisplayBarcodeITSupport()
        {
            // Generate barcode

            string baseUrl = "http://172.19.160.3:8686/it-admin-system/document_validation.aspx";
            string id = txtTicketNo.Value; // Replace with the actual value for 'id'
            string nik = hlbnikitsupport.Value; // Replace with the actual value for 'name'

            // Constructing the URL with parameters
            string data = $"{baseUrl}?id={Uri.EscapeDataString(id)}&nik={Uri.EscapeDataString(nik)}";

            System.Drawing.Image barcodeImage = GenerateBarcodeImageITSupport(data);

            // Save the barcode image to a folder
            string folderPath = Server.MapPath("~/Barcode/ReqItem");
            SaveBarcodeImageITSupport(barcodeImage, folderPath);

            // Display the barcode image on the page
            DisplayImageOnPageITSupport(barcodeImage);
        }

        private void SaveBarcodeImageITSupport(System.Drawing.Image barcodeImage, string folderPath)
        {
            // Create the folder if it doesn't exist
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            // Save the barcode image to the folder
            string fileName = "barcode_request_item_ITSupport.png";  // You can customize the file name
            string filePath = Path.Combine(folderPath, fileName);
            barcodeImage.Save(filePath, System.Drawing.Imaging.ImageFormat.Png);
        }

        private System.Drawing.Image GenerateBarcodeImageITSupport(string data)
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

        private void DisplayImageOnPageITSupport(System.Drawing.Image barcodeImage)
        {
            // Save the barcode image to a MemoryStream
            using (MemoryStream stream = new MemoryStream())
            {
                barcodeImage.Save(stream, System.Drawing.Imaging.ImageFormat.Png);

                // Set the Image control's properties
                imgQRCode.ImageUrl = "data:image/png;base64," + Convert.ToBase64String(stream.ToArray());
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
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewStockItemProccess");
            sqlcomm.Parameters.AddWithValue("@nama_barang", txtNamaBarang.Value);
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

        protected void BindDataTableRequestItemOut()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_RequestItem";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Value);
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewItemOut");
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableRequestItemOut.DataSource = dtb;
            TableRequestItemOut.DataBind();

            TableRequestItemOut.UseAccessibleHeader = true;
            TableRequestItemOut.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();

        }

        protected void TableRequestItemOut_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableRequestItemOut_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        protected void TableRequestItemOut_RowDataBound(object sender, GridViewRowEventArgs e)
        {

            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                int rowIndex = e.Row.RowIndex;

                TableCell statusCell = e.Row.Cells[4];

                string statusapprove = TableRequestItemOut.DataKeys[rowIndex]["status_approve"].ToString();
                string statusitem = TableRequestItemOut.DataKeys[rowIndex]["status_item"].ToString();
                string statusreq = TableRequestItemOut.DataKeys[rowIndex]["status_req"].ToString();

                LinkButton btnCancel = e.Row.FindControl("btnCancel") as LinkButton;
                LinkButton btnView = e.Row.FindControl("btnView") as LinkButton;
                LinkButton btnSendEmail = e.Row.FindControl("btnSendEmail") as LinkButton;

                if (btnCancel != null) btnCancel.Visible = true;
                if (btnView != null) btnView.Visible = true;

                //untuk debug
                //if (statusitem == "RETURN")
                //{
                    
                //}


                if (btnSendEmail != null) btnSendEmail.Visible = true;
                
                if (statusreq == "CANCEL" || statusapprove == "CANCEL" || statusapprove == "REJECT")
                {
                    statusCell.Text = "Cancel";
                    btnCancel.Visible = false;
                    btnView.Visible = false;                 
                    btnSendEmail.Visible = false;
                    statusCell.ControlStyle.Font.Bold = true;
                    statusCell.ControlStyle.ForeColor = System.Drawing.Color.Black;
                    statusCell.BackColor = System.Drawing.Color.Red;


                }
                else if (statusreq == "Not Complete" && statusapprove == "NOT YET")
                {
                    statusCell.Text = "Not Complete";
                    btnView.Visible = false;
                    statusCell.ControlStyle.Font.Bold = true;
                    statusCell.ControlStyle.ForeColor = System.Drawing.Color.Black;
                    statusCell.BackColor = System.Drawing.ColorTranslator.FromHtml("#a0a0a0");

                }else if (statusreq == "Not Complete" && statusapprove == "APPROVE")
                {

                    statusCell.Text = "Need Execution IT";
                    btnSendEmail.Visible = false;
                    statusCell.ControlStyle.Font.Bold = true;
                    statusCell.ControlStyle.ForeColor = System.Drawing.Color.Black;
                    statusCell.BackColor = System.Drawing.Color.LightGreen;

                }
                else if (statusreq == "Complete"  && statusitem == "RETURN")
                {

                    statusCell.Text = "Complete - RETURN";
                    btnCancel.Visible = false;
                    btnView.Visible = false;
                    btnSendEmail.Visible = false;
                    statusCell.ControlStyle.Font.Bold = true;
                    statusCell.ControlStyle.ForeColor = System.Drawing.Color.Black;
                    statusCell.BackColor = System.Drawing.Color.LightBlue;

                }
                else if (statusreq == "Complete"  && statusitem == "OUT")
                {
                    statusCell.Text = "Complete";
                    btnCancel.Visible = false;
                    btnView.Visible = false;
                    btnSendEmail.Visible = false;
                    statusCell.ControlStyle.Font.Bold = true;
                    statusCell.ControlStyle.ForeColor = System.Drawing.Color.Black;
                    statusCell.BackColor = System.Drawing.Color.LightBlue;

                } 


            }

        }


        private string PopulateBody(string reqby, string reqno, string finished, string reqdate, string item, string supportby)
        {

            string body = string.Empty;
            using (StreamReader reader = new StreamReader(Server.MapPath("~/EmailTempleteRequestItemFinished.html")))
            {
                body = reader.ReadToEnd();
            }
            body = body.Replace("{REQUESTER}", reqby);
            //body = body.Replace("{STATUS}", status);
            //body = body.Replace("{Tittle}", tittle);
            //body = body.Replace("{Branch}", branch);
            body = body.Replace("{ReqNo}", reqno);
            body = body.Replace("{Finished}", finished);
            body = body.Replace("{ReqDate}", reqdate);
            body = body.Replace("{ItemName}", item);
            body = body.Replace("{ITSuport}", supportby);
            return body;
        }


        private async Task SendEmail()
        {
            string body = this.PopulateBody
            (txtRequester.Value, txtTicketNo.Value, txtFinishDate.Value, txtReqDate.Value, txtNamaBarang.Value, txtSupportIT.Value);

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
                    sqlcomm.CommandText = "sp_IT_STOCK_Attachment_RequestItemFinish";
                    sqlcomm.CommandType = CommandType.StoredProcedure;
                    sqlcomm.Parameters.AddWithValue("@ticket_no", txtTicketNo.Value.Trim());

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


                    GenerateAndDisplayBarcode();
                    GenerateAndDisplayBarcodeApproval();
                    GenerateAndDisplayBarcodeITSupport();
                    RequestItemOut.ProcessingMode = ProcessingMode.Local;
                    RequestItemOut.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormRequestItemFinish.rdlc");
                    RequestItemOut.LocalReport.EnableExternalImages = true;
                    RequestItemOut.LocalReport.DataSources.Clear();
                    RequestItemOut.LocalReport.DataSources.Add(new ReportDataSource("DataSetRequestItemFinish", dtb));


                    ReportParameter[] param = new ReportParameter[]
                    {
                        new ReportParameter("Agreement", agreement),
                        new ReportParameter("Statement", statement)
                    };

                    RequestItemOut.LocalReport.SetParameters(param);

                    RequestItemOut.LocalReport.Refresh();

                    string FileName = "Request_Item_" + txtTicketNo.Value + ".pdf";
                    string extension;
                    string encoding;
                    string mimeType;
                    string[] streams;
                    Warning[] warnings;
                    Byte[] mybytes = RequestItemOut.LocalReport.Render("PDF", null,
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
                            toRecipients = new[] { new { emailAddress = new { address = hlbemailrequester.Value.Trim() } } },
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




        protected async void btnSendEmail_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;
            int rowIndex = row.RowIndex;
            txtTicketNo.Value = row.Cells[1].Text.ToString();
            txtReqDate.Value = row.Cells[2].Text.ToString();
            txtRequester.Value = row.Cells[5].Text.ToString();
            txtApprover.Value = row.Cells[6].Text.ToString();
            txtNamaBarang.Value = row.Cells[12].Text.ToString();
            txtSupportIT.Value = row.Cells[7].Text.ToString();
            hlbemailapprover.Value = /*row.Cells[6].Text.ToString();*/ TableRequestItemOut.DataKeys[rowIndex]["EmailApprover"].ToString();
            hlbemailrequester.Value = /*row.Cells[5].Text.ToString();*/ TableRequestItemOut.DataKeys[rowIndex]["EmailRequester"].ToString();
            hlbnikrequester.Value = /*row.Cells[5].Text.ToString();*/ TableRequestItemOut.DataKeys[rowIndex]["nik_requester"].ToString();

            await SendEmailReminderEmailNeedApproveReqItem();
            BindDataTableRequestItemOut();

        }



        //private void SendHtmlFormattedEmail(string recepientEmail, string subject, string body)
        //{
        //    string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
        //    SqlConnection Con = new SqlConnection(path);
        //    Con.Open();
        //    SqlCommand sqlcomm = new SqlCommand();
        //    sqlcomm.CommandText = "sp_IT_STOCK_Attachment_RequestItemFinish";
        //    sqlcomm.CommandType = CommandType.StoredProcedure;
        //    sqlcomm.Parameters.AddWithValue("@ticket_no", txtTicketNo.Value.Trim());

        //    sqlcomm.Connection = Con;
        //    DataTable dtb = new DataTable();
        //    SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

        //    sda.Fill(dtb);
        //    RequestItemOut.ProcessingMode = ProcessingMode.Local;
        //    RequestItemOut.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormRequestItemFinish.rdlc");
        //    RequestItemOut.LocalReport.DataSources.Clear();
        //    RequestItemOut.LocalReport.DataSources.Add(new ReportDataSource("DataSetRequestItemFinish", dtb));
        //    RequestItemOut.LocalReport.Refresh();

        //    string FileName = "Request_Item_" + txtTicketNo.Value + ".pdf";
        //    string extension;
        //    string encoding;
        //    string mimeType;
        //    string[] streams;
        //    Warning[] warnings;
        //    Byte[] mybytes = RequestItemOut.LocalReport.Render("PDF", null,
        //                  out extension, out encoding,
        //                  out mimeType, out streams, out warnings);
        //    using (FileStream fs = File.Create(Server.MapPath("~/Prints/" + FileName)))
        //    {
        //        fs.Write(mybytes, 0, mybytes.Length);
        //    }
        //    using (MailMessage mm = new MailMessage(_SMTPHost, hlbemailrequester.Value.Trim()))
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
        //    (txtRequester.Value, txtTicketNo.Value, txtFinishDate.Value, txtReqDate.Value, txtNamaBarang.Value, txtSupportIT.Value);
        //    this.SendHtmlFormattedEmail("widhitech@gmail.com", "New article published!", body);

        //}

        protected void StockRegular_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;

            txtKodeBarang.Value = row.Cells[3].Text.ToString();
            txtkodestok.Value = row.Cells[2].Text.ToString();
            txtMerk.Value = row.Cells[6].Text.ToString();
            hlbJmlStock.Value = row.Cells[8].Text.ToString();
            BindDataTableRequestItemOut();
        
        }

        //protected void StockReturn_Click(object sender, EventArgs e)
        //{
        //    Button btn = (Button)sender;
        //    GridViewRow row = (GridViewRow)btn.NamingContainer;

        //    txtKodeBarang.Value = row.Cells[3].Text.ToString();
        //    txtMerk.Value = row.Cells[6].Text.ToString();
        //    hlbJmlStockReturn.Value = row.Cells[9].Text.ToString();
        //    BindDataTableRequestItemOut();
        //}

        protected async void SaveDataStockRegular()
        {
            Int32 jml;
            Int32 stok;
            
            jml = Convert.ToInt32(txtJmlItem.Value);
            stok = Convert.ToInt32(hlbJmlStock.Value);
            

            if (jml == 0 || jml > stok)
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "OutOfStock();", true);
                hlbJmlStock.Value = "";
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
                sqlcomm.Parameters.AddWithValue("@StatementType", "SaveFinishStockRegular");
                sqlcomm.Parameters.AddWithValue("@ticket_no", txtTicketNo.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@finish_date", txtFinishDate.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@status_req", "Complete");
                sqlcomm.Parameters.AddWithValue("@status_item", "OUT");
                sqlcomm.Parameters.AddWithValue("@kode_barang", txtKodeBarang.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@kode_stok", txtkodestok.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@jumlah", txtJmlItem.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@jumlah_item", txtJmlItem.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@nik_itsupport", hlbnikitsupport.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@item", txtNamaBarang.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@note", txtNote.Value.Trim());
                sqlcomm.ExecuteNonQuery();
                await SendEmail();
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
                BindDataTableRequestItemOut();
            }
            
        }


        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("ItemOut.aspx");

        }
        protected async void SaveDataStockReturn()
        {
            Int32 jml;
            Int32 stok;

            jml = Convert.ToInt32(txtJmlItem.Value);
            stok = Convert.ToInt32(hlbJmlStockReturn.Value);


            if (jml == 0 || jml > stok)
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "OutOfStock();", true);
                hlbJmlStockReturn.Value = "";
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
                sqlcomm.Parameters.AddWithValue("@StatementType", "SaveFinishStockReturn");
                sqlcomm.Parameters.AddWithValue("@ticket_no", txtTicketNo.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@finish_date", txtFinishDate.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@status_req", "Complete");
                sqlcomm.Parameters.AddWithValue("@status_item", "OUT");
                sqlcomm.Parameters.AddWithValue("@kode_barang", txtKodeBarang.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@jumlah", txtJmlItem.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@jumlah_item", txtJmlItem.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@nik_itsupport", hlbnikitsupport.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@item", txtNamaBarang.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@note", txtNote.Value.Trim());
                sqlcomm.ExecuteNonQuery();
                await SendEmail();
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
                BindDataTableRequestItemOut();
            }

        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (hlbJmlStockReturn.Value=="")
            {
                SaveDataStockRegular();
            }
            else
            {
                SaveDataStockReturn();
            }
          
        }


        protected void TableBarang_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                //change it according your cell number or find element
                Int32 stok;
                stok = Convert.ToInt32(e.Row.Cells[8].Text.ToString());
                TableCell statusCell = e.Row.Cells[1];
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
                    e.Row.Cells[2].BackColor = System.Drawing.Color.Yellow;
                    e.Row.Cells[3].BackColor = System.Drawing.Color.Yellow;
                    e.Row.Cells[4].BackColor = System.Drawing.Color.Yellow;
                    e.Row.Cells[5].BackColor = System.Drawing.Color.Yellow;
                    e.Row.Cells[6].BackColor = System.Drawing.Color.Yellow;
                    e.Row.Cells[7].BackColor = System.Drawing.Color.Yellow;
                    e.Row.Cells[8].BackColor = System.Drawing.Color.Yellow;
                    e.Row.Cells[9].BackColor = System.Drawing.Color.Yellow;
                }
                else if (stok == 0)
                {
                    // e.Row.Cells[5].BackColor = System.Drawing.Color.Red;
                    statusCell.Text = "Habis";
                    statusCell.ControlStyle.Font.Bold = true;
                    statusCell.ControlStyle.ForeColor = System.Drawing.Color.White;
                    statusCell.BackColor = System.Drawing.Color.Red;
                    e.Row.Cells[2].BackColor = System.Drawing.Color.Red;
                    e.Row.Cells[3].BackColor = System.Drawing.Color.Red;
                    e.Row.Cells[4].BackColor = System.Drawing.Color.Red;
                    e.Row.Cells[5].BackColor = System.Drawing.Color.Red;
                    e.Row.Cells[6].BackColor = System.Drawing.Color.Red;
                    e.Row.Cells[7].BackColor = System.Drawing.Color.Red;
                    e.Row.Cells[8].BackColor = System.Drawing.Color.Red;
                    e.Row.Cells[9].BackColor = System.Drawing.Color.Red;


                    e.Row.Cells[2].ControlStyle.ForeColor = System.Drawing.Color.White;
                    e.Row.Cells[3].ControlStyle.ForeColor = System.Drawing.Color.White;
                    e.Row.Cells[4].ControlStyle.ForeColor = System.Drawing.Color.White;
                    e.Row.Cells[5].ControlStyle.ForeColor = System.Drawing.Color.White;
                    e.Row.Cells[6].ControlStyle.ForeColor = System.Drawing.Color.White;
                    e.Row.Cells[7].ControlStyle.ForeColor = System.Drawing.Color.White;
                    e.Row.Cells[8].ControlStyle.ForeColor = System.Drawing.Color.White;
                    e.Row.Cells[9].ControlStyle.ForeColor = System.Drawing.Color.White;

                }
                else
                {
                    // e.Row.Cells[5].BackColor = System.Drawing.Color.Yellow;
                    statusCell.Text = "Cukup";
                    statusCell.ControlStyle.Font.Bold = true;
                    statusCell.ControlStyle.ForeColor = System.Drawing.Color.White;
                    statusCell.BackColor = System.Drawing.Color.Green;
                    e.Row.Cells[2].BackColor = System.Drawing.Color.Green;
                    e.Row.Cells[3].BackColor = System.Drawing.Color.Green;
                    e.Row.Cells[4].BackColor = System.Drawing.Color.Green;
                    e.Row.Cells[5].BackColor = System.Drawing.Color.Green;
                    e.Row.Cells[6].BackColor = System.Drawing.Color.Green;
                    e.Row.Cells[7].BackColor = System.Drawing.Color.Green;
                    e.Row.Cells[8].BackColor = System.Drawing.Color.Green;
                    e.Row.Cells[9].BackColor = System.Drawing.Color.Green;


                    e.Row.Cells[2].ControlStyle.ForeColor = System.Drawing.Color.White;
                    e.Row.Cells[3].ControlStyle.ForeColor = System.Drawing.Color.White;
                    e.Row.Cells[4].ControlStyle.ForeColor = System.Drawing.Color.White;
                    e.Row.Cells[5].ControlStyle.ForeColor = System.Drawing.Color.White;
                    e.Row.Cells[6].ControlStyle.ForeColor = System.Drawing.Color.White;
                    e.Row.Cells[7].ControlStyle.ForeColor = System.Drawing.Color.White;
                    e.Row.Cells[8].ControlStyle.ForeColor = System.Drawing.Color.White;
                    e.Row.Cells[9].ControlStyle.ForeColor = System.Drawing.Color.White;

                }
            }
        }

        protected void TableBarang_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableBarang_SelectedIndexChanged(object sender, EventArgs e)
        {

            

        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlBarang').modal();", true);
            BindDataTableBarang();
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

        protected void GetItemName()
        {

            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_RequestItem";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "AddItems");
            sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Value);
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableItem.DataSource = dtb;
            TableItem.DataBind();

            TableItem.UseAccessibleHeader = true;
            TableItem.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();
        }


        protected void btnEdit_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlITSupport').modal();", true);
            GetITSupport();
            BindDataTableRequestItemOut();
        }

        protected void TableITSupport_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }

        protected void TableITSupport_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableITSupport_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtSupportIT.Value = TableITSupport.SelectedRow.Cells[1].Text.ToString();
            hlbnikitsupport.Value = TableITSupport.SelectedRow.Cells[2].Text.ToString();
            BindDataTableRequestItemOut();
        }

        protected void btnEditItem_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlItem').modal();", true);
            GetItemName();
            BindDataTableRequestItemOut();
        }

        protected void TableItem_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }

        protected void TableItem_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableItem_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindDataTableRequestItemOut();
            txtNamaBarang.Value = TableItem.SelectedRow.Cells[1].Text.ToString();
        }

        protected void btnEditQuantity_Click(object sender, EventArgs e)
        {
            BindDataTableRequestItemOut();
            txtJmlItem.Disabled = false;
        }

        protected void btnView_Click(object sender, EventArgs e)
        {
            BindDataTableRequestItemOut();
            
            LinkButton btn = (LinkButton)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;
            int rowIndex = row.RowIndex;

            string emailreq = TableRequestItemOut.DataKeys[rowIndex]["EmailRequester"].ToString();
            string emailapprover = TableRequestItemOut.DataKeys[rowIndex]["EmailApprover"].ToString();
            string emailsupport = TableRequestItemOut.DataKeys[rowIndex]["EmailSupport"].ToString();
            string nikreq = TableRequestItemOut.DataKeys[rowIndex]["nik_requester"].ToString();
            string nikapprover = TableRequestItemOut.DataKeys[rowIndex]["nik_approver"].ToString();
            string nikitsupport = TableRequestItemOut.DataKeys[rowIndex]["nik_itsupport"].ToString();

            FldTabItemout.Visible = false;
            FldReqitem.Visible = true;
            txtFinishDate.Disabled = false;
            
            txtTicketNo.Value = row.Cells[1].Text.ToString();
            txtRequester.Value = row.Cells[5].Text.ToString();
            txtNamaBarang.Value = row.Cells[12].Text.ToString();
            txtDescription.Value = row.Cells[9].Text.ToString();
            txtJmlItem.Value = row.Cells[13].Text.ToString();
            txtNote.Value = row.Cells[10].Text.ToString();
            txtApprover.Value = row.Cells[6].Text.ToString();
            txtReqDate.Value = row.Cells[2].Text.ToString();
            txtSupportIT.Value = row.Cells[7].Text.ToString();
            hlbemailapprover.Value = emailapprover;
            hlbemailrequester.Value = emailreq;
            hlbnikrequester.Value = nikreq;
            hlbnikapprover.Value = nikapprover;
            hlbnikitsupport.Value = nikitsupport;
            //hlbemailrequester.Value = row.Cells[5].Text.ToString(); //isi pakai datakeys
            //hlbemailapprover.Value = row.Cells[8].Text.ToString();  //isi pakai datakeys

            //hlbnikrequester.Value = row.Cells[3].Text.ToString();  //isi pakai datakeys
            //hlbnikapprover.Value = row.Cells[6].Text.ToString();  //isi pakai datakeys
            //hlbnikitsupport.Value = row.Cells[17].Text.ToString();  //isi pakai datakeys
        }

        //protected void DeleteRecord(int ticketno)
        //{
        //    string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
        //    SqlConnection Con = new SqlConnection(path);
        //    Con.Open();
        //    SqlCommand sqlcomm = new SqlCommand();
        //    sqlcomm.CommandText = "sp_IT_STOCK_RequestItem";
        //    sqlcomm.CommandType = CommandType.StoredProcedure;
        //    sqlcomm.Connection = Con;
        //    sqlcomm.Parameters.AddWithValue("@StatementType", "UpdateStatus");
        //    sqlcomm.Parameters.AddWithValue("@ticket_no", ticketno);
        //    sqlcomm.Parameters.AddWithValue("@status_req", "CANCEL");
        //    sqlcomm.Parameters.AddWithValue("@status_approve", "CANCEL");
        //    sqlcomm.Parameters.AddWithValue("@status_item", "CANCEL");
        //    sqlcomm.ExecuteNonQuery();
        //    Con.Close();
        //}


        
        protected void btnFilter_Click(object sender, EventArgs e)
        {

            string selectedBranch = ddlBranch.SelectedValue;
            string selectedStatus = ddlStatus.SelectedValue;

            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_RequestItem";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@nama_branch", selectedBranch.ToString());
            sqlcomm.Parameters.AddWithValue("@statusindex", selectedStatus.ToString());
            sqlcomm.Parameters.AddWithValue("@StatementType", "FilterIndex");
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableRequestItemOut.DataSource = dtb;
            TableRequestItemOut.DataBind();

            TableRequestItemOut.UseAccessibleHeader = true;
            TableRequestItemOut.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();


        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;
            BindDataTableRequestItemOut();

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
            Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncCancel();", true);
        }

        private string PopulateBodyReminderEmailNeedApproveReqItem(string reqby, string reqno, string approver, string reqdate, string item, string supportby)
        {

            string body = string.Empty;
            using (StreamReader reader = new StreamReader(Server.MapPath("~/EmailTempleteReminderNeedApproveReqItem.html")))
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





        private async Task SendEmailReminderEmailNeedApproveReqItem()
        {
            string body = this.PopulateBodyReminderEmailNeedApproveReqItem
            (txtRequester.Value, txtTicketNo.Value, txtApprover.Value, txtReqDate.Value, txtNamaBarang.Value, txtSupportIT.Value);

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
                    GenerateAndDisplayBarcode();
                    RequestItemOut.ProcessingMode = ProcessingMode.Local;
                    RequestItemOut.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormRequestItem.rdlc");
                    RequestItemOut.LocalReport.EnableExternalImages = true;
                    RequestItemOut.LocalReport.DataSources.Clear();
                    RequestItemOut.LocalReport.DataSources.Add(new ReportDataSource("DataSetRequestItem", dtb));
                    RequestItemOut.LocalReport.Refresh();

                    string FileName = "Request_Item_" + txtTicketNo.Value + ".pdf";
                    string extension;
                    string encoding;
                    string mimeType;
                    string[] streams;
                    Warning[] warnings;
                    Byte[] mybytes = RequestItemOut.LocalReport.Render("PDF", null,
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
                            subject = "REMINDER FOR REQUEST ITEM : " + txtTicketNo.Value,
                            body = new
                            {
                                contentType = "HTML",
                                content = body
                            },
                            toRecipients = new[] { new { emailAddress = new { address = hlbemailapprover.Value.Trim() } } },
                            ccRecipients = new[] { new { emailAddress = new { address = hlbemailrequester.Value } }, new { emailAddress = new { address = "ylid.ml.it@id.yusen-logistics.com" } } },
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
            catch (Exception ex)
            {
                // Handle exceptions
                Response.Write(ex.ToString());
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FailedSend();", true);
            }
        }






        //protected void btnCancel_Click(object sender, EventArgs e)
        //{
        //    foreach (GridViewRow grow in TableRequestItemOut.Rows)
        //    {
        //        //Searching CheckBox("chkSelect") in an individual row of Grid  
        //        CheckBox chkdel = (CheckBox)grow.FindControl("chkSelect");
        //        //If CheckBox is checked than delete the record with particular empid  
        //        if (chkdel.Checked)
        //        {
        //            int ticketno = Convert.ToInt32(grow.Cells[2].Text);
        //            DeleteRecord(ticketno);
        //        }
        //    }
        //    //Displaying the Data in GridView  
        //    BindDataTableRequestItemOut();
        //    Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncCancel();", true);
        //}
    }
}