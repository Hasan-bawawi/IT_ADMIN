using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.DirectoryServices;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IT_ADMIN
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "CallMyFunction", "InfoBox();", true);
            }
        }

        public bool IsAuthenticated(string username, string password)        
        {
            string domain = "ylid.local";
            //string username = txtUserName.Text;
            //string password = txtPassword.Text;
            string domainAndUsername = domain + @"\" + username;
            DirectoryEntry entry = new DirectoryEntry("LDAP://DC=ylid,DC=local", domainAndUsername, password);

            try
            {
                // Bind to the native AdsObject to force authentication.
                DirectorySearcher search = new DirectorySearcher(entry);
                search.Filter = "(sAMAccountName=" + username + ")";
                search.PropertiesToLoad.Add("cn");
                //search.PropertiesToLoad.Add("mail");
                //search.PropertiesToLoad.Add("givenname");
                //search.PropertiesToLoad.Add("sn");
                //search.PropertiesToLoad.Add("title");
                //search.PropertiesToLoad.Add("telephoneNumber");
                SearchResult result = search.FindOne();
                if (null == result)
                {
                    return false;
                }
                else { return true; }
                // Update the new path to the user in the directory
                //_path = result.Path;
                //_filterAttribute = (String)result.Properties["cn"][0];
            }
            catch (Exception ex)
            {
                //throw new Exception("Error authenticating user. " + ex.Message);
                return false;
                //ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "text", "Func1()", true);
            }

        }

        public bool CheckUser(string username, string password, int _vFlag)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Login";
            sqlcomm.CommandType = CommandType.StoredProcedure;

            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@username", username);
            sqlcomm.Parameters.AddWithValue("@password", password);
            sqlcomm.Parameters.AddWithValue("@Flag", _vFlag);
            SqlDataReader dr = null;
            dr = sqlcomm.ExecuteReader();



            if (dr.Read())
            {

                Session.Add("level_user", (string)dr["level_user"]);
                Session.Add("nik", (string)dr["nik"]);
                Session.Add("username", (string)dr["username"]);
                Session.Add("password", (string)dr["password"]);
                //Session.Add("signature", (byte[])dr["signature"]);
                Session.Add("nama_branch", (string)dr["nama_branch"]);
                Session.Add("fullname", (string)dr["fullname"]);
                Session.Add("tittle", (string)dr["tittle"].ToString());
                Session.Add("section", (string)dr["section"].ToString());
                Session.Add("division", (string)dr["division"].ToString());
                Session.Add("email_karyawan", (string)dr["email_karyawan"]);
                Session.Add("username_AD", (string)dr["username_AD"]);
                Session.Add("user_approval_yunas", (bool)dr["user_approval_yunas"]);
                Session.Add("user_request_system", (bool)dr["user_request_system"]);
                return true;
            }
            else
            {
                return false;
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            //string domain = "ylid.local";
            //string username = txtusername.Value;
            //string password = txtpass.Value;
            //string domainAndUsername = domain + @"\" + username;
            //DirectoryEntry entry = new DirectoryEntry("LDAP://DC=ylid,DC=local", domainAndUsername, password);
            //DirectorySearcher search = new DirectorySearcher(entry);
            //search.Filter = "(sAMAccountName=" + username + ")";
            //search.PropertiesToLoad.Add("cn");
            //search.PropertiesToLoad.Add("mail");
            //search.PropertiesToLoad.Add("givenname");
            //search.PropertiesToLoad.Add("sn");
            //search.PropertiesToLoad.Add("title");
            //search.PropertiesToLoad.Add("telephoneNumber");
            //SearchResult result = search.FindOne();

            if (IsPostBack)
            {

                //bool isexists = CheckUser(txtusername.Value, txtpass.Value);
                bool isexistsAD = IsAuthenticated(txtusername.Value, txtpass.Value);
                //if (isexistsAD && Session["level_user"].ToString() == "ADMIN")
                if (isexistsAD)
                {

                    bool isexists = CheckUser(txtusername.Value, txtpass.Value,1);
                    if (isexists && (Session["level_user"].ToString() == "ADMIN" || Session["level_user"].ToString() == "SUPER ADMIN"))
                    {
                        string ReturnUrl = Convert.ToString(Request.QueryString["url"]);
                        if (!string.IsNullOrEmpty(ReturnUrl))
                        {
                            txtFullnameUser.InnerText = Session["fullname"].ToString();
                            ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "text", "Func()", true);
                            Response.Redirect(ReturnUrl);
                        }
                        else
                        {
                            txtFullnameUser.InnerText = Session["fullname"].ToString();
                            ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "text", "Func()", true);
                        }

                    }
                    else if (isexists && Session["level_user"].ToString() == "USER")
                    {
                        string ReturnUrl = Convert.ToString(Request.QueryString["url"]);
                        if (!string.IsNullOrEmpty(ReturnUrl))
                        {
                            txtFullnameUser2.InnerText = Session["fullname"].ToString();
                            ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "text", "Func2()", true);
                            Response.Redirect(ReturnUrl);
                        }
                        else
                        {
                            txtFullnameUser2.InnerText = Session["fullname"].ToString();
                            ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "text", "Func2()", true);
                        }

                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "text", "Func1()", true);
                    }

                }
                else
                {
                    bool isexists = CheckUser(txtusername.Value, txtpass.Value,0);
                    if (isexists && (Session["level_user"].ToString() == "ADMIN" || Session["level_user"].ToString() == "SUPER ADMIN"))
                    {
                        string ReturnUrl = Convert.ToString(Request.QueryString["url"]);
                        if (!string.IsNullOrEmpty(ReturnUrl))
                        {
                            txtFullnameUser.InnerText = Session["fullname"].ToString();
                            ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "text", "Func()", true);
                            Response.Redirect(ReturnUrl);
                        }
                        else
                        {
                            txtFullnameUser.InnerText = Session["fullname"].ToString();
                            ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "text", "Func()", true);
                        }

                    }
                    else if (isexists && Session["level_user"].ToString() == "USER")
                    {
                        string ReturnUrl = Convert.ToString(Request.QueryString["url"]);
                        if (!string.IsNullOrEmpty(ReturnUrl))
                        {
                            txtFullnameUser2.InnerText = Session["fullname"].ToString();
                            ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "text", "Func2()", true);
                            Response.Redirect(ReturnUrl);
                        }
                        else
                        {
                            txtFullnameUser2.InnerText = Session["fullname"].ToString();
                            ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "text", "Func2()", true);
                        }

                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "text", "Func1()", true);
                    }
                }


            }
        }


    }
}