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
using System.Web.UI.DataVisualization.Charting;
using System.Web.Services;
using Microsoft.Graph.Models;
using DocumentFormat.OpenXml.Spreadsheet;
using static Microsoft.Exchange.WebServices.Data.SearchFilter;
using DocuSign.eSign.Model;


namespace IT_ADMIN
{
    public partial class ExecutionReqAccessIT : System.Web.UI.Page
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
            if (string.IsNullOrEmpty(Convert.ToString(Session["nik"])))
            {
                Response.Redirect("Login.aspx?url=" + Server.UrlEncode(Request.Url.AbsoluteUri));
            }
            lblNamaBranch.Text = Session["nama_branch"].ToString();
            hlbniksystemowner.Value = Session["nik"].ToString();

            if (!this.IsPostBack)
            {
                GetTableUserAccess();
            }
        }


        protected void GetTableUserAccess()
        {

            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_RequestAccess";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewReqITall");
            //sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);

            foreach (DataRow row in dtb.Rows)
            {
                foreach (DataColumn col in dtb.Columns)
                {
                    if (col.DataType == typeof(string) && row[col] != DBNull.Value)
                    {
                        row[col] = HttpUtility.HtmlDecode(row[col].ToString());
                    }
                }
            }

            ViewState["myViewState"] = dtb;
            TableStatusUserRequestAcces.DataSource = dtb;
            TableStatusUserRequestAcces.DataBind();

            TableStatusUserRequestAcces.UseAccessibleHeader = true;
            TableStatusUserRequestAcces.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();
        }


        
        protected void TableStatusUserRequestAcces_RowDataBound(object sender, GridViewRowEventArgs e)
        {

            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                int rowIndex = e.Row.RowIndex;

                string statusex = /*e.Row.Cells[5].Text.ToString();*/TableStatusUserRequestAcces.DataKeys[rowIndex]["status_execution"].ToString();
                string statusrequest = /*e.Row.Cells[3].Text.ToString();*/ TableStatusUserRequestAcces.DataKeys[rowIndex]["status_request"].ToString();
                string statusapproval = /*e.Row.Cells[4].Text.ToString();*/ TableStatusUserRequestAcces.DataKeys[rowIndex]["status_approve"].ToString();
                string yunasaccepted = TableStatusUserRequestAcces.DataKeys[rowIndex]["YunasAccepted"].ToString();
                string reqtype = TableStatusUserRequestAcces.DataKeys[rowIndex]["request_type"].ToString();
                string yunas = e.Row.Cells[7].Text.ToString();
                string email = e.Row.Cells[8].Text.ToString();
                string ffis = e.Row.Cells[9].Text.ToString();
                string network = e.Row.Cells[10].Text.ToString();
                string ApproverYunas = TableStatusUserRequestAcces.DataKeys[rowIndex]["ApproverYunas"].ToString();
                string ApproverSuperior = TableStatusUserRequestAcces.DataKeys[rowIndex]["Superior"].ToString();


                TableCell statusCell = e.Row.Cells[6];

                LinkButton btnCancel = e.Row.FindControl("btnCancel") as LinkButton;
                LinkButton btnView = e.Row.FindControl("btnView") as LinkButton;
                LinkButton btnExecute = e.Row.FindControl("btnExecute") as LinkButton;
                LinkButton btnSendEmail = e.Row.FindControl("btnSendEmail") as LinkButton;
                LinkButton btnSendYunas = e.Row.FindControl("btnSendEmailyun") as LinkButton;

                if (btnCancel != null) btnCancel.Visible = true;
                if (btnView != null) btnView.Visible = true;
                if (btnExecute != null) btnExecute.Visible = true;
                if (btnSendEmail != null) btnSendEmail.Visible = true;
                if (btnSendYunas != null) btnSendYunas.Visible = true;



                if (statusex == "CANCEL" || statusrequest == "CANCEL" || statusapproval == "REJECT" || statusapproval == "CANCEL")
                {
                    statusCell.Text = "Cancel";
                    btnCancel.Visible = false;
                    btnView.Visible = false;
                    btnExecute.Visible = false;                   
                    btnSendEmail.Visible = false;
                    btnSendYunas.Visible = false;
                    statusCell.ControlStyle.Font.Bold = true;
                    statusCell.ControlStyle.ForeColor = System.Drawing.Color.Black;
                    statusCell.BackColor = System.Drawing.Color.Red;

                }
                else if (statusapproval == "APPROVE" && (statusrequest == "Not Complete" || statusrequest == "On Process"))
                {
                    btnExecute.Visible = false;

                    if ((ApproverYunas != null || ApproverYunas != "") && yunas == "YES" && email == "NO" && ffis == "NO" && network == "NO" && yunasaccepted == "NO")
                    {       

                            statusCell.Text = "Must Approveed Yunas";
                           
                            btnSendEmail.Visible = false;
                            btnView.Visible = false;

                            //if (reqtype == "DELETE")
                            //{
                            //  btnSendYunas.Visible = false;

                            //}
                            statusCell.ControlStyle.Font.Bold = true;
                            statusCell.ControlStyle.ForeColor = System.Drawing.Color.Black;
                            statusCell.BackColor = System.Drawing.Color.Purple;
                            btnSendYunas.BackColor = System.Drawing.Color.Purple;
                            btnSendYunas.ControlStyle.ForeColor = System.Drawing.Color.White;

                    }                                                                     
                    else if ((ApproverYunas != null || ApproverYunas != "") && yunasaccepted == "NO" && yunas == "YES")
                        {
                            statusCell.Text = "Approved (superior)";
                            btnSendEmail.Visible = false;
                            statusCell.ControlStyle.Font.Bold = true;
                            statusCell.ControlStyle.ForeColor = System.Drawing.Color.Black;
                            statusCell.BackColor = System.Drawing.ColorTranslator.FromHtml("#ff6d10");
                       }
                     else
                        {
                           statusCell.Text = "Need Approved IT";
                           btnSendEmail.Visible = false;
                           btnSendYunas.Visible = false;
                           statusCell.ControlStyle.Font.Bold = true;
                           statusCell.ControlStyle.ForeColor = System.Drawing.Color.Black;
                           statusCell.BackColor = System.Drawing.Color.LightYellow;

                    }

                }
                else if (statusrequest == "Not Complete" && statusex == "NOT YET")
                {
                    
                    statusCell.Text = "Not Complete";
                    btnView.Visible = false;
                    btnExecute.Visible = false;
                    btnSendYunas.Visible = false;
                    statusCell.ControlStyle.Font.Bold = true;
                    statusCell.ControlStyle.ForeColor = System.Drawing.Color.Black;
                    statusCell.BackColor = System.Drawing.ColorTranslator.FromHtml("#a0a0a0");

                }
                else if (statusrequest == "Complete" && statusex == "NOT YET")
                {
                    statusCell.Text = "Need Execution";
                    btnView.Visible = false;

                    if ((ApproverYunas != null || ApproverYunas != "") && yunasaccepted == "YES")
                    {
                        btnSendYunas.Visible = false;
                    }
                    else if (ApproverYunas == null || ApproverYunas == "")
                    {
                        btnSendYunas.Visible = false;

                    }

                    btnSendEmail.Visible = false;


                    statusCell.ControlStyle.Font.Bold = true;
                    statusCell.ControlStyle.ForeColor = System.Drawing.Color.Black;
                    statusCell.BackColor = System.Drawing.Color.LightGreen;

                }
                else if (statusrequest == "Complete" && statusex == "FINISHED")
                {
                    statusCell.Text = "Complete";
                    btnCancel.Visible = false;
                    btnView.Visible = false;
                    btnExecute.Visible = false;
                    btnSendEmail.Visible = false;
                    btnSendYunas.Visible = false;
                    statusCell.ControlStyle.Font.Bold = true;
                    statusCell.ControlStyle.ForeColor = System.Drawing.Color.Black;
                    statusCell.BackColor = System.Drawing.Color.LightBlue;

                }


                if (yunas == "YES")
                {
                    e.Row.Cells[7].ControlStyle.Font.Bold = true;
                    e.Row.Cells[7].ControlStyle.ForeColor = System.Drawing.Color.LightGreen;

                }

                if (email == "YES")
                {
                    e.Row.Cells[8].ControlStyle.Font.Bold = true;
                    e.Row.Cells[8].ControlStyle.ForeColor = System.Drawing.Color.LightGreen;
                }

                if (ffis == "YES")
                {
                    e.Row.Cells[9].ControlStyle.Font.Bold = true;
                    e.Row.Cells[9].ControlStyle.ForeColor = System.Drawing.Color.LightGreen;
                }

                if (network == "YES")
                {
                    e.Row.Cells[10].ControlStyle.Font.Bold = true;
                    e.Row.Cells[10].ControlStyle.ForeColor = System.Drawing.Color.LightGreen;
                }





                //if (statusrequest == "Complete" && statusex == "FINISHED")
                //{


                //    for (int i = 3; i <= 5; i++)
                //    {
                //        e.Row.Cells[i].ControlStyle.Font.Bold = true;
                //        e.Row.Cells[i].ControlStyle.ForeColor = System.Drawing.Color.Black;
                //        e.Row.Cells[i].BackColor = System.Drawing.Color.Blue;
                //    }

                //}
                //else if (statusrequest == "CANCEL" || statusapproval == "REJECT" || statusapproval == "CANCEL" || statusex == "CANCEL")
                //{

                //    for (int i = 3; i <= 5; i++)
                //    {
                //        e.Row.Cells[i].ControlStyle.Font.Bold = true;
                //        e.Row.Cells[i].ControlStyle.ForeColor = System.Drawing.Color.Black;
                //        e.Row.Cells[i].BackColor = System.Drawing.Color.IndianRed;
                //    }

                //}
                //else if (statusrequest == "Not Complete")
                //{


                //    for (int i = 3; i <= 5; i++)
                //    {
                //        e.Row.Cells[i].ControlStyle.Font.Bold = true;
                //        e.Row.Cells[i].ControlStyle.ForeColor = System.Drawing.Color.Black;
                //        e.Row.Cells[i].BackColor = System.Drawing.Color.LightGreen;
                //    }

                //}
                //else if (statusrequest == "On Process" || (statusrequest == "Complete" && statusapproval == "APPROVE" && statusex == "NOT YET"))
                //{

                //    for (int i = 3; i <= 5; i++)
                //    {
                //        e.Row.Cells[i].ControlStyle.Font.Bold = true;
                //        e.Row.Cells[i].ControlStyle.ForeColor = System.Drawing.Color.Black;
                //        e.Row.Cells[i].BackColor = System.Drawing.Color.LightYellow;
                //    }

                //}




            }

        }


        protected void btnFilter_Click(object sender, EventArgs e)
        {

            string selectedBranch = ddlBranch.SelectedValue;
            string selectedStatus = ddlStatus.SelectedValue;
            string selecteType = ddlreqtype.SelectedValue;


            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_RequestAccess";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "FilterIndex");
            sqlcomm.Parameters.AddWithValue("@nama_branch", selectedBranch.ToString());
            sqlcomm.Parameters.AddWithValue("@statusindex", selectedStatus.ToString());
            sqlcomm.Parameters.AddWithValue("@typeAccess", selecteType.ToString());

            //sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);

            foreach (DataRow row in dtb.Rows)
            {
                foreach (DataColumn col in dtb.Columns)
                {
                    if (col.DataType == typeof(string) && row[col] != DBNull.Value)
                    {
                        row[col] = HttpUtility.HtmlDecode(row[col].ToString());
                    }
                }
            }

            ViewState["myViewState"] = dtb;
            TableStatusUserRequestAcces.DataSource = dtb;
            TableStatusUserRequestAcces.DataBind();

            TableStatusUserRequestAcces.UseAccessibleHeader = true;
            TableStatusUserRequestAcces.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();



        }

        protected void TableStatusUserRequestAcces_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableStatusUserRequestAcces_SelectedIndexChanged(object sender, EventArgs e)
        {


        }

        protected void btnemailnotyet_Click(object sender, EventArgs e)
        {
            GetTableUserAccess();
            btnSaveExEmail.Visible = true;
            login_name_email.Visible = true;
            password_email.Visible = true;
            date_of_filling_email.Visible = true;

            btnSaveExFFIS.Visible = false;
            password_ffis.Visible = false;
            login_name_ffis.Visible = false;
            date_of_filling_ffis.Visible = false;

            btnSaveExYunas.Visible = false;
            password_yunas.Visible = false;
            login_name_yunas.Visible = false;
            date_of_filling_yunas.Visible = false;

            btnSaveExNet.Visible = false;
            password_Network.Visible = false;
            login_name_net.Visible = false;
            date_of_filling_net.Visible = false;
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlexe').modal();", true);
        }

        protected void btnffisnotyet_Click(object sender, EventArgs e)
        {
            GetTableUserAccess();
            btnSaveExFFIS.Visible = true;
            login_name_ffis.Visible = true;
            password_ffis.Visible = true;
            date_of_filling_ffis.Visible = true;

            btnSaveExEmail.Visible = false;
            password_email.Visible = false;
            login_name_email.Visible = false;
            date_of_filling_email.Visible = false;

            btnSaveExYunas.Visible = false;
            login_name_yunas.Visible = false;
            password_yunas.Visible = false;
            date_of_filling_yunas.Visible = false;

            btnSaveExNet.Visible = false;
            password_Network.Visible = false;
            login_name_net.Visible = false;
            date_of_filling_net.Visible = false;
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlexe').modal();", true);
        }

        protected void btnyunasnotyet_Click(object sender, EventArgs e)
        {
            //LinkButton btn = (LinkButton)sender;
            //GridViewRow row = (GridViewRow)btn.NamingContainer;
            //int rowIndex = row.RowIndex;


            if (hlbYunasacpted.Value.ToString() == "NO")
            {

                //ScriptManager.RegisterStartupScript(Page, Page.GetType(), "showModals", "$('#mdlexe').modal(); $('#mdlConfirmYunas').modal();", true);

                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "showModalsWithDelay", @" $('#mdlexe').modal(); setTimeout(function() {  $('#mdlConfirmYunas').modal();}, 1000);", true);
                //txtNoTicket.Value = txtNoTicket.Value.ToString();

                txtDateOfFilling.Value = txtDateOfFilling.Value.ToString();

                //txtRequester.Value = txtRequesterex.Value.ToString();

                hlbnamesuperior.Value = hlbnamesuperior.Value.ToString();
                
                //txtNote.Value = hlbDescription.ToString();
                
                txtSystemOwner.Value = hlbnamesystemowner.Value.ToString();

                //hlbemailrequester.Value = hlbemailrequester.Value.ToString();
                //hlbemailapprover.Value = emailapprover.ToString();
                //hlbemailappyunas.Value = emailappyunas.ToString();
                //hlbnameyunasapp.Value = approveryunas.ToString();

                GetTableUserAccess();
            }
            else
            {

                GetTableUserAccess();
                btnSaveExYunas.Visible = true;
                login_name_yunas.Visible = true;
                password_yunas.Visible = true;
                date_of_filling_yunas.Visible = true;

                btnSaveExFFIS.Visible = false;
                login_name_ffis.Visible = false;
                password_ffis.Visible = false;
                date_of_filling_ffis.Visible = false;

                btnSaveExEmail.Visible = false;
                login_name_email.Visible = false;
                password_email.Visible = false;
                date_of_filling_email.Visible = false;

                btnSaveExNet.Visible = false;
                login_name_net.Visible = false;
                password_Network.Visible = false;
                date_of_filling_net.Visible = false;
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlexe').modal();", true);



            }
          
        }

        protected void btnnetnotyet_Click(object sender, EventArgs e)
        {
            GetTableUserAccess();
            btnSaveExNet.Visible = true;
            login_name_net.Visible = true;
            password_Network.Visible = true;
            date_of_filling_net.Visible = true;

            btnSaveExYunas.Visible = false;
            login_name_yunas.Visible = false;
            password_yunas.Visible = false;
            date_of_filling_yunas.Visible = false;

            btnSaveExFFIS.Visible = false;
            login_name_ffis.Visible = false;
            password_ffis.Visible = false;
            date_of_filling_ffis.Visible = false;

            btnSaveExEmail.Visible = false;
            login_name_email.Visible = false;
            password_email.Visible = false;
            date_of_filling_email.Visible = false;
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlexe').modal();", true);
        }

        private string PopulateBodyExecutionEmail(string reqby, string reqno, string reqdate, string DateExecution, string remaks, string loginname, string password)
        {

            string body = string.Empty;
            using (StreamReader reader = new StreamReader(Server.MapPath("~/EmailTemplateRequestAccessExecutionEmail.html")))
            {
                body = reader.ReadToEnd();

            }
            body = body.Replace("{ReqBy}", reqby);
            body = body.Replace("{ReqNo}", reqno);
            body = body.Replace("{ReqDate}", reqdate);
            body = body.Replace("{DateExecution}", DateExecution);
            body = body.Replace("{REMAKS}", remaks);
            body = body.Replace("{LoginName}", loginname);
            body = body.Replace("{PASSWORD}", password);
            return body;
        }

        private async Task SendEmailExecutionEmail()
        {
            string body = this.PopulateBodyExecutionEmail
            (txtRequester.Value, txtNoTicket.Value, txtDateOfFilling.Value, txtDateOfExecutionEmail.Value, txtRemaks.Value, txtLoginNameEmail.Value, txtPasswordEmail.Value);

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
                            subject = "REQUEST ACCESS : " + txtNoTicket.Value,
                            body = new
                            {
                                contentType = "HTML",
                                content = body
                            },
                            toRecipients = new[] { new { emailAddress = new { address = "ylid.ml.it@id.yusen-logistics.com" } } },
                            ccRecipients = new[] { new { emailAddress = new { address = "ylid.ml.hr@id.yusen-logistics.com" } }, new { emailAddress = new { address = hlbemailrequester.Value.Trim() } }, new { emailAddress = new { address = hlbemailapprover.Value.Trim() } } }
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

   

        private string PopulateBodyExecutionNet(string reqby, string reqno, string reqdate, string DateExecution, string remaks, string loginname, string password)
        {

            string body = string.Empty;
            using (StreamReader reader = new StreamReader(Server.MapPath("~/EmailTemplateRequestAccessExecutionNet.html")))
            {
                body = reader.ReadToEnd();

            }
            body = body.Replace("{ReqBy}", reqby);
            body = body.Replace("{ReqNo}", reqno);
            body = body.Replace("{ReqDate}", reqdate);
            body = body.Replace("{DateExecution}", DateExecution);
            body = body.Replace("{REMAKS}", remaks);
            body = body.Replace("{LoginName}", loginname);
            body = body.Replace("{PASSWORD}", password);
            return body;
        }

        private async Task SendEmailExecutionNet()
        {
            string body = this.PopulateBodyExecutionNet
            (txtRequester.Value, txtNoTicket.Value, txtDateOfFilling.Value, txtDateOfExecutionNetwork.Value, txtRemaks.Value, txtLoginNameNetwork.Value, txtPasswordNet.Value);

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
                            subject = "REQUEST ACCESS : " + txtNoTicket.Value,
                            body = new
                            {
                                contentType = "HTML",
                                content = body
                            },
                            toRecipients = new[] { new { emailAddress = new { address = "ylid.ml.it@id.yusen-logistics.com" } } },
                            ccRecipients = new[] { new { emailAddress = new { address = hlbemailrequester.Value } }, new { emailAddress = new { address = hlbemailapprover.Value.Trim() } } }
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

       
        private string PopulateBodyExecutionFFIS(string reqby, string reqno, string reqdate, string DateExecution, string remaks, string loginname, string password)
        {

            string body = string.Empty;
            using (StreamReader reader = new StreamReader(Server.MapPath("~/EmailTemplateRequestAccessExecutionFFIS.html")))
            {
                body = reader.ReadToEnd();

            }
            body = body.Replace("{ReqBy}", reqby);
            body = body.Replace("{ReqNo}", reqno);
            body = body.Replace("{ReqDate}", reqdate);
            body = body.Replace("{DateExecution}", DateExecution);
            body = body.Replace("{REMAKS}", remaks);
            body = body.Replace("{LoginName}", loginname);
            body = body.Replace("{PASSWORD}", password);
            return body;
        }

        private async Task SendEmailExecutionFFIS()
        {
            string body = this.PopulateBodyExecutionFFIS
            (txtRequester.Value, txtNoTicket.Value, txtDateOfFilling.Value, txtDateOfExecutionFFIS.Value, txtRemaks.Value, txtLoginNameFFIS.Value, txtPasswordFFIS.Value);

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
                            subject = "REQUEST ACCESS : " + txtNoTicket.Value,
                            body = new
                            {
                                contentType = "HTML",
                                content = body
                            },
                            toRecipients = new[] { new { emailAddress = new { address = "ylid.ml.it@id.yusen-logistics.com" } } },
                            ccRecipients = new[] { new { emailAddress = new { address = hlbemailrequester.Value } }, new { emailAddress = new { address = hlbemailapprover.Value.Trim() } } }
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

      

        private string PopulateBodyExecutionYunas(string reqby, string reqno, string reqdate, string DateExecution, string remaks, string loginname, string password)
        {

            string body = string.Empty;
            using (StreamReader reader = new StreamReader(Server.MapPath("~/EmailTemplateRequestAccessExecutionYunas.html")))
            {
                body = reader.ReadToEnd();

            }
            body = body.Replace("{ReqBy}", reqby);
            body = body.Replace("{ReqNo}", reqno);
            body = body.Replace("{ReqDate}", reqdate);
            body = body.Replace("{DateExecution}", DateExecution);
            body = body.Replace("{REMAKS}", remaks);
            body = body.Replace("{LoginName}", loginname);
            body = body.Replace("{PASSWORD}", password);
            return body;
        }

        private async Task SendEmailExecutionYunas()
        {
            string body = this.PopulateBodyExecutionYunas
            (txtRequester.Value, txtNoTicket.Value, txtDateOfFilling.Value, txtDateOfExecutionYunas.Value, txtRemaks.Value, txtLoginNameYunas.Value, txtPasswordYunas.Value);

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
                            subject = "REQUEST ACCESS : " + txtNoTicket.Value,
                            body = new
                            {
                                contentType = "HTML",
                                content = body
                            },
                            toRecipients = new[] { new { emailAddress = new { address = "ylid.ml.it@id.yusen-logistics.com" } } },
                            ccRecipients = new[] { new { emailAddress = new { address = hlbemailrequester.Value } }, new { emailAddress = new { address = hlbemailapprover.Value.Trim() } } }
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

      
        private string PopulateBodyAllExecutionFinish(string reqby, string reqno, string reqdate, string supportby, string description)
        {

            string body = string.Empty;
            using (StreamReader reader = new StreamReader(Server.MapPath("~/EmailTemplateRequestAccessExecutionFinish.html")))
            {
                body = reader.ReadToEnd();
            }
            body = body.Replace("{ReqBy}", reqby);
            body = body.Replace("{ReqNo}", reqno);
            body = body.Replace("{ReqDate}", reqdate);
            body = body.Replace("{ITSuport}", supportby);
            body = body.Replace("{DESCRIPTION}", description);
            return body;
        }

        private async Task SendEmailAllExecutionFinish()
        {
            string body = this.PopulateBodyAllExecutionFinish
            (txtRequester.Value, txtNoTicket.Value, txtDateOfFilling.Value, hlbnamesystemowner.Value, hlbDescription.Value);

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
                            subject = "REQUEST ACCESS : " + txtNoTicket.Value,
                            body = new
                            {
                                contentType = "HTML",
                                content = body
                            },
                            toRecipients = new[] { new { emailAddress = new { address = "ylid.ml.it@id.yusen-logistics.com" } } },
                            ccRecipients = new[] { new { emailAddress = new { address = hlbemailrequester.Value } }, new { emailAddress = new { address = hlbemailapprover.Value.Trim() } } }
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

     
        protected async void btnSaveExEmail_Click(object sender, EventArgs e)
        {
            Int32 total_execution;

            total_execution = Convert.ToInt32(hlbTotalExecution.Value);
            if (txtDateOfExecutionEmail.Value == "")
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FailedExecute();", true);
            }
            else
            {
                if (total_execution == 1)
                {
                    UpdateFinishAllExecution();
                    string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                    SqlConnection Con = new SqlConnection(path);
                    Con.Open();
                    SqlCommand sqlcomm = new SqlCommand();
                    sqlcomm.CommandText = "sp_IT_STOCK_RequestAccess";
                    sqlcomm.CommandType = CommandType.StoredProcedure;
                    sqlcomm.Connection = Con;
                    sqlcomm.Parameters.AddWithValue("@StatementType", "SaveExecuteEmail");
                    sqlcomm.Parameters.AddWithValue("@ticket_no", txtNoTicket.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@login_email", txtLoginNameEmail.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@date_execution_email", txtDateOfExecutionEmail.Value.Trim());

                    sqlcomm.ExecuteNonQuery();
                    await SendEmailExecutionEmail();
                    await SendEmailAllExecutionFinish();
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
                }
                else
                {
                    string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                    SqlConnection Con = new SqlConnection(path);
                    Con.Open();
                    SqlCommand sqlcomm = new SqlCommand();
                    sqlcomm.CommandText = "sp_IT_STOCK_RequestAccess";
                    sqlcomm.CommandType = CommandType.StoredProcedure;
                    sqlcomm.Connection = Con;
                    sqlcomm.Parameters.AddWithValue("@StatementType", "SaveExecuteEmail");
                    sqlcomm.Parameters.AddWithValue("@ticket_no", txtNoTicket.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@login_email", txtLoginNameEmail.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@date_execution_email", txtDateOfExecutionEmail.Value.Trim());

                    sqlcomm.ExecuteNonQuery();
                    await SendEmailExecutionEmail();
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
                }
            }
        }

        protected async void btnSaveExFFIS_Click(object sender, EventArgs e)
        {
            Int32 total_execution;

            total_execution = Convert.ToInt32(hlbTotalExecution.Value);

            if (txtDateOfExecutionFFIS.Value == "")
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FailedExecute();", true);
            }
            else
            {
                if (total_execution == 1)
                {
                    UpdateFinishAllExecution();
                    string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                    SqlConnection Con = new SqlConnection(path);
                    Con.Open();
                    SqlCommand sqlcomm = new SqlCommand();
                    sqlcomm.CommandText = "sp_IT_STOCK_RequestAccess";
                    sqlcomm.CommandType = CommandType.StoredProcedure;
                    sqlcomm.Connection = Con;
                    sqlcomm.Parameters.AddWithValue("@StatementType", "SaveExecuteFFIS");
                    sqlcomm.Parameters.AddWithValue("@ticket_no", txtNoTicket.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@login_ffis", txtLoginNameFFIS.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@date_execution_ffis", txtDateOfExecutionFFIS.Value.Trim());


                    sqlcomm.ExecuteNonQuery();
                    await SendEmailExecutionFFIS();
                    await SendEmailAllExecutionFinish();
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);

                }
                else
                {
                    string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                    SqlConnection Con = new SqlConnection(path);
                    Con.Open();
                    SqlCommand sqlcomm = new SqlCommand();
                    sqlcomm.CommandText = "sp_IT_STOCK_RequestAccess";
                    sqlcomm.CommandType = CommandType.StoredProcedure;
                    sqlcomm.Connection = Con;
                    sqlcomm.Parameters.AddWithValue("@StatementType", "SaveExecuteFFIS");
                    sqlcomm.Parameters.AddWithValue("@ticket_no", txtNoTicket.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@login_ffis", txtLoginNameFFIS.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@date_execution_ffis", txtDateOfExecutionFFIS.Value.Trim());

                    sqlcomm.ExecuteNonQuery();
                    await SendEmailExecutionFFIS();
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);

                }
            }
        }

        protected async void btnSaveExYunas_Click(object sender, EventArgs e)
        {
            Int32 total_execution;

            total_execution = Convert.ToInt32(hlbTotalExecution.Value);

            if (txtDateOfExecutionYunas.Value == "")
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FailedExecute();", true);
            }
            else
            {
                if (total_execution == 1)
                {
                    UpdateFinishAllExecution();
                    string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                    SqlConnection Con = new SqlConnection(path);
                    Con.Open();
                    SqlCommand sqlcomm = new SqlCommand();
                    sqlcomm.CommandText = "sp_IT_STOCK_RequestAccess";
                    sqlcomm.CommandType = CommandType.StoredProcedure;
                    sqlcomm.Connection = Con;
                    sqlcomm.Parameters.AddWithValue("@StatementType", "SaveExecuteYunas");
                    sqlcomm.Parameters.AddWithValue("@ticket_no", txtNoTicket.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@login_yunas", txtLoginNameYunas.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@date_execution_yunas", txtDateOfExecutionYunas.Value.Trim());


                    sqlcomm.ExecuteNonQuery();
                    await SendEmailExecutionYunas();
                    await SendEmailAllExecutionFinish();
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
                }
                else
                {
                    string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                    SqlConnection Con = new SqlConnection(path);
                    Con.Open();
                    SqlCommand sqlcomm = new SqlCommand();
                    sqlcomm.CommandText = "sp_IT_STOCK_RequestAccess";
                    sqlcomm.CommandType = CommandType.StoredProcedure;
                    sqlcomm.Connection = Con;
                    sqlcomm.Parameters.AddWithValue("@StatementType", "SaveExecuteYunas");
                    sqlcomm.Parameters.AddWithValue("@ticket_no", txtNoTicket.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@login_yunas", txtLoginNameYunas.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@date_execution_yunas", txtDateOfExecutionYunas.Value.Trim());

                    sqlcomm.ExecuteNonQuery();
                    await SendEmailExecutionYunas();
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
                }
            }
        }

        protected async void btnSaveExNet_Click(object sender, EventArgs e)
        {
            Int32 total_execution;

            total_execution = Convert.ToInt32(hlbTotalExecution.Value);
            if (txtDateOfExecutionNetwork.Value == "")
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FailedExecute();", true);
            }
            else
            {
                if (total_execution == 1)
                {
                    UpdateFinishAllExecution();
                    string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                    SqlConnection Con = new SqlConnection(path);
                    Con.Open();
                    SqlCommand sqlcomm = new SqlCommand();
                    sqlcomm.CommandText = "sp_IT_STOCK_RequestAccess";
                    sqlcomm.CommandType = CommandType.StoredProcedure;
                    sqlcomm.Connection = Con;
                    sqlcomm.Parameters.AddWithValue("@StatementType", "SaveExecuteNetwork");
                    sqlcomm.Parameters.AddWithValue("@ticket_no", txtNoTicket.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@login_network", txtLoginNameNetwork.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@date_execution_network", txtDateOfExecutionNetwork.Value.Trim());


                    sqlcomm.ExecuteNonQuery();
                    await SendEmailExecutionNet();
                    await SendEmailAllExecutionFinish();
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
                }
                else
                {
                    string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                    SqlConnection Con = new SqlConnection(path);
                    Con.Open();
                    SqlCommand sqlcomm = new SqlCommand();
                    sqlcomm.CommandText = "sp_IT_STOCK_RequestAccess";
                    sqlcomm.CommandType = CommandType.StoredProcedure;
                    sqlcomm.Connection = Con;
                    sqlcomm.Parameters.AddWithValue("@StatementType", "SaveExecuteNetwork");
                    sqlcomm.Parameters.AddWithValue("@ticket_no", txtNoTicket.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@login_network", txtLoginNameNetwork.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@date_execution_network", txtDateOfExecutionNetwork.Value.Trim());

                    sqlcomm.ExecuteNonQuery();
                    await SendEmailExecutionNet();
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
                }
            }
        }

        protected void btnClose_Click(object sender, EventArgs e)
        {
            Response.Redirect("ExecutionReqAccessIT.aspx");
        }

        protected void UpdateFinishAllExecution()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_RequestAccess";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "SaveFinishedExecute");
            sqlcomm.Parameters.AddWithValue("@ticket_no", txtNoTicket.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@status_execution", "FINISHED");

            sqlcomm.ExecuteNonQuery();
            Con.Close();
        }

        protected void btnExecute_Click(object sender, EventArgs e)
        {
            GetTableUserAccess();

            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlexe').modal();", true);
            LinkButton btn = (LinkButton)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;
            int rowIndex = row.RowIndex;
            
            string note = TableStatusUserRequestAcces.DataKeys[rowIndex]["note"].ToString();
            string fillingdate = TableStatusUserRequestAcces.DataKeys[rowIndex]["filing_date"].ToString();
            string emailrequester = TableStatusUserRequestAcces.DataKeys[rowIndex]["EmailRequester"].ToString();
            string emailapprover = TableStatusUserRequestAcces.DataKeys[rowIndex]["EmailApprover"].ToString();
            string systemowner = TableStatusUserRequestAcces.DataKeys[rowIndex]["SystemOwner"].ToString();
            string superior = TableStatusUserRequestAcces.DataKeys[rowIndex]["Superior"].ToString();
            string emailappyunas = TableStatusUserRequestAcces.DataKeys[rowIndex]["EmailApproverYunas"].ToString();
            string approveryunas = TableStatusUserRequestAcces.DataKeys[rowIndex]["ApproverYunas"].ToString();
            string YunasAcptd = TableStatusUserRequestAcces.DataKeys[rowIndex]["YunasAccepted"].ToString();
            string executeemail = TableStatusUserRequestAcces.DataKeys[rowIndex]["date_execution_email"].ToString();
            string executeffis = TableStatusUserRequestAcces.DataKeys[rowIndex]["date_execution_ffis"].ToString();
            string executeyunas = TableStatusUserRequestAcces.DataKeys[rowIndex]["date_execution_yunas"].ToString();
            string executenetwork = TableStatusUserRequestAcces.DataKeys[rowIndex]["date_execution_network"].ToString();



            txtstatustab.Value = row.Cells[6].Text.ToString();
            hlbTotalExecution.Value = row.Cells[13].Text.ToString();
            hlbemailrequester.Value = emailrequester.ToString();
            hlbemailapprover.Value = emailapprover.ToString();
            txtNoTicket.Value = row.Cells[1].Text.ToString();
            txtRequester.Value = row.Cells[3].Text.ToString();
            txtDateOfFilling.Value = fillingdate.ToString();
            txtNoTicketex.Value = row.Cells[1].Text.ToString();
            txtRequesterex.Value = row.Cells[3].Text.ToString();
            txtDateOfFillingex.Value = fillingdate.ToString();
            hlbnamesystemowner.Value = systemowner.ToString();
            hlbDescription.Value = note.ToString();
            hlbYunasacpted.Value = YunasAcptd.ToString();
            hlbnamesuperior.Value = superior.ToString();
            hlbemailappyunas.Value = emailappyunas.ToString();
            hlbnameyunasapp.Value = approveryunas.ToString();
            txtNoteexe.Value = HttpUtility.HtmlDecode(note);
            note.ToString();


            if (row.Cells[8].Text.ToString() == "YES" && /*row.Cells[10].Text.ToString()*/ (executeemail.ToString() == "&nbsp;" || executeemail.ToString() == ""))
            {
                btnemailnotyet.Visible = true;
                emaildone.Visible = false;
            }
            else if (row.Cells[8].Text.ToString() == "NO" && /*row.Cells[10].Text.ToString()*/ (executeemail.ToString() == "&nbsp;" || executeemail.ToString() == ""))
            {
                btnemailnotyet.Visible = false;
                emaildone.Visible = false;
            }
            else
            {
                btnemailnotyet.Visible = false;
                emaildone.Visible = true;
            }

            if (row.Cells[9].Text.ToString() == "YES" && /*row.Cells[12].Text.ToString()*/ (executeffis.ToString() == "&nbsp;" || executeffis.ToString() == ""))
            {
                btnffisnotyet.Visible = true;
                ffisdone.Visible = false;
            }
            else if (row.Cells[9].Text.ToString() == "NO" && /*row.Cells[12].Text.ToString()*/ (executeffis.ToString() == "&nbsp;" || executeffis.ToString() == ""))
            {
                btnffisnotyet.Visible = false;
                ffisdone.Visible = false;
            }
            else
            {
                btnffisnotyet.Visible = false;
                ffisdone.Visible = true;
            }

            if (row.Cells[7].Text.ToString() == "YES" && /*row.Cells[11].Text.ToString()*/ (executeyunas.ToString()  == "&nbsp;" || executeyunas.ToString() == ""))
            {
                btnyunasnotyet.Visible = true;
                yunasdone.Visible = false;
            }
            else if (row.Cells[7].Text.ToString() == "NO" && /*row.Cells[11].Text.ToString()*/ (executeyunas.ToString() == "&nbsp;" || executeyunas.ToString() == ""))
            {
                btnyunasnotyet.Visible = false;
                yunasdone.Visible = false;
            }
            else
            {
                btnyunasnotyet.Visible = false;
                yunasdone.Visible = true;
            }

            if (row.Cells[10].Text.ToString() == "YES" && /*row.Cells[13].Text.ToString()*/ (executenetwork.ToString() == "&nbsp;" || executenetwork.ToString() == "") )
            {
                btnnetnotyet.Visible = true;
                netdone.Visible = false;
            }
            else if (row.Cells[10].Text.ToString() == "NO" && /*row.Cells[13].Text.ToString()*/ (executenetwork.ToString() == "&nbsp;" || executenetwork.ToString() == ""))
            {
                btnnetnotyet.Visible = false;
                netdone.Visible = false;
            }
            else
            {
                btnnetnotyet.Visible = false;
                netdone.Visible = true;
            }
        }



        private string PopulateBody(string reqby, string reqno, string reqdate, string supportby, string description)
        {

            string body = string.Empty;
            using (StreamReader reader = new StreamReader(Server.MapPath("~/EmailTemplateRequestAccessFinish.html")))
            {
                body = reader.ReadToEnd();
            }
            body = body.Replace("{ReqBy}", reqby);
            body = body.Replace("{ReqNo}", reqno);
            body = body.Replace("{ReqDate}", reqdate);
            body = body.Replace("{ITSuport}", supportby);
            body = body.Replace("{DESCRIPTION}", description);
            return body;
        }

        private async Task SendEmail()
        {
            string body = this.PopulateBody
            (txtRequester.Value, txtNoTicket.Value, txtDateOfFilling.Value, txtSystemOwner.Value, txtNote.Value);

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
                    sqlcomm.CommandText = "sp_IT_STOCK_Attachment_RequestAccessFinished";
                    sqlcomm.CommandType = CommandType.StoredProcedure;
                    sqlcomm.Parameters.AddWithValue("@ticket_no", txtNoTicket.Value.Trim());

                    sqlcomm.Connection = Con;
                    DataTable dtb = new DataTable();
                    SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

                    sda.Fill(dtb);


                    foreach (DataRow row in dtb.Rows)
                    {
                        if (row["note"] != DBNull.Value)
                        {
                            row["note"] = HttpUtility.HtmlDecode(row["note"].ToString());
                        }
                    }

                    FinishRequestAccess.ProcessingMode = ProcessingMode.Local;
                    FinishRequestAccess.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormRequestAccessFinish.rdlc");
                    FinishRequestAccess.LocalReport.DataSources.Clear();
                    FinishRequestAccess.LocalReport.DataSources.Add(new ReportDataSource("DataSetRequestAccessFinished", dtb));
                    FinishRequestAccess.LocalReport.Refresh();

                    string FileName = "Request_Access_" + txtNoTicket.Value + ".pdf";
                    string extension;
                    string encoding;
                    string mimeType;
                    string[] streams;
                    Warning[] warnings;
                    Byte[] mybytes = FinishRequestAccess.LocalReport.Render("PDF", null,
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
                            subject = "REQUEST ACCESS : " + txtNoTicket.Value,
                            body = new
                            {
                                contentType = "HTML",
                                content = body
                            },
                            toRecipients = new[] { new { emailAddress = new { address = "ylid.ml.it@id.yusen-logistics.com" } } },
                            ccRecipients = new[] { new { emailAddress = new { address = hlbemailrequester.Value.Trim() } }, new { emailAddress = new { address = hlbemailapprover.Value.Trim() } } },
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

        private async Task SendEmailCCHR()
        {
            string body = this.PopulateBody
            (txtRequester.Value, txtNoTicket.Value, txtDateOfFilling.Value, txtSystemOwner.Value, txtNote.Value);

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
                    sqlcomm.CommandText = "sp_IT_STOCK_Attachment_RequestAccessFinished";
                    sqlcomm.CommandType = CommandType.StoredProcedure;
                    sqlcomm.Parameters.AddWithValue("@ticket_no", txtNoTicket.Value.Trim());

                    sqlcomm.Connection = Con;
                    DataTable dtb = new DataTable();
                    SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

                    sda.Fill(dtb);

                    foreach (DataRow row in dtb.Rows)
                    {
                        if (row["note"] != DBNull.Value)
                        {
                            row["note"] = HttpUtility.HtmlDecode(row["note"].ToString());
                        }
                    }

                    FinishRequestAccess.ProcessingMode = ProcessingMode.Local;
                    FinishRequestAccess.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormRequestAccessFinish.rdlc");
                    FinishRequestAccess.LocalReport.DataSources.Clear();
                    FinishRequestAccess.LocalReport.DataSources.Add(new ReportDataSource("DataSetRequestAccessFinished", dtb));
                    FinishRequestAccess.LocalReport.Refresh();

                    string FileName = "Request_Access_" + txtNoTicket.Value + ".pdf";
                    string extension;
                    string encoding;
                    string mimeType;
                    string[] streams;
                    Warning[] warnings;
                    Byte[] mybytes = FinishRequestAccess.LocalReport.Render("PDF", null,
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
                            subject = "REQUEST ACCESS : " + txtNoTicket.Value,
                            body = new
                            {
                                contentType = "HTML",
                                content = body
                            },
                            toRecipients = new[] { new { emailAddress = new { address = "ylid.ml.it@id.yusen-logistics.com" } } },
                            ccRecipients = new[] { new { emailAddress = new { address = "ylid.ml.hr@id.yusen-logistics.com" } }, new { emailAddress = new { address = hlbemailrequester.Value.Trim() } }, new { emailAddress = new { address = hlbemailapprover.Value.Trim() } } },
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





        protected void btfinish_Click(object sender, EventArgs e)
        {

        }

        protected async void btnSave_Click(object sender, EventArgs e)
        {

            if (hlbreqType.Value == "DELETE")
            {

                string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                SqlConnection Con = new SqlConnection(path);
                Con.Open();
                SqlCommand sqlcomm = new SqlCommand();
                sqlcomm.CommandText = "sp_IT_STOCK_RequestAccess";
                sqlcomm.CommandType = CommandType.StoredProcedure;
                sqlcomm.Connection = Con;
                sqlcomm.Parameters.AddWithValue("@StatementType", "SaveFinished");
                sqlcomm.Parameters.AddWithValue("@ticket_no", txtNoTicket.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@status_request", "Complete");
                sqlcomm.Parameters.AddWithValue("@note", txtNote.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@nik_system_owner", hlbniksystemowner.Value.Trim());
                sqlcomm.ExecuteNonQuery();
                await SendEmailCCHR();
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
                GetTableUserAccess();
            }
            else
            {
                string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                SqlConnection Con = new SqlConnection(path);
                Con.Open();
                SqlCommand sqlcomm = new SqlCommand();
                sqlcomm.CommandText = "sp_IT_STOCK_RequestAccess";
                sqlcomm.CommandType = CommandType.StoredProcedure;
                sqlcomm.Connection = Con;
                sqlcomm.Parameters.AddWithValue("@StatementType", "SaveFinished");
                sqlcomm.Parameters.AddWithValue("@ticket_no", txtNoTicket.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@status_request", "Complete");
                sqlcomm.Parameters.AddWithValue("@note", txtNote.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@nik_system_owner", hlbniksystemowner.Value.Trim());
                sqlcomm.ExecuteNonQuery();
                await SendEmail();
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
                GetTableUserAccess();
            }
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
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewITDevelopSystem");
            //sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Value);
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

        protected void btnEditSystemOwner_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlITSupport').modal();", true);
            GetITSupport();
            GetTableUserAccess();

        }

        protected void TableITSupport_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }

        protected void TableITSupport_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableITSupport_SelectedIndexChanged(object sender, EventArgs e)
        {
            GetTableUserAccess();
            txtSystemOwner.Value = TableITSupport.SelectedRow.Cells[1].Text.ToString();
            hlbniksystemowner.Value = TableITSupport.SelectedRow.Cells[2].Text.ToString();
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlProcessRequestAccess1').modal();", true);
        }

        protected void btnView_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;
            int rowIndex = row.RowIndex;
            string note = TableStatusUserRequestAcces.DataKeys[rowIndex]["note"].ToString();
            string fillingdate = TableStatusUserRequestAcces.DataKeys[rowIndex]["filing_date"].ToString();
            string rqtype = TableStatusUserRequestAcces.DataKeys[rowIndex]["request_type"].ToString();
            string emailrequester = TableStatusUserRequestAcces.DataKeys[rowIndex]["EmailRequester"].ToString();
            string emailapprover = TableStatusUserRequestAcces.DataKeys[rowIndex]["EmailApprover"].ToString();
            string systemowner = TableStatusUserRequestAcces.DataKeys[rowIndex]["SystemOwner"].ToString();
            string niksystemowner = TableStatusUserRequestAcces.DataKeys[rowIndex]["nik_system_owner"].ToString();
            //if (row.Cells[12].Text.ToString() == "YES" && row.Cells[16].Text.ToString() == "Not Complete" && row.Cells[17].Text.ToString() == "APPROVE")
            //{
            //    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlConfirmYunas').modal();", true);
            //    txtNoTicket.Value = row.Cells[2].Text.ToString();
            //    txtDateOfFilling.Value = row.Cells[7].Text.ToString();
            //    txtRequester.Value = row.Cells[3].Text.ToString();
            //    hlbnamesuperior.Value = row.Cells[4].Text.ToString();
            //    txtNote.Value = row.Cells[11].Text.ToString();
            //    txtSystemOwner.Value = row.Cells[5].Text.ToString();
            //    hlbemailrequester.Value = row.Cells[20].Text.ToString();
            //    hlbemailapprover.Value = row.Cells[21].Text.ToString();
            //    hlbemailappyunas.Value = row.Cells[19].Text.ToString();
            //    hlbnameyunasapp.Value = row.Cells[6].Text.ToString();

            //    GetTableUserAccess();
            //}
            //else
            //{
            GetTableUserAccess();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlProcessRequestAccess1').modal();", true);
                hlbreqType.Value = rqtype.ToString();
                txtNoTicket.Value = row.Cells[1].Text.ToString();
                hlbemailrequester.Value = emailrequester.ToString();
                hlbemailapprover.Value = emailapprover.ToString();
                txtRequester.Value = row.Cells[2].Text.ToString();
                txtDateOfFilling.Value = fillingdate.ToString();
                txtNote.Value = /*row.Cells[13].Text.ToString();*/ note.ToString();
                txtSystemOwner.Value = systemowner.ToString();
                hlbniksystemowner.Value = niksystemowner.ToString();
            //}

        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;
            GetTableUserAccess();

            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_RequestAccess";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "CancelForm");
            sqlcomm.Parameters.AddWithValue("@ticket_no", row.Cells[1].Text);

            sqlcomm.ExecuteNonQuery();
            Con.Close();
            Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncDelete();", true);
        }

        #region SendEmailReminder
        private string PopulateBodyYunas(string reqby, string reqno, string reqdate, string approveby, string description, string appyunas)
        {

            string body = string.Empty;
            using (StreamReader reader = new StreamReader(Server.MapPath("~/EmailApprovalTemplateRequestAccessYunasReminder.html")))
            {
                body = reader.ReadToEnd();
            }
            body = body.Replace("{REQUESTER}", reqby);
            body = body.Replace("{ReqNo}", reqno);
            //body = body.Replace("{STATUS}", status);
            body = body.Replace("{ReqDate}", reqdate);
            body = body.Replace("{APPROVER}", approveby);
            body = body.Replace("{DESCRIPTION}", description);
            body = body.Replace("{APPYUNAS}", appyunas);
            return body;
        }

        private async Task SendEmailYunasReq(string status)
        {
            string body = this.PopulateBodyYunas
            (txtRequester.Value, txtNoTicket.Value, txtDateOfFilling.Value, hlbnamesuperior.Value, txtNote.Value, hlbnameyunasapp.Value);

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
                    sqlcomm.CommandText = "sp_IT_STOCK_Approval_RequestAccess";
                    sqlcomm.CommandType = CommandType.StoredProcedure;
                    sqlcomm.Parameters.AddWithValue("@ticket_no", txtNoTicket.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@menu", status);

                    sqlcomm.Connection = Con;
                    DataTable dtb = new DataTable();
                    SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

                    sda.Fill(dtb);

                    foreach (DataRow row in dtb.Rows)
                    {
                        if (row["note"] != DBNull.Value)
                        {
                            row["note"] = HttpUtility.HtmlDecode(row["note"].ToString());
                        }
                    }

                    FinishRequestAccess.ProcessingMode = ProcessingMode.Local;
                    FinishRequestAccess.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormApprovalRequestAccess.rdlc");
                    FinishRequestAccess.LocalReport.DataSources.Clear();
                    FinishRequestAccess.LocalReport.DataSources.Add(new ReportDataSource("DataSetApprovalRequestAccess", dtb));
                    FinishRequestAccess.LocalReport.Refresh();

                    string FileName = "Request_Access_" + txtNoTicket.Value + ".pdf";
                    string extension;
                    string encoding;
                    string mimeType;
                    string[] streams;
                    Warning[] warnings;
                    Byte[] mybytes = FinishRequestAccess.LocalReport.Render("PDF", null,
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
                            subject = "REMINDER FOR REQUEST ACCESS : " + txtNoTicket.Value,
                            body = new
                            {
                                contentType = "HTML",
                                content = body
                            },
                            toRecipients = new[] { new { emailAddress = new { address = hlbemailappyunas.Value.Trim() } } },
                            ccRecipients = new[] { new { emailAddress = new { address = "ylid.ml.it@id.yusen-logistics.com" } }, new { emailAddress = new { address = hlbemailrequester.Value } } },
                            //toRecipients = new[] { new { emailAddress = new { address = "widhi.kusuma@id.yusen-logistics.com" } } },
                            //ccRecipients = new[] { new { emailAddress = new { address = "widhi.kusuma@id.yusen-logistics.com" } }, new { emailAddress = new { address = hlbemailrequester.Value } } },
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
        #endregion

        protected async void btnSend_Click(object sender, EventArgs e)
        {


            await SendEmailYunasReq(txtstatustab.Value.ToString());
            Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSendReminder();", true);
            GetTableUserAccess();
        }

        protected async void btnSendEmail_Click (object sender, EventArgs e)
        {

            LinkButton btn = (LinkButton)sender;
            string commandName = btn.CommandName;  
            GridViewRow row = (GridViewRow)btn.NamingContainer;
            int rowIndex = row.RowIndex;


            string note = TableStatusUserRequestAcces.DataKeys[rowIndex]["note"].ToString();
            string fillingdate = TableStatusUserRequestAcces.DataKeys[rowIndex]["filing_date"].ToString();
            string emailrequester = TableStatusUserRequestAcces.DataKeys[rowIndex]["EmailRequester"].ToString();
            string emailapprover = TableStatusUserRequestAcces.DataKeys[rowIndex]["EmailApprover"].ToString();
            string systemowner = TableStatusUserRequestAcces.DataKeys[rowIndex]["SystemOwner"].ToString();
            string superior = TableStatusUserRequestAcces.DataKeys[rowIndex]["Superior"].ToString();
            string emailappyunas = TableStatusUserRequestAcces.DataKeys[rowIndex]["EmailApproverYunas"].ToString();
            string approveryunas = TableStatusUserRequestAcces.DataKeys[rowIndex]["ApproverYunas"].ToString();
            string YunasAcptd = TableStatusUserRequestAcces.DataKeys[rowIndex]["YunasAccepted"].ToString();
            string statustab = row.Cells[6].Text.ToString();  

            txtNoTicket.Value = row.Cells[1].Text.ToString();
            txtDateOfFilling.Value = fillingdate.ToString();
            txtRequester.Value = row.Cells[2].Text.ToString();
            hlbnamesuperior.Value = superior.ToString();
            txtNote.Value = note.ToString();
            txtSystemOwner.Value = systemowner.ToString();
            hlbemailrequester.Value = emailrequester.ToString();
            hlbemailapprover.Value = emailapprover.ToString();
            hlbemailappyunas.Value = emailappyunas.ToString();
            hlbnameyunasapp.Value = approveryunas.ToString();


            if (commandName == "DefaultEmail")
            {
                await SendEmailReminderEmailNeedApproveReqAccess();
                //Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSendReminder();", true);

            }
            else if (commandName == "YunasEmail")
            {
                await SendEmailYunasReq(statustab);
                //Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSendReminder();", true);

            }


            GetTableUserAccess();

        }

        private string PopulateBodyReminderEmailNeedApproveReqAccess(string reqby, string reqno, string approver, string reqdate, string supportby, string description)
        {

            string body = string.Empty;
            using (StreamReader reader = new StreamReader(Server.MapPath("~/EmailTempleteReminderNeedApproveReqAccess.html")))
            {
                body = reader.ReadToEnd();
            }
            body = body.Replace("{ReqBy}", reqby);
            body = body.Replace("{ReqNo}", reqno);
            body = body.Replace("{APPROVER}", approver);
            body = body.Replace("{ReqDate}", reqdate);
            body = body.Replace("{ITSuport}", supportby);
            body = body.Replace("{DESCRIPTION}", description);
            return body;
        }


        private async Task SendEmailReminderEmailNeedApproveReqAccess()
        {
            string body = this.PopulateBodyReminderEmailNeedApproveReqAccess
            (txtRequester.Value, txtNoTicket.Value, hlbnamesuperior.Value, txtDateOfFilling.Value, txtSystemOwner.Value, txtNote.Value);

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
                    sqlcomm.CommandText = "sp_IT_STOCK_Attachment_RequestAccess";
                    sqlcomm.CommandType = CommandType.StoredProcedure;
                    sqlcomm.Parameters.AddWithValue("@ticket_no", txtNoTicket.Value.Trim());

                    sqlcomm.Connection = Con;
                    DataTable dtb = new DataTable();
                    SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

                    sda.Fill(dtb);

                    foreach (DataRow row in dtb.Rows)
                    {
                        if (row["note"] != DBNull.Value)
                        {
                            row["note"] = HttpUtility.HtmlDecode(row["note"].ToString());
                        }
                    }

                    FinishRequestAccess.ProcessingMode = ProcessingMode.Local;
                    FinishRequestAccess.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormRequestAccess.rdlc");
                    FinishRequestAccess.LocalReport.DataSources.Clear();
                    FinishRequestAccess.LocalReport.DataSources.Add(new ReportDataSource("DataSetReqUserAccess", dtb));
                    FinishRequestAccess.LocalReport.Refresh();

                    string FileName = "Request_Access_" + txtNoTicket.Value + ".pdf";
                    string extension;
                    string encoding;
                    string mimeType;
                    string[] streams;
                    Warning[] warnings;
                    Byte[] mybytes = FinishRequestAccess.LocalReport.Render("PDF", null,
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
                            subject = "REMINDER FOR REQUEST ACCESS : " + txtNoTicket.Value,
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


    }

}