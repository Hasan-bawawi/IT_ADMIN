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
    public partial class Register : System.Web.UI.Page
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
            FileUpload1.Enabled = false;
            btnSubmit.Enabled = false;
            int a;
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            string query = "select Max(Cast(id as Int)) from App_Superior";
            SqlCommand cmd = new SqlCommand(query, Con);
            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                string val = dr[0].ToString();
                if (val == "")
                {
                    hlbKodeApp.Value = "APPSUP-01";
                }
                else
                {
                    a = Convert.ToInt32(dr[0].ToString());
                    a = a + 1;
                    hlbKodeApp.Value = "APPSUP-0" + a.ToString();
                }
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

                Session.Add("nik", (string)dr["nik"]);
                Session.Add("nama_branch", (string)dr["nama_branch"]);
                Session.Add("tittle", (string)dr["tittle"]);
                Session.Add("email_karyawan", (string)dr["email_karyawan"]);
                Session.Add("fullname", (string)dr["fullname"]);
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool CheckUserDuplicate(string nik)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            string sqlquery = "select * from Employee where nik=@nik and username is not null";
            SqlCommand sqlcomm = new SqlCommand(sqlquery, Con);
            sqlcomm.Parameters.AddWithValue("@nik", nik);

            SqlDataReader dr = null;
            dr = sqlcomm.ExecuteReader();

            if (dr.Read())
            {

                Session.Add("nik", (string)dr["nik"]);
                Session.Add("username", (string)dr["username"]);
                return true;
            }
            else
            {
                return false;
            }
        }

        protected void ClearPage()
        {
            txtNIK.Value = "";
            txtBranch.Value = "";
            txtUsername1.Value = "";
            txtPass1.Value = "";
            txtConPass.Value = "";
            txtUsername1.Disabled = true;
            txtPass1.Disabled = true;
            txtConPass.Disabled = true;
            txtBranch.Disabled = true;
            btnCek.Enabled = true;
            btnSubmit.Enabled = false;


        }

        protected void btnCek_Click(object sender, EventArgs e)
        {
            if (IsPostBack)
            {

                bool isexists = CheckUser(txtNIK.Value);
                bool isexistsduplicate = CheckUserDuplicate(txtNIK.Value);
                if (isexistsduplicate)
                {
                    ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "text", "Func4()", true);
                    ClearPage();

                    //txtNIK.Disabled = true;
                    //btnCek.Enabled=false;

                }
                else if (isexists)
                {
                    txtPass1.Disabled = false;
                    txtConPass.Disabled = false;
                    txtBranch.Value = Session["nama_branch"].ToString();
                    txtTitle.Value = Session["tittle"].ToString();
                    txtUsername1.Value = "ID" + Session["nik"].ToString();
                    hlbEmail.Value = Session["email_karyawan"].ToString();
                    hlbFullname.Value = Session["fullname"].ToString();
                    FileUpload1.Enabled = true;
                    btnSubmit.Enabled = true;

                }
                else
                {
                    ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "text", "Func1()", true);
                    ClearPage();
                }
            }
        }

        private string PopulateBody(string reqby, string createby, string nik, string username, string pass)
        {

            string body = string.Empty;
            using (StreamReader reader = new StreamReader(Server.MapPath("~/EmailTempleteFinishRegister.html")))
            {
                body = reader.ReadToEnd();
            }
            body = body.Replace("{ReqBy}", reqby);
            body = body.Replace("{CreateDate}", createby);
            //body = body.Replace("{APPROVER}", approver);
            body = body.Replace("{NIK}", nik);
            body = body.Replace("{Username}", username);
            body = body.Replace("{Password}", pass);
            return body;
        }

        private async Task SendEmail()
        {
            string body = this.PopulateBody
            (hlbFullname.Value, DateTime.Now.ToString(), txtNIK.Value, txtUsername1.Value, txtPass1.Value);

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
                            subject = "[IT-ADMINSYSTEM] Finish Register",
                            body = new
                            {
                                contentType = "HTML",
                                content = body
                            },
                            toRecipients = new[] { new { emailAddress = new { address = hlbEmail.Value.Trim() } } }
                            //hlbEmail.Value.Trim()
                            //"hasan.bawawi@id.yusen-logistics.com"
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

        //private void SendHtmlFormattedEmail(string recepientEmail, string subject, string body)
        //{

        //    using (MailMessage mm = new MailMessage(_SMTPHost, hlbEmail.Value.Trim()))
        //    {
        //        //mm.CC.Add(new MailAddress("ylid.ml.it@id.yusen-logistics.com"));
        //        mm.Subject = "[IT-ADMINSYSTEM] Finish Register";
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

        //protected void SendEmail()
        //{

        //    string body = this.PopulateBody
        //    (hlbFullname.Value, DateTime.Now.ToString(), txtNIK.Value, txtUsername1.Value, txtPass1.Value);
        //    this.SendHtmlFormattedEmail("widhitech@gmail.com", "New article published!", body);

        //}

        protected async void btnSubmit_Click(object sender, EventArgs e)
        {
            if (IsPostBack)
            {
                HttpPostedFile postedFile = FileUpload1.PostedFile;
                string filename = Path.GetFileName(postedFile.FileName);
                string fileExtension = Path.GetExtension(filename);
                int filesize = postedFile.ContentLength;

                if (!FileUpload1.HasFile)
                {
                    ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "text", "Func2()", true);
                    ClearPage();

                }

                else if (txtPass1.Value != txtConPass.Value)
                {
                    ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "text", "Func5()", true);
                    ClearPage();
                }

                else if (fileExtension.ToLower() == ".jpg" || fileExtension.ToLower() == ".gif" || fileExtension.ToLower() == ".png" || fileExtension.ToLower() == ".bmp")
                {

                    byte[] bytes = FileUpload1.FileBytes;

                    string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                    using (SqlConnection Con = new SqlConnection(path))
                    {
                        Con.Open();
                        SqlCommand sqlcomm = new SqlCommand();
                        sqlcomm.CommandText = "sp_IT_STOCK_UserRegister_Add";
                        sqlcomm.CommandType = CommandType.StoredProcedure;
                        sqlcomm.Connection = Con;

                        sqlcomm.Parameters.AddWithValue("@nik", txtNIK.Value.Trim());
                        sqlcomm.Parameters.AddWithValue("@username", txtUsername1.Value.Trim());
                        sqlcomm.Parameters.AddWithValue("@password", txtPass1.Value.Trim());
                        sqlcomm.Parameters.AddWithValue("@level_user", "USER");
                        sqlcomm.Parameters.AddWithValue("@signature", SqlDbType.Image).Value = bytes;
                        sqlcomm.Parameters.AddWithValue("@size", SqlDbType.Int).Value = filesize;
                        sqlcomm.Parameters.AddWithValue("@username_AD", "YLID-" + Session["nik"].ToString());

                        sqlcomm.ExecuteNonQuery();
                        await SendEmail();
                        ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "text", "Func()", true);
                        ClearPage();
                        Con.Close();

                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "text", "Func3()", true);
                    ClearPage();
                }
            }
        }
    }
    
}