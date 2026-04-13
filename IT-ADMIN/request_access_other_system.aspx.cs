using Microsoft.Graph.Models.ExternalConnectors;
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
using System.Net.Http.Headers;
using System.Net.Http;
using System.Text;
using System.Web;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Threading.Tasks;

namespace IT_ADMIN
{
    public partial class request_access_other_system : System.Web.UI.Page
    {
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
            txtDateofFilling.Value = DateTime.Now.ToString();
            if (!Page.IsPostBack)
            {

                int a;
                string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                SqlConnection Con = new SqlConnection(path);
                Con.Open();
                string query = "select Max(Cast(id as Int)) from RequestAccessOtherSystem";
                SqlCommand cmd = new SqlCommand(query, Con);
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    string val = dr[0].ToString();
                    if (val == "")
                    {
                        txtFormNo.Value = "REQOS-1";
                    }
                    else
                    {
                        a = Convert.ToInt32(dr[0].ToString());
                        a = a + 1;
                        txtFormNo.Value = "REQOS-" + a.ToString();
                    }
                }

                GetDataSystemOwner();
                GetDataEmailEmployees();
                GetApprover();
            }
        }

        protected void GetApprover()
        {
            ddlSuperior.Items.Clear();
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
                System.Web.UI.WebControls.ListItem newItem = new System.Web.UI.WebControls.ListItem();
                newItem.Text = "<Select PIC>";
                newItem.Value = "0";
                ddlSuperior.Items.Add(newItem);

                Con.Open();
                dr = sqlcomm.ExecuteReader();

                while (dr.Read())
                {
                    newItem = new System.Web.UI.WebControls.ListItem();
                    newItem.Text = dr["fullname"].ToString();
                    newItem.Value = dr["nik"].ToString();
                    ddlSuperior.Items.Add(newItem);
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

        protected void GetDataSystemOwner()
        {
            ddlSystemOwner.Items.Clear();
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);

            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_RequestAccessOtherSystem";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewSystemOwner");


            SqlDataReader dr;


            try
            {
                System.Web.UI.WebControls.ListItem newItem = new System.Web.UI.WebControls.ListItem();
                newItem.Text = "<Select PIC>";
                newItem.Value = "0";
                ddlSystemOwner.Items.Add(newItem);

                Con.Open();
                dr = sqlcomm.ExecuteReader();

                while (dr.Read())
                {
                    newItem = new System.Web.UI.WebControls.ListItem();
                    newItem.Text = dr["fullname"].ToString();
                    newItem.Value = dr["nik"].ToString();
                    ddlSystemOwner.Items.Add(newItem);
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

        protected void btnCheck_Click(object sender, EventArgs e)
        {
            if (IsPostBack)
            {
                bool isexists = CheckUser(hlbnikreporter.Value);
                if (isexists)
                {
                    txtFullname.Value = Session["fullname"].ToString();
                    txtEmail.Value = Session["email_karyawan"].ToString();
                    txtBranch.Value = Session["nama_branch"].ToString();
                    txtSection.Value = Session["section"].ToString();
                    txtNameofSystem.Disabled=false;
                    txtNote.Disabled=false;
                    divSubmit.Visible=true;
                    GetDataEmailEmployees();
                }
                else
                {
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "NotifNIKDoesntExist();", true);
                }
            }
        }

        private string GetEmailSuperior(string nik)
        {
            string email = string.Empty;

            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            using (SqlConnection Con = new SqlConnection(path))
            {
                SqlCommand sqlcomm = new SqlCommand();
                sqlcomm.CommandText = "sp_IT_STOCK_RequestAccessOtherSystem";
                sqlcomm.CommandType = CommandType.StoredProcedure;
                sqlcomm.Connection = Con;
                sqlcomm.Parameters.AddWithValue("@StatementType", "ViewEmailSuperior");
                sqlcomm.Parameters.AddWithValue("@nik", nik);

                try
                {
                    Con.Open();
                    SqlDataReader dr = sqlcomm.ExecuteReader();

                    if (dr.Read())
                    {
                        email = dr["EmailSuperior"].ToString();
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

        private string GetEmailSystemOwner(string nik)
        {
            string email = string.Empty;

            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            using (SqlConnection Con = new SqlConnection(path))
            {
                SqlCommand sqlcomm = new SqlCommand();
                sqlcomm.CommandText = "sp_IT_STOCK_RequestAccessOtherSystem";
                sqlcomm.CommandType = CommandType.StoredProcedure;
                sqlcomm.Connection = Con;
                sqlcomm.Parameters.AddWithValue("@StatementType", "ViewEmailSystemOwner");
                sqlcomm.Parameters.AddWithValue("@nik", nik);

                try
                {
                    Con.Open();
                    SqlDataReader dr = sqlcomm.ExecuteReader();

                    if (dr.Read())
                    {
                        email = dr["EmailSystemOwner"].ToString();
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

        protected void ddlRequestType_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void ddlLevelUser_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void ddlPhase_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void ddlSystemOwner_SelectedIndexChanged(object sender, EventArgs e)
        {
            hlbnikSystemOwner.Value = ddlSystemOwner.SelectedItem.Value;
            string selectedNik = ddlSystemOwner.SelectedValue;

            if (selectedNik != "0") // Pastikan bukan nilai default "<Select PIC>"
            {
                string selectedEmail = GetEmailSystemOwner(selectedNik);

                // Lakukan sesuatu dengan nilai email yang didapatkan
                // Misalnya, tampilkan di label atau simpan ke variabel lain
                hlbemailSystemOwner.Value = selectedEmail;
            }
        }

        protected void ddlSuperior_SelectedIndexChanged(object sender, EventArgs e)
        {
            hlbnikSuperior.Value = ddlSuperior.SelectedItem.Value;
            string selectedNik = ddlSuperior.SelectedValue;

            if (selectedNik != "0") // Pastikan bukan nilai default "<Select PIC>"
            {
                string selectedEmail = GetEmailSuperior(selectedNik);

                // Lakukan sesuatu dengan nilai email yang didapatkan
                // Misalnya, tampilkan di label atau simpan ke variabel lain
                hlbemailSuperior.Value = selectedEmail;
            }
        }

        protected void ddlCCEmail_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected async void btnSubmit_Click(object sender, EventArgs e)
        {
            if (ddlLevelUser.SelectedItem.Text == "Select Level")
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "EmptyLevel();", true);
            }
            else if (ddlRequestType.SelectedItem.Text == "Select Tipe")
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "EmptyReType();", true);
            }
            else if (ddlPhase.SelectedItem.Text == "Select Phase")
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "EmptyPhase();", true);
            }
            else if (txtNameofSystem.Value == "")
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "EmptyNameSystem();", true);
            }
            else
            {
                string filePath = FileUpload1.PostedFile.FileName; // getting the file path of uploaded file  
                string filename1 = Path.GetFileName(filePath); // getting the file name of uploaded file  
                string ext = Path.GetExtension(filename1); // getting the file extension of uploaded file  
                string type = String.Empty;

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
                        sqlcomm.CommandText = "sp_IT_STOCK_RequestAccessOtherSystem";
                        sqlcomm.CommandType = CommandType.StoredProcedure;
                        sqlcomm.Connection = Con;
                        sqlcomm.Parameters.AddWithValue("@StatementType", "Save");
                        sqlcomm.Parameters.AddWithValue("@id", Convert.ToInt32(hlbID.Value == "" ? "0" : hlbID.Value));
                        sqlcomm.Parameters.AddWithValue("@form_no", txtFormNo.Value.Trim());
                        sqlcomm.Parameters.AddWithValue("@nik_user_request", hlbnikreporter.Value.Trim());
                        sqlcomm.Parameters.AddWithValue("@nik_approver", ddlSuperior.SelectedValue);
                        sqlcomm.Parameters.AddWithValue("@nik_system_owner",ddlSystemOwner.SelectedValue);
                        sqlcomm.Parameters.AddWithValue("@filing_date", txtDateofFilling.Value);
                        sqlcomm.Parameters.AddWithValue("@request_type", ddlRequestType.SelectedItem.Text.ToString());
                        sqlcomm.Parameters.AddWithValue("@system_name", HttpUtility.HtmlDecode(txtNameofSystem.Value.Trim()));
                        sqlcomm.Parameters.AddWithValue("@level_user", ddlLevelUser.SelectedItem.Text);
                        sqlcomm.Parameters.AddWithValue("@phase_usage", ddlPhase.SelectedItem.Text);
                        sqlcomm.Parameters.AddWithValue("@status_request", "Not Complete");
                        sqlcomm.Parameters.AddWithValue("@status_approve", "NOT YET");
                        sqlcomm.Parameters.AddWithValue("@nama_branch", txtBranch.Value.Trim());
                        //sqlcomm.Parameters.AddWithValue("@date_execution", txt.Value.Trim());
                        sqlcomm.Parameters.AddWithValue("@status_execution", "NOT YET");
                        sqlcomm.Parameters.AddWithValue("@note", HttpUtility.HtmlDecode(txtNote.Value.Trim()));
                        sqlcomm.Parameters.AddWithValue("@status_form", "Open");
                        sqlcomm.Parameters.AddWithValue("@login_name", "-");
                        sqlcomm.Parameters.AddWithValue("@FileFormat", SqlDbType.VarChar).Value = type;
                        sqlcomm.Parameters.AddWithValue("@atachment", SqlDbType.VarChar).Value = filename1.Trim();
                        sqlcomm.Parameters.AddWithValue("@FileUpload", SqlDbType.Binary).Value = bytes;
                        sqlcomm.Parameters.AddWithValue("@ccemail", ddlCCEmail.SelectedItem.Text.ToString());

                        sqlcomm.ExecuteNonQuery();
                        Con.Close();

                        await SendEmail();
                        Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);

                    }
                    else
                    {
                        Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FileExtentionFailed();", true);
                    }
                }
                else
                {
                    string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                    SqlConnection Con = new SqlConnection(path);
                    Con.Open();
                    Stream fs = FileUpload1.PostedFile.InputStream;
                    BinaryReader br = new BinaryReader(fs); //reads the binary files  
                    Byte[] bytes = br.ReadBytes((Int32)fs.Length); //counting the file length into bytes  
                    SqlCommand sqlcomm = new SqlCommand();
                    sqlcomm.CommandText = "sp_IT_STOCK_RequestAccessOtherSystem";
                    sqlcomm.CommandType = CommandType.StoredProcedure;
                    sqlcomm.Connection = Con;
                    sqlcomm.Parameters.AddWithValue("@StatementType", "Save");
                    sqlcomm.Parameters.AddWithValue("@id", Convert.ToInt32(hlbID.Value == "" ? "0" : hlbID.Value));
                    sqlcomm.Parameters.AddWithValue("@form_no", txtFormNo.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@nik_user_request", hlbnikreporter.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@nik_approver", ddlSuperior.SelectedValue);
                    sqlcomm.Parameters.AddWithValue("@nik_system_owner", ddlSystemOwner.SelectedValue);
                    sqlcomm.Parameters.AddWithValue("@filing_date", txtDateofFilling.Value);
                    sqlcomm.Parameters.AddWithValue("@request_type", ddlRequestType.SelectedItem.Text.ToString());
                    sqlcomm.Parameters.AddWithValue("@system_name", HttpUtility.HtmlDecode(txtNameofSystem.Value.Trim()));
                    sqlcomm.Parameters.AddWithValue("@level_user", ddlLevelUser.SelectedItem.Text);
                    sqlcomm.Parameters.AddWithValue("@phase_usage", ddlPhase.SelectedItem.Text);
                    sqlcomm.Parameters.AddWithValue("@status_request", "Not Complete");
                    sqlcomm.Parameters.AddWithValue("@status_approve", "NOT YET");
                    sqlcomm.Parameters.AddWithValue("@nama_branch", txtBranch.Value.Trim());
                    //sqlcomm.Parameters.AddWithValue("@date_execution", txt.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@status_execution", "NOT YET");
                    sqlcomm.Parameters.AddWithValue("@note", HttpUtility.HtmlDecode(txtNote.Value.Trim()));
                    sqlcomm.Parameters.AddWithValue("@status_form", "Open");
                    sqlcomm.Parameters.AddWithValue("@login_name", "-");
                    sqlcomm.Parameters.AddWithValue("@FileFormat", SqlDbType.VarChar).Value = type;
                    sqlcomm.Parameters.AddWithValue("@atachment", SqlDbType.VarChar).Value = filename1.Trim();
                    sqlcomm.Parameters.AddWithValue("@FileUpload", SqlDbType.Binary).Value = bytes;
                    sqlcomm.Parameters.AddWithValue("@ccemail", ddlCCEmail.SelectedItem.Text.ToString());

                    sqlcomm.ExecuteNonQuery();
                    Con.Close();

                    await SendEmail();
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
                }
            }
        }

        protected void GetFileAttachmentFromDataBase()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Attachment_RequestAccessOtherSystem";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@form_no", txtFormNo.Value);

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
            (txtFullname.Value, txtFormNo.Value, ddlSuperior.SelectedItem.Text, txtDateofFilling.Value, ddlSystemOwner.SelectedItem.Text, txtNote.Value);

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
                        string FileNameAttch = Session["atachment"].ToString();
                        byte[] filePathAttch = (byte[])Session["FileUpload"];
                        File.WriteAllBytes(Server.MapPath("~/Prints/" + FileNameAttch), filePathAttch);

                        byte[] attachmentBytesAttch = File.ReadAllBytes(Server.MapPath("~/Prints/" + FileNameAttch));
                        var attachmentBase64Attch = Convert.ToBase64String(attachmentBytesAttch);
                        var attachmentAttch = new FileAttachment
                        {
                            Type = "#microsoft.graph.fileAttachment",
                            Name = FileNameAttch,
                            ContentBytes = attachmentBase64Attch
                        };

                        // Read HTML content from file
                        string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                        SqlConnection Con = new SqlConnection(path);
                        Con.Open();
                        SqlCommand sqlcomm = new SqlCommand();
                        sqlcomm.CommandText = "sp_IT_STOCK_Attachment_RequestAccessOtherSystem";
                        sqlcomm.CommandType = CommandType.StoredProcedure;
                        sqlcomm.Parameters.AddWithValue("@form_no", txtFormNo.Value.Trim());

                        sqlcomm.Connection = Con;
                        DataTable dtb = new DataTable();
                        SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

                        sda.Fill(dtb);
                        ReportViewerReqAccessOS.ProcessingMode = ProcessingMode.Local;
                        ReportViewerReqAccessOS.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormRequestAccessOS.rdlc");
                        ReportViewerReqAccessOS.LocalReport.DataSources.Clear();
                        ReportViewerReqAccessOS.LocalReport.DataSources.Add(new ReportDataSource("DataSetReqUserAccess", dtb));
                        ReportViewerReqAccessOS.LocalReport.Refresh();

                        string FileName = "Request_Access_Other_System" + txtFormNo.Value + ".pdf";
                        string extension;
                        string encoding;
                        string mimeType;
                        string[] streams;
                        Warning[] warnings;
                        Byte[] mybytes = ReportViewerReqAccessOS.LocalReport.Render("PDF", null,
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
                                subject = "REQUEST ACCESS OTHER SYSTEM : " + txtFormNo.Value,
                                body = new
                                {
                                    contentType = "HTML",
                                    content = body
                                },
                                toRecipients = new[] { new { emailAddress = new { address = "widhi.kusuma@id.yusen-logistics.com" } } },
                                ccRecipients = new[] { new { emailAddress = new { address = "widhi.kusuma@id.yusen-logistics.com" } }, new { emailAddress = new { address = "widhi.kusuma@id.yusen-logistics.com" } } },
                                attachments = new[] { attachment },
                                attachments2 = new[] { attachmentAttch }
                                //toRecipients = new[] { new { emailAddress = new { address = hlbemailSuperior.Value.Trim() } } },
                                //ccRecipients = new[] { new { emailAddress = new { address = hlbemailRequester.Value } }, new { emailAddress = new { address = "ylid.ml.it@id.yusen-logistics.com" } } },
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
                    else
                    {
                        string FileNameAttch = Session["atachment"].ToString();
                        byte[] filePathAttch = (byte[])Session["FileUpload"];
                        File.WriteAllBytes(Server.MapPath("~/Prints/" + FileNameAttch), filePathAttch);

                        byte[] attachmentBytesAttch = File.ReadAllBytes(Server.MapPath("~/Prints/" + FileNameAttch));
                        var attachmentBase64Attch = Convert.ToBase64String(attachmentBytesAttch);
                        var attachmentAttch = new FileAttachment
                        {
                            Type = "#microsoft.graph.fileAttachment",
                            Name = FileNameAttch,
                            ContentBytes = attachmentBase64Attch
                        };

                        // Read HTML content from file
                        string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                        SqlConnection Con = new SqlConnection(path);
                        Con.Open();
                        SqlCommand sqlcomm = new SqlCommand();
                        sqlcomm.CommandText = "sp_IT_STOCK_Attachment_RequestAccessOtherSystem";
                        sqlcomm.CommandType = CommandType.StoredProcedure;
                        sqlcomm.Parameters.AddWithValue("@form_no", txtFormNo.Value.Trim());

                        sqlcomm.Connection = Con;
                        DataTable dtb = new DataTable();
                        SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

                        sda.Fill(dtb);
                        ReportViewerReqAccessOS.ProcessingMode = ProcessingMode.Local;
                        ReportViewerReqAccessOS.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormRequestAccessOS.rdlc");
                        ReportViewerReqAccessOS.LocalReport.DataSources.Clear();
                        ReportViewerReqAccessOS.LocalReport.DataSources.Add(new ReportDataSource("DataSetReqUserAccess", dtb));
                        ReportViewerReqAccessOS.LocalReport.Refresh();

                        string FileName = "Request_Access_Other_System" + txtFormNo.Value + ".pdf";
                        string extension;
                        string encoding;
                        string mimeType;
                        string[] streams;
                        Warning[] warnings;
                        Byte[] mybytes = ReportViewerReqAccessOS.LocalReport.Render("PDF", null,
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
                                subject = "REQUEST ACCESS OTHER SYSTEM : " + txtFormNo.Value,
                                body = new
                                {
                                    contentType = "HTML",
                                    content = body
                                },
                                toRecipients = new[] { new { emailAddress = new { address = "widhi.kusuma@id.yusen-logistics.com" } } },
                                ccRecipients = new[] { new { emailAddress = new { address = "widhi.kusuma@id.yusen-logistics.com" } }, new { emailAddress = new { address = "widhi.kusuma@id.yusen-logistics.com" } } },
                                attachments = new[] { attachment }
                                //toRecipients = new[] { new { emailAddress = new { address = hlbemailSuperior.Value.Trim() } } },
                                //ccRecipients = new[] { new { emailAddress = new { address = hlbemailRequester.Value } }, new { emailAddress = new { address = "ylid.ml.it@id.yusen-logistics.com" } } },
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
            }
            catch (Exception ex)
            {
                // Handle exceptions
                Response.Write(ex.ToString());
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FailedSend();", true);
            }
        }
    }
}