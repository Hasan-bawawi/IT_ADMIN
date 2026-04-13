using Microsoft.Graph.Models.ExternalConnectors;
using Microsoft.Identity.Client;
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
    public partial class DetailTicketHelpdesk : System.Web.UI.Page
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
            if (!IsPostBack)
            {
                if (string.IsNullOrEmpty(Convert.ToString(Session["nik"])))
                {
                    Response.Redirect("Login.aspx?url=" + Server.UrlEncode(Request.Url.AbsoluteUri));
                }
                GetITSupport();
                if (Session["level_user"].ToString() == "ADMIN" || Session["level_user"].ToString() == "SUPER ADMIN")
                {
                    string id = Request.QueryString["ticket_no"];
                    string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(path))
                    {
                        SqlCommand sqlcomm = new SqlCommand();
                        sqlcomm.CommandText = "sp_IT_STOCK_ITHelpdesk";
                        sqlcomm.CommandType = CommandType.StoredProcedure;
                        sqlcomm.Connection = con;
                        sqlcomm.Parameters.AddWithValue("@StatementType", "View_Click_Detail");
                        sqlcomm.Parameters.AddWithValue("@ticket_no", id);
                        con.Open();
                        using (SqlDataReader rdr = sqlcomm.ExecuteReader())
                        {
                            while (rdr.Read())
                            {
                                Session.Add("ticket_no", (string)rdr["ticket_no"]);
                                Session.Add("date_report", (DateTime)rdr["date_report"]);
                                Session.Add("Reporter", (string)rdr["Reporter"]);
                                Session.Add("Email", (string)rdr["Email"]);
                                Session.Add("nama_branch", (string)rdr["nama_branch"]);
                                Session.Add("Section", (string)rdr["Section"]);
                                Session.Add("type", (string)rdr["type"]);
                                Session.Add("priority", (string)rdr["priority"]);
                                Session.Add("PICHelpdesk", (string)rdr["PICHelpdesk"]);
                                Session.Add("subject", (string)rdr["subject"]);
                                Session.Add("inquiry", (string)rdr["inquiry"]);
                                Session.Add("nik_support", (string)rdr["nik_support"]);
                                Session.Add("NIKReporter", (string)rdr["NIKReporter"]);
                                Session.Add("status", (string)rdr["status"]);
                                Session.Add("cc_email", (string)(rdr.IsDBNull(20) ? null : rdr["cc_email"]));
                                
                                //txtTicketNo.Value = rdr["ticket_no"].ToString();
                                //txtReportDate.Value = rdr["date_report"].ToString();
                                //txtFullname.Value = rdr["Reporter"].ToString();
                                //txtEmail.Value = rdr["Email"].ToString();
                                //txtBranch.Value = rdr["nama_branch"].ToString();
                                //txtSection.Value = rdr["Section"].ToString();
                                //txtType.Value = rdr["type"].ToString();
                                //txtPriority.Value = rdr["priority"].ToString();
                                //txtPICHelpdesk.Value = rdr["PICHelpdesk"].ToString();
                                //txtSubject.Value = rdr["subject"].ToString();
                                //txtInquiry.Value = rdr["inquiry"].ToString();
                                //hlbnikitsupport.Value = rdr["nik_support"].ToString();
                                //ddlStatus.SelectedItem.Text = rdr["status"].ToString();
                            }
                        }
                        con.Close();
                    }
                    txtTicketNo.Value = Session["ticket_no"].ToString();
                    txtReportDate.Value = Session["date_report"].ToString();
                    txtFullname.Value = Session["Reporter"].ToString();
                    txtEmail.Value = Session["Email"].ToString();
                    txtBranch.Value = Session["nama_branch"].ToString();
                    txtSection.Value = Session["Section"].ToString();
                    txtType.Value = Session["type"].ToString();
                    txtPriority.Value = Session["priority"].ToString();
                    txtPICHelpdesk.Value = Session["PICHelpdesk"].ToString();
                    txtSubject.Value = Session["subject"].ToString();
                    txtInquiry.Value = Session["inquiry"].ToString();
                    hlbnikitsupport.Value = Session["nik_support"].ToString();
                    ddlStatus.SelectedItem.Text = Session["status"].ToString();
                    txtnikreporter.Value = Session["NIKReporter"].ToString();

                    if (Session["cc_email"].ToString()=="" || Session["cc_email"].ToString() == "&nbsp;" || Session["cc_email"] is null)
                    {
                        txtCCEmail.Value = "";
                    }
                    else
                    {
                        txtCCEmail.Value = Session["cc_email"].ToString();
                    }
                }
                else
                {
                    Response.Write("<script>alert('Access Denied!!, Administrator Only!'),window.location.href = 'Login.aspx';</script>");
                }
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


        private string PopulateBody(string itsupport, string ticketno, string reportdate, string reporter, string type, string priority, string status, string subject, string inquiry, string reply, string note, string closedate)
        {

            string body = string.Empty;
            using (StreamReader reader = new StreamReader(Server.MapPath("~/EmailTemplateITHelpdeskToUser.html")))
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
            body = body.Replace("{CloseDate}", closedate);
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
            if (txtCCEmail.Value == "" || txtCCEmail.Value == "&nbsp;")
            {
                string body = this.PopulateBody
                (txtPICHelpdesk.Value, txtTicketNo.Value, txtReportDate.Value, txtFullname.Value,
                txtType.Value, txtPriority.Value, ddlStatus.SelectedItem.Text.ToString(), txtSubject.Value, txtInquiry.Value, txtReply.Value, txtAdmNote.Value, txtDateClose.Value);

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
                                    toRecipients = new[] { new { emailAddress = new { address = txtEmail.Value } } },
                                    ccRecipients = new[] { new { emailAddress = new { address = "YLID.ML.IT@id.yusen-logistics.com" } } },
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
                                    toRecipients = new[] { new { emailAddress = new { address = txtEmail.Value } } },
                                    ccRecipients = new[] { new { emailAddress = new { address = "YLID.ML.IT@id.yusen-logistics.com" } } },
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
            else
            {
                string body = this.PopulateBody
                (txtPICHelpdesk.Value, txtTicketNo.Value, txtReportDate.Value, txtFullname.Value,
                txtType.Value, txtPriority.Value, ddlStatus.SelectedItem.Text.ToString(), txtSubject.Value, txtInquiry.Value, txtReply.Value, txtAdmNote.Value, txtDateClose.Value);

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
                                    toRecipients = new[] { new { emailAddress = new { address = txtEmail.Value } } },
                                    ccRecipients = new[] { new { emailAddress = new { address = "YLID.ML.IT@id.yusen-logistics.com" } }, new { emailAddress = new { address = txtCCEmail.Value } } },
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
                                    toRecipients = new[] { new { emailAddress = new { address = txtEmail.Value } } },
                                    ccRecipients = new[] { new { emailAddress = new { address = "YLID.ML.IT@id.yusen-logistics.com" } }, new { emailAddress = new { address = txtCCEmail.Value } } },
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

        private async Task SendEmailEdit()
        {
            if (txtCCEmail.Value == "" || txtCCEmail.Value == "&nbsp;")
            {
                string body = this.PopulateBody
                (hlbnamesupportedit.Value, txtTicketNo.Value, txtReportDate.Value, txtFullname.Value,
                txtType.Value, txtPriority.Value, ddlStatus.SelectedItem.Text.ToString(), txtSubject.Value, txtInquiry.Value, txtReply.Value, txtAdmNote.Value, txtDateClose.Value);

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
                                    toRecipients = new[] { new { emailAddress = new { address = txtEmail.Value } } },
                                    ccRecipients = new[] { new { emailAddress = new { address = "YLID.ML.IT@id.yusen-logistics.com" } } },
                                    //ccRecipients = new[] { new { emailAddress = new { address = ddlCCEmail.SelectedItem.Text } } },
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
                                    toRecipients = new[] { new { emailAddress = new { address = txtEmail.Value } } },
                                    ccRecipients = new[] { new { emailAddress = new { address = "YLID.ML.IT@id.yusen-logistics.com" } } },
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
            else
            {
                string body = this.PopulateBody
                (hlbnamesupportedit.Value, txtTicketNo.Value, txtReportDate.Value, txtFullname.Value,
                txtType.Value, txtPriority.Value, ddlStatus.SelectedItem.Text.ToString(), txtSubject.Value, txtInquiry.Value, txtReply.Value, txtAdmNote.Value, txtDateClose.Value);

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
                                    toRecipients = new[] { new { emailAddress = new { address = txtEmail.Value } } },
                                    ccRecipients = new[] { new { emailAddress = new { address = "YLID.ML.IT@id.yusen-logistics.com" } }, new { emailAddress = new { address = txtCCEmail.Value } } },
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
                                    toRecipients = new[] { new { emailAddress = new { address = txtEmail.Value } } },
                                    ccRecipients = new[] { new { emailAddress = new { address = "YLID.ML.IT@id.yusen-logistics.com" } }, new { emailAddress = new { address = txtCCEmail.Value } } },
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

        //private void SendHtmlFormattedEmail(string recepientEmail, string subject, string body)
        //{

        //    using (MailMessage mm = new MailMessage(_SMTPHostHelpDesk, /*"widhi.kusuma@id.yusen-logistics.com"*/"YLID.ML.IT@id.yusen-logistics.com"))
        //    {
        //        if (txtCCEmail.Value == "" || txtCCEmail.Value == "&nbsp;" )
        //        {
        //            mm.CC.Add(new MailAddress(txtEmail.Value));
        //            mm.Subject = "[IT-HELPDESK] TICKET NO:" + txtTicketNo.Value;
        //            foreach (DataRow dr in GetFileAttachmentFromDataBase().Rows)
        //            {
        //                if (dr["atachment"].ToString() != "")
        //                {
        //                    mm.Attachments.Add(new Attachment(new MemoryStream((byte[])dr["FileUpload"]), dr["atachment"].ToString()));
        //                }

        //            }
        //            mm.Body = body;
        //            mm.IsBodyHtml = true;
        //            SmtpClient smtp = new SmtpClient();
        //            smtp.Host = _SMTPServerHelpDesk;
        //            NetworkCredential credential = new NetworkCredential();
        //            credential.UserName = _SMTPCredentialHelpDesk;
        //            credential.Password = _SMTPPasswordHelpDesk;
        //            smtp.UseDefaultCredentials = true;
        //            smtp.Credentials = credential;
        //            smtp.Port = _SMTPPortHelpDesk;
        //            smtp.EnableSsl = true;
        //            smtp.Send(mm);
        //        }
        //        else
        //        {
        //            mm.CC.Add(new MailAddress(txtEmail.Value));
        //            mm.CC.Add(new MailAddress(txtCCEmail.Value));
        //            mm.Subject = "[IT-HELPDESK] TICKET NO:" + txtTicketNo.Value;
        //            foreach (DataRow dr in GetFileAttachmentFromDataBase().Rows)
        //            {
        //                if (dr["atachment"].ToString() != "")
        //                {
        //                    mm.Attachments.Add(new Attachment(new MemoryStream((byte[])dr["FileUpload"]), dr["atachment"].ToString()));
        //                }

        //            }
        //            mm.Body = body;
        //            mm.IsBodyHtml = true;
        //            SmtpClient smtp = new SmtpClient();
        //            smtp.Host = _SMTPServerHelpDesk;
        //            NetworkCredential credential = new NetworkCredential();
        //            credential.UserName = _SMTPCredentialHelpDesk;
        //            credential.Password = _SMTPPasswordHelpDesk;
        //            smtp.UseDefaultCredentials = true;
        //            smtp.Credentials = credential;
        //            smtp.Port = _SMTPPortHelpDesk;
        //            smtp.EnableSsl = true;
        //            smtp.Send(mm);
        //        }

        //    }

        //}

        //protected void SendEmail()
        //{

        //    string body = this.PopulateBody
        //    (txtPICHelpdesk.Value, txtTicketNo.Value, txtReportDate.Value, txtFullname.Value,
        //    txtType.Value, txtPriority.Value, ddlStatus.SelectedItem.Text.ToString(), txtSubject.Value, txtInquiry.Value, txtReply.Value, txtAdmNote.Value, txtDateClose.Value);
        //    this.SendHtmlFormattedEmail("widhitech@gmail.com", "New article published!", body);

        //}

        //protected void SendEmailEdit()
        //{

        //    string body = this.PopulateBody
        //    (hlbnamesupportedit.Value, txtTicketNo.Value, txtReportDate.Value, txtFullname.Value,
        //    txtType.Value, txtPriority.Value, ddlStatus.SelectedItem.Text.ToString(), txtSubject.Value, txtInquiry.Value, txtReply.Value, txtAdmNote.Value, txtDateClose.Value);
        //    this.SendHtmlFormattedEmail("widhitech@gmail.com", "New article published!", body);

        //}


        protected async void btnSubmit_Click(object sender, EventArgs e)
        {
            //if (txtAdmNote.Value=="")
            //{
            //    Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "CheckEmptyNote();", true);
            //}
            if (txtInquiry.Value=="")
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "CheckEmptyInq();", true);
            }
            else
            {
                if (hlbEdit.Value == "OK")
                {
                    string filePath = FileUpload1.PostedFile.FileName; // getting the file path of uploaded file  
                    string filename1 = Path.GetFileName(filePath); // getting the file name of uploaded file  
                    string ext = Path.GetExtension(filename1); // getting the file extension of uploaded file  
                    string type = "application/pdf";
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
                    sqlcomm.Parameters.AddWithValue("@StatementType", "Update");
                    sqlcomm.Parameters.AddWithValue("@ticket_no", txtTicketNo.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@category", ddlCategory.SelectedItem.Text.ToString());
                    sqlcomm.Parameters.AddWithValue("@FileFormat", SqlDbType.VarChar).Value = type;
                    sqlcomm.Parameters.AddWithValue("@atachment", SqlDbType.VarChar).Value = filename1;
                    sqlcomm.Parameters.AddWithValue("@date_start", txtStartDate.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@date_close", txtDateClose.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@status", ddlStatus.SelectedItem.Text.ToString());
                    sqlcomm.Parameters.AddWithValue("@reply", txtReply.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@adm_note", txtAdmNote.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@FileUpload", SqlDbType.Binary).Value = bytes;
                    sqlcomm.Parameters.AddWithValue("@nik_support", hlbniksupportedit.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@inquiry", txtInquiry.Value);
                    sqlcomm.Parameters.AddWithValue("@subject", txtSubject.Value);

                    sqlcomm.ExecuteNonQuery();
                    Con.Close();
                    await SendEmailEdit();
                    //Page.ClientScript.RegisterStartupScript(this.GetType(), "CallMyFunction", "showSucces();", true);
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "Func();", true);

                }
                else
                {
                    string filePath = FileUpload1.PostedFile.FileName; // getting the file path of uploaded file  
                    string filename1 = Path.GetFileName(filePath); // getting the file name of uploaded file  
                    string ext = Path.GetExtension(filename1); // getting the file extension of uploaded file  
                    string type = "application/pdf";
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
                    sqlcomm.Parameters.AddWithValue("@StatementType", "Update");
                    sqlcomm.Parameters.AddWithValue("@ticket_no", txtTicketNo.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@category", ddlCategory.SelectedItem.Text.ToString());
                    sqlcomm.Parameters.AddWithValue("@FileFormat", SqlDbType.VarChar).Value = type;
                    sqlcomm.Parameters.AddWithValue("@atachment", SqlDbType.VarChar).Value = filename1;
                    sqlcomm.Parameters.AddWithValue("@date_start", txtStartDate.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@date_close", txtDateClose.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@status", ddlStatus.SelectedItem.Text.ToString());
                    sqlcomm.Parameters.AddWithValue("@reply", txtReply.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@adm_note", txtAdmNote.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@FileUpload", SqlDbType.Binary).Value = bytes;
                    sqlcomm.Parameters.AddWithValue("@nik_support", hlbnikitsupport.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@inquiry", txtInquiry.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@subject", txtSubject.Value.Trim());

                    sqlcomm.ExecuteNonQuery();
                    Con.Close();
                    await SendEmail();
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "Func();", true);

                }
            }
        }

        protected void ddlCategory_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void TableITSupport_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }

        protected void TableITSupport_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableITSupport_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtPICHelpdesk.Value = TableITSupport.SelectedRow.Cells[1].Text.ToString();
            hlbnamesupportedit.Value= TableITSupport.SelectedRow.Cells[1].Text.ToString();
            hlbnikitsupport.Value = TableITSupport.SelectedRow.Cells[2].Text.ToString();
            hlbniksupportedit.Value = TableITSupport.SelectedRow.Cells[2].Text.ToString();
        }

        protected void btnAddITSupport_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlITSupport').modal();", true);
            GetITSupport();
            hlbEdit.Value = "OK";
        }

        //protected void btnEditSubject_Click(object sender, EventArgs e)
        //{
        //    txtSubject.Disabled = false;
           
        //}

        //protected void btnEditInquiry_Click(object sender, EventArgs e)
        //{
        //    txtInquiry.Disabled = false;
            
        //}
    }
}