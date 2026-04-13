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
    public partial class Purchase : System.Web.UI.Page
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
            lblNamaBranch.Text = Session["nama_branch"].ToString();
            hblNIK.Value = Session["nik"].ToString();
            txtRequester.Value = Session["fullname"].ToString();
            txtPosition.Value = Session["tittle"].ToString();
            txtSection.Value = Session["section"].ToString();
            if (Page.IsPostBack)
            {
                GetDataTableBeli();
                BindDataTableBarang();
                GetApprover();
                
                divBtnAddCart.Visible = false;
                divBtnSave.Visible = false;
                divBtnUpdate.Visible = false;
                divBtnDelete.Visible = false;
                txtDescription.Disabled = false;
                txtJumlahBeli.Disabled = false;
                txtRemaks.Disabled = false;


            }
            if (!IsPostBack)
            {
                GetDataUOM();
            }


        }

        protected void GetDataUOM()
        {
            ddlUOM.Items.Clear();
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);

            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Purchase";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "AddUnit");

            SqlDataReader dr;

            try
            {
                System.Web.UI.WebControls.ListItem newItem = new System.Web.UI.WebControls.ListItem();
                newItem.Text = "";
                newItem.Value = "";
                ddlUOM.Items.Add(newItem);

                Con.Open();
                dr = sqlcomm.ExecuteReader();

                while (dr.Read())
                {
                    newItem = new System.Web.UI.WebControls.ListItem();
                    newItem.Text = dr["unit_name"].ToString();
                    newItem.Value = dr["id"].ToString();
                    ddlUOM.Items.Add(newItem);
                }
                dr.Close();
            }
            catch (Exception err)
            {
                string _ErrorMsg = err.Message;
            }
            finally
            {
                Con.Close();
            }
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
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewApproverPurchase");
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableOfApprover.DataSource = dtb;
            TableOfApprover.DataBind();

            TableOfApprover.UseAccessibleHeader = true;
            TableOfApprover.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();
        }

        protected void SaveBarangMasuk()
        {
            DateTime Reqdate = GlobalHelper.ParseFlexibleDate(txtReqDate.Value);

            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;

            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Purchase";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "SaveDetailBarangMasuk");
            sqlcomm.Parameters.AddWithValue("@id", Convert.ToInt32(hlbID.Value == "" ? "0" : hlbID.Value));
            sqlcomm.Parameters.AddWithValue("@kode_barang", txtKodeBarang.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@nota", txtNota.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@tanggal_input", /*txtReqDate.Value.Trim()*/Reqdate);
            sqlcomm.Parameters.AddWithValue("@quantity_input", "0");
            sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);

            sqlcomm.ExecuteNonQuery();
            Con.Close();
        }

        protected void BindDataTableBarang()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Items";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewAllStock");
            sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);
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

        protected void GetDataTableBeli()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Purchase";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewPurchase");
            sqlcomm.Parameters.AddWithValue("@nota", txtNota.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableItemPurchase.DataSource = dtb;
            TableItemPurchase.DataBind();
            TableItemPurchase.UseAccessibleHeader = true;
            TableItemPurchase.HeaderRow.TableSection = TableRowSection.TableHeader;
            Con.Close();


        }

        //protected void btnNew_Click(object sender, EventArgs e)
        //{
        //    int a;
        //    string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
        //    SqlConnection Con = new SqlConnection(path);
        //    Con.Open();
        //    string query = "select Max(Cast(id as Int)) from DetailPurchase";
        //    SqlCommand cmd = new SqlCommand(query, Con);
        //    SqlDataReader dr = cmd.ExecuteReader();
        //    if (dr.Read())
        //    {
        //        string val = dr[0].ToString();
        //        if (val == "")
        //        {
        //            txtNota.Value = "REQPUR-01";
        //        }
        //        else
        //        {
        //            a = Convert.ToInt32(dr[0].ToString());
        //            a = a + 1;
        //            txtNota.Value = "REQPUR-0" + a.ToString();
        //        }
        //    }
        //    GetDataTableBeli();
        //    ClearData();
        //    btnNew.Enabled = false;
        //    divBtnAddCart.Visible = false;
        //    divBtnSave.Visible = false;
        //    divBtnUpdate.Visible = false;
        //    divBtnDelete.Visible = false;
        //    txtDescription.Disabled = false;
        //    txtJumlahBeli.Disabled = false;
        //    txtRemaks.Disabled = false;
        //}

        protected void SaveDetPurchase()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Purchase";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "SaveMasterPurchase");
            sqlcomm.Parameters.AddWithValue("@id", Convert.ToInt32(hlbID.Value == "" ? "0" : hlbID.Value));
            sqlcomm.Parameters.AddWithValue("@nota", txtNota.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@status_approve", "NOT YET");
            sqlcomm.Parameters.AddWithValue("@status", "Not Complete");
            sqlcomm.Parameters.AddWithValue("@nik_approver", hlbNikApp.Value/*"891277"*/);
            sqlcomm.Parameters.AddWithValue("@nik_gm_approver", "890556" /*"891277"*/);
            sqlcomm.Parameters.AddWithValue("@nik_requester", hblNIK.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text.Trim());

            sqlcomm.ExecuteNonQuery();
            Con.Close();
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            //if (txtNota.Value=="")
            //{
            //    Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "CheckNota();", true);
            //    divBtnAddCart.Visible = true;
            //    divBtnSave.Visible = false;
            //    divBtnUpdate.Visible = false;
            //    divBtnDelete.Visible = false;
            //}
            if (ddlReqType.SelectedItem.Text == "Select Request Type")
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "CheckType();", true);
                divBtnAddCart.Visible = true;
                divBtnSave.Visible = false;
                divBtnUpdate.Visible = false;
                divBtnDelete.Visible = false;
            }
            else if (txtApprover.Value == "")
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "CheckApprover();", true);
                divBtnAddCart.Visible = true;
                divBtnSave.Visible = false;
                divBtnUpdate.Visible = false;
                divBtnDelete.Visible = false;
            }
            else
            {

                DateTime Reqdate = GlobalHelper.ParseFlexibleDate(txtReqDate.Value);


                string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                SqlConnection Con = new SqlConnection(path);
                Con.Open();
                SqlCommand sqlcomm = new SqlCommand();
                sqlcomm.CommandText = "sp_IT_STOCK_Purchase";
                sqlcomm.CommandType = CommandType.StoredProcedure;
                sqlcomm.Connection = Con;
                sqlcomm.Parameters.AddWithValue("@StatementType", "SaveDetailPurchase");
                sqlcomm.Parameters.AddWithValue("@id", Convert.ToInt32(hlbID.Value == "" ? "0" : hlbID.Value));
                //sqlcomm.Parameters.AddWithValue("@nota", txtNota.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@nota",string.IsNullOrWhiteSpace(txtNota.Value) ? (object)DBNull.Value : txtNota.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@nik_requester", hblNIK.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@kode_barang", txtKodeBarang.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@jumlah_beli", txtJumlahBeli.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@tanggal_beli", Reqdate);
                sqlcomm.Parameters.AddWithValue("@remaks", txtRemaks.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@status", "Not Complete");
                //sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);
                //sqlcomm.Parameters.AddWithValue("@kode_approval_superior", hlbKodeAppSup.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@type_request", ddlReqType.SelectedItem.Text.ToString());
                sqlcomm.Parameters.AddWithValue("@status_approve", "NOT YET");
                sqlcomm.Parameters.AddWithValue("@description", txtDescription.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@nik_approver", hlbNikApp.Value);
                sqlcomm.Parameters.AddWithValue("@nik_gm_approver", "890556" /*"891277"*/);
                sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);
                sqlcomm.Parameters.AddWithValue("@price_estimation", txtPriceEstimation.Value);
                sqlcomm.Parameters.AddWithValue("@id_unit", ddlUOM.SelectedValue);

                object resultTicketNo = sqlcomm.ExecuteScalar();
                //sqlcomm.ExecuteNonQuery();

                txtNota.Value = resultTicketNo.ToString();

                SaveBarangMasuk();

                GetDataTableBeli();
                txtDescription.Disabled = false;
                txtJumlahBeli.Disabled = false;
                txtRemaks.Disabled = false;

                divBtnAddCart.Visible = false;
                divBtnSave.Visible = true;
                divBtnUpdate.Visible = false;
                divBtnDelete.Visible = false;


                txtJumlahBeli.Value = "0";
                txtMerk.Value = "-";
                txtNamaBarangBeli.Value = "-";
                txtTipe.Value = "-";
                txtDescription.Value = "-";
                txtRemaks.Value = "-";
                
            }
            
        }

        private string PopulateBodyToManagerApprover(string reqby, string reqno, string approver, string reqdate)
        {

            string body = string.Empty;
            using (StreamReader reader = new StreamReader(Server.MapPath("~/EmailTempleteRequestPurchase.html")))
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
            //body = body.Replace("{ItemName}", item);
            //body = body.Replace("{ITSuport}", supportby);
            return body;
        }

        private async Task SendEmailToManagerApprover()
        {
            string body = this.PopulateBodyToManagerApprover
            (txtRequester.Value, txtNota.Value, txtApprover.Value, txtReqDate.Value);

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
                    

                    sqlcomm.Connection = Con;
                    DataTable dtb = new DataTable();
                    SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

                    sda.Fill(dtb);
                    ReportViewerPurchase.ProcessingMode = ProcessingMode.Local;
                    ReportViewerPurchase.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormCreatePurchase.rdlc");
                    ReportViewerPurchase.LocalReport.DataSources.Clear();
                    ReportViewerPurchase.LocalReport.DataSources.Add(new ReportDataSource("DataSetFullApprovalRequestPurchase", dtb));
                    ReportViewerPurchase.LocalReport.Refresh();

                    string FileName = "RequesitionForm_" + txtNota.Value + ".pdf";
                    string extension;
                    string encoding;
                    string mimeType;
                    string[] streams;
                    Warning[] warnings;
                    Byte[] mybytes = ReportViewerPurchase.LocalReport.Render("PDF", null,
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
                            toRecipients = new[] { new { emailAddress = new { address = hlbEmailApp.Value } } },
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
                        Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSendReminder();", true);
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

        //private void SendHtmlFormattedEmailToManagerApprover(string recepientEmail, string subject, string body)
        //{
        //    string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
        //    SqlConnection Con = new SqlConnection(path);
        //    Con.Open();
        //    SqlCommand sqlcomm = new SqlCommand();
        //    sqlcomm.CommandText = "sp_IT_STOCK_Attachment_Purchase";
        //    sqlcomm.CommandType = CommandType.StoredProcedure;
        //    sqlcomm.Parameters.AddWithValue("@nota", txtNota.Value.Trim());

        //    sqlcomm.Connection = Con;
        //    DataTable dtb = new DataTable();
        //    SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

        //    sda.Fill(dtb);
        //    ReportViewerPurchase.ProcessingMode = ProcessingMode.Local;
        //    ReportViewerPurchase.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormPurchase.rdlc");
        //    ReportViewerPurchase.LocalReport.DataSources.Clear();
        //    ReportViewerPurchase.LocalReport.DataSources.Add(new ReportDataSource("DataSetFormPurchase", dtb));
        //    ReportViewerPurchase.LocalReport.Refresh();

        //    string FileName = "RequesitionForm_" + txtNota.Value + ".pdf";
        //    string extension;
        //    string encoding;
        //    string mimeType;
        //    string[] streams;
        //    Warning[] warnings;
        //    Byte[] mybytes = ReportViewerPurchase.LocalReport.Render("PDF", null,
        //                  out extension, out encoding,
        //                  out mimeType, out streams, out warnings);
        //    using (FileStream fs = File.Create(Server.MapPath("~/Prints/" + FileName)))
        //    {
        //        fs.Write(mybytes, 0, mybytes.Length);
        //    }
        //    using (MailMessage mm = new MailMessage(_SMTPHost, /*"widhi.kusuma@id.yusen-logistics.com"*/  hlbEmailApp.Value))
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

        //protected void SendEmailToManagerApprover()
        //{

        //    string body = this.PopulateBodyToManagerApprover
        //    (txtRequester.Value, txtNota.Value, txtApprover.Value, txtReqDate.Value);
        //    this.SendHtmlFormattedEmailToManagerApprover("widhitech@gmail.com", "New article published!", body);

        //}

        
        protected async void btnSave_Click(object sender, EventArgs e)
        {
            if (/*txtNota.Value=="" ||*/ ddlReqType.SelectedItem.Text.ToString() == "Select Request Type")
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "CheckType();", true);
                divBtnAddCart.Visible = true;
                divBtnSave.Visible = false;
                divBtnUpdate.Visible = false;
                divBtnDelete.Visible = false;
            }
            else
            {
                SaveDetPurchase();
                await SendEmailToManagerApprover();
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
                ClearData();
                GetDataTableBeli();
                divBtnAddCart.Visible = false;
                divBtnSave.Visible = false;
                divBtnUpdate.Visible = false;
                divBtnDelete.Visible = false;
                txtDescription.Disabled = true;
                txtJumlahBeli.Disabled = true;
                txtRemaks.Disabled = true;
            }
            

        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            DateTime Reqdate = GlobalHelper.ParseFlexibleDate(txtReqDate.Value);
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Purchase";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "Update");
            sqlcomm.Parameters.AddWithValue("@kode_barang", txtKodeBarang.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@jumlah_beli", txtJumlahBeli.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@tanggal_beli", /*txtReqDate.Value.Trim()*/Reqdate);
            sqlcomm.Parameters.AddWithValue("@remaks", txtRemaks.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@description", txtDescription.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@price_estimation", txtPriceEstimation.Value);

            sqlcomm.ExecuteNonQuery();

            GetDataTableBeli();
            ClearData();
            divBtnAddCart.Visible = false;
            divBtnSave.Visible = true;
            divBtnUpdate.Visible = false;
            divBtnDelete.Visible = false;

            txtJumlahBeli.Value = "0";
            txtMerk.Value = "-";
            txtNamaBarangBeli.Value = "-";
            txtTipe.Value = "-";
            txtDescription.Value = "-";
            txtRemaks.Value = "-";
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Purchase";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "Delete");
            sqlcomm.Parameters.AddWithValue("@kode_barang", txtKodeBarang.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@nota", txtKodeBarang.Value.Trim());

            sqlcomm.ExecuteNonQuery();

            GetDataTableBeli();
            ClearData();
            divBtnAddCart.Visible = false;
            divBtnSave.Visible = true;
            divBtnUpdate.Visible = false;
            divBtnDelete.Visible = false;

            txtJumlahBeli.Value = "0";
            txtMerk.Value = "-";
            txtNamaBarangBeli.Value = "-";
            txtTipe.Value = "-";
            txtDescription.Value = "-";
            txtRemaks.Value = "-";
        }

        protected void btnApp_Click(object sender, EventArgs e)
        {
            
        }

        protected void ClearData()
        {
            
            txtJumlahBeli.Value = "";
            txtMerk.Value = "";
            txtNamaBarangBeli.Value = "";
            txtTipe.Value = "";
            txtKodeBarang.Value = "";
            txtDescription.Value = "";
            txtRemaks.Value = "";
        }

        protected void TableItemPurchase_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableItemPurchase_SelectedIndexChanged(object sender, EventArgs e)
        {
            divBtnAddCart.Visible = false;
            divBtnSave.Visible = false;
            divBtnUpdate.Visible = true;
            divBtnDelete.Visible = true;
            txtNamaBarangBeli.Value = TableItemPurchase.SelectedRow.Cells[5].Text.ToString();
            txtKodeBarang.Value = TableItemPurchase.SelectedRow.Cells[4].Text.ToString();
            txtMerk.Value = TableItemPurchase.SelectedRow.Cells[4].Text.ToString();
            //txtTipe.Value = TableItemPurchase.SelectedRow.Cells[5].Text.ToString();
            txtDescription.Value = TableItemPurchase.SelectedRow.Cells[7].Text.ToString();
            txtJumlahBeli.Value = TableItemPurchase.SelectedRow.Cells[8].Text.ToString();
            txtRemaks.Value = TableItemPurchase.SelectedRow.Cells[10].Text.ToString();
            txtReqDate.Value = TableItemPurchase.SelectedRow.Cells[9].Text.ToString();
            txtApprover.Value = TableItemPurchase.SelectedRow.Cells[15].Text.ToString();
            GetDataTableBeli();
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
            txtNamaBarangBeli.Value = TableBarang.SelectedRow.Cells[2].Text.ToString();
            txtKodeBarang.Value = TableBarang.SelectedRow.Cells[1].Text.ToString();
            txtMerk.Value = TableBarang.SelectedRow.Cells[4].Text.ToString();
            txtTipe.Value = TableBarang.SelectedRow.Cells[5].Text.ToString();
            BindDataTableBarang();
            divBtnAddCart.Visible = true;
            divBtnSave.Visible = false;
            divBtnUpdate.Visible = false;
            divBtnDelete.Visible = false;
        }

        protected void TableApprover_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }

        protected void TableApprover_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableApprover_SelectedIndexChanged(object sender, EventArgs e)
        {
            //txtApprover.Value = TableApprover.SelectedRow.Cells[2].Text.ToString();
            //lblEmail.Text = TableApprover.SelectedRow.Cells[8].Text.ToString();
            //hlbNikApp.Value = TableApprover.SelectedRow.Cells[3].Text.ToString();
        }

        protected void ddlReqType_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void btnYes_Click(object sender, EventArgs e)
        {

        }

        protected void btnNo_Click(object sender, EventArgs e)
        {

        }

        protected void btnApprover_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlApprover').modal();", true);
            GetApprover();

        }

        protected void TableOfApprover_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtApprover.Value = TableOfApprover.SelectedRow.Cells[1].Text.ToString();
            hlbEmailApp.Value = TableOfApprover.SelectedRow.Cells[5].Text.ToString();
            hlbNikApp.Value = TableOfApprover.SelectedRow.Cells[2].Text.ToString();
            BindDataTableBarang();
            divBtnAddCart.Visible = true;
            divBtnSave.Visible = false;
            divBtnUpdate.Visible = false;
            divBtnDelete.Visible = false;
        }

        protected void TableOfApprover_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }

        protected void TableOfApprover_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void ddlUOM_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}