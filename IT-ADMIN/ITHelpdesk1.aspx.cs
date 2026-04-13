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
using DocumentFormat.OpenXml.Wordprocessing;
using System.Globalization;

namespace IT_ADMIN
{
    public partial class ITHelpdesk1 : System.Web.UI.Page
    {
        //string _SMTPPasswordHelpDesk = WebConfigurationManager.AppSettings["SMTPPasswordHelpDesk"];
        //string _SMTPHostHelpDesk = WebConfigurationManager.AppSettings["SMTPHostHelpDesk"];
        //string _SMTPCredentialHelpDesk = WebConfigurationManager.AppSettings["SMTPCredentialHelpDesk"];
        //int _SMTPPortHelpDesk = Convert.ToInt16(WebConfigurationManager.AppSettings["SMTPPortHelpDesk"]);
        //string _SMTPServerHelpDesk = WebConfigurationManager.AppSettings["SMTPServerHelpDesk"];

        string _clientId = WebConfigurationManager.AppSettings["clientId"];
        string _clientSecret = WebConfigurationManager.AppSettings["clientSecret"];
        string _tenantId = WebConfigurationManager.AppSettings["tenantId"];
        string ithelpdesk_endpoint = WebConfigurationManager.AppSettings["ithelpdesk_endpoint"];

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


            hlbnikreporter.Value = Session["nik"].ToString();
            txtFullname.Value = Session["fullname"].ToString();
            txtEmail.Value = Session["email_karyawan"].ToString();
            txtBranch.Value = Session["nama_branch"].ToString();
            txtSection.Value = Session["section"].ToString();
            hlbnikreporter.Disabled = true;
            ddlType.Enabled = true;
            ddlPriority.Enabled = true;
            ddlPICHelpdesk.Enabled = true;
            ddlCCEmail.Enabled = true;
            txtSubject.Disabled = false;
            txtInquiry.Disabled = false;
            BindDataTableITHelpdesk();
            GetDataEmailEmployees();

            txtReportDate.Value = DateTime.Now.ToString();
            if (!Page.IsPostBack)
            {
                
                //int a;
                //string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                //SqlConnection Con = new SqlConnection(path);
                //Con.Open();
                //string query = "select Max(Cast(id as Int)) from ITHelpdesks";
                //SqlCommand cmd = new SqlCommand(query, Con);
                //SqlDataReader dr = cmd.ExecuteReader();
                //if (dr.Read())
                //{
                //    string val = dr[0].ToString();
                //    if (val == "")
                //    {
                //        txtTicketNo.Value = "ITH-1";
                //    }
                //    else
                //    {
                //        a = Convert.ToInt32(dr[0].ToString());
                //        a = a + 1;
                //        txtTicketNo.Value = "ITH-" + a.ToString();
                //    }
                //}
                
                GetDataPICHelpdesk();
                GetDataEmailEmployees();
            }
        }

        public bool CheckUser(string nik)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            string sqlquery = "select * from Employee where nik=@nik";
            SqlCommand sqlcomm = new SqlCommand(sqlquery, Con);
            sqlcomm.Parameters.AddWithValue("@nik", nik);

            SqlDataReader dr = null;
            dr = sqlcomm.ExecuteReader();

            if (dr.Read())
            {

                Session.Add("fullname", (string)dr["fullname"]);
                Session.Add("section", (string)dr["section"]);
                Session.Add("nama_branch", (string)dr["nama_branch"]);
                Session.Add("email_karyawan", (string)dr["email_karyawan"]);
                return true;
            }
            else
            {
                return false;
            }
        }

        //protected void GetDataEmployees()
        //{
        //    string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
        //    SqlConnection Con = new SqlConnection(path);
        //    Con.Open();
        //    SqlCommand sqlcomm = new SqlCommand();
        //    sqlcomm.CommandText = "sp_IT_STOCK_Employees";
        //    sqlcomm.CommandType = CommandType.StoredProcedure;

        //    sqlcomm.Connection = Con;
        //    sqlcomm.Parameters.AddWithValue("@StatementType", "ChekEmployees");
        //    sqlcomm.Parameters.AddWithValue("@nik", hlbnikreporter.Value);
        //    SqlDataReader dr = null;
        //    dr = sqlcomm.ExecuteReader();

        //    if (dr.Read())
        //    {
        //        Session.Add("fullname", (string)dr["fullname"]);
        //        Session.Add("section", (string)dr["section"]);
        //        Session.Add("nama_branch", (string)dr["nama_branch"]);
        //        Session.Add("email_karyawan", (string)dr["email_karyawan"]);
        //    }
        //    else
        //    {

        //    }
        //}

        protected void BindDataTableITHelpdesk()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_ITHelpdesk";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "View");
            sqlcomm.Parameters.AddWithValue("@nik", hlbnikreporter.Value);

            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableITHelpdesk.DataSource = dtb;
            TableITHelpdesk.DataBind();

            TableITHelpdesk.UseAccessibleHeader = true;
            TableITHelpdesk.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();


        }

        protected void GetDataPICHelpdesk()
        {
            ddlPICHelpdesk.Items.Clear();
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
                System.Web.UI.WebControls.ListItem newItem = new System.Web.UI.WebControls.ListItem();
                newItem.Text = "<Select PIC>";
                newItem.Value = "0";
                ddlPICHelpdesk.Items.Add(newItem);

                Con.Open();
                dr = sqlcomm.ExecuteReader();

                while (dr.Read())
                {
                    newItem = new System.Web.UI.WebControls.ListItem();
                    newItem.Text = dr["fullname"].ToString();
                    newItem.Value = dr["nik"].ToString();
                    ddlPICHelpdesk.Items.Add(newItem);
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

        protected void GetDataEmailEmployees()
        {
            ddlCCEmail.Items.Clear();
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);

            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_ITHelpdesk";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "EmailEmployees");


            SqlDataReader dr;


            try
            {
                System.Web.UI.WebControls.ListItem newItem = new System.Web.UI.WebControls.ListItem();
                newItem.Text = "";
                newItem.Value = "0";
                ddlCCEmail.Items.Add(newItem);

                Con.Open();
                dr = sqlcomm.ExecuteReader();

                while (dr.Read())
                {
                    newItem = new System.Web.UI.WebControls.ListItem();
                    newItem.Text = dr["email_karyawan"].ToString();
                    newItem.Value = dr["nik"].ToString();
                    ddlCCEmail.Items.Add(newItem);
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

        protected void TableITHelpdesk_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableITHelpdesk_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void ddlType_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void ddlPriority_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void ddlPICHelpdesk_SelectedIndexChanged(object sender, EventArgs e)
        {
            hlbnikitsupport.Value = ddlPICHelpdesk.SelectedItem.Value;
            string selectedNik = ddlPICHelpdesk.SelectedValue;

            if (selectedNik != "0") // Pastikan bukan nilai default "<Select PIC>"
            {
                string selectedEmail = GetEmailByNik(selectedNik);

                // Lakukan sesuatu dengan nilai email yang didapatkan
                // Misalnya, tampilkan di label atau simpan ke variabel lain
                hlbemailitsupport.Value = selectedEmail;
            }
        }

        private string GetEmailByNik(string nik)
        {
            string email = string.Empty;

            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            using (SqlConnection Con = new SqlConnection(path))
            {
                SqlCommand sqlcomm = new SqlCommand();
                sqlcomm.CommandText = "sp_IT_STOCK_Employees";
                sqlcomm.CommandType = CommandType.StoredProcedure;
                sqlcomm.Connection = Con;
                sqlcomm.Parameters.AddWithValue("@StatementType", "ViewPICITHelpdesk");
                sqlcomm.Parameters.AddWithValue("@nik", nik);

                try
                {
                    Con.Open();
                    SqlDataReader dr = sqlcomm.ExecuteReader();

                    if (dr.Read())
                    {
                        email = dr["EmailPICHelpdesk"].ToString();
                    }

                    dr.Close();
                }
                catch (Exception err)
                {
                    //TODO: Handle the exception
                }
            }

            return email;
        }

        private string PopulateBody(string itsupport, string ticketno, string reportdate, string reporter, string type, string priority, string status, string subject, string inquiry, string reply, string note)
        {

            string body = string.Empty;
            using (StreamReader reader = new StreamReader(Server.MapPath("~/EmailTemplateITHelpdeskToTeamIT.html")))
            {
                body = reader.ReadToEnd();
            }
            body = body.Replace("{ITSUPPORT}", itsupport);
            body = body.Replace("{TicketNo}", ticketno);
            body = body.Replace("{ReportDate}", reportdate);
            body = body.Replace("{Reporter}", reporter);
            body = body.Replace("{Type}", type);
            body = body.Replace("{Priority}", priority);
            body = body.Replace("{Status}", status);
            body = body.Replace("{Subject}", subject);
            body = body.Replace("{Inquiry}", inquiry);
            body = body.Replace("{Reply}", reply);
            body = body.Replace("{Note}", note);

            return body;
        }

        protected void GetFileAttachmentFromDataBase()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Attachment_ITHelpdesk";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@ticket_no", txtTicketNo.Value);

            SqlDataReader dr = null;
            dr = sqlcomm.ExecuteReader();

            if (dr.Read())
            {
                Session.Add("atachment", (string)dr["atachment"]);
                Session.Add("FileUpload", (byte[])dr["FileUpload"]);
            }
            else
            {

            }
        }

        private async Task SendEmail()
        {
            if (ddlCCEmail.SelectedItem.Text == "")
            {
                string body = this.PopulateBody
                (ddlPICHelpdesk.SelectedItem.Text.ToString(), txtTicketNo.Value, txtReportDate.Value, txtFullname.Value,
                ddlType.SelectedItem.Text.ToString(), ddlPriority.SelectedItem.Text.ToString(), "Open", txtSubject.Value, txtInquiry.Value, "", "");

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
                        GetFileAttachmentFromDataBase();
                        if (Session["atachment"].ToString() != "")
                        {
                            string FileName = Session["atachment"].ToString();
                            byte[] filePath = (byte[])Session["FileUpload"];
                            File.WriteAllBytes(Server.MapPath("~/Prints/" + FileName), filePath);

                            byte[] attachmentBytes = File.ReadAllBytes(Server.MapPath("~/Prints/" + FileName));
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
                                    subject = "[IT-HELPDESK] TICKET NO:" + txtTicketNo.Value,
                                    body = new
                                    {
                                        contentType = "HTML",
                                        content = body
                                    },
                                    //toRecipients = new[] { new { emailAddress = new { address = "sardi.evelina@id.yusen-logistics.com" } }, new { emailAddress = new { address = "rizal.syahputra@id.yusen-logistics.com" } } },
                                    //ccRecipients = new[] { new { emailAddress = new { address = "YLID.ML.IT@id.yusen-logistics.com" } }, new { emailAddress = new { address = hlbEmailRequester.Value } } },
                                    toRecipients = new[] { new { emailAddress = new { address = "YLID.ML.IT@id.yusen-logistics.com" } }, new { emailAddress = new { address = hlbemailitsupport.Value } } },
                                    ccRecipients = new[] { new { emailAddress = new { address = txtEmail.Value } } },
                                    attachments = new[] { attachment }
                                },
                                saveToSentItems = true
                            };

                            var emailBodyJson = JsonConvert.SerializeObject(emailBody);
                            var content = new StringContent(emailBodyJson, Encoding.UTF8, "application/json");

                            File.Delete(Server.MapPath("~/Prints/" + FileName));

                            // Send HTTP request to send email
                            var response = await httpClient.PostAsync(ithelpdesk_endpoint, content);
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
                        else
                        {
                            var emailBody = new
                            {
                                message = new
                                {
                                    subject = "[IT-HELPDESK] TICKET NO:" + txtTicketNo.Value,
                                    body = new
                                    {
                                        contentType = "HTML",
                                        content = body
                                    },
                                    //toRecipients = new[] { new { emailAddress = new { address = "sardi.evelina@id.yusen-logistics.com" } }, new { emailAddress = new { address = "rizal.syahputra@id.yusen-logistics.com" } } },
                                    //ccRecipients = new[] { new { emailAddress = new { address = "YLID.ML.IT@id.yusen-logistics.com" } }, new { emailAddress = new { address = hlbEmailRequester.Value } } },
                                    toRecipients = new[] { new { emailAddress = new { address = "YLID.ML.IT@id.yusen-logistics.com" } }, new { emailAddress = new { address = hlbemailitsupport.Value } } },
                                    ccRecipients = new[] { new { emailAddress = new { address = txtEmail.Value } } },
                                    //ccRecipients = new[] { new { emailAddress = new { address = ddlCCEmail.SelectedItem.Text } } },
                                    //attachments = new[] { attachment }
                                },
                                saveToSentItems = true
                            };

                            var emailBodyJson = JsonConvert.SerializeObject(emailBody);
                            var content = new StringContent(emailBodyJson, Encoding.UTF8, "application/json");

                            //File.Delete(Server.MapPath("~/Prints/" + FileName));

                            // Send HTTP request to send email
                            var response = await httpClient.PostAsync(ithelpdesk_endpoint, content);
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
                }
                catch (Exception ex)
                {
                    // Handle exceptions
                    Response.Write(ex.ToString());
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FailedSend();", true);
                }
            }
            else
            {
                string body = this.PopulateBody
            (ddlPICHelpdesk.SelectedItem.Text.ToString(), txtTicketNo.Value, txtReportDate.Value, txtFullname.Value,
            ddlType.SelectedItem.Text.ToString(), ddlPriority.SelectedItem.Text.ToString(), "Open", txtSubject.Value, txtInquiry.Value, "", "");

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
                        GetFileAttachmentFromDataBase();
                        // Read HTML content from file
                        if (Session["atachment"].ToString() != "")
                        {
                            string FileName = Session["atachment"].ToString();
                            byte[] filePath = (byte[])Session["FileUpload"];
                            File.WriteAllBytes(Server.MapPath("~/Prints/" + FileName), filePath);

                            byte[] attachmentBytes = File.ReadAllBytes(Server.MapPath("~/Prints/" + FileName));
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
                                    subject = "[IT-HELPDESK] TICKET NO:" + txtTicketNo.Value,
                                    body = new
                                    {
                                        contentType = "HTML",
                                        content = body
                                    },
                                    //toRecipients = new[] { new { emailAddress = new { address = "sardi.evelina@id.yusen-logistics.com" } }, new { emailAddress = new { address = "rizal.syahputra@id.yusen-logistics.com" } } },
                                    //ccRecipients = new[] { new { emailAddress = new { address = "YLID.ML.IT@id.yusen-logistics.com" } }, new { emailAddress = new { address = hlbEmailRequester.Value } } },
                                    toRecipients = new[] { new { emailAddress = new { address = "YLID.ML.IT@id.yusen-logistics.com" } }, new { emailAddress = new { address = hlbemailitsupport.Value } } },
                                    ccRecipients = new[] { new { emailAddress = new { address = ddlCCEmail.SelectedItem.Text } }, new { emailAddress = new { address = txtEmail.Value } } },
                                    attachments = new[] { attachment }
                                },
                                saveToSentItems = true
                            };

                            var emailBodyJson = JsonConvert.SerializeObject(emailBody);
                            var content = new StringContent(emailBodyJson, Encoding.UTF8, "application/json");

                            File.Delete(Server.MapPath("~/Prints/" + FileName));

                            // Send HTTP request to send email
                            var response = await httpClient.PostAsync(ithelpdesk_endpoint, content);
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
                        else
                        {
                            var emailBody = new
                            {
                                message = new
                                {
                                    subject = "[IT-HELPDESK] TICKET NO:" + txtTicketNo.Value,
                                    body = new
                                    {
                                        contentType = "HTML",
                                        content = body
                                    },
                                    //toRecipients = new[] { new { emailAddress = new { address = "sardi.evelina@id.yusen-logistics.com" } }, new { emailAddress = new { address = "rizal.syahputra@id.yusen-logistics.com" } } },
                                    //ccRecipients = new[] { new { emailAddress = new { address = "YLID.ML.IT@id.yusen-logistics.com" } }, new { emailAddress = new { address = hlbEmailRequester.Value } } },
                                    toRecipients = new[] { new { emailAddress = new { address = "YLID.ML.IT@id.yusen-logistics.com" } }, new { emailAddress = new { address = hlbemailitsupport.Value } } },
                                    ccRecipients = new[] { new { emailAddress = new { address = ddlCCEmail.SelectedItem.Text } }, new { emailAddress = new { address = txtEmail.Value } } },
                                    //attachments = new[] { attachment }
                                },
                                saveToSentItems = true
                            };

                            var emailBodyJson = JsonConvert.SerializeObject(emailBody);
                            var content = new StringContent(emailBodyJson, Encoding.UTF8, "application/json");

                            //File.Delete(Server.MapPath("~/Prints/" + FileName));

                            // Send HTTP request to send email
                            var response = await httpClient.PostAsync(ithelpdesk_endpoint, content);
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
                }
                catch (Exception ex)
                {
                    // Handle exceptions
                    Response.Write(ex.ToString());
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FailedSend();", true);
                }
            }
                
        }

        protected async void btnSubmit_Click(object sender, EventArgs e)
        {


            if (ddlPICHelpdesk.SelectedItem.Text.ToString()== "<Select PIC>")
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "PICNotSelect();", true);
            }
            else if (ddlPriority.SelectedItem.Text.ToString() == "Select Priority")
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "PriorityNotSelect();", true);
            }
            else if (ddlType.SelectedItem.Text.ToString() == "Select Type")
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "TypeNotSelect();", true);
            }
            else
            {
                string filePath = FileUpload1.PostedFile.FileName; // getting the file path of uploaded file  
                string filename1 = Path.GetFileName(filePath); // getting the file name of uploaded file  
                string ext = Path.GetExtension(filename1); // getting the file extension of uploaded file  
                string type = String.Empty;

                //DateTime reportDate = DateTime.ParseExact(txtReportDate.Value, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                DateTime reportDate = GlobalHelper.ParseFlexibleDate(txtReportDate.Value);

                if (FileUpload1.HasFile)
                {
                    if (ext.ToLower() == ".pdf" || ext.ToLower() == ".docx" || ext.ToLower() == ".jpg" || ext.ToLower() == ".xlsx")
                    {
                        switch (ext)
                        {
                            case ".pdf":
                                type = ".pdf";
                                break;
                            case ".docx":
                                type = ".docx";
                                break;
                            case ".jpg":
                                type = ".jpg";
                                break;
                            case ".xlsx":
                                type = ".xlsx";
                                break;

                        }
                        
                        string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                        SqlConnection Con = new SqlConnection(path);
                        Con.Open();
                        Stream fs = FileUpload1.PostedFile.InputStream;
                        BinaryReader br = new BinaryReader(fs); //reads the binary files  
                        Byte[] bytes = br.ReadBytes((Int32)fs.Length); //counting the file length into bytes  
                        SqlCommand sqlcomm = new SqlCommand();
                        sqlcomm.CommandText = "sp_IT_STOCK_ITHelpdesk";
                        sqlcomm.CommandType = CommandType.StoredProcedure;
                        sqlcomm.Connection = Con;
                        sqlcomm.Parameters.AddWithValue("@StatementType", "Save");
                        sqlcomm.Parameters.AddWithValue("@id", Convert.ToInt32(hlbID.Value == "" ? "0" : hlbID.Value));
                        sqlcomm.Parameters.AddWithValue("@ticket_no", txtTicketNo.Value.Trim());
                        sqlcomm.Parameters.AddWithValue("@nik_reporter", hlbnikreporter.Value.Trim());
                        sqlcomm.Parameters.AddWithValue("@nik_support", hlbnikitsupport.Value.Trim());
                        sqlcomm.Parameters.AddWithValue("@type", ddlType.SelectedItem.Text.ToString());
                        sqlcomm.Parameters.AddWithValue("@cc_email", ddlCCEmail.SelectedItem.Text.ToString());
                        sqlcomm.Parameters.AddWithValue("@priority", ddlPriority.SelectedItem.Text.ToString());
                        sqlcomm.Parameters.AddWithValue("@category", "NULL");
                        sqlcomm.Parameters.AddWithValue("@subject", txtSubject.Value.Trim());
                        sqlcomm.Parameters.AddWithValue("@FileFormat", SqlDbType.VarChar).Value = type;
                        sqlcomm.Parameters.AddWithValue("@atachment", SqlDbType.VarChar).Value = filename1.Trim();
                        sqlcomm.Parameters.AddWithValue("@date_report", reportDate);
                        sqlcomm.Parameters.AddWithValue("@date_start", SqlDateTime.Null);
                        sqlcomm.Parameters.AddWithValue("@date_close", SqlDateTime.Null);
                        sqlcomm.Parameters.AddWithValue("@status", "Open");
                        sqlcomm.Parameters.AddWithValue("@inquiry", txtInquiry.Value);
                        sqlcomm.Parameters.AddWithValue("@reply", "");
                        sqlcomm.Parameters.AddWithValue("@adm_note", "");
                        sqlcomm.Parameters.AddWithValue("@FileUpload", SqlDbType.Binary).Value = bytes;
                        sqlcomm.Parameters.AddWithValue("@nama_branch", txtBranch.Value.Trim());



                        object resultTicketNo = sqlcomm.ExecuteScalar();

                        if (resultTicketNo != null)
                        {
                            Con.Close();
                            txtTicketNo.Value = resultTicketNo.ToString(); // Set nilai ticket_no ke textbox
                            await SendEmail();
                            Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "Func();", true);
                            BindDataTableITHelpdesk();
                            ddlType.Enabled = false;
                            ddlPriority.Enabled = false;
                            ddlPICHelpdesk.Enabled = false;
                            txtSubject.Disabled = true;
                            txtInquiry.Disabled = true;
                            txtSubject.Value = "";
                            txtInquiry.Value = "";

                        }


                       
                    }
                    else
                    {
                        Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FileExtentionFailed();", true);
                    }
                    
                }
                else
                {
                    //DateTime Rportdate = DateTime.ParseExact(txtReportDate.Value, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                    DateTime Rportdate = GlobalHelper.ParseFlexibleDate(txtReportDate.Value);

                    string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                    SqlConnection Con = new SqlConnection(path);
                    Con.Open();
                    Stream fs = FileUpload1.PostedFile.InputStream;
                    BinaryReader br = new BinaryReader(fs); //reads the binary files  
                    Byte[] bytes = br.ReadBytes((Int32)fs.Length); //counting the file length into bytes  
                    SqlCommand sqlcomm = new SqlCommand();
                    sqlcomm.CommandText = "sp_IT_STOCK_ITHelpdesk";
                    sqlcomm.CommandType = CommandType.StoredProcedure;
                    sqlcomm.Connection = Con;
                    sqlcomm.Parameters.AddWithValue("@StatementType", "Save");
                    sqlcomm.Parameters.AddWithValue("@id", Convert.ToInt32(hlbID.Value == "" ? "0" : hlbID.Value));
                    sqlcomm.Parameters.AddWithValue("@ticket_no", txtTicketNo.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@nik_reporter", hlbnikreporter.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@nik_support", hlbnikitsupport.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@type", ddlType.SelectedItem.Text.ToString());
                    sqlcomm.Parameters.AddWithValue("@cc_email", ddlCCEmail.SelectedItem.Text.ToString());
                    sqlcomm.Parameters.AddWithValue("@priority", ddlPriority.SelectedItem.Text.ToString());
                    sqlcomm.Parameters.AddWithValue("@category", "NULL");
                    sqlcomm.Parameters.AddWithValue("@subject", txtSubject.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@FileFormat", SqlDbType.VarChar).Value = type;
                    sqlcomm.Parameters.AddWithValue("@atachment", SqlDbType.VarChar).Value = filename1;
                    sqlcomm.Parameters.AddWithValue("@date_report", Rportdate);
                    sqlcomm.Parameters.AddWithValue("@date_start", SqlDateTime.Null);
                    sqlcomm.Parameters.AddWithValue("@date_close", SqlDateTime.Null);
                    sqlcomm.Parameters.AddWithValue("@status", "Open");
                    sqlcomm.Parameters.AddWithValue("@inquiry", txtInquiry.Value);
                    sqlcomm.Parameters.AddWithValue("@reply", "");
                    sqlcomm.Parameters.AddWithValue("@adm_note", "");
                    sqlcomm.Parameters.AddWithValue("@FileUpload", SqlDbType.Binary).Value = bytes;
                    sqlcomm.Parameters.AddWithValue("@nama_branch", txtBranch.Value.Trim());


                    //sqlcomm.ExecuteNonQuery();
                    //Con.Close();
                    //await SendEmail();
                    //Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "Func();", true);
                    //BindDataTableITHelpdesk();
                    //ddlType.Enabled = false;
                    //ddlPriority.Enabled = false;
                    //ddlPICHelpdesk.Enabled = false;
                    //txtSubject.Disabled = true;
                    //txtInquiry.Disabled = true;
                    //txtSubject.Value = "";
                    //txtInquiry.Value = "";

                    object resultTicketNo = sqlcomm.ExecuteScalar();

                    if (resultTicketNo != null)
                    {
                        Con.Close();
                        txtTicketNo.Value = resultTicketNo.ToString(); // Set nilai ticket_no ke textbox
                        await SendEmail();
                        Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "Func();", true);
                        BindDataTableITHelpdesk();
                        ddlType.Enabled = false;
                        ddlPriority.Enabled = false;
                        ddlPICHelpdesk.Enabled = false;
                        txtSubject.Disabled = true;
                        txtInquiry.Disabled = true;
                        txtSubject.Value = "";
                        txtInquiry.Value = "";

                    }


                }
                    
                
            }
            

        }

        protected void btnCheck_Click(object sender, EventArgs e)
        {
            if (IsPostBack)
            {
                bool isexists = CheckUser(hlbnikreporter.Value);
                if (isexists)
                {
                    //GetDataEmployees();
                    txtFullname.Value = Session["fullname"].ToString();
                    txtEmail.Value = Session["email_karyawan"].ToString();
                    txtBranch.Value = Session["nama_branch"].ToString();
                    txtSection.Value = Session["section"].ToString();
                    hlbnikreporter.Disabled = true;
                    ddlType.Enabled = true;
                    ddlPriority.Enabled = true;
                    ddlPICHelpdesk.Enabled = true;
                    ddlCCEmail.Enabled = true;
                    txtSubject.Disabled = false;
                    txtInquiry.Disabled = false;
                    BindDataTableITHelpdesk();
                    GetDataEmailEmployees();
                }
                else
                {
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "NotifNIKDoesntExist();", true);
                }
            }
           
            
        }

        protected void ddlCCEmail_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}