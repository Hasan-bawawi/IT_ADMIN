using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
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
    public partial class ITHelpdesk : System.Web.UI.Page
    {
        string _SMTPPasswordHelpDesk = WebConfigurationManager.AppSettings["SMTPPasswordHelpDesk"];
        string _SMTPHostHelpDesk = WebConfigurationManager.AppSettings["SMTPHostHelpDesk"];
        string _SMTPCredentialHelpDesk = WebConfigurationManager.AppSettings["SMTPCredentialHelpDesk"];
        int _SMTPPortHelpDesk = Convert.ToInt16(WebConfigurationManager.AppSettings["SMTPPortHelpDesk"]);
        string _SMTPServerHelpDesk = WebConfigurationManager.AppSettings["SMTPServerHelpDesk"];

        protected void Page_Load(object sender, EventArgs e)
        {
            txtReportDate.Value = DateTime.Now.ToString();
            lblNamaBranch.Text = Session["nama_branch"].ToString();
            txtBranch.Value = Session["nama_branch"].ToString();
            hlbnikreporter.Value = Session["nik"].ToString();
            txtEmail.Value = Session["email_karyawan"].ToString();
            txtFullname.Value = Session["fullname"].ToString();
            txtSection.Value = Session["section"].ToString();
            
            if (!Page.IsPostBack)
            {
                BindDataTableITHelpdesk();
                int a;
                string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                SqlConnection Con = new SqlConnection(path);
                Con.Open();
                string query = "select Max(Cast(id as Int)) from ITHelpdesks";
                SqlCommand cmd = new SqlCommand(query, Con);
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    string val = dr[0].ToString();
                    if (val == "")
                    {
                        txtTicketNo.Value = "ITHD-1";
                    }
                    else
                    {
                        a = Convert.ToInt32(dr[0].ToString());
                        a = a + 1;
                        txtTicketNo.Value = "ITHD-" + a.ToString();
                    }
                }
                lblNamaBranch.Text = Session["nama_branch"].ToString();
                GetDataPICHelpdesk();
            }
        }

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
            //sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);

            SqlDataReader dr;


            try
            {
                ListItem newItem = new ListItem();
                newItem.Text = "<Select PIC>";
                newItem.Value = "0";
                ddlPICHelpdesk.Items.Add(newItem);

                Con.Open();
                dr = sqlcomm.ExecuteReader();

                while (dr.Read())
                {
                    newItem = new ListItem();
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

        protected void ddlType_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void ddlPriority_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void ddlPICHelpdesk_SelectedIndexChanged(object sender, EventArgs e)
        {
            hlbnikitsupport.Value = ddlPICHelpdesk.SelectedItem.Value;
        }

        private string PopulateBody(string itsupport, string ticketno, string reportdate, string reporter, string type,string priority, string status, string subject, string inquiry, string reply, string note)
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

        private void SendHtmlFormattedEmail(string recepientEmail, string subject, string body)
        {

            using (MailMessage mm = new MailMessage(_SMTPHostHelpDesk, "YLID.ML.IT@id.yusen-logistics.com"))
            {
                mm.CC.Add(new MailAddress(txtEmail.Value));
                mm.Subject = "[IT-HELPDESK] TICKET NO:"+txtTicketNo.Value;
                mm.Body = body;
                mm.IsBodyHtml = true;
                SmtpClient smtp = new SmtpClient();
                smtp.Host = _SMTPServerHelpDesk;
                NetworkCredential credential = new NetworkCredential();
                credential.UserName = _SMTPCredentialHelpDesk;
                credential.Password = _SMTPPasswordHelpDesk;
                smtp.UseDefaultCredentials = true;
                smtp.Credentials = credential;
                smtp.Port = _SMTPPortHelpDesk;
                smtp.EnableSsl = true;
                smtp.Send(mm);
            }

        }

        protected void SendEmail()
        {

            string body = this.PopulateBody
            (ddlPICHelpdesk.SelectedItem.Text.ToString(), txtTicketNo.Value, txtReportDate.Value, txtFullname.Value, 
            ddlType.SelectedItem.Text.ToString(), ddlPriority.SelectedItem.Text.ToString(), "Open",txtSubject.Value,txtInquiry.Value,"","");
            this.SendHtmlFormattedEmail("widhitech@gmail.com", "New article published!", body);

        }

        protected void btnSubmit_Click(object sender, EventArgs e)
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
                sqlcomm.Parameters.AddWithValue("@StatementType", "Save");
                sqlcomm.Parameters.AddWithValue("@id", Convert.ToInt32(hlbID.Value == "" ? "0" : hlbID.Value));
                sqlcomm.Parameters.AddWithValue("@ticket_no", txtTicketNo.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@nik_reporter", hlbnikreporter.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@nik_support", hlbnikitsupport.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@type", ddlType.SelectedItem.Text.ToString());
                sqlcomm.Parameters.AddWithValue("@priority", ddlPriority.SelectedItem.Text.ToString());
                sqlcomm.Parameters.AddWithValue("@category", "NULL");
                sqlcomm.Parameters.AddWithValue("@subject", txtSubject.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@FileFormat", SqlDbType.VarChar).Value = type;
                sqlcomm.Parameters.AddWithValue("@atachment", SqlDbType.VarChar).Value = filename1;
                sqlcomm.Parameters.AddWithValue("@date_report", txtReportDate.Value);
                sqlcomm.Parameters.AddWithValue("@date_close", SqlDateTime.Null);
                sqlcomm.Parameters.AddWithValue("@status", "Open");
                sqlcomm.Parameters.AddWithValue("@inquiry", txtInquiry.Value);
                sqlcomm.Parameters.AddWithValue("@reply", "");
                sqlcomm.Parameters.AddWithValue("@adm_note", "");
                sqlcomm.Parameters.AddWithValue("@FileUpload", SqlDbType.Binary).Value = bytes;
                sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);

                sqlcomm.ExecuteNonQuery();
                Con.Close();
                SendEmail();
                Page.ClientScript.RegisterStartupScript(this.GetType(), "CallMyFunction", "showSucces();", true);
                BindDataTableITHelpdesk();
                
                        
        }

        protected void TableITHelpdesk_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableITHelpdesk_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}