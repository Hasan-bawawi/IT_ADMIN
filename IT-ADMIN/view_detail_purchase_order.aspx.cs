using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace IT_ADMIN
{
    public partial class view_detail_purchase_order : System.Web.UI.Page
    {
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
            lbRequester.Text = Session["Requester"].ToString() + " (" + Session["Dept"].ToString() + ")";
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

            if (grandtotal < 1000000)
            {
                if (Session["approve_status"].ToString()=="PO Created")
                {
                    divUnder_1jt_po_created.Visible = true;
                    divUnder_1jt_manager_approved.Visible = false;

                    divBeetwen_1jt_15jt_po_created.Visible = false;
                    divBeetwen_1jt_15jt_manager_approved.Visible = false;
                    divBeetwen_1jt_15jt_gm_approved.Visible = false;

                    divUpper_15jt_po_created.Visible = false;
                    divUpper_15jt_manager_approved.Visible = false;
                    divUpper_15jt_gm_approved.Visible = false;
                    divUpper_15jt_bod_approved.Visible = false;
                }
                else if (Session["approve_status"].ToString() == "Manager Approved")
                {
                    divUnder_1jt_manager_approved.Visible = true;
                    divUnder_1jt_po_created.Visible = false;

                    divBeetwen_1jt_15jt_po_created.Visible = false;
                    divBeetwen_1jt_15jt_manager_approved.Visible = false;
                    divBeetwen_1jt_15jt_gm_approved.Visible = false;

                    divUpper_15jt_po_created.Visible = false;
                    divUpper_15jt_manager_approved.Visible = false;
                    divUpper_15jt_gm_approved.Visible = false;
                    divUpper_15jt_bod_approved.Visible = false;
                }
                else
                {
                    divUnder_1jt_po_created.Visible = false;
                    divUnder_1jt_manager_approved.Visible = false;

                    divBeetwen_1jt_15jt_po_created.Visible = false;
                    divBeetwen_1jt_15jt_manager_approved.Visible = false;
                    divBeetwen_1jt_15jt_gm_approved.Visible = false;

                    divUpper_15jt_po_created.Visible = false;
                    divUpper_15jt_manager_approved.Visible = false;
                    divUpper_15jt_gm_approved.Visible = false;
                    divUpper_15jt_bod_approved.Visible = false;
                }
            }
            else if (grandtotal > 1000000 && grandtotal < 15000000)
            {
                if (Session["approve_status"].ToString() == "PO Created")
                {
                    divBeetwen_1jt_15jt_po_created.Visible = true;
                    divBeetwen_1jt_15jt_manager_approved.Visible = false;
                    divBeetwen_1jt_15jt_gm_approved.Visible = false;

                    divUnder_1jt_po_created.Visible = false;
                    divUnder_1jt_manager_approved.Visible = false;

                    divUpper_15jt_po_created.Visible = false;
                    divUpper_15jt_manager_approved.Visible = false;
                    divUpper_15jt_gm_approved.Visible = false;
                    divUpper_15jt_bod_approved.Visible = false;
                }
                else if (Session["approve_status"].ToString() == "Manager Approved")
                {
                    divBeetwen_1jt_15jt_po_created.Visible = false;
                    divBeetwen_1jt_15jt_manager_approved.Visible = true;
                    divBeetwen_1jt_15jt_gm_approved.Visible = false;

                    divUnder_1jt_manager_approved.Visible = false;
                    divUnder_1jt_po_created.Visible = false;

                    divUpper_15jt_po_created.Visible = false;
                    divUpper_15jt_manager_approved.Visible = false;
                    divUpper_15jt_gm_approved.Visible = false;
                    divUpper_15jt_bod_approved.Visible = false;
                }
                else if (Session["approve_status"].ToString() == "GM Approved")
                {
                    divBeetwen_1jt_15jt_po_created.Visible = false;
                    divBeetwen_1jt_15jt_manager_approved.Visible = false;
                    divBeetwen_1jt_15jt_gm_approved.Visible = true;

                    divUnder_1jt_manager_approved.Visible = false;
                    divUnder_1jt_po_created.Visible = false;

                    divUpper_15jt_po_created.Visible = false;
                    divUpper_15jt_manager_approved.Visible = false;
                    divUpper_15jt_gm_approved.Visible = false;
                    divUpper_15jt_bod_approved.Visible = false;
                }
                else
                {
                    divUnder_1jt_po_created.Visible = false;
                    divUnder_1jt_manager_approved.Visible = false;

                    divBeetwen_1jt_15jt_po_created.Visible = false;
                    divBeetwen_1jt_15jt_manager_approved.Visible = false;
                    divBeetwen_1jt_15jt_gm_approved.Visible = false;

                    divUpper_15jt_po_created.Visible = false;
                    divUpper_15jt_manager_approved.Visible = false;
                    divUpper_15jt_gm_approved.Visible = false;
                    divUpper_15jt_bod_approved.Visible = false;
                }
            }
            else if (grandtotal > 15000000)
            {
                if (Session["approve_status"].ToString() == "PO Created")
                {
                    divUpper_15jt_po_created.Visible = true;
                    divUpper_15jt_manager_approved.Visible = false;
                    divUpper_15jt_gm_approved.Visible = false;
                    divUpper_15jt_bod_approved.Visible = false;

                    divBeetwen_1jt_15jt_po_created.Visible = false;
                    divBeetwen_1jt_15jt_manager_approved.Visible = false;
                    divBeetwen_1jt_15jt_gm_approved.Visible = false;

                    divUnder_1jt_po_created.Visible = false;
                    divUnder_1jt_manager_approved.Visible = false;
                }
                else if (Session["approve_status"].ToString() == "Manager Approved")
                {
                    divUpper_15jt_po_created.Visible = false;
                    divUpper_15jt_manager_approved.Visible = true;
                    divUpper_15jt_gm_approved.Visible = false;
                    divUpper_15jt_bod_approved.Visible = false;

                    divBeetwen_1jt_15jt_po_created.Visible = false;
                    divBeetwen_1jt_15jt_manager_approved.Visible = false;
                    divBeetwen_1jt_15jt_gm_approved.Visible = false;

                    divUnder_1jt_manager_approved.Visible = false;
                    divUnder_1jt_po_created.Visible = false;
                }
                else if (Session["approve_status"].ToString() == "GM Approved")
                {
                    divUpper_15jt_po_created.Visible = false;
                    divUpper_15jt_manager_approved.Visible = false;
                    divUpper_15jt_gm_approved.Visible = true;
                    divUpper_15jt_bod_approved.Visible = false;

                    divBeetwen_1jt_15jt_po_created.Visible = false;
                    divBeetwen_1jt_15jt_manager_approved.Visible = false;
                    divBeetwen_1jt_15jt_gm_approved.Visible = false;

                    divUnder_1jt_manager_approved.Visible = false;
                    divUnder_1jt_po_created.Visible = false;
                }
                else if (Session["approve_status"].ToString() == "BOD Approved")
                {
                    divUpper_15jt_po_created.Visible = false;
                    divUpper_15jt_manager_approved.Visible = false;
                    divUpper_15jt_gm_approved.Visible = false;
                    divUpper_15jt_bod_approved.Visible = true;

                    divBeetwen_1jt_15jt_po_created.Visible = false;
                    divBeetwen_1jt_15jt_manager_approved.Visible = false;
                    divBeetwen_1jt_15jt_gm_approved.Visible = false;

                    divUnder_1jt_manager_approved.Visible = false;
                    divUnder_1jt_po_created.Visible = false;
                }
                else
                {
                    divUnder_1jt_po_created.Visible = false;
                    divUnder_1jt_manager_approved.Visible = false;

                    divBeetwen_1jt_15jt_po_created.Visible = false;
                    divBeetwen_1jt_15jt_manager_approved.Visible = false;
                    divBeetwen_1jt_15jt_gm_approved.Visible = false;

                    divUpper_15jt_po_created.Visible = false;
                    divUpper_15jt_manager_approved.Visible = false;
                    divUpper_15jt_gm_approved.Visible = false;
                    divUpper_15jt_bod_approved.Visible = false;
                }
            }
            else
            {
                divUnder_1jt_po_created.Visible = false;
                divUnder_1jt_manager_approved.Visible = false;

                divBeetwen_1jt_15jt_po_created.Visible = false;
                divBeetwen_1jt_15jt_manager_approved.Visible = false;
                divBeetwen_1jt_15jt_gm_approved.Visible = false;

                divUpper_15jt_po_created.Visible = false;
                divUpper_15jt_manager_approved.Visible = false;
                divUpper_15jt_gm_approved.Visible = false;
                divUpper_15jt_bod_approved.Visible = false;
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
            Int32 grandtotal;
            grandtotal = Convert.ToInt32(hlbGrandTotal.Value);

            if (grandtotal < 1000000)
            {
                if (Session["approve_status"].ToString() == "PO Created")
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
                    FormPurchaseOrder.ProcessingMode = ProcessingMode.Local;
                    FormPurchaseOrder.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormPurchaseOrderCreated.rdlc");
                    FormPurchaseOrder.LocalReport.DataSources.Clear();
                    FormPurchaseOrder.LocalReport.DataSources.Add(new ReportDataSource("DataSetFormPurchaseOrderCreated", dtb));
                    FormPurchaseOrder.LocalReport.Refresh();

                    string FileName = "Purchase Order - " + lbPONumberBreadcrumb.Text + ".pdf";
                    string extension;
                    string encoding;
                    string mimeType;
                    string[] streams;
                    Warning[] warnings;
                    Byte[] mybytes = FormPurchaseOrder.LocalReport.Render("PDF", null,
                                    out extension, out encoding,
                                    out mimeType, out streams, out warnings);
                    Response.Buffer = true;
                    Response.Clear();
                    Response.ContentType = mimeType;
                    Response.AddHeader("content-disposition", "attachment; filename=" + FileName);
                    Response.BinaryWrite(mybytes); // create the file
                    Response.Flush();
                }
                else if (Session["approve_status"].ToString() == "Manager Approved")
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
                    FormPurchaseOrder.ProcessingMode = ProcessingMode.Local;
                    FormPurchaseOrder.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormPurchaseOrderManagerApproved.rdlc");
                    FormPurchaseOrder.LocalReport.DataSources.Clear();
                    FormPurchaseOrder.LocalReport.DataSources.Add(new ReportDataSource("DataSetFormPurchaseOrderManagerApproved", dtb));
                    FormPurchaseOrder.LocalReport.Refresh();

                    string FileName = "Purchase Order - " + lbPONumberBreadcrumb.Text + ".pdf";
                    string extension;
                    string encoding;
                    string mimeType;
                    string[] streams;
                    Warning[] warnings;
                    Byte[] mybytes = FormPurchaseOrder.LocalReport.Render("PDF", null,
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
            else if (grandtotal > 1000000 && grandtotal < 15000000)
            {
                if (Session["approve_status"].ToString() == "PO Created")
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
                    FormPurchaseOrder.ProcessingMode = ProcessingMode.Local;
                    FormPurchaseOrder.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormPurchaseOrderCreated.rdlc");
                    FormPurchaseOrder.LocalReport.DataSources.Clear();
                    FormPurchaseOrder.LocalReport.DataSources.Add(new ReportDataSource("DataSetFormPurchaseOrderCreated", dtb));
                    FormPurchaseOrder.LocalReport.Refresh();

                    string FileName = "Purchase Order - " + lbPONumberBreadcrumb.Text + ".pdf";
                    string extension;
                    string encoding;
                    string mimeType;
                    string[] streams;
                    Warning[] warnings;
                    Byte[] mybytes = FormPurchaseOrder.LocalReport.Render("PDF", null,
                                    out extension, out encoding,
                                    out mimeType, out streams, out warnings);
                    Response.Buffer = true;
                    Response.Clear();
                    Response.ContentType = mimeType;
                    Response.AddHeader("content-disposition", "attachment; filename=" + FileName);
                    Response.BinaryWrite(mybytes); // create the file
                    Response.Flush();
                }
                else if (Session["approve_status"].ToString() == "Manager Approved")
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
                    FormPurchaseOrder.ProcessingMode = ProcessingMode.Local;
                    FormPurchaseOrder.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormPurchaseOrderManagerApproved.rdlc");
                    FormPurchaseOrder.LocalReport.DataSources.Clear();
                    FormPurchaseOrder.LocalReport.DataSources.Add(new ReportDataSource("DataSetFormPurchaseOrderManagerApproved", dtb));
                    FormPurchaseOrder.LocalReport.Refresh();

                    string FileName = "Purchase Order - " + lbPONumberBreadcrumb.Text + ".pdf";
                    string extension;
                    string encoding;
                    string mimeType;
                    string[] streams;
                    Warning[] warnings;
                    Byte[] mybytes = FormPurchaseOrder.LocalReport.Render("PDF", null,
                                    out extension, out encoding,
                                    out mimeType, out streams, out warnings);
                    Response.Buffer = true;
                    Response.Clear();
                    Response.ContentType = mimeType;
                    Response.AddHeader("content-disposition", "attachment; filename=" + FileName);
                    Response.BinaryWrite(mybytes); // create the file
                    Response.Flush();
                }
                else if (Session["approve_status"].ToString() == "GM Approved")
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
                    FormPurchaseOrder.ProcessingMode = ProcessingMode.Local;
                    FormPurchaseOrder.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormPurchaseOrderGMApproved.rdlc");
                    FormPurchaseOrder.LocalReport.DataSources.Clear();
                    FormPurchaseOrder.LocalReport.DataSources.Add(new ReportDataSource("DataSetFormPurchaseOrderGMApproved", dtb));
                    FormPurchaseOrder.LocalReport.Refresh();

                    string FileName = "Purchase Order - " + lbPONumberBreadcrumb.Text + ".pdf";
                    string extension;
                    string encoding;
                    string mimeType;
                    string[] streams;
                    Warning[] warnings;
                    Byte[] mybytes = FormPurchaseOrder.LocalReport.Render("PDF", null,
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
            else if (grandtotal > 15000000)
            {
                if (Session["approve_status"].ToString() == "PO Created")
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
                    FormPurchaseOrder.ProcessingMode = ProcessingMode.Local;
                    FormPurchaseOrder.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormPurchaseOrderCreated.rdlc");
                    FormPurchaseOrder.LocalReport.DataSources.Clear();
                    FormPurchaseOrder.LocalReport.DataSources.Add(new ReportDataSource("DataSetFormPurchaseOrderCreated", dtb));
                    FormPurchaseOrder.LocalReport.Refresh();

                    string FileName = "Purchase Order - " + lbPONumberBreadcrumb.Text + ".pdf";
                    string extension;
                    string encoding;
                    string mimeType;
                    string[] streams;
                    Warning[] warnings;
                    Byte[] mybytes = FormPurchaseOrder.LocalReport.Render("PDF", null,
                                    out extension, out encoding,
                                    out mimeType, out streams, out warnings);
                    Response.Buffer = true;
                    Response.Clear();
                    Response.ContentType = mimeType;
                    Response.AddHeader("content-disposition", "attachment; filename=" + FileName);
                    Response.BinaryWrite(mybytes); // create the file
                    Response.Flush();
                }
                else if (Session["approve_status"].ToString() == "Manager Approved")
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
                    FormPurchaseOrder.ProcessingMode = ProcessingMode.Local;
                    FormPurchaseOrder.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormPurchaseOrderManagerApproved.rdlc");
                    FormPurchaseOrder.LocalReport.DataSources.Clear();
                    FormPurchaseOrder.LocalReport.DataSources.Add(new ReportDataSource("DataSetFormPurchaseOrderManagerApproved", dtb));
                    FormPurchaseOrder.LocalReport.Refresh();

                    string FileName = "Purchase Order - " + lbPONumberBreadcrumb.Text + ".pdf";
                    string extension;
                    string encoding;
                    string mimeType;
                    string[] streams;
                    Warning[] warnings;
                    Byte[] mybytes = FormPurchaseOrder.LocalReport.Render("PDF", null,
                                    out extension, out encoding,
                                    out mimeType, out streams, out warnings);
                    Response.Buffer = true;
                    Response.Clear();
                    Response.ContentType = mimeType;
                    Response.AddHeader("content-disposition", "attachment; filename=" + FileName);
                    Response.BinaryWrite(mybytes); // create the file
                    Response.Flush();
                }
                else if (Session["approve_status"].ToString() == "GM Approved")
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
                    FormPurchaseOrder.ProcessingMode = ProcessingMode.Local;
                    FormPurchaseOrder.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormPurchaseOrderGMApproved.rdlc");
                    FormPurchaseOrder.LocalReport.DataSources.Clear();
                    FormPurchaseOrder.LocalReport.DataSources.Add(new ReportDataSource("DataSetFormPurchaseOrderGMApproved", dtb));
                    FormPurchaseOrder.LocalReport.Refresh();

                    string FileName = "Purchase Order - " + lbPONumberBreadcrumb.Text + ".pdf";
                    string extension;
                    string encoding;
                    string mimeType;
                    string[] streams;
                    Warning[] warnings;
                    Byte[] mybytes = FormPurchaseOrder.LocalReport.Render("PDF", null,
                                    out extension, out encoding,
                                    out mimeType, out streams, out warnings);
                    Response.Buffer = true;
                    Response.Clear();
                    Response.ContentType = mimeType;
                    Response.AddHeader("content-disposition", "attachment; filename=" + FileName);
                    Response.BinaryWrite(mybytes); // create the file
                    Response.Flush();
                }
                else if (Session["approve_status"].ToString() == "BOD Approved")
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
                    FormPurchaseOrder.ProcessingMode = ProcessingMode.Local;
                    FormPurchaseOrder.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormPurchaseOrderBODApproved.rdlc");
                    FormPurchaseOrder.LocalReport.DataSources.Clear();
                    FormPurchaseOrder.LocalReport.DataSources.Add(new ReportDataSource("DataSetFormPurchaseOrderBODApproved", dtb));
                    FormPurchaseOrder.LocalReport.Refresh();

                    string FileName = "Purchase Order - " + lbPONumberBreadcrumb.Text + ".pdf";
                    string extension;
                    string encoding;
                    string mimeType;
                    string[] streams;
                    Warning[] warnings;
                    Byte[] mybytes = FormPurchaseOrder.LocalReport.Render("PDF", null,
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
        }
    }
}