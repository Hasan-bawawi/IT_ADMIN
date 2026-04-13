using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Web;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IT_ADMIN
{
    public partial class ForgotPassword : System.Web.UI.Page
    {
        string _SMTPPassword = WebConfigurationManager.AppSettings["SMTPPassword"];
        string _SMTPHost = WebConfigurationManager.AppSettings["SMTPHost"];
        string _SMTPCredential = WebConfigurationManager.AppSettings["SMTPCredential"];
        int _SMTPPort = Convert.ToInt16(WebConfigurationManager.AppSettings["SMTPPort"]);
        string _SMTPServer = WebConfigurationManager.AppSettings["SMTPServer"];

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (IsPostBack)
            {
                bool CheckUserRegist = CheckUserRegistered(txtNIK.Value);
                if (CheckUserRegist)
                {
                    hlbUsername.Value = Session["username"].ToString();
                    hlbPassword.Value = Session["password"].ToString();
                }
            }
            SendEmail();
            ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "text", "Func()", true);
            ClearPage();
        }

        private string PopulateBody(string user, string nik, string username, string pass)
        {

            string body = string.Empty;
            using (StreamReader reader = new StreamReader(Server.MapPath("~/TempleteForgotPassword.html")))
            {
                body = reader.ReadToEnd();
            }
            body = body.Replace("{USER}", user);
            //body = body.Replace("{CreateDate}", createby);
            //body = body.Replace("{APPROVER}", approver);
            body = body.Replace("{NIK}", nik);
            body = body.Replace("{Username}", username);
            body = body.Replace("{Password}", pass);
            return body;
        }

        private void SendHtmlFormattedEmail(string recepientEmail, string subject, string body)
        {

            using (MailMessage mm = new MailMessage(_SMTPHost, txtEmail.Value.Trim()))
            {
                //mm.CC.Add(new MailAddress("ylid.ml.it@id.yusen-logistics.com"));
                mm.Subject = "[IT-ADMINSYSTEM] FORGOT PASSWORD";
                mm.Body = body;
                mm.IsBodyHtml = true;
                SmtpClient smtp = new SmtpClient();
                smtp.Host = _SMTPServer;
                NetworkCredential credential = new NetworkCredential();
                credential.UserName = _SMTPCredential;
                credential.Password = _SMTPPassword;
                smtp.UseDefaultCredentials = true;
                smtp.Credentials = credential;
                smtp.Port = _SMTPPort;
                smtp.EnableSsl = true;
                smtp.Send(mm);
            }

        }

        protected void SendEmail()
        {

            string body = this.PopulateBody
            (txtFullname.Value, txtNIK.Value, hlbUsername.Value, hlbPassword.Value);
            this.SendHtmlFormattedEmail("widhitech@gmail.com", "New article published!", body);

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

        public bool CheckUserNotYetRegis(string nik)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            string sqlquery = "select * from Employee where nik=@nik and username is null";
            SqlCommand sqlcomm = new SqlCommand(sqlquery, Con);
            sqlcomm.Parameters.AddWithValue("@nik", nik);

            SqlDataReader dr = null;
            dr = sqlcomm.ExecuteReader();
            
            if (dr.Read())
            {

                Session.Add("nik", (string)dr["nik"]);
                
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool CheckUserRegistered(string nik)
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
                Session.Add("username", (string)dr["username"]);
                Session.Add("password", (string)dr["password"]);
                return true;

            }
            else
            {
                return false;
            }
        }


        protected void btnCek_Click(object sender, EventArgs e)
        {
            bool isexists = CheckUser(txtNIK.Value);
            bool isnotyetregist = CheckUserNotYetRegis(txtNIK.Value);
            if (IsPostBack)
            {
               
                if (isnotyetregist)
                {
                    
                    ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "text", "Func4()", true);
                    ClearPage();

                }
                else if (isexists)
                {
                    txtEmail.Value = Session["email_karyawan"].ToString();
                    txtFullname.Value = Session["fullname"].ToString();
                    
                    btnSubmit.Enabled = true;
                    txtNIK.Disabled = true;

                }
                else
                {
                    ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "text", "Func1()", true);
                    ClearPage();
                }

            }
        }

        protected void ClearPage()
        {
            txtNIK.Value = "";
            txtEmail.Value = "";
            txtFullname.Value = "";
            btnCek.Enabled = true;
            btnSubmit.Enabled = false;
            txtNIK.Disabled = false;

        }
    }
}