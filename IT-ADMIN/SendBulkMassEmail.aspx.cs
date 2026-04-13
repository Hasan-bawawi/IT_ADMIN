using Castle.Components.DictionaryAdapter.Xml;
using ClosedXML.Excel;
using Microsoft.Identity.Client;
using Microsoft.Reporting.WebForms;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.OleDb;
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
using DocuSign.eSign.Model;

namespace IT_ADMIN
{
    public partial class SendBulkMassEmail : System.Web.UI.Page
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
            GetDataTableEmployee();
        }

        protected void GetDataTotalUserSender()
        {

            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            string sqlquery = "SELECT COUNT(id) AS Total from UserVPN";
            SqlCommand sqlcomm = new SqlCommand(sqlquery, Con);
            
            SqlDataReader dr = null;
            dr = sqlcomm.ExecuteReader();

            if (dr.Read())
            {

                Session.Add("Total", (int)dr["Total"]);
           
            }
            else
            {
                
            }
        }

        protected void GetDataTableEmployee()
        {

            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_SendBulkMassEmailUserVPN";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "View");
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableEmployees.DataSource = dtb;
            TableEmployees.DataBind();

            TableEmployees.UseAccessibleHeader = true;
            TableEmployees.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();
        }

        protected void btnImportExcel_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#myModal').modal();", true);
        }

        private string PopulateBody(string username, string fullname, string nik, string pass)
        {

            string body = string.Empty;
            using (StreamReader reader = new StreamReader(Server.MapPath("~/EmailTempleteSendMass.html")))
            {
                body = reader.ReadToEnd();
            }
            body = body.Replace("{Username}", username);
            body = body.Replace("{FULLNAME}", fullname);
            body = body.Replace("{NIK}", nik);
            body = body.Replace("{Password}", pass);
            return body;
        }

        private async Task SendEmail()
        {
            string body = this.PopulateBody
            (txtusername.Value, txtfullname.Value, txtnik.Value, txtpass.Value);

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
                    
                    // Create email content with HTML body
                    var emailBody = new
                    {
                        message = new
                        {
                            subject = "[IT-ADMIN SYSTEM] - UPDATE PASSWORD VPN",
                            body = new
                            {
                                contentType = "HTML",
                                content = body
                            },
                            toRecipients = new[] { new { emailAddress = new { address = txtEmail.Value.Trim() } } }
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

        protected async void btnSendEmail_Click(object sender, EventArgs e)
        {
            foreach (GridViewRow grow in TableEmployees.Rows)
            {
                txtfullname.Value = grow.Cells[2].Text.Trim();
                txtusername.Value = grow.Cells[4].Text.Trim();
                txtEmail.Value = grow.Cells[3].Text.Trim();
                txtnik.Value = grow.Cells[1].Text.Trim();
                txtpass.Value = grow.Cells[5].Text.Trim();

                await SendEmail();
                string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                SqlConnection Con = new SqlConnection(path);
                Con.Open();
                SqlCommand sqlcomm = new SqlCommand();
                sqlcomm.CommandText = "sp_IT_STOCK_SendBulkMassEmailUserVPN";
                sqlcomm.CommandType = CommandType.StoredProcedure;
                sqlcomm.Connection = Con;
                sqlcomm.Parameters.AddWithValue("@StatementType", "Delete");

                sqlcomm.ExecuteNonQuery();
                Con.Close();
                ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "text", "Func()", true);
                
            }
        }

        protected void btnUpload_Click(object sender, EventArgs e)
        {
            
            //Upload and save the file
            string excelPath = Server.MapPath("~/UploadFile/") + Path.GetFileName(FileUpload1.PostedFile.FileName);
            FileUpload1.SaveAs(excelPath);

            #region old
            //string conString = string.Empty;
            //string extension = Path.GetExtension(FileUpload1.PostedFile.FileName);
            //switch (extension)
            //{
            //    case ".xls": //Excel 97-03
            //        conString = ConfigurationManager.ConnectionStrings["Excel03ConString"].ConnectionString;
            //        break;
            //    case ".xlsx": //Excel 07 or higher
            //        conString = ConfigurationManager.ConnectionStrings["Excel07+ConString"].ConnectionString;
            //        break;

            //}
            //conString = string.Format(conString, excelPath);
            //using (OleDbConnection excel_con = new OleDbConnection(conString))
            //{
            //    excel_con.Open();
            //    string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
            //    DataTable dtExcelData = new DataTable();

            //    //[OPTIONAL]: It is recommended as otherwise the data will be considered as String by default.
            //    dtExcelData.Columns.AddRange(new DataColumn[6] { new DataColumn("id", typeof(int)),
            //    new DataColumn("NIK", typeof(string)),
            //    new DataColumn("FULLNAME", typeof(string)),
            //    new DataColumn("EMAIL", typeof(string)),
            //    new DataColumn("USERNAME", typeof(string)),
            //    new DataColumn("PASSWORD", typeof(string)) });

            //    using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
            //    {
            //        oda.Fill(dtExcelData);
            //    }

            //    excel_con.Close();

            //    string consString = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            //    using (SqlConnection con = new SqlConnection(consString))
            //    {
            //        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
            //        {
            //            //Set the database table name
            //            sqlBulkCopy.DestinationTableName = "dbo.UserVPN";

            //            //[OPTIONAL]: Map the Excel columns with that of the database table
            //            sqlBulkCopy.ColumnMappings.Add("id", "id");
            //            sqlBulkCopy.ColumnMappings.Add("NIK", "NIK");
            //            sqlBulkCopy.ColumnMappings.Add("FULLNAME", "FULLNAME");
            //            sqlBulkCopy.ColumnMappings.Add("EMAIL", "EMAIL");
            //            sqlBulkCopy.ColumnMappings.Add("USERNAME", "USERNAME");
            //            sqlBulkCopy.ColumnMappings.Add("PASSWORD", "PASSWORD");
            //            con.Open();
            //            sqlBulkCopy.WriteToServer(dtExcelData);
            //            con.Close();
            //            ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "text", "Func2()", true);
            //            GetDataTableEmployee();
            //            File.Delete(Server.MapPath("~/UploadFile/" + FileUpload1.PostedFile.FileName));
            //        }
            //    }
            //}
            #endregion

            #region DefineTable
            DataTable dt = new DataTable();
            dt.Columns.Add("id", typeof(System.String));
            dt.Columns.Add("NIK", typeof(System.String));
            dt.Columns.Add("FULLNAME", typeof(System.String));
            dt.Columns.Add("EMAIL", typeof(System.String));
            dt.Columns.Add("USERNAME", typeof(System.String));
            dt.Columns.Add("PASSWORD", typeof(System.String));
            #endregion

            XLWorkbook _vWBUpload = new XLWorkbook(excelPath);
            foreach (IXLWorksheet _vWorksheet in _vWBUpload.Worksheets)
            {
                int _ExcelRow = 2;

                while (_vWorksheet.Cell(_ExcelRow, 2).Value.ToString().Length > 0)
                {

                    DataRow _dr = dt.NewRow();

                    #region DefineValue
                    _dr["id"] = _vWorksheet.Cell(_ExcelRow, 1).Value.ToString();
                    _dr["NIK"] = _vWorksheet.Cell(_ExcelRow, 2).Value.ToString();
                    _dr["FULLNAME"] = _vWorksheet.Cell(_ExcelRow, 3).Value.ToString();
                    _dr["EMAIL"] = _vWorksheet.Cell(_ExcelRow, 4).Value.ToString();
                    _dr["USERNAME"] = _vWorksheet.Cell(_ExcelRow, 5).Value.ToString();
                    _dr["PASSWORD"] = _vWorksheet.Cell(_ExcelRow, 6).Value.ToString();
                    #endregion

                    dt.Rows.Add(_dr);

                    _ExcelRow = _ExcelRow + 1;
                }

                string pathdb = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                SqlConnection Con = new SqlConnection(pathdb);
                SqlCommand sqlcomm = new SqlCommand();
                sqlcomm.CommandText = "sp_IT_STOCK_UserVPN_ViewUserVPN";
                sqlcomm.CommandType = CommandType.StoredProcedure;
                sqlcomm.Connection = Con;

                Con.Open();

                foreach (DataRow _dr1 in dt.Rows)
                {
                    #region ParametersValue
                    sqlcomm.Parameters.AddWithValue("@StatementType", "Save");
                    sqlcomm.Parameters.AddWithValue("@id", _dr1["id"]);
                    sqlcomm.Parameters.AddWithValue("@NIK", _dr1["NIK"]);
                    sqlcomm.Parameters.AddWithValue("@FULLNAME", _dr1["FULLNAME"]);
                    sqlcomm.Parameters.AddWithValue("@EMAIL", _dr1["EMAIL"]);
                    sqlcomm.Parameters.AddWithValue("@USERNAME", _dr1["USERNAME"]);
                    sqlcomm.Parameters.AddWithValue("@PASSWORD", _dr1["PASSWORD"]);
                    #endregion

                    sqlcomm.ExecuteNonQuery();

                    sqlcomm.Parameters.Clear();

                    //BindDataTablePersonalInformation();
                    //lblMessage.Text = "Your file uploaded successfully";
                    //lblMessage.ForeColor = System.Drawing.Color.Green;

                }
                Con.Close();
                ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "text", "Func2()", true);
                GetDataTableEmployee();
                File.Delete(Server.MapPath("~/UploadFile/" + FileUpload1.PostedFile.FileName));
            }

        }

        protected void TableEmployees_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableEmployees_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void btnDownloadTemplate_Click(object sender, EventArgs e)
        {
            //Content types:
            //.htm, .html Response.ContentType = "text/HTML";
            //.txt Response.ContentType = "text/plain";
            //.doc, .rtf, .docx Response.ContentType = "Application/msword";
            //.xls, .xlsx Response.ContentType = "Application/x-msexcel";
            //.jpg, .jpeg Response.ContentType = "image/jpeg";
            //.gif Response.ContentType = "image/GIF";
            //.pdf Response.ContentType = "application/pdf";

            string filePath = Path.GetFileName(Server.MapPath("~/ExcelUserVPN/TEMPLATE_USER_VPN-YLID.xlsx"));
            Response.ContentType = "Application/x-msexcel";
            Response.AppendHeader("Content-Disposition", "attachment;filename=" + Path.GetFileName(filePath));
            Response.TransmitFile(Server.MapPath("~/ExcelUserVPN/TEMPLATE_USER_VPN-YLID.xlsx"));
            Response.End();
        }


        //public string GeneratePassword()
        //{
        //    string PasswordLength = "8";
        //    string NewPassword = "";

        //    string allowedChars = "";
        //    allowedChars = "1,2,3,4,5,6,7,8,9,0";
        //    allowedChars += "A,B,C,D,E,F,G,H,I,J,K,L,M,N,O,P,Q,R,S,T,U,V,W,X,Y,Z,";
        //    allowedChars += "a,b,c,d,e,f,g,h,i,j,k,l,m,n,o,p,q,r,s,t,u,v,w,x,y,z,";


        //    char[] sep = {
        //    ','
        //};
        //    string[] arr = allowedChars.Split(sep);


        //    string IDString = "";
        //    string temp = "";

        //    Random rand = new Random();

        //    for (int i = 0; i < Convert.ToInt32(PasswordLength); i++)
        //    {
        //        temp = arr[rand.Next(0, arr.Length)];
        //        IDString += temp;
        //        NewPassword = IDString;

        //    }
        //    return NewPassword;
        //}



    }
}