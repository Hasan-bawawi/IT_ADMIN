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

namespace IT_ADMIN
{
    public partial class ProjectTimeTables : System.Web.UI.Page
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
            GetTableUserReqSystem();
            
            lblNamaBranch.Text = Session["nama_branch"].ToString();
            if (!Page.IsPostBack)
            {
                GetTableUserReqSystem();
                GetDataTypePhase();
                //GetTablePIC();
                GetTableProjectTime();
                GetDataPICHelpdesk();
            }
        }

        public bool CheckActivityDuplicate(string idactivity, string reqno)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            string sqlquery = "SELECT * FROM ActivityProject WHERE id_phase_activities = @id_phase_activities and request_no = @request_no";
            SqlCommand sqlcomm = new SqlCommand(sqlquery, Con);
            sqlcomm.Parameters.AddWithValue("@id_phase_activities", idactivity);
            sqlcomm.Parameters.AddWithValue("@request_no", reqno);

            SqlDataReader dr = null;
            dr = sqlcomm.ExecuteReader();

            if (dr.Read())
            {

                Session.Add("id_phase_activities", (Int32)dr["id_phase_activities"]);
                Session.Add("request_no", (string)dr["request_no"]);
                return true;
            }
            else
            {
                return false;
            }
        }

        protected void GetDataPICHelpdesk()
        {
            ddlPIC.Items.Clear();
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);

            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Employees";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "View");


            SqlDataReader dr;


            try
            {
                ListItem newItem = new ListItem();
                newItem.Text = "<Select PIC>";
                newItem.Value = "0";
                ddlPIC.Items.Add(newItem);

                Con.Open();
                dr = sqlcomm.ExecuteReader();

                while (dr.Read())
                {
                    newItem = new ListItem();
                    newItem.Text = dr["fullname"].ToString();
                    newItem.Value = dr["nik"].ToString();
                    ddlPIC.Items.Add(newItem);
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

        protected void GetDataTypePhase()
        {
            ddlTypePhase.Items.Clear();
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);

            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Master_PhaseType";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "View");
            sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);

            SqlDataReader dr;


            try
            {
                ListItem newItem = new ListItem();
                newItem.Text = "<Select Phase>";
                newItem.Value = "0";
                ddlTypePhase.Items.Add(newItem);

                Con.Open();
                dr = sqlcomm.ExecuteReader();

                while (dr.Read())
                {
                    newItem = new ListItem();
                    newItem.Text = dr["phase_type_name"].ToString();
                    newItem.Value = dr["id"].ToString();
                    ddlTypePhase.Items.Add(newItem);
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

        protected void GetTableUserReqSystem()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_ProjectTimeTable_ViewRequestOnSystem";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableReqDevSystem.DataSource = dtb;
            TableReqDevSystem.DataBind();

            TableReqDevSystem.UseAccessibleHeader = true;
            TableReqDevSystem.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();
        }

        protected void GetTableActivityType()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_ActivityProject";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@phase_type_name", ddlTypePhase.SelectedItem.Text.ToString());
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewPhaseActivity");
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableActivityType.DataSource = dtb;
            TableActivityType.DataBind();

            TableActivityType.UseAccessibleHeader = true;
            TableActivityType.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();
        }

        protected void GetTablePIC()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Employee_ViewApproverManagerUp";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;

            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableUserPIC.DataSource = dtb;
            TableUserPIC.DataBind();

            TableUserPIC.UseAccessibleHeader = true;
            TableUserPIC.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();
        }

        protected void GetTableProjectTime()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_ActivityProject";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewProjectTimeTable");
            sqlcomm.Parameters.AddWithValue("@request_no", lbReqNo.InnerText);
            sqlcomm.Connection = Con;

            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableProjectTime.DataSource = dtb;
            TableProjectTime.DataBind();

            TableProjectTime.UseAccessibleHeader = true;
            TableProjectTime.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();
        }

        protected void TableReqDevSystem_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            
        }

        protected void TableReqDevSystem_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            

        }

        private string PopulateBody(string reqby, string reqno, string reqdate, string subjects, string supportby)
        {

            string body = string.Empty;
            using (StreamReader reader = new StreamReader(Server.MapPath("~/EmailTempleteProjectTimeTable.html")))
            {
                body = reader.ReadToEnd();
            }
            body = body.Replace("{ReqBy}", reqby);
            body = body.Replace("{ReqNo}", reqno);
            //body = body.Replace("{APPROVER}", approver);
            body = body.Replace("{ReqDate}", reqdate);
            body = body.Replace("{Subject}", subjects);
            body = body.Replace("{ITSupport}", supportby);
            return body;
        }

        private async Task SendEmail()
        {
            string body = this.PopulateBody
            (hlbRequester.Value, lbReqNo.InnerText, hlbReqDate.Value, hlbSubject.Value, hlbITSupport.Value);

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
                    sqlcomm.CommandText = "[sp_IT_STOCK_GenerateExcel_DetailProjectTimeTable]";
                    sqlcomm.CommandType = CommandType.StoredProcedure;
                    sqlcomm.Parameters.AddWithValue("@request_no", lbReqNo.InnerText);

                    sqlcomm.Connection = Con;
                    DataTable dtb = new DataTable();
                    SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

                    sda.Fill(dtb);
                    ReportViewerDetailProjectTimeTable.ProcessingMode = ProcessingMode.Local;
                    ReportViewerDetailProjectTimeTable.LocalReport.ReportPath = Server.MapPath("~/Prints/ReportProjectTimeTable.rdlc");
                    ReportViewerDetailProjectTimeTable.LocalReport.DataSources.Clear();
                    ReportViewerDetailProjectTimeTable.LocalReport.DataSources.Add(new ReportDataSource("DataSetGenerateDetailProjectTimeTable", dtb));
                    ReportViewerDetailProjectTimeTable.LocalReport.Refresh();

                    string FileName = "Project_Time_Table_" + lbReqNo.InnerText + ".xlsx";
                    string extension;
                    string encoding;
                    string mimeType;
                    string[] streams;
                    Warning[] warnings;
                    string renderFormat = (FileName.EndsWith(".xlsx") ? "EXCELOPENXML" : "Excel");
                    Byte[] mybytes = ReportViewerDetailProjectTimeTable.LocalReport.Render(renderFormat, null,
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
                            subject = "Project_Time_Table_ : " + lbReqNo.InnerText,
                            body = new
                            {
                                contentType = "HTML",
                                content = body
                            },
                            toRecipients = new[] { new { emailAddress = new { address = hlbemail.Value.Trim() } } },
                            ccRecipients = new[] { new { emailAddress = new { address = "dudi.setiadi@id.yusen-logistics.com" } }, new { emailAddress = new { address = "ibnu.aldhila@id.yusen-logistics.com" } }, new { emailAddress = new { address = hlbEmailPIC.Value.Trim() } }, new { emailAddress = new { address = "ylid.ml.it@id.yusen-logistics.com" } } },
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

        //private void SendHtmlFormattedEmail(string recepientEmail, string subject, string body)
        //{
        //    string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
        //    SqlConnection Con = new SqlConnection(path);
        //    Con.Open();
        //    SqlCommand sqlcomm = new SqlCommand();
        //    sqlcomm.CommandText = "[sp_IT_STOCK_GenerateExcel_DetailProjectTimeTable]";
        //    sqlcomm.CommandType = CommandType.StoredProcedure;
        //    sqlcomm.Parameters.AddWithValue("@request_no", lbReqNo.InnerText);

        //    sqlcomm.Connection = Con;
        //    DataTable dtb = new DataTable();
        //    SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

        //    sda.Fill(dtb);
        //    ReportViewerDetailProjectTimeTable.ProcessingMode = ProcessingMode.Local;
        //    ReportViewerDetailProjectTimeTable.LocalReport.ReportPath = Server.MapPath("~/Prints/ReportProjectTimeTable.rdlc");
        //    ReportViewerDetailProjectTimeTable.LocalReport.DataSources.Clear();
        //    ReportViewerDetailProjectTimeTable.LocalReport.DataSources.Add(new ReportDataSource("DataSetGenerateDetailProjectTimeTable", dtb));
        //    ReportViewerDetailProjectTimeTable.LocalReport.Refresh();

        //    string FileName = "Project_Time_Table_" + lbReqNo.InnerText + ".xlsx";
        //    string extension;
        //    string encoding;
        //    string mimeType;
        //    string[] streams;
        //    Warning[] warnings;
        //    string renderFormat = (FileName.EndsWith(".xlsx") ? "EXCELOPENXML" : "Excel");
        //    Byte[] mybytes = ReportViewerDetailProjectTimeTable.LocalReport.Render(renderFormat, null,
        //                  out extension, out encoding,
        //                  out mimeType, out streams, out warnings);
        //    using (FileStream fs = File.Create(Server.MapPath("~/Prints/" + FileName)))
        //    {
        //        fs.Write(mybytes, 0, mybytes.Length);
        //    }

        //    using (MailMessage mm = new MailMessage(_SMTPHost, hlbemail.Value.Trim()))
        //    {
        //        mm.CC.Add(new MailAddress("dudi.setiadi@id.yusen-logistics.com"));
        //        mm.CC.Add(new MailAddress("ibnu.aldhila@id.yusen-logistics.com"));
        //        mm.CC.Add(new MailAddress("ylid.ml.it@id.yusen-logistics.com"));
        //        mm.CC.Add(new MailAddress(hlbEmailPIC.Value.Trim()));
        //        mm.Subject = "Project_Time_Table_ : " + lbReqNo.InnerText;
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
        //    (hlbRequester.Value, lbReqNo.InnerText, hlbReqDate.Value, hlbSubject.Value, hlbITSupport.Value);
        //    this.SendHtmlFormattedEmail("widhitech@gmail.com", "New article published!", body);

        //}

        protected void btnSave_Click(object sender, EventArgs e)
        {
            bool isduplicateActivity = CheckActivityDuplicate(lblIDActivityPhase.Value, lbReqNo.InnerText);
            if (isduplicateActivity)
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlAddProject').modal();", true);
                lbMessegeError.Text = "Save Failed, Duplicate Activity Phase!";
                lbMessegeSuccess.Text = "";
            }
            else
            {
                string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                SqlConnection Con = new SqlConnection(path);
                Con.Open();
                SqlCommand sqlcomm = new SqlCommand();
                sqlcomm.CommandText = "sp_IT_STOCK_ActivityProject";
                sqlcomm.CommandType = CommandType.StoredProcedure;
                sqlcomm.Connection = Con;
                sqlcomm.Parameters.AddWithValue("@id", Convert.ToInt32(hlbID.Value == "" ? "0" : hlbID.Value));
                sqlcomm.Parameters.AddWithValue("@request_no", lbReqNo.InnerText);
                sqlcomm.Parameters.AddWithValue("@id_phase_activities", lblIDActivityPhase.Value);
                sqlcomm.Parameters.AddWithValue("@nik_pic", lblNIK.Value);
                sqlcomm.Parameters.AddWithValue("@status", ddlStatus.SelectedItem.Text.ToString());
                sqlcomm.Parameters.AddWithValue("@start_date", txtStartDate.Value);
                sqlcomm.Parameters.AddWithValue("@end_date", txtEndDate.Value);
                sqlcomm.Parameters.AddWithValue("@actual_end_date", SqlDateTime.Null);
                sqlcomm.Parameters.AddWithValue("@work_day", txtWorkday.Value);
                sqlcomm.Parameters.AddWithValue("@StatementType", "Save");

                sqlcomm.ExecuteNonQuery();
                Con.Close();
                
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlAddProject').modal();", true);
                lbMessegeSuccess.Text = "Save Successfully!";
                lbMessegeError.Text = "";
            }

        }

        //protected void btnAddProject_Click(object sender, EventArgs e)
        //{
        //    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlAddProject').modal();", true);
        //}

        protected void btnAddActivity_Click(object sender, EventArgs e)
        {
            GetTableActivityType();
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlActivityType').modal();", true);
            
        }

        protected void TableActivityType_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }

        protected void TableActivityType_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableActivityType_SelectedIndexChanged(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlAddProject').modal();", true);
            lblIDActivityPhase.Value = TableActivityType.SelectedRow.Cells[1].Text.ToString();
            txtActivityName.Value = TableActivityType.SelectedRow.Cells[2].Text.ToString();
        }

        //protected void btnPIC_Click(object sender, EventArgs e)
        //{
        //    GetDataPICHelpdesk();
        //    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlPIC').modal();", true);
        //}

        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void btnCheck_Click(object sender, EventArgs e)
        {
            DateTime startDate = Convert.ToDateTime(txtStartDate.Value.ToString());
            DateTime endDate = Convert.ToDateTime(txtEndDate.Value.ToString());
            int workingDays = 0;
            for (DateTime date = startDate; date <= endDate; date = date.AddDays(1))
            {
                if (date.DayOfWeek != DayOfWeek.Saturday && date.DayOfWeek != DayOfWeek.Sunday)
                {
                    workingDays++;
                }
            }
            txtWorkday.Value = workingDays.ToString();
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlAddProject').modal();", true);
        }

        
        protected void TableProjectTime_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableProjectTime_SelectedIndexChanged(object sender, EventArgs e)
        {
           

           
        }

        protected void btnSaveActivity_Click(object sender, EventArgs e)
        {
            string activitydate = txtActivityDate.Value;
            DateTime date1 = Convert.ToDateTime(activitydate);
            string startdate = txtStartDate2.Value;
            DateTime date2 = Convert.ToDateTime(startdate);
            string enddate = txtEndDate2.Value;
            DateTime date3 = Convert.ToDateTime(enddate);
            if (date1 < date2)
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlAddTimeActivity').modal();", true);
                lbSaveEror.Text = "Save Failed!, Activity Date cannot be smaller than the Start Date";
                lbSaveSuccess.Text = "";
            }
            else if (date1 > date3)
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlAddTimeActivity').modal();", true);
                lbSaveEror.Text = "Save Failed!, Activity Date cannot be greater than the End Date";
                lbSaveSuccess.Text = "";
            }
            else
            {
                string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                SqlConnection Con = new SqlConnection(path);
                Con.Open();
                SqlCommand sqlcomm = new SqlCommand();
                sqlcomm.CommandText = "sp_IT_STOCK_ActivityProject";
                sqlcomm.CommandType = CommandType.StoredProcedure;
                sqlcomm.Connection = Con;
                sqlcomm.Parameters.AddWithValue("@id", hlbIDDetail.Value);
                sqlcomm.Parameters.AddWithValue("@id_activity_project", txtIDActivity.Value);
                sqlcomm.Parameters.AddWithValue("@activity_date", txtActivityDate.Value);
                sqlcomm.Parameters.AddWithValue("@StatementType", "SaveActivityProjectDetail");

                sqlcomm.ExecuteNonQuery();

                Con.Close();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlAddTimeActivity').modal();", true);
                lbSaveSuccess.Text = "Save Successfully!";
                lbSaveEror.Text = "";
            }
            

        }

        protected void Detail_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;
            lbReqNo.InnerText = row.Cells[2].Text;
            GetTableProjectTime();
        }

        protected void AddActivity_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;
            lbReqNo.InnerText = row.Cells[2].Text;
            hlbRequester.Value= row.Cells[3].Text;
            hlbReqDate.Value = row.Cells[8].Text;
            hlbSubject.Value = row.Cells[6].Text;
            hlbITSupport.Value = row.Cells[5].Text;
            hlbemail.Value = row.Cells[19].Text;
            //lblStartDevelopDate.InnerText = row.Cells[9].Text;
            //lblTargetFinishDate.InnerText = row.Cells[10].Text;
            GetDataPICHelpdesk();
            GetDataTypePhase();
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlAddProject').modal();", true);
            
        }

        protected void TableReqDevSystem_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }

        protected void TableUserPIC_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }

        protected void TableUserPIC_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableUserPIC_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }

        protected void Unnamed_Click2(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;
            txtIDActivity.Value = row.Cells[2].Text;
            txtActivity.Value = row.Cells[6].Text;
            txtStartDate2.Value = row.Cells[9].Text;
            txtEndDate2.Value = row.Cells[10].Text;
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlAddTimeActivity').modal();", true);
        }

        protected void AddActualEndDate_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;
            txtIDActivity2.Value = row.Cells[2].Text;
            txtActivityName2.Value = row.Cells[6].Text;
            txtStartDate3.Value = row.Cells[9].Text;
            txtEndDate3.Value = row.Cells[10].Text;
            hlbemail.Value = row.Cells[13].Text;
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlAddActualEndDate').modal();", true);
        }

        protected async void SendProgress_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;
            lbReqNo.InnerText = row.Cells[3].Text;
            hlbRequester.Value = row.Cells[16].Text;
            hlbReqDate.Value = row.Cells[14].Text;
            hlbSubject.Value = row.Cells[15].Text;
            hlbITSupport.Value = row.Cells[17].Text;
            hlbemail.Value = row.Cells[13].Text;
            hlbEmailPIC.Value = row.Cells[18].Text;
            await SendEmail();
            Page.ClientScript.RegisterStartupScript(this.GetType(), "CallMyFunction", "showSuccesSend();", true);
        }

        protected void btnSaveActualEndDate_Click(object sender, EventArgs e)
        {
            string actualdate = txtActualEndDate.Value;
            DateTime date1 = Convert.ToDateTime(actualdate);
            string startdate = txtStartDate3.Value;
            DateTime date2 = Convert.ToDateTime(startdate);
            string enddate = txtEndDate3.Value;
            DateTime date3 = Convert.ToDateTime(enddate);
            if (date1 < date2)
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlAddActualEndDate').modal();", true);
                lbMsgErrorr.Text = "Save Failed!, Actual End Date cannot be smaller than the Start Date";
                lbMsgSuccess.Text = "";
            }
            else if (date1 > date3)
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlAddActualEndDate').modal();", true);
                lbMsgErrorr.Text = "Save Failed!, Actual End Date cannot be greater than the End Date";
                lbMsgSuccess.Text = "";
            }
            else
            {
                string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                SqlConnection Con = new SqlConnection(path);
                Con.Open();
                SqlCommand sqlcomm = new SqlCommand();
                sqlcomm.CommandText = "sp_IT_STOCK_ActivityProject";
                sqlcomm.CommandType = CommandType.StoredProcedure;
                sqlcomm.Connection = Con;
                sqlcomm.Parameters.AddWithValue("@id", txtIDActivity2.Value);
                sqlcomm.Parameters.AddWithValue("@actual_end_date", txtActualEndDate.Value);
                sqlcomm.Parameters.AddWithValue("@StatementType", "UpdateActualEndDate");
                sqlcomm.Parameters.AddWithValue("@status", ddlUpdateStatus.SelectedItem.Text.ToString());

                sqlcomm.ExecuteNonQuery();

                Con.Close();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlAddActualEndDate').modal();", true);
                lbMsgSuccess.Text = "Save Successfully!";
                lbMsgErrorr.Text = "";
            }
            
        }

        protected void ddlPIC_SelectedIndexChanged1(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlAddProject').modal();", true);
            lblNIK.Value = ddlPIC.SelectedItem.Value;
        }

       
        protected void ddlTypePhase_SelectedIndexChanged(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlAddProject').modal();", true);
        }

        protected void ddlUpdateStatus_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}