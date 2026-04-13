using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Web;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace IT_ADMIN
{
    public partial class detail_purchase_order : System.Web.UI.Page
    {
        string _SMTPPassword = WebConfigurationManager.AppSettings["SMTPPassword"];
        string _SMTPHost = WebConfigurationManager.AppSettings["SMTPHost"];
        string _SMTPCredential = WebConfigurationManager.AppSettings["SMTPCredential"];
        int _SMTPPort = Convert.ToInt16(WebConfigurationManager.AppSettings["SMTPPort"]);
        string _SMTPServer = WebConfigurationManager.AppSettings["SMTPServer"];

        protected void Page_Load(object sender, EventArgs e)
        {
            string po_no = Request.QueryString["po_number"];
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            using (SqlConnection con = new SqlConnection(path))
            {
                SqlCommand sqlcomm = new SqlCommand();
                sqlcomm.CommandText = "sp_IT_STOCK_PurchaseOrder";
                sqlcomm.CommandType = CommandType.StoredProcedure;
                sqlcomm.Connection = con;
                sqlcomm.Parameters.AddWithValue("@StatementType", "ViewDetailPurchaseOrderNeedApprove");
                sqlcomm.Parameters.AddWithValue("@po_number", po_no);
                con.Open();
                using (SqlDataReader rdr = sqlcomm.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        Session.Add("po_number", (string)rdr["po_number"]);
                        Session.Add("rf_number", (string)rdr["rf_number"]);
                        Session.Add("Qty", (int)rdr["Qty"]);
                        Session.Add("RemarksItem", (string)rdr["RemarksItem"]);
                        Session.Add("id_vendor", (string)rdr["id_vendor"].ToString());
                        Session.Add("Vendor", (string)rdr["Vendor"]);
                        Session.Add("po_date", (DateTime)rdr["po_date"]);
                        Session.Add("delivery_date", (DateTime)rdr["delivery_date"]);
                        Session.Add("delivery_to", (string)rdr["delivery_to"]);
                        Session.Add("kode_barang", (string)rdr["kode_barang"]);
                        Session.Add("Item", (string)rdr["Item"]);
                        Session.Add("UOM", (string)rdr["UOM"]);
                        Session.Add("price", (int)rdr["price"]);
                        Session.Add("vat", (int)rdr["vat"]);
                        Session.Add("payment_term", (string)rdr["payment_term"]);
                        Session.Add("remarks", (string)rdr["remarks"]);
                        Session.Add("aset_status", (string)rdr["aset_status"]);
                        Session.Add("po_created_by", (string)rdr["po_created_by"]);
                        Session.Add("POCreated", (string)rdr["POCreated"]);
                        //Session.Add("authorized_by", (string)rdr["authorized_by"]);
                        //Session.Add("po_approved_by", (string)rdr["po_approved_by"]);
                        //Session.Add("po_checked_by", (string)rdr["po_checked_by"]);
                        Session.Add("approve_status", (string)rdr["approve_status"]);
                        Session.Add("po_status", (string)rdr["po_status"]);
                        Session.Add("amount", (int)rdr["amount"]);
                        Session.Add("po_type", (string)rdr["po_type"]);
                        Session.Add("requesting_dept", (string)rdr["requesting_dept"].ToString());
                        Session.Add("Dept", (string)rdr["Dept"]);
                        Session.Add("Requester", (string)rdr["Requester"]);
                    }
                }
                sqlcomm.Dispose();
                con.Close();
                con.Dispose();
            }
            lbPONumberBreadcrumb.Text = Session["po_number"].ToString();
            lbPONumberHeader.Text = Session["po_number"].ToString();
            lbIssuedDate.Text = Session["po_date"].ToString();
            lbRequester.Text = Session["Requester"].ToString()+" (" + Session["Dept"].ToString() + ")";
            lbDeliveryDate.Text = Session["delivery_date"].ToString();
            lbAssetType.Text = Session["aset_status"].ToString();
            lbVendorName.Text = Session["Vendor"].ToString();
            lbPaymentTerms.Text = Session["payment_term"].ToString();
            txtVAT.Value = Session["vat"].ToString();

            GetTableItemPO();
            int total = 0;
            foreach (GridViewRow grow in TableItemPO.Rows)
            {
                HtmlInputText amount = (HtmlInputText)grow.FindControl("txtAmount");
                decimal parsedValue = decimal.Parse(amount.Value, NumberStyles.Currency);
                int getAmount = Convert.ToInt32(parsedValue);
                total += getAmount;
            }
            int vat = Convert.ToInt32(txtVAT.Value.ToString());
            decimal vatValue = vat / 100m;
            int getTotal = Convert.ToInt32(total);
            decimal vatAmount;

            vatAmount = vatValue * getTotal;

            txtVatAmount.Value = vatAmount.ToString("#,##0.00");

            decimal grandTotal = getTotal + vatAmount;
            txtGrandTotal.Value = grandTotal.ToString("#,##0.00");
            int getGrandTotal = Convert.ToInt32(grandTotal);
            hlbGrandTotal.Value = getGrandTotal.ToString();

            // Display the total value
            decimal value;
            value = Convert.ToDecimal(total);
            txtTotalAmount.Value = value.ToString("#,##0.00");

            Int32 grandtotal;
            grandtotal = Convert.ToInt32(hlbGrandTotal.Value);
            if (Session["nik"].ToString() == "880123")
            {
                if (grandtotal < 1000000)
                {
                    divManagerUnder_1jt.Visible = true;
                    divManagerBeetwen_1jt_15jt.Visible = false;
                    divManagerUpper_15jt.Visible = false;
                    divGMBeetwen_1jt_15jt.Visible = false;
                    divGMUpper_15jt.Visible = false;
                    divBOD.Visible = false;
                }
                else if (grandtotal > 1000000 && grandtotal < 15000000)
                {
                    divManagerUnder_1jt.Visible = false;
                    divManagerBeetwen_1jt_15jt.Visible = true;
                    divManagerUpper_15jt.Visible = false;
                    divGMBeetwen_1jt_15jt.Visible = false;
                    divGMUpper_15jt.Visible = false;
                    divBOD.Visible = false;
                }
                else if (grandtotal > 15000000)
                {
                    divManagerUnder_1jt.Visible = false;
                    divManagerBeetwen_1jt_15jt.Visible = false;
                    divManagerUpper_15jt.Visible = true;
                    divGMBeetwen_1jt_15jt.Visible = false;
                    divGMUpper_15jt.Visible = false;
                    divBOD.Visible = false;
                }
            }
            else if (Session["nik"].ToString() == "890556")
            {
                if (grandtotal > 1000000 && grandtotal < 15000000)
                {
                    divManagerUnder_1jt.Visible = false;
                    divManagerBeetwen_1jt_15jt.Visible = false;
                    divManagerUpper_15jt.Visible = false;
                    divGMBeetwen_1jt_15jt.Visible = true;
                    divGMUpper_15jt.Visible = false;
                    divBOD.Visible = false;
                }
                else if (grandtotal > 15000000)
                {
                    divManagerUnder_1jt.Visible = false;
                    divManagerBeetwen_1jt_15jt.Visible = false;
                    divManagerUpper_15jt.Visible = false;
                    divGMBeetwen_1jt_15jt.Visible = false;
                    divGMUpper_15jt.Visible = true;
                    divBOD.Visible = false;
                }
            }
            else if (Session["nik"].ToString() == "880713")
            {
                if (grandtotal > 15000000)
                {
                    divManagerUnder_1jt.Visible = false;
                    divManagerBeetwen_1jt_15jt.Visible = false;
                    divManagerUpper_15jt.Visible = false;
                    divGMBeetwen_1jt_15jt.Visible = false;
                    divGMUpper_15jt.Visible = false;
                    divBOD.Visible = true;
                }
            }
            else
            {
                divManagerUnder_1jt.Visible = false;
                divManagerBeetwen_1jt_15jt.Visible = false;
                divManagerUpper_15jt.Visible = false;
                divGMBeetwen_1jt_15jt.Visible = false;
                divGMUpper_15jt.Visible = false;
                divBOD.Visible = false;
            }
        }

        protected void GetTableItemPO()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_PurchaseOrder";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewDetailPurchaseOrderNeedApprove");
            sqlcomm.Parameters.AddWithValue("@po_number", lbPONumberBreadcrumb.Text);
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableItemPO.DataSource = dtb;
            TableItemPO.DataBind();

            TableItemPO.UseAccessibleHeader = true;
            TableItemPO.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();
        }

        protected void GetKodeApproval()
        {
            int a;
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            string query = "select Max(Cast(id as Int)) from ApprovalPurchaseOrder";
            SqlCommand cmd = new SqlCommand(query, Con);
            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                string val = dr[0].ToString();
                if (val == "")
                {
                    hlbKodeApproval.Value = "APPO-01";
                }
                else
                {
                    a = Convert.ToInt32(dr[0].ToString());
                    a = a + 1;
                    hlbKodeApproval.Value = "APPO-0" + a.ToString();

                }
            }
        }

        private string PopulateBodySendEmailFullApprove(string po_no, string issued_date, string reqby, string preparedby, string po_status, string status)
        {
            string body = string.Empty;
            using (StreamReader reader = new StreamReader(Server.MapPath("~/EmailTemplatePurchaseOrderFullApproved.html")))
            {
                body = reader.ReadToEnd();
            }
            body = body.Replace("{PONo}", po_no);
            body = body.Replace("{IssuedDate}", issued_date);
            body = body.Replace("{RequestBy}", reqby);
            body = body.Replace("{PreparedBy}", preparedby);
            body = body.Replace("{POStatus}", po_status);
            body = body.Replace("{STATUS}", status);

            return body;
        }

        private string PopulateBodySendEmailManagerApproved(string approver, string po_no, string issued_date, string reqby, string preparedby, string po_status)
        {
            string body = string.Empty;
            using (StreamReader reader = new StreamReader(Server.MapPath("~/EmailTemplatePurchaseOrderManagerApproved.html")))
            {
                body = reader.ReadToEnd();
            }
            body = body.Replace("{Approver}", approver);
            body = body.Replace("{PONo}", po_no);
            body = body.Replace("{IssuedDate}", issued_date);
            body = body.Replace("{RequestBy}", reqby);
            body = body.Replace("{PreparedBy}", preparedby);
            body = body.Replace("{POStatus}", po_status);

            return body;
        }

        private string PopulateBodySendEmailGMApproved(string approver, string po_no, string issued_date, string reqby, string preparedby, string po_status)
        {
            string body = string.Empty;
            using (StreamReader reader = new StreamReader(Server.MapPath("~/EmailTemplatePurchaseOrderManagerApproved.html")))
            {
                body = reader.ReadToEnd();
            }
            body = body.Replace("{Approver}", approver);
            body = body.Replace("{PONo}", po_no);
            body = body.Replace("{IssuedDate}", issued_date);
            body = body.Replace("{RequestBy}", reqby);
            body = body.Replace("{PreparedBy}", preparedby);
            body = body.Replace("{POStatus}", po_status);

            return body;
        }

        private void SendHtmlFormattedEmailSendEmailManagerApproved_under_1jt(string recepientEmail, string subject, string body)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Attachment_PurchaseOrderManagerApproved";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Parameters.AddWithValue("@po_number", lbPONumberBreadcrumb.Text);

            sqlcomm.Connection = Con;
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ApprovalPurchaseOreder.ProcessingMode = ProcessingMode.Local;
            ApprovalPurchaseOreder.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormPurchaseOrderManagerApproved.rdlc");
            ApprovalPurchaseOreder.LocalReport.DataSources.Clear();
            ApprovalPurchaseOreder.LocalReport.DataSources.Add(new ReportDataSource("DataSetFormPurchaseOrderManagerApproved", dtb));
            ApprovalPurchaseOreder.LocalReport.Refresh();

            string FileName = "Purchase Order - " + lbPONumberBreadcrumb.Text + ".pdf";
            string extension;
            string encoding;
            string mimeType;
            string[] streams;
            Warning[] warnings;
            Byte[] mybytes = ApprovalPurchaseOreder.LocalReport.Render("PDF", null,
                          out extension, out encoding,
                          out mimeType, out streams, out warnings);
            using (FileStream fs = File.Create(Server.MapPath("~/Prints/" + FileName)))
            {
                fs.Write(mybytes, 0, mybytes.Length);
            }
            using (MailMessage mm = new MailMessage(_SMTPHost, "widhi.kusuma@id.yusen-logistics.com"/*"sardi.evelina@id.yusen-logistics.com"*/))
            {
                //mm.CC.Add(new MailAddress("dudi.setiadi@id.yusen-logistics.com"));
                //mm.CC.Add(new MailAddress("ylid.ml.it@id.yusen-logistics.com"));
                mm.Subject = "PURCHASE ORDER FORM : " + lbPONumberBreadcrumb.Text;
                mm.Attachments.Add(new Attachment(Server.MapPath("~/Prints/" + FileName)));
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
            File.Delete(Server.MapPath("~/Prints/" + FileName));
        }

        private void SendHtmlFormattedEmailSendEmailManagerApproved_beetwen_1jt_15jt(string recepientEmail, string subject, string body)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Attachment_PurchaseOrderManagerApproved";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Parameters.AddWithValue("@po_number", lbPONumberBreadcrumb.Text);

            sqlcomm.Connection = Con;
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ApprovalPurchaseOreder.ProcessingMode = ProcessingMode.Local;
            ApprovalPurchaseOreder.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormPurchaseOrderManagerApproved.rdlc");
            ApprovalPurchaseOreder.LocalReport.DataSources.Clear();
            ApprovalPurchaseOreder.LocalReport.DataSources.Add(new ReportDataSource("DataSetFormPurchaseOrderManagerApproved", dtb));
            ApprovalPurchaseOreder.LocalReport.Refresh();

            string FileName = "Purchase Order - " + lbPONumberBreadcrumb.Text + ".pdf";
            string extension;
            string encoding;
            string mimeType;
            string[] streams;
            Warning[] warnings;
            Byte[] mybytes = ApprovalPurchaseOreder.LocalReport.Render("PDF", null,
                          out extension, out encoding,
                          out mimeType, out streams, out warnings);
            using (FileStream fs = File.Create(Server.MapPath("~/Prints/" + FileName)))
            {
                fs.Write(mybytes, 0, mybytes.Length);
            }
            using (MailMessage mm = new MailMessage(_SMTPHost, "widhi.kusuma@id.yusen-logistics.com"/*"anita.dewi@id.yusen-logistics.com"*/)) 
            {
                //mm.CC.Add(new MailAddress("sardi.evelina@id.yusen-logistics.com"));
                //mm.CC.Add(new MailAddress("dudi.setiadi@id.yusen-logistics.com"));
                //mm.CC.Add(new MailAddress("ylid.ml.it@id.yusen-logistics.com"));
                mm.Subject = "PURCHASE ORDER FORM : " + lbPONumberBreadcrumb.Text;
                mm.Attachments.Add(new Attachment(Server.MapPath("~/Prints/" + FileName)));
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
            File.Delete(Server.MapPath("~/Prints/" + FileName));
        }

        private void SendHtmlFormattedEmailSendEmailManagerApproved_upper_15jt(string recepientEmail, string subject, string body)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Attachment_PurchaseOrderManagerApproved";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Parameters.AddWithValue("@po_number", lbPONumberBreadcrumb.Text);

            sqlcomm.Connection = Con;
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ApprovalPurchaseOreder.ProcessingMode = ProcessingMode.Local;
            ApprovalPurchaseOreder.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormPurchaseOrderManagerApproved.rdlc");
            ApprovalPurchaseOreder.LocalReport.DataSources.Clear();
            ApprovalPurchaseOreder.LocalReport.DataSources.Add(new ReportDataSource("DataSetFormPurchaseOrderManagerApproved", dtb));
            ApprovalPurchaseOreder.LocalReport.Refresh();

            string FileName = "Purchase Order - " + lbPONumberBreadcrumb.Text + ".pdf";
            string extension;
            string encoding;
            string mimeType;
            string[] streams;
            Warning[] warnings;
            Byte[] mybytes = ApprovalPurchaseOreder.LocalReport.Render("PDF", null,
                          out extension, out encoding,
                          out mimeType, out streams, out warnings);
            using (FileStream fs = File.Create(Server.MapPath("~/Prints/" + FileName)))
            {
                fs.Write(mybytes, 0, mybytes.Length);
            }
            using (MailMessage mm = new MailMessage(_SMTPHost, "widhi.kusuma@id.yusen-logistics.com"/*"anita.dewi@id.yusen-logistics.com"*/))
            {
                //mm.CC.Add(new MailAddress("sardi.evelina@id.yusen-logistics.com"));
                //mm.CC.Add(new MailAddress("dudi.setiadi@id.yusen-logistics.com"));
                //mm.CC.Add(new MailAddress("ylid.ml.it@id.yusen-logistics.com"));
                mm.Subject = "PURCHASE ORDER FORM : " + lbPONumberBreadcrumb.Text;
                mm.Attachments.Add(new Attachment(Server.MapPath("~/Prints/" + FileName)));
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
            File.Delete(Server.MapPath("~/Prints/" + FileName));
        }

        private void SendHtmlFormattedEmailSendEmailGMApproved_beetwen_1jt_15jt(string recepientEmail, string subject, string body)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Attachment_PurchaseOrderGMApproved";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Parameters.AddWithValue("@po_number", lbPONumberBreadcrumb.Text);

            sqlcomm.Connection = Con;
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ApprovalPurchaseOreder.ProcessingMode = ProcessingMode.Local;
            ApprovalPurchaseOreder.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormPurchaseOrderGMApproved.rdlc");
            ApprovalPurchaseOreder.LocalReport.DataSources.Clear();
            ApprovalPurchaseOreder.LocalReport.DataSources.Add(new ReportDataSource("DataSetFormPurchaseOrderGMApproved", dtb));
            ApprovalPurchaseOreder.LocalReport.Refresh();

            string FileName = "Purchase Order - " + lbPONumberBreadcrumb.Text + ".pdf";
            string extension;
            string encoding;
            string mimeType;
            string[] streams;
            Warning[] warnings;
            Byte[] mybytes = ApprovalPurchaseOreder.LocalReport.Render("PDF", null,
                          out extension, out encoding,
                          out mimeType, out streams, out warnings);
            using (FileStream fs = File.Create(Server.MapPath("~/Prints/" + FileName)))
            {
                fs.Write(mybytes, 0, mybytes.Length);
            }
            using (MailMessage mm = new MailMessage(_SMTPHost, "widhi.kusuma@id.yusen-logistics.com"/*"sardi.evelina@id.yusen-logistics.com"*/))
            {
                //mm.CC.Add(new MailAddress("anita.dewi@id.yusen-logistics.com"));
                //mm.CC.Add(new MailAddress("dudi.setiadi@id.yusen-logistics.com"));
                //mm.CC.Add(new MailAddress("ylid.ml.it@id.yusen-logistics.com"));
                mm.Subject = "PURCHASE ORDER FORM : " + lbPONumberBreadcrumb.Text;
                mm.Attachments.Add(new Attachment(Server.MapPath("~/Prints/" + FileName)));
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
            File.Delete(Server.MapPath("~/Prints/" + FileName));
        }

        private void SendHtmlFormattedEmailSendEmailGMApproved_upper_15jt(string recepientEmail, string subject, string body)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Attachment_PurchaseOrderGMApproved";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Parameters.AddWithValue("@po_number", lbPONumberBreadcrumb.Text);

            sqlcomm.Connection = Con;
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ApprovalPurchaseOreder.ProcessingMode = ProcessingMode.Local;
            ApprovalPurchaseOreder.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormPurchaseOrderGMApproved.rdlc");
            ApprovalPurchaseOreder.LocalReport.DataSources.Clear();
            ApprovalPurchaseOreder.LocalReport.DataSources.Add(new ReportDataSource("DataSetFormPurchaseOrderGMApproved", dtb));
            ApprovalPurchaseOreder.LocalReport.Refresh();

            string FileName = "Purchase Order - " + lbPONumberBreadcrumb.Text + ".pdf";
            string extension;
            string encoding;
            string mimeType;
            string[] streams;
            Warning[] warnings;
            Byte[] mybytes = ApprovalPurchaseOreder.LocalReport.Render("PDF", null,
                          out extension, out encoding,
                          out mimeType, out streams, out warnings);
            using (FileStream fs = File.Create(Server.MapPath("~/Prints/" + FileName)))
            {
                fs.Write(mybytes, 0, mybytes.Length);
            }
            using (MailMessage mm = new MailMessage(_SMTPHost, "widhi.kusuma@id.yusen-logistics.com"/*"yosette.verdooren@id.yusen-logistics.com"*/))
            {
                //mm.CC.Add(new MailAddress("sardi.evelina@id.yusen-logistics.com"));
                //mm.CC.Add(new MailAddress("anita.dewi@id.yusen-logistics.com"));
                //mm.CC.Add(new MailAddress("dudi.setiadi@id.yusen-logistics.com"));
                //mm.CC.Add(new MailAddress("ylid.ml.it@id.yusen-logistics.com"));
                mm.Subject = "PURCHASE ORDER FORM : " + lbPONumberBreadcrumb.Text;
                mm.Attachments.Add(new Attachment(Server.MapPath("~/Prints/" + FileName)));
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
            File.Delete(Server.MapPath("~/Prints/" + FileName));
        }

        private void SendHtmlFormattedEmailSendEmailBODApproved_upper_15jt(string recepientEmail, string subject, string body)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Attachment_PurchaseOrderBODApproved";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Parameters.AddWithValue("@po_number", lbPONumberBreadcrumb.Text);

            sqlcomm.Connection = Con;
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ApprovalPurchaseOreder.ProcessingMode = ProcessingMode.Local;
            ApprovalPurchaseOreder.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormPurchaseOrderBODApproved.rdlc");
            ApprovalPurchaseOreder.LocalReport.DataSources.Clear();
            ApprovalPurchaseOreder.LocalReport.DataSources.Add(new ReportDataSource("DataSetFormPurchaseOrderBODApproved", dtb));
            ApprovalPurchaseOreder.LocalReport.Refresh();

            string FileName = "Purchase Order - " + lbPONumberBreadcrumb.Text + ".pdf";
            string extension;
            string encoding;
            string mimeType;
            string[] streams;
            Warning[] warnings;
            Byte[] mybytes = ApprovalPurchaseOreder.LocalReport.Render("PDF", null,
                          out extension, out encoding,
                          out mimeType, out streams, out warnings);
            using (FileStream fs = File.Create(Server.MapPath("~/Prints/" + FileName)))
            {
                fs.Write(mybytes, 0, mybytes.Length);
            }
            using (MailMessage mm = new MailMessage(_SMTPHost, "widhi.kusuma@id.yusen-logistics.com"/*"sardi.evelina@id.yusen-logistics.com"*/))
            {
                //mm.CC.Add(new MailAddress("anita.dewi@id.yusen-logistics.com"));
                //mm.CC.Add(new MailAddress("dudi.setiadi@id.yusen-logistics.com"));
                //mm.CC.Add(new MailAddress("yosette.verdooren@id.yusen-logistics.com"));
                //mm.CC.Add(new MailAddress("ylid.ml.it@id.yusen-logistics.com"));
                mm.Subject = "PURCHASE ORDER FORM : " + lbPONumberBreadcrumb.Text;
                mm.Attachments.Add(new Attachment(Server.MapPath("~/Prints/" + FileName)));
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
            File.Delete(Server.MapPath("~/Prints/" + FileName));
        }

        protected void SendEmailToManagerApproved_under_1jt()
        {
            string body = this.PopulateBodySendEmailFullApprove
            (lbPONumberBreadcrumb.Text, lbIssuedDate.Text, lbRequester.Text, Session["POCreated"].ToString(), "Manager " + ddlApproval.SelectedItem.Text.ToString(), ddlApproval.SelectedItem.Text.ToString());
            this.SendHtmlFormattedEmailSendEmailManagerApproved_under_1jt("widhitech@gmail.com", "New article published!", body);
        }

        protected void SendEmailToManagerApproved_beetwen_1jt_15jt()
        {
            string body = this.PopulateBodySendEmailManagerApproved
            ("DAMAYANTI ANITA DEWI S.H. M.PSI", lbPONumberBreadcrumb.Text, lbIssuedDate.Text, lbRequester.Text, Session["POCreated"].ToString(), "Manager " + ddlApproval.SelectedItem.Text.ToString());
            this.SendHtmlFormattedEmailSendEmailManagerApproved_beetwen_1jt_15jt("widhitech@gmail.com", "New article published!", body);
        }

        protected void SendEmailToManagerApproved_upper_15jt()
        {
            string body = this.PopulateBodySendEmailManagerApproved
            ("DAMAYANTI ANITA DEWI S.H. M.PSI", lbPONumberBreadcrumb.Text, lbIssuedDate.Text, lbRequester.Text, Session["POCreated"].ToString(), "Manager " + ddlApproval.SelectedItem.Text.ToString());
            this.SendHtmlFormattedEmailSendEmailManagerApproved_upper_15jt("widhitech@gmail.com", "New article published!", body);
        }

        protected void SendEmailToGMApproved_beetwen_1jt_15jt()
        {
            string body = this.PopulateBodySendEmailFullApprove
            (lbPONumberBreadcrumb.Text, lbIssuedDate.Text, lbRequester.Text, Session["POCreated"].ToString(), "GM " + ddlApproval.SelectedItem.Text.ToString(), ddlApproval.SelectedItem.Text.ToString());
            this.SendHtmlFormattedEmailSendEmailGMApproved_beetwen_1jt_15jt("widhitech@gmail.com", "New article published!", body);
        }

        protected void SendEmailToGMApproved_upper_15jt()
        {
            string body = this.PopulateBodySendEmailGMApproved
            ("YOSETTE VERDOOREN", lbPONumberBreadcrumb.Text, lbIssuedDate.Text, lbRequester.Text, Session["POCreated"].ToString(), "GM " + ddlApproval.SelectedItem.Text.ToString());
            this.SendHtmlFormattedEmailSendEmailGMApproved_upper_15jt("widhitech@gmail.com", "New article published!", body);
        }

        protected void SendEmailToBODApproved_upper_15jt()
        {
            string body = this.PopulateBodySendEmailFullApprove
            (lbPONumberBreadcrumb.Text, lbIssuedDate.Text, lbRequester.Text, Session["POCreated"].ToString(), "BOD " + ddlApproval.SelectedItem.Text.ToString(), ddlApproval.SelectedItem.Text.ToString());
            this.SendHtmlFormattedEmailSendEmailBODApproved_upper_15jt("widhitech@gmail.com", "New article published!", body);
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            Int32 grandtotal;
            grandtotal = Convert.ToInt32(hlbGrandTotal.Value);
            if (ddlApproval.SelectedItem.Text.ToString() == "Select Approval" || txtApprovalDate.Value == "")
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "CheckApproval();", true);
            }
            else
            {
                if (Session["nik"].ToString() == "880123")
                {
                    if (grandtotal < 1000000)
                    {
                        GetKodeApproval();
                        string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                        SqlConnection Con = new SqlConnection(path);
                        Con.Open();
                        SqlCommand sqlcomm = new SqlCommand();
                        sqlcomm.CommandText = "sp_IT_STOCK_PurchaseOrder";
                        sqlcomm.CommandType = CommandType.StoredProcedure;
                        sqlcomm.Connection = Con;
                        sqlcomm.Parameters.AddWithValue("@StatementType", "Approval_Save");
                        sqlcomm.Parameters.AddWithValue("@id_approval", Convert.ToInt32(hlbID.Value == "" ? "0" : hlbID.Value));
                        sqlcomm.Parameters.AddWithValue("@kode_approve", hlbKodeApproval.Value.Trim());
                        sqlcomm.Parameters.AddWithValue("@po_number", lbPONumberBreadcrumb.Text.Trim());
                        sqlcomm.Parameters.AddWithValue("@approve_status", "Manager " + ddlApproval.SelectedItem.Text.ToString());
                        sqlcomm.Parameters.AddWithValue("@approve_date", txtApprovalDate.Value.Trim());
                        sqlcomm.Parameters.AddWithValue("@nik_approver", Session["nik"].ToString());
                        sqlcomm.Parameters.AddWithValue("@level_approver", "Manager Approval");

                        sqlcomm.ExecuteNonQuery();

                        if (ddlApproval.SelectedItem.Text.ToString() == "Reject" || ddlApproval.SelectedItem.Text.ToString() == "Cancel")
                        {
                            SendEmailToManagerApproved_under_1jt();
                            Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncReject();", true);
                        }
                        else
                        {
                            SendEmailToManagerApproved_under_1jt();
                            Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
                        }
                    }
                    else if (grandtotal > 1000000 && grandtotal < 15000000)
                    {
                        GetKodeApproval();
                        string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                        SqlConnection Con = new SqlConnection(path);
                        Con.Open();
                        SqlCommand sqlcomm = new SqlCommand();
                        sqlcomm.CommandText = "sp_IT_STOCK_PurchaseOrder";
                        sqlcomm.CommandType = CommandType.StoredProcedure;
                        sqlcomm.Connection = Con;
                        sqlcomm.Parameters.AddWithValue("@StatementType", "Approval_Save");
                        sqlcomm.Parameters.AddWithValue("@id_approval", Convert.ToInt32(hlbID.Value == "" ? "0" : hlbID.Value));
                        sqlcomm.Parameters.AddWithValue("@kode_approve", hlbKodeApproval.Value.Trim());
                        sqlcomm.Parameters.AddWithValue("@po_number", lbPONumberBreadcrumb.Text.Trim());
                        sqlcomm.Parameters.AddWithValue("@approve_status", "Manager " + ddlApproval.SelectedItem.Text.ToString());
                        sqlcomm.Parameters.AddWithValue("@approve_date", txtApprovalDate.Value.Trim());
                        sqlcomm.Parameters.AddWithValue("@nik_approver", Session["nik"].ToString());
                        sqlcomm.Parameters.AddWithValue("@level_approver", "Manager Approval");

                        sqlcomm.ExecuteNonQuery();

                        if (ddlApproval.SelectedItem.Text.ToString() == "Reject" || ddlApproval.SelectedItem.Text.ToString() == "Cancel")
                        {
                            SendEmailToManagerApproved_under_1jt();
                            Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncReject();", true);
                        }
                        else
                        {
                            SendEmailToManagerApproved_beetwen_1jt_15jt();
                            Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
                        }
                    }
                    else if (grandtotal > 15000000)
                    {
                        GetKodeApproval();
                        string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                        SqlConnection Con = new SqlConnection(path);
                        Con.Open();
                        SqlCommand sqlcomm = new SqlCommand();
                        sqlcomm.CommandText = "sp_IT_STOCK_PurchaseOrder";
                        sqlcomm.CommandType = CommandType.StoredProcedure;
                        sqlcomm.Connection = Con;
                        sqlcomm.Parameters.AddWithValue("@StatementType", "Approval_Save");
                        sqlcomm.Parameters.AddWithValue("@id_approval", Convert.ToInt32(hlbID.Value == "" ? "0" : hlbID.Value));
                        sqlcomm.Parameters.AddWithValue("@kode_approve", hlbKodeApproval.Value.Trim());
                        sqlcomm.Parameters.AddWithValue("@po_number", lbPONumberBreadcrumb.Text.Trim());
                        sqlcomm.Parameters.AddWithValue("@approve_status", "Manager " + ddlApproval.SelectedItem.Text.ToString());
                        sqlcomm.Parameters.AddWithValue("@approve_date", txtApprovalDate.Value.Trim());
                        sqlcomm.Parameters.AddWithValue("@nik_approver", Session["nik"].ToString());
                        sqlcomm.Parameters.AddWithValue("@level_approver", "Manager Approval");

                        sqlcomm.ExecuteNonQuery();

                        if (ddlApproval.SelectedItem.Text.ToString() == "Reject" || ddlApproval.SelectedItem.Text.ToString() == "Cancel")
                        {
                            SendEmailToManagerApproved_under_1jt();
                            Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncReject();", true);
                        }
                        else
                        {
                            SendEmailToManagerApproved_upper_15jt();
                            Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
                        }
                    }
                    

                }
                else if (Session["nik"].ToString() == "890556")
                {
                    if (grandtotal > 1000000 && grandtotal < 15000000)
                    {
                        GetKodeApproval();
                        string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                        SqlConnection Con = new SqlConnection(path);
                        Con.Open();
                        SqlCommand sqlcomm = new SqlCommand();
                        sqlcomm.CommandText = "sp_IT_STOCK_PurchaseOrder";
                        sqlcomm.CommandType = CommandType.StoredProcedure;
                        sqlcomm.Connection = Con;
                        sqlcomm.Parameters.AddWithValue("@StatementType", "Approval_Save");
                        sqlcomm.Parameters.AddWithValue("@id_approval", Convert.ToInt32(hlbID.Value == "" ? "0" : hlbID.Value));
                        sqlcomm.Parameters.AddWithValue("@kode_approve", hlbKodeApproval.Value.Trim());
                        sqlcomm.Parameters.AddWithValue("@po_number", lbPONumberBreadcrumb.Text.Trim());
                        sqlcomm.Parameters.AddWithValue("@approve_status", "GM " + ddlApproval.SelectedItem.Text.ToString());
                        sqlcomm.Parameters.AddWithValue("@approve_date", txtApprovalDate.Value.Trim());
                        sqlcomm.Parameters.AddWithValue("@nik_approver", Session["nik"].ToString());
                        sqlcomm.Parameters.AddWithValue("@level_approver", "GM Approval");

                        sqlcomm.ExecuteNonQuery();

                        if (ddlApproval.SelectedItem.Text.ToString() == "Reject" || ddlApproval.SelectedItem.Text.ToString() == "Cancel")
                        {
                            SendEmailToGMApproved_beetwen_1jt_15jt();
                            Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncReject();", true);
                        }
                        else
                        {
                            SendEmailToGMApproved_beetwen_1jt_15jt();
                            Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
                        }
                    }
                    else if (grandtotal > 15000000)
                    {
                        GetKodeApproval();
                        string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                        SqlConnection Con = new SqlConnection(path);
                        Con.Open();
                        SqlCommand sqlcomm = new SqlCommand();
                        sqlcomm.CommandText = "sp_IT_STOCK_PurchaseOrder";
                        sqlcomm.CommandType = CommandType.StoredProcedure;
                        sqlcomm.Connection = Con;
                        sqlcomm.Parameters.AddWithValue("@StatementType", "Approval_Save");
                        sqlcomm.Parameters.AddWithValue("@id_approval", Convert.ToInt32(hlbID.Value == "" ? "0" : hlbID.Value));
                        sqlcomm.Parameters.AddWithValue("@kode_approve", hlbKodeApproval.Value.Trim());
                        sqlcomm.Parameters.AddWithValue("@po_number", lbPONumberBreadcrumb.Text.Trim());
                        sqlcomm.Parameters.AddWithValue("@approve_status", "GM " + ddlApproval.SelectedItem.Text.ToString());
                        sqlcomm.Parameters.AddWithValue("@approve_date", txtApprovalDate.Value.Trim());
                        sqlcomm.Parameters.AddWithValue("@nik_approver", Session["nik"].ToString());
                        sqlcomm.Parameters.AddWithValue("@level_approver", "GM Approval");

                        sqlcomm.ExecuteNonQuery();

                        if (ddlApproval.SelectedItem.Text.ToString() == "Reject" || ddlApproval.SelectedItem.Text.ToString() == "Cancel")
                        {
                            SendEmailToGMApproved_beetwen_1jt_15jt();
                            Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncReject();", true);
                        }
                        else
                        {
                            SendEmailToGMApproved_upper_15jt();
                            Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
                        }
                    }
                }
                else if (Session["nik"].ToString() == "880713")
                {
                    GetKodeApproval();
                    string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                    SqlConnection Con = new SqlConnection(path);
                    Con.Open();
                    SqlCommand sqlcomm = new SqlCommand();
                    sqlcomm.CommandText = "sp_IT_STOCK_PurchaseOrder";
                    sqlcomm.CommandType = CommandType.StoredProcedure;
                    sqlcomm.Connection = Con;
                    sqlcomm.Parameters.AddWithValue("@StatementType", "Approval_Save");
                    sqlcomm.Parameters.AddWithValue("@id_approval", Convert.ToInt32(hlbID.Value == "" ? "0" : hlbID.Value));
                    sqlcomm.Parameters.AddWithValue("@kode_approve", hlbKodeApproval.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@po_number", lbPONumberBreadcrumb.Text.Trim());
                    sqlcomm.Parameters.AddWithValue("@approve_status", "BOD " + ddlApproval.SelectedItem.Text.ToString());
                    sqlcomm.Parameters.AddWithValue("@approve_date", txtApprovalDate.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@nik_approver", Session["nik"].ToString());
                    sqlcomm.Parameters.AddWithValue("@level_approver", "BOD Approval");

                    sqlcomm.ExecuteNonQuery();

                    if (ddlApproval.SelectedItem.Text.ToString() == "Reject" || ddlApproval.SelectedItem.Text.ToString() == "Cancel")
                    {
                        SendEmailToBODApproved_upper_15jt();
                        Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncReject();", true);
                    }
                    else
                    {
                        SendEmailToBODApproved_upper_15jt();
                        Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
                    }
                }

            }
        }

        protected void TableItemPO_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableItemPO_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }

        protected void TableItemPO_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void btnViewForm_Click(object sender, EventArgs e)
        {
            if (Session["nik"].ToString() == "880123")
            {
                string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                SqlConnection Con = new SqlConnection(path);
                Con.Open();
                SqlCommand sqlcomm = new SqlCommand();
                sqlcomm.CommandText = "sp_IT_STOCK_Attachment_PurchaseOrederCreated";
                sqlcomm.CommandType = CommandType.StoredProcedure;
                sqlcomm.Parameters.AddWithValue("@po_number", lbPONumberBreadcrumb.Text);

                sqlcomm.Connection = Con;
                DataTable dtb = new DataTable();
                SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

                sda.Fill(dtb);
                ApprovalPurchaseOreder.ProcessingMode = ProcessingMode.Local;
                ApprovalPurchaseOreder.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormPurchaseOrderCreated.rdlc");
                ApprovalPurchaseOreder.LocalReport.DataSources.Clear();
                ApprovalPurchaseOreder.LocalReport.DataSources.Add(new ReportDataSource("DataSetFormPurchaseOrderCreated", dtb));
                ApprovalPurchaseOreder.LocalReport.Refresh();

                string FileName = "Purchase Order - " + lbPONumberBreadcrumb.Text + ".pdf";
                string extension;
                string encoding;
                string mimeType;
                string[] streams;
                Warning[] warnings;
                Byte[] mybytes = ApprovalPurchaseOreder.LocalReport.Render("PDF", null,
                                out extension, out encoding,
                                out mimeType, out streams, out warnings);
                Response.Buffer = true;
                Response.Clear();
                Response.ContentType = mimeType;
                Response.AddHeader("content-disposition", "attachment; filename=" + FileName);
                Response.BinaryWrite(mybytes); // create the file
                Response.Flush();
            }
            else if (Session["nik"].ToString() == "890556")
            {
                string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                SqlConnection Con = new SqlConnection(path);
                Con.Open();
                SqlCommand sqlcomm = new SqlCommand();
                sqlcomm.CommandText = "sp_IT_STOCK_Attachment_PurchaseOrderManagerApproved";
                sqlcomm.CommandType = CommandType.StoredProcedure;
                sqlcomm.Parameters.AddWithValue("@po_number", lbPONumberBreadcrumb.Text);

                sqlcomm.Connection = Con;
                DataTable dtb = new DataTable();
                SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

                sda.Fill(dtb);
                ApprovalPurchaseOreder.ProcessingMode = ProcessingMode.Local;
                ApprovalPurchaseOreder.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormPurchaseOrderManagerApproved.rdlc");
                ApprovalPurchaseOreder.LocalReport.DataSources.Clear();
                ApprovalPurchaseOreder.LocalReport.DataSources.Add(new ReportDataSource("DataSetFormPurchaseOrderManagerApproved", dtb));
                ApprovalPurchaseOreder.LocalReport.Refresh();

                string FileName = "Purchase Order - " + lbPONumberBreadcrumb.Text + ".pdf";
                string extension;
                string encoding;
                string mimeType;
                string[] streams;
                Warning[] warnings;
                Byte[] mybytes = ApprovalPurchaseOreder.LocalReport.Render("PDF", null,
                                out extension, out encoding,
                                out mimeType, out streams, out warnings);
                Response.Buffer = true;
                Response.Clear();
                Response.ContentType = mimeType;
                Response.AddHeader("content-disposition", "attachment; filename=" + FileName);
                Response.BinaryWrite(mybytes); // create the file
                Response.Flush();
            }
            else if (Session["nik"].ToString() == "880713")
            {
                string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                SqlConnection Con = new SqlConnection(path);
                Con.Open();
                SqlCommand sqlcomm = new SqlCommand();
                sqlcomm.CommandText = "sp_IT_STOCK_Attachment_PurchaseOrderGMApproved";
                sqlcomm.CommandType = CommandType.StoredProcedure;
                sqlcomm.Parameters.AddWithValue("@po_number", lbPONumberBreadcrumb.Text);

                sqlcomm.Connection = Con;
                DataTable dtb = new DataTable();
                SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

                sda.Fill(dtb);
                ApprovalPurchaseOreder.ProcessingMode = ProcessingMode.Local;
                ApprovalPurchaseOreder.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormPurchaseOrderGMApproved.rdlc");
                ApprovalPurchaseOreder.LocalReport.DataSources.Clear();
                ApprovalPurchaseOreder.LocalReport.DataSources.Add(new ReportDataSource("DataSetFormPurchaseOrderGMApproved", dtb));
                ApprovalPurchaseOreder.LocalReport.Refresh();

                string FileName = "Purchase Order - " + lbPONumberBreadcrumb.Text + ".pdf";
                string extension;
                string encoding;
                string mimeType;
                string[] streams;
                Warning[] warnings;
                Byte[] mybytes = ApprovalPurchaseOreder.LocalReport.Render("PDF", null,
                                out extension, out encoding,
                                out mimeType, out streams, out warnings);
                Response.Buffer = true;
                Response.Clear();
                Response.ContentType = mimeType;
                Response.AddHeader("content-disposition", "attachment; filename=" + FileName);
                Response.BinaryWrite(mybytes); // create the file
                Response.Flush();
            }
        }

        protected void ddlApproval_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}