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
    public partial class create_purchase_order_standart : System.Web.UI.Page
    {
        string _SMTPPassword = WebConfigurationManager.AppSettings["SMTPPassword"];
        string _SMTPHost = WebConfigurationManager.AppSettings["SMTPHost"];
        string _SMTPCredential = WebConfigurationManager.AppSettings["SMTPCredential"];
        int _SMTPPort = Convert.ToInt16(WebConfigurationManager.AppSettings["SMTPPort"]);
        string _SMTPServer = WebConfigurationManager.AppSettings["SMTPServer"];

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                GridTemporary();
                GetVendors();
                GetSection();
            }
            
            int a;
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            string query = "select Max(Cast(number as Int)) from MasterPurchaseOrder";
            SqlCommand cmd = new SqlCommand(query, Con);
            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                string val = dr[0].ToString();
                var year = DateTime.Now.Year;
                if (val == "")
                {
                    txtPONumber.Value = "YLID-PO-" + year + "-01";
                }
                else
                {
                    a = Convert.ToInt32(dr[0].ToString());
                    a = a + 1;
                    txtPONumber.Value = "YLID-PO-" + year + "-0" + a.ToString();
                }
            }
        }

        protected void GetDetailVendor()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Vendor";
            sqlcomm.CommandType = CommandType.StoredProcedure;

            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewDetailVendors");
            sqlcomm.Parameters.AddWithValue("@id", ddlVendor.SelectedValue);

            SqlDataReader dr = null;
            dr = sqlcomm.ExecuteReader();

            if (dr.Read())
            {
                Session.Add("id", (Guid)dr["id"]);
                Session.Add("id_category", (Guid)dr["id_category"]);
                Session.Add("Category", (string)dr["Category"]);
                Session.Add("vendor_name", (string)dr["vendor_name"]);
                Session.Add("sales_pic_name", (string)dr["sales_pic_name"]);
                Session.Add("sales_phone_number", (string)dr["sales_phone_number"]);
                Session.Add("sales_email", (string)dr["sales_email"]);
                Session.Add("invoice_pic_name", (string)dr["invoice_pic_name"].ToString());
                Session.Add("invoice_phone_number", (string)dr["invoice_phone_number"].ToString());
                Session.Add("invoice_email", (string)dr["invoice_email"]);
                Session.Add("address", (string)dr["address"]);
                Session.Add("t_o_p", (string)dr["t_o_p"]);
                Session.Add("pkp_nonpkp", (string)dr["pkp_nonpkp"]);
            }
            else
            {

            }
        }

        protected void GetVendors()
        {
            ddlVendor.Items.Clear();
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);

            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Purchase";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "AddVendor");

            SqlDataReader dr;


            try
            {
                ListItem newItem = new ListItem();
                newItem.Text = "";
                newItem.Value = "00000000-0000-0000-0000-000000000000";
                ddlVendor.Items.Add(newItem);

                Con.Open();
                dr = sqlcomm.ExecuteReader();

                while (dr.Read())
                {
                    newItem = new ListItem();
                    newItem.Text = dr["vendor_name"].ToString();
                    newItem.Value = dr["id"].ToString();
                    ddlVendor.Items.Add(newItem);
                }
                dr.Close();
            }
            catch (Exception err)
            {
                string _ErrorMsg = err.Message;
            }
            finally
            {
                Con.Close();
            }
        }

        protected void GetSection()
        {
            ddlRequester.Items.Clear();
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);

            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_PurchaseOrder";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "AddSectionName");

            SqlDataReader dr;


            try
            {
                ListItem newItem = new ListItem();
                newItem.Text = "";
                newItem.Value = "00000000-0000-0000-0000-000000000000";
                ddlRequester.Items.Add(newItem);

                Con.Open();
                dr = sqlcomm.ExecuteReader();

                while (dr.Read())
                {
                    newItem = new ListItem();
                    newItem.Text = dr["section"].ToString();
                    newItem.Value = dr["id"].ToString();
                    ddlRequester.Items.Add(newItem);
                }
                dr.Close();
            }
            catch (Exception err)
            {
                string _ErrorMsg = err.Message;
            }
            finally
            {
                Con.Close();
            }
        }

        protected void GetDataItemRF()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Purchase";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewItemPurchaseNotYetPO");
            sqlcomm.Parameters.AddWithValue("@id_vendor", ddlVendor.SelectedValue);
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableRequesitionItem.DataSource = dtb;
            TableRequesitionItem.DataBind();

            TableRequesitionItem.Columns[2].Visible = false;
            //TableRequesitionItem.Columns[6].Visible = false;

            TableRequesitionItem.Columns[16].Visible = false;
            TableRequesitionItem.Columns[17].Visible = false;
            TableRequesitionItem.Columns[18].Visible = false;
            TableRequesitionItem.Columns[19].Visible = false;
            TableRequesitionItem.Columns[20].Visible = false;
            TableRequesitionItem.Columns[24].Visible = false;
            TableRequesitionItem.Columns[26].Visible = false;
            TableRequesitionItem.Columns[27].Visible = false;

            TableRequesitionItem.UseAccessibleHeader = true;
            TableRequesitionItem.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();
        }

        protected void GridTemporary()
        {
            DataTable dt = (DataTable)ViewState["GetRecords"];
            TableItemPO.DataSource = dt;
            TableItemPO.DataBind();
            //TableItemPO.Columns[9].Visible = false;
        }

        private void GetSelectedRows()
        {
            DataTable dt;
            if (ViewState["GetRecords"] != null)
                dt = (DataTable)ViewState["GetRecords"];
            else
                dt = CreateTable();
            for (int i = 0; i < TableRequesitionItem.Rows.Count; i++)
            {
                CheckBox chk = (CheckBox)TableRequesitionItem.Rows[i].Cells[0].FindControl("chkSelect");
                if (chk.Checked)
                {
                    dt = AddGridRow(TableRequesitionItem.Rows[i], dt);
                }
                else
                {
                    dt = RemoveRow(TableRequesitionItem.Rows[i], dt);
                }
            }
            ViewState["GetRecords"] = dt;
        }

        private DataTable CreateTable()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Requesition No.");
            dt.Columns.Add("kode_barang");
            dt.Columns.Add("Item");
            dt.Columns.Add("Qty");
            dt.Columns.Add("UOM");
            dt.Columns.Add("Remark");
            dt.Columns.Add("Price");
            dt.Columns.Add("Amount");

            dt.AcceptChanges();
            return dt;
        }

        private DataTable AddGridRow(GridViewRow gvRow, DataTable dt)
        {
            DataRow[] dr = dt.Select("kode_barang = '" + gvRow.Cells[6].Text + "'");
            if (dr.Length <= 0)
            {
                dt.Rows.Add();
                int rowscount = dt.Rows.Count - 1;
                dt.Rows[rowscount]["kode_barang"] = gvRow.Cells[6].Text;
                dt.Rows[rowscount]["Requesition No."] = gvRow.Cells[1].Text;
                dt.Rows[rowscount]["Item"] = gvRow.Cells[7].Text;
                dt.Rows[rowscount]["Qty"] = gvRow.Cells[10].Text;
                dt.Rows[rowscount]["UOM"] = gvRow.Cells[11].Text;
                dt.Rows[rowscount]["Remark"] = gvRow.Cells[13].Text;
                dt.Rows[rowscount]["Price"] = gvRow.Cells[22].Text;
                dt.Rows[rowscount]["Amount"] = gvRow.Cells[27].Text;
                dt.AcceptChanges();
            }
            return dt;
        }

        private DataTable RemoveRow(GridViewRow gvRow, DataTable dt)
        {
            DataRow[] dr = dt.Select("kode_barang = '" + gvRow.Cells[6].Text + "'");
            if (dr.Length > 0)
            {
                dt.Rows.Remove(dr[0]);
                dt.AcceptChanges();
            }
            return dt;
        }

        protected void ddlRequester_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void ddlVendor_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlVendor.SelectedItem.Text == "")
            {
                Response.Redirect("create_purchase_order_standart.aspx");
            }
            else
            {
                GetDetailVendor();
                if (Session["pkp_nonpkp"].ToString() == "PKP")
                {
                    txtVAT.Text = "11";
                }
                else
                {
                    txtVAT.Text = "0";
                }
                txtAddress.Value = Session["address"].ToString();
                txtPaymentTerms.Value = Session["t_o_p"].ToString() + " " + "days after invoice received";
                txtDeliveryTo.Value = "PT. Yusen Logistics Indonesia\r\nTemas Building Lantai 3A\r\nJl. Yos Sudarso Kav.33,Sunter Jaya\r\nJakarta Utara 14350, Indonesia";
            }
        }

        protected void ddlAssetStatus_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void btnAddItem_Click(object sender, EventArgs e)
        {
            if (ddlVendor.SelectedItem.Text == "")
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "SelectVendor();", true);
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlNewPO').modal();", true);
                GetDataItemRF();
            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlAddItem').modal();", true);
                GetDataItemRF();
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

        protected void btnRemove_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;
            DataTable dt = (DataTable)ViewState["GetRecords"];
            dt.Rows.RemoveAt(row.RowIndex);

            TableItemPO.DataSource = dt;
            TableItemPO.DataBind();
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlNewPO').modal();", true);

            int total = 0;
            foreach (GridViewRow grow in TableItemPO.Rows)
            {
                HtmlInputText amount = (HtmlInputText)grow.FindControl("txtAmount");
                decimal parsedValue = decimal.Parse(amount.Value, NumberStyles.Currency);
                int getAmount = Convert.ToInt32(parsedValue);
                total += getAmount;
            }

            int vat = Convert.ToInt32(txtVAT.Text.ToString());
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

        }

        protected void btnSubmitPO_Click(object sender, EventArgs e)
        {
            if (ddlVendor.SelectedItem.Text.ToString() == "")
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "SelectVendorFirst();", true);
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlNewPO').modal();", true);
            }
            else if (txtIssuedDate.Value == "")
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "SelectIssuedDate();", true);
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlNewPO').modal();", true);
            }
            else if (txtDeliveryDate.Value == "")
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "SelectDeliveryDate();", true);
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlNewPO').modal();", true);
            }
            else if (txtDeliveryTo.Value == "")
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "SelectDeliveryTo();", true);
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlNewPO').modal();", true);
            }
            else if (ddlRequester.SelectedItem.Text.ToString() == "")
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "SelectRequester();", true);
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlNewPO').modal();", true);
            }
            else if (ddlAssetStatus.SelectedItem.Text.ToString() == "Select Asset")
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "SelectAssetType();", true);
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlNewPO').modal();", true);
            }
            else if (txtPaymentTerms.Value == "")
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "SelectPaymentTerm();", true);
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlNewPO').modal();", true);
            }
            else if (txtTotalAmount.Value == "")
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "SelectItem();", true);
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlNewPO').modal();", true);
            }
            else
            {
                Int32 grandtotal;
                grandtotal = Convert.ToInt32(hlbGrandTotal.Value);
                if (grandtotal < 1000000)
                {
                    SaveMasterPO_under_1JT();
                    UpdateNoPO_RF();

                    foreach (GridViewRow row in TableItemPO.Rows)
                    {
                        string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                        SqlConnection Con = new SqlConnection(path);
                        Con.Open();
                        SqlCommand sqlcomm = new SqlCommand();
                        sqlcomm.CommandText = "sp_IT_STOCK_PurchaseOrder";
                        sqlcomm.CommandType = CommandType.StoredProcedure;
                        sqlcomm.Connection = Con;
                        sqlcomm.Parameters.AddWithValue("@StatementType", "SaveDetailPurchaseOrder");
                        sqlcomm.Parameters.AddWithValue("@po_number", txtPONumber.Value);
                        sqlcomm.Parameters.AddWithValue("@rf_number", row.Cells[1].Text.ToString());
                        sqlcomm.Parameters.AddWithValue("@id_vendor", ddlVendor.SelectedValue);
                        sqlcomm.Parameters.AddWithValue("@po_date", txtIssuedDate.Value);
                        sqlcomm.Parameters.AddWithValue("@delivery_date", txtDeliveryDate.Value);
                        sqlcomm.Parameters.AddWithValue("@delivery_to", txtDeliveryTo.Value);
                        sqlcomm.Parameters.AddWithValue("@kode_barang", row.Cells[2].Text.ToString());
                        sqlcomm.Parameters.AddWithValue("@unit", row.Cells[6].Text.ToString());
                        HtmlInputText price = (HtmlInputText)row.FindControl("txtPrice");
                        decimal parsedValue = decimal.Parse(price.Value, NumberStyles.Currency);
                        int getprice = Convert.ToInt32(parsedValue);
                        sqlcomm.Parameters.AddWithValue("@price", getprice);
                        sqlcomm.Parameters.AddWithValue("@vat", Convert.ToInt32(txtVAT.Text.ToString()));
                        HtmlInputText amount = (HtmlInputText)row.FindControl("txtAmount");
                        decimal parsedAmount = decimal.Parse(amount.Value, NumberStyles.Currency);
                        int getAmount = Convert.ToInt32(parsedAmount);
                        sqlcomm.Parameters.AddWithValue("@amount", getAmount);
                        sqlcomm.Parameters.AddWithValue("@payment_term", txtPaymentTerms.Value);
                        sqlcomm.Parameters.AddWithValue("@remarks", row.Cells[4].Text.ToString());
                        sqlcomm.Parameters.AddWithValue("@aset_status", ddlAssetStatus.SelectedItem.Text);
                        sqlcomm.Parameters.AddWithValue("@po_created_by", Session["nik"].ToString());
                        //sqlcomm.Parameters.AddWithValue("@po_approved_by", "890556");
                        sqlcomm.Parameters.AddWithValue("@po_checked_by", "880123");
                        //sqlcomm.Parameters.AddWithValue("@authorized_by", "880713");
                        sqlcomm.Parameters.AddWithValue("@approve_status", "PO Created");
                        sqlcomm.Parameters.AddWithValue("@po_status", "Not Complete");
                        sqlcomm.Parameters.AddWithValue("@po_type", "PO Standart");
                        sqlcomm.Parameters.AddWithValue("@requesting_dept", ddlRequester.SelectedValue);
                        sqlcomm.Parameters.AddWithValue("@po_modification_by", Session["nik"].ToString());
                        sqlcomm.Parameters.AddWithValue("@modification_date", DateTime.Now.ToString());

                        sqlcomm.ExecuteNonQuery();

                        Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
                        sqlcomm.Dispose();
                        Con.Close();
                        Con.Dispose();
                    }
                    SendEmailToManagerApprover_under_1jt();
                }
                else if (grandtotal > 1000000 && grandtotal < 15000000)
                {
                    SaveMasterPO_beetwen_1JT_15JT();
                    UpdateNoPO_RF();

                    foreach (GridViewRow row in TableItemPO.Rows)
                    {
                        string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                        SqlConnection Con = new SqlConnection(path);
                        Con.Open();
                        SqlCommand sqlcomm = new SqlCommand();
                        sqlcomm.CommandText = "sp_IT_STOCK_PurchaseOrder";
                        sqlcomm.CommandType = CommandType.StoredProcedure;
                        sqlcomm.Connection = Con;
                        sqlcomm.Parameters.AddWithValue("@StatementType", "SaveDetailPurchaseOrder");
                        sqlcomm.Parameters.AddWithValue("@po_number", txtPONumber.Value);
                        sqlcomm.Parameters.AddWithValue("@rf_number", row.Cells[1].Text.ToString());
                        sqlcomm.Parameters.AddWithValue("@id_vendor", ddlVendor.SelectedValue);
                        sqlcomm.Parameters.AddWithValue("@po_date", txtIssuedDate.Value);
                        sqlcomm.Parameters.AddWithValue("@delivery_date", txtDeliveryDate.Value);
                        sqlcomm.Parameters.AddWithValue("@delivery_to", txtDeliveryTo.Value);
                        sqlcomm.Parameters.AddWithValue("@kode_barang", row.Cells[2].Text.ToString());
                        sqlcomm.Parameters.AddWithValue("@unit", row.Cells[6].Text.ToString());
                        HtmlInputText price = (HtmlInputText)row.FindControl("txtPrice");
                        decimal parsedValue = decimal.Parse(price.Value, NumberStyles.Currency);
                        int getprice = Convert.ToInt32(parsedValue);
                        sqlcomm.Parameters.AddWithValue("@price", getprice);
                        sqlcomm.Parameters.AddWithValue("@vat", Convert.ToInt32(txtVAT.Text.ToString()));
                        HtmlInputText amount = (HtmlInputText)row.FindControl("txtAmount");
                        decimal parsedAmount = decimal.Parse(amount.Value, NumberStyles.Currency);
                        int getAmount = Convert.ToInt32(parsedAmount);
                        sqlcomm.Parameters.AddWithValue("@amount", getAmount);
                        sqlcomm.Parameters.AddWithValue("@payment_term", txtPaymentTerms.Value);
                        sqlcomm.Parameters.AddWithValue("@remarks", row.Cells[4].Text.ToString());
                        sqlcomm.Parameters.AddWithValue("@aset_status", ddlAssetStatus.SelectedItem.Text);
                        sqlcomm.Parameters.AddWithValue("@po_created_by", Session["nik"].ToString());
                        sqlcomm.Parameters.AddWithValue("@po_approved_by", "890556");
                        sqlcomm.Parameters.AddWithValue("@po_checked_by", "880123");
                        //sqlcomm.Parameters.AddWithValue("@authorized_by", "880713");
                        sqlcomm.Parameters.AddWithValue("@approve_status", "PO Created");
                        sqlcomm.Parameters.AddWithValue("@po_status", "Not Complete");
                        sqlcomm.Parameters.AddWithValue("@po_type", "PO Standart");
                        sqlcomm.Parameters.AddWithValue("@requesting_dept", ddlRequester.SelectedValue);
                        sqlcomm.Parameters.AddWithValue("@po_modification_by", Session["nik"].ToString());
                        sqlcomm.Parameters.AddWithValue("@modification_date", DateTime.Now.ToString());

                        sqlcomm.ExecuteNonQuery();

                        Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
                        sqlcomm.Dispose();
                        Con.Close();
                        Con.Dispose();
                    }
                    SendEmailToManagerApprover_beetwen_1jt_15jt();
                }
                else if (grandtotal > 15000000)
                {
                    SaveMasterPO_up_15JT();
                    UpdateNoPO_RF();

                    foreach (GridViewRow row in TableItemPO.Rows)
                    {
                        string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                        SqlConnection Con = new SqlConnection(path);
                        Con.Open();
                        SqlCommand sqlcomm = new SqlCommand();
                        sqlcomm.CommandText = "sp_IT_STOCK_PurchaseOrder";
                        sqlcomm.CommandType = CommandType.StoredProcedure;
                        sqlcomm.Connection = Con;
                        sqlcomm.Parameters.AddWithValue("@StatementType", "SaveDetailPurchaseOrder");
                        sqlcomm.Parameters.AddWithValue("@po_number", txtPONumber.Value);
                        sqlcomm.Parameters.AddWithValue("@rf_number", row.Cells[1].Text.ToString());
                        sqlcomm.Parameters.AddWithValue("@id_vendor", ddlVendor.SelectedValue);
                        sqlcomm.Parameters.AddWithValue("@po_date", txtIssuedDate.Value);
                        sqlcomm.Parameters.AddWithValue("@delivery_date", txtDeliveryDate.Value);
                        sqlcomm.Parameters.AddWithValue("@delivery_to", txtDeliveryTo.Value);
                        sqlcomm.Parameters.AddWithValue("@kode_barang", row.Cells[2].Text.ToString());
                        sqlcomm.Parameters.AddWithValue("@unit", row.Cells[6].Text.ToString());
                        HtmlInputText price = (HtmlInputText)row.FindControl("txtPrice");
                        decimal parsedValue = decimal.Parse(price.Value, NumberStyles.Currency);
                        int getprice = Convert.ToInt32(parsedValue);
                        sqlcomm.Parameters.AddWithValue("@price", getprice);
                        sqlcomm.Parameters.AddWithValue("@vat", Convert.ToInt32(txtVAT.Text.ToString()));
                        HtmlInputText amount = (HtmlInputText)row.FindControl("txtAmount");
                        decimal parsedAmount = decimal.Parse(amount.Value, NumberStyles.Currency);
                        int getAmount = Convert.ToInt32(parsedAmount);
                        sqlcomm.Parameters.AddWithValue("@amount", getAmount);
                        sqlcomm.Parameters.AddWithValue("@payment_term", txtPaymentTerms.Value);
                        sqlcomm.Parameters.AddWithValue("@remarks", row.Cells[4].Text.ToString());
                        sqlcomm.Parameters.AddWithValue("@aset_status", ddlAssetStatus.SelectedItem.Text);
                        sqlcomm.Parameters.AddWithValue("@po_created_by", Session["nik"].ToString());
                        sqlcomm.Parameters.AddWithValue("@po_approved_by", "890556");
                        sqlcomm.Parameters.AddWithValue("@po_checked_by", "880123");
                        sqlcomm.Parameters.AddWithValue("@authorized_by", "880713");
                        sqlcomm.Parameters.AddWithValue("@approve_status", "PO Created");
                        sqlcomm.Parameters.AddWithValue("@po_status", "Not Complete");
                        sqlcomm.Parameters.AddWithValue("@po_type", "PO Standart");
                        sqlcomm.Parameters.AddWithValue("@requesting_dept", ddlRequester.SelectedValue);
                        sqlcomm.Parameters.AddWithValue("@po_modification_by", Session["nik"].ToString());
                        sqlcomm.Parameters.AddWithValue("@modification_date", DateTime.Now.ToString());

                        sqlcomm.ExecuteNonQuery();

                        Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
                        sqlcomm.Dispose();
                        Con.Close();
                        Con.Dispose();
                    }
                    SendEmailToManagerApprover_up_15jt();
                }
                
            }
        }

        protected void btnCloseModalAddItem_Click(object sender, EventArgs e)
        {

        }

        protected void TableRequesitionItem_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableRequesitionItem_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Int32 qty;
                Int32 amount;
                Int32 price;

                price = Convert.ToInt32(e.Row.Cells[22].Text.ToString());
                qty = Convert.ToInt32(e.Row.Cells[10].Text.ToString());
                amount = price * qty;
                TableCell CellAmount = e.Row.Cells[27];
                CellAmount.Text = amount.ToString();
            }
        }

        protected void TableRequesitionItem_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void chkSelect_CheckedChanged(object sender, EventArgs e)
        {

        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            GetSelectedRows();
            GridTemporary();
            decimal total = 0;
            for (int i = 0; i < TableRequesitionItem.Rows.Count; i++)
            {
                CheckBox chk = (CheckBox)TableRequesitionItem.Rows[i].Cells[0].FindControl("chkSelect");
                if (chk.Checked)
                {
                    decimal fieldValue = Convert.ToDecimal(TableRequesitionItem.Rows[i].Cells[27].Text);
                    total += fieldValue;
                }
            }
            int vat = Convert.ToInt32(txtVAT.Text.ToString());
            decimal vatValue = vat / 100m;
            int getTotal = Convert.ToInt32(total);
            decimal vatAmount;
            //string vatDecimal= vatValue.ToString("0.00");

            vatAmount = vatValue * getTotal;

            txtVatAmount.Value = vatAmount.ToString("#,##0.00");

            decimal grandTotal = getTotal + vatAmount;
            txtGrandTotal.Value = grandTotal.ToString("#,##0.00");
            int getGrandTotal = Convert.ToInt32(grandTotal);
            hlbGrandTotal.Value = getGrandTotal.ToString();

            // Display the total value
            decimal value;
            Decimal.TryParse(total.ToString(), out value);
            txtTotalAmount.Value = value.ToString("#,##0.00");
        }

        protected void txtVAT_TextChanged(object sender, EventArgs e)
        {
            int total = 0;
            foreach (GridViewRow grow in TableItemPO.Rows)
            {
                HtmlInputText amount = (HtmlInputText)grow.FindControl("txtAmount");
                decimal parsedValue = decimal.Parse(amount.Value, NumberStyles.Currency);
                int getAmount = Convert.ToInt32(parsedValue);
                total += getAmount;
            }

            int vat = Convert.ToInt32(txtVAT.Text.ToString());
            decimal vatValue = vat / 100m;
            int getTotal = Convert.ToInt32(total);
            decimal vatAmount;
            //string vatDecimal= vatValue.ToString("0.00");

            vatAmount = vatValue * getTotal;

            txtVatAmount.Value = vatAmount.ToString("#,##0.00");

            decimal grandTotal = getTotal + vatAmount;
            txtGrandTotal.Value = grandTotal.ToString("#,##0.00");
            int getGrandTotal = Convert.ToInt32(grandTotal);
            hlbGrandTotal.Value = getGrandTotal.ToString();

            // Display the total value
            decimal value;
            Decimal.TryParse(total.ToString(), out value);
            txtTotalAmount.Value = value.ToString("#,##0.00");
        }

        protected void SaveMasterPO_under_1JT()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_PurchaseOrder";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "SaveMasterPurchaseOrder");
            sqlcomm.Parameters.AddWithValue("@po_number", txtPONumber.Value);
            sqlcomm.Parameters.AddWithValue("@id_vendor", ddlVendor.SelectedValue);
            sqlcomm.Parameters.AddWithValue("@po_date", txtIssuedDate.Value);
            sqlcomm.Parameters.AddWithValue("@delivery_date", txtDeliveryDate.Value);
            sqlcomm.Parameters.AddWithValue("@aset_status", ddlAssetStatus.SelectedItem.Text);
            sqlcomm.Parameters.AddWithValue("@po_created_by", Session["nik"].ToString());
            //sqlcomm.Parameters.AddWithValue("@po_approved_by", "890556");
            sqlcomm.Parameters.AddWithValue("@po_checked_by", "880123");
            //sqlcomm.Parameters.AddWithValue("@authorized_by", "880713");
            sqlcomm.Parameters.AddWithValue("@approve_status", "PO Created");
            sqlcomm.Parameters.AddWithValue("@po_status", "Not Complete");
            sqlcomm.Parameters.AddWithValue("@po_type", "PO Standart");
            sqlcomm.Parameters.AddWithValue("@po_modification_by", Session["nik"].ToString());
            sqlcomm.Parameters.AddWithValue("@modification_date", DateTime.Now.ToString());

            sqlcomm.ExecuteNonQuery();
            sqlcomm.Dispose();
            Con.Close();
            Con.Dispose();
        }

        protected void SaveMasterPO_beetwen_1JT_15JT()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_PurchaseOrder";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "SaveMasterPurchaseOrder");
            sqlcomm.Parameters.AddWithValue("@po_number", txtPONumber.Value);
            sqlcomm.Parameters.AddWithValue("@id_vendor", ddlVendor.SelectedValue);
            sqlcomm.Parameters.AddWithValue("@po_date", txtIssuedDate.Value);
            sqlcomm.Parameters.AddWithValue("@delivery_date", txtDeliveryDate.Value);
            sqlcomm.Parameters.AddWithValue("@aset_status", ddlAssetStatus.SelectedItem.Text);
            sqlcomm.Parameters.AddWithValue("@po_created_by", Session["nik"].ToString());
            sqlcomm.Parameters.AddWithValue("@po_approved_by", "890556");
            sqlcomm.Parameters.AddWithValue("@po_checked_by", "880123");
            //sqlcomm.Parameters.AddWithValue("@authorized_by", "880713");
            sqlcomm.Parameters.AddWithValue("@approve_status", "PO Created");
            sqlcomm.Parameters.AddWithValue("@po_status", "Not Complete");
            sqlcomm.Parameters.AddWithValue("@po_type", "PO Standart");
            sqlcomm.Parameters.AddWithValue("@po_modification_by", Session["nik"].ToString());
            sqlcomm.Parameters.AddWithValue("@modification_date", DateTime.Now.ToString());

            sqlcomm.ExecuteNonQuery();
            sqlcomm.Dispose();
            Con.Close();
            Con.Dispose();
        }

        protected void SaveMasterPO_up_15JT()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_PurchaseOrder";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "SaveMasterPurchaseOrder");
            sqlcomm.Parameters.AddWithValue("@po_number", txtPONumber.Value);
            sqlcomm.Parameters.AddWithValue("@id_vendor", ddlVendor.SelectedValue);
            sqlcomm.Parameters.AddWithValue("@po_date", txtIssuedDate.Value);
            sqlcomm.Parameters.AddWithValue("@delivery_date", txtDeliveryDate.Value);
            sqlcomm.Parameters.AddWithValue("@aset_status", ddlAssetStatus.SelectedItem.Text);
            sqlcomm.Parameters.AddWithValue("@po_created_by", Session["nik"].ToString());
            sqlcomm.Parameters.AddWithValue("@po_approved_by", "890556");
            sqlcomm.Parameters.AddWithValue("@po_checked_by", "880123");
            sqlcomm.Parameters.AddWithValue("@authorized_by", "880713");
            sqlcomm.Parameters.AddWithValue("@approve_status", "PO Created");
            sqlcomm.Parameters.AddWithValue("@po_status", "Not Complete");
            sqlcomm.Parameters.AddWithValue("@po_type", "PO Standart");
            sqlcomm.Parameters.AddWithValue("@po_modification_by", Session["nik"].ToString());
            sqlcomm.Parameters.AddWithValue("@modification_date", DateTime.Now.ToString());

            sqlcomm.ExecuteNonQuery();
            sqlcomm.Dispose();
            Con.Close();
            Con.Dispose();
        }

        protected void UpdateNoPO_RF()
        {
            foreach (GridViewRow row in TableItemPO.Rows)
            {
                string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                SqlConnection Con = new SqlConnection(path);
                Con.Open();
                SqlCommand sqlcomm = new SqlCommand();
                sqlcomm.CommandText = "sp_IT_STOCK_PurchaseOrder";
                sqlcomm.CommandType = CommandType.StoredProcedure;
                sqlcomm.Connection = Con;
                sqlcomm.Parameters.AddWithValue("@StatementType", "UpdateNoPO_RF");
                sqlcomm.Parameters.AddWithValue("@po_number", txtPONumber.Value);
                HtmlInputText amount = (HtmlInputText)row.FindControl("txtAmount");
                decimal parsedAmount = decimal.Parse(amount.Value, NumberStyles.Currency);
                int getAmount = Convert.ToInt32(parsedAmount);
                sqlcomm.Parameters.AddWithValue("@amount", getAmount);
                sqlcomm.Parameters.AddWithValue("@kode_barang", row.Cells[2].Text.ToString());

                sqlcomm.ExecuteNonQuery();
                sqlcomm.Dispose();
                Con.Close();
                Con.Dispose();
            }

        }

        private string PopulateBodySendToManagerApprove(string approver, string po_no, string issued_date, string reqby, string preparedby, string po_status)
        {

            string body = string.Empty;
            using (StreamReader reader = new StreamReader(Server.MapPath("~/EmailTemplatePurchaseOrderCreated.html")))
            {
                body = reader.ReadToEnd();
            }
            body = body.Replace("{APPROVER}", approver);
            body = body.Replace("{PONo}", po_no);
            body = body.Replace("{IssuedDate}", issued_date);
            body = body.Replace("{RequestBy}", reqby);
            body = body.Replace("{PreparedBy}", preparedby);
            body = body.Replace("{POStatus}", po_status);

            return body;
        }

        private void SendHtmlFormattedEmailSendToManagerApprove_under_1jt(string recepientEmail, string subject, string body)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Attachment_PurchaseOrederCreated";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Parameters.AddWithValue("@po_number", txtPONumber.Value);

            sqlcomm.Connection = Con;
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            PurchaseOrederCreated.ProcessingMode = ProcessingMode.Local;
            PurchaseOrederCreated.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormPurchaseOrderCreated.rdlc");
            PurchaseOrederCreated.LocalReport.DataSources.Clear();
            PurchaseOrederCreated.LocalReport.DataSources.Add(new ReportDataSource("DataSetFormPurchaseOrderCreated", dtb));
            PurchaseOrederCreated.LocalReport.Refresh();

            string FileName = "Purchase Order - " + txtPONumber.Value + ".pdf";
            string extension;
            string encoding;
            string mimeType;
            string[] streams;
            Warning[] warnings;
            Byte[] mybytes = PurchaseOrederCreated.LocalReport.Render("PDF", null,
                          out extension, out encoding,
                          out mimeType, out streams, out warnings);
            using (FileStream fs = File.Create(Server.MapPath("~/Prints/" + FileName)))
            {
                fs.Write(mybytes, 0, mybytes.Length);
            }
            using (MailMessage mm = new MailMessage(_SMTPHost, "widhi.kusuma@id.yusen-logistics.com"/*"dudi.setiadi@id.yusen-logistics.com"*/))
            {
                //mm.CC.Add(new MailAddress("sardi.evelina@id.yusen-logistics.com"));
                //mm.CC.Add(new MailAddress("ylid.ml.it@id.yusen-logistics.com"));
                mm.Subject = "PURCHASE ORDER FORM : " + txtPONumber.Value;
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

        private void SendHtmlFormattedEmailSendToManagerApprove_beetwen_1jt_15jt(string recepientEmail, string subject, string body)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Attachment_PurchaseOrederCreated";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Parameters.AddWithValue("@po_number", txtPONumber.Value);

            sqlcomm.Connection = Con;
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            PurchaseOrederCreated.ProcessingMode = ProcessingMode.Local;
            PurchaseOrederCreated.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormPurchaseOrderCreated.rdlc");
            PurchaseOrederCreated.LocalReport.DataSources.Clear();
            PurchaseOrederCreated.LocalReport.DataSources.Add(new ReportDataSource("DataSetFormPurchaseOrderCreated", dtb));
            PurchaseOrederCreated.LocalReport.Refresh();

            string FileName = "Purchase Order - " + txtPONumber.Value + ".pdf";
            string extension;
            string encoding;
            string mimeType;
            string[] streams;
            Warning[] warnings;
            Byte[] mybytes = PurchaseOrederCreated.LocalReport.Render("PDF", null,
                          out extension, out encoding,
                          out mimeType, out streams, out warnings);
            using (FileStream fs = File.Create(Server.MapPath("~/Prints/" + FileName)))
            {
                fs.Write(mybytes, 0, mybytes.Length);
            }
            using (MailMessage mm = new MailMessage(_SMTPHost, "widhi.kusuma@id.yusen-logistics.com"/*"dudi.setiadi@id.yusen-logistics.com"*/))
            {
                //mm.CC.Add(new MailAddress("sardi.evelina@id.yusen-logistics.com"));
                //mm.CC.Add(new MailAddress("ylid.ml.it@id.yusen-logistics.com"));
                mm.Subject = "PURCHASE ORDER FORM : " + txtPONumber.Value;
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

        private void SendHtmlFormattedEmailSendToManagerApprove_up_15jt(string recepientEmail, string subject, string body)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Attachment_PurchaseOrederCreated";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Parameters.AddWithValue("@po_number", txtPONumber.Value);

            sqlcomm.Connection = Con;
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            PurchaseOrederCreated.ProcessingMode = ProcessingMode.Local;
            PurchaseOrederCreated.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormPurchaseOrderCreated.rdlc");
            PurchaseOrederCreated.LocalReport.DataSources.Clear();
            PurchaseOrederCreated.LocalReport.DataSources.Add(new ReportDataSource("DataSetFormPurchaseOrderCreated", dtb));
            PurchaseOrederCreated.LocalReport.Refresh();

            string FileName = "Purchase Order - " + txtPONumber.Value + ".pdf";
            string extension;
            string encoding;
            string mimeType;
            string[] streams;
            Warning[] warnings;
            Byte[] mybytes = PurchaseOrederCreated.LocalReport.Render("PDF", null,
                          out extension, out encoding,
                          out mimeType, out streams, out warnings);
            using (FileStream fs = File.Create(Server.MapPath("~/Prints/" + FileName)))
            {
                fs.Write(mybytes, 0, mybytes.Length);
            }
            using (MailMessage mm = new MailMessage(_SMTPHost, "widhi.kusuma@id.yusen-logistics.com"/*"dudi.setiadi@id.yusen-logistics.com"*/))
            {
                //mm.CC.Add(new MailAddress("sardi.evelina@id.yusen-logistics.com"));
                //mm.CC.Add(new MailAddress("ylid.ml.it@id.yusen-logistics.com"));
                mm.Subject = "PURCHASE ORDER FORM : " + txtPONumber.Value;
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

        protected void SendEmailToManagerApprover_under_1jt()
        {

            string body = this.PopulateBodySendToManagerApprove
            ("DUDY SETIADI", txtPONumber.Value, txtIssuedDate.Value, ddlRequester.SelectedItem.Text, Session["fullname"].ToString(), "PO Created");
            this.SendHtmlFormattedEmailSendToManagerApprove_under_1jt("widhitech@gmail.com", "New article published!", body);

        }

        protected void SendEmailToManagerApprover_beetwen_1jt_15jt()
        {

            string body = this.PopulateBodySendToManagerApprove
            ("DUDY SETIADI", txtPONumber.Value, txtIssuedDate.Value, ddlRequester.SelectedItem.Text, Session["fullname"].ToString(), "PO Created");
            this.SendHtmlFormattedEmailSendToManagerApprove_beetwen_1jt_15jt("widhitech@gmail.com", "New article published!", body);

        }

        protected void SendEmailToManagerApprover_up_15jt()
        {

            string body = this.PopulateBodySendToManagerApprove
            ("DUDY SETIADI", txtPONumber.Value, txtIssuedDate.Value, ddlRequester.SelectedItem.Text, Session["fullname"].ToString(), "PO Created");
            this.SendHtmlFormattedEmailSendToManagerApprove_up_15jt("widhitech@gmail.com", "New article published!", body);

        }
    }
}