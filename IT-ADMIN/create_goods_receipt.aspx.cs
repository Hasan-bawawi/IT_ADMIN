using DocuSign.eSign.Model;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IT_ADMIN
{
    public partial class create_goods_receipt : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                GetTableRF();
            }
        }

        protected void GetTableRF()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Purchase";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewItemPurchasePOIssued");
            sqlcomm.Parameters.AddWithValue("@nik_requester", Session["nik"].ToString());
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableRequesitionItem.DataSource = dtb;
            TableRequesitionItem.DataBind();

            TableRequesitionItem.Columns[3].Visible = false;
            //TableRequesitionItem.Columns[6].Visible = false;

            TableRequesitionItem.Columns[17].Visible = false; 
            TableRequesitionItem.Columns[18].Visible = false; 
            TableRequesitionItem.Columns[19].Visible = false; 
            TableRequesitionItem.Columns[20].Visible = false; 
            TableRequesitionItem.Columns[21].Visible = false; 
            TableRequesitionItem.Columns[25].Visible = false; 
            TableRequesitionItem.Columns[26].Visible = false; 
            TableRequesitionItem.Columns[27].Visible = false; 

            TableRequesitionItem.UseAccessibleHeader = true;
            TableRequesitionItem.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();
        }

        protected void GetTableItemPO()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_GoodsReceipt";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewDetailPurchaseOrder");
            sqlcomm.Parameters.AddWithValue("@po_number", lbPONumber.Text);
            sqlcomm.Parameters.AddWithValue("@nik_requester", Session["nik"].ToString());
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableItemPO.DataSource = dtb;
            TableItemPO.DataBind();

            TableItemPO.Columns[7].Visible = false;

            TableItemPO.UseAccessibleHeader = true;
            TableItemPO.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();
        }

        protected void CountTotalStatus()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_GoodsReceipt";
            sqlcomm.CommandType = CommandType.StoredProcedure;

            sqlcomm.Connection = Con;

            sqlcomm.Parameters.AddWithValue("@StatementType", "CountStatusPO");
            sqlcomm.Parameters.AddWithValue("@po_number", lbPONumber.Text);

            SqlDataReader dr = null;
            dr = sqlcomm.ExecuteReader();

            if (dr.Read())
            {
                Session.Add("TotalStatusCount", (Int32)dr["TotalStatusCount"]);
            }
            else
            {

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

        protected void GetGRNumber()
        {
            int a;
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            string query = "select Max(Cast(number as Int)) from GoodsReceipt";
            SqlCommand cmd = new SqlCommand(query, Con);
            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                string val = dr[0].ToString();
                var year = DateTime.Now.Year;
                if (val == "")
                {
                    lbGRNumber.Text = "YLID-GR-" + year + "-01";
                }
                else
                {
                    a = Convert.ToInt32(dr[0].ToString());
                    a = a + 1;
                    lbGRNumber.Text = "YLID-GR-" + year + "-0" + a.ToString();
                }
            }
        }

        protected void chkSelect_CheckedChanged(object sender, EventArgs e)
        {

        }

        protected void ddlLocation_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            CountTotalStatus();
            hlbCountStatus.Value = Session["TotalStatusCount"].ToString();
        }

        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void btnAddRF_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlAddRF').modal();", true);
            GetTableRF();
        }

        protected void btnSelect_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;
            GetGRNumber();
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            using (SqlConnection con = new SqlConnection(path))
            {
                SqlCommand sqlcomm = new SqlCommand();
                sqlcomm.CommandText = "sp_IT_STOCK_GoodsReceipt";
                sqlcomm.CommandType = CommandType.StoredProcedure;
                sqlcomm.Connection = con;
                sqlcomm.Parameters.AddWithValue("@StatementType", "ViewDetailPurchaseOrder");
                sqlcomm.Parameters.AddWithValue("@po_number", row.Cells[2].Text);
                sqlcomm.Parameters.AddWithValue("@nik_requester", Session["nik"].ToString());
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
                        Session.Add("nik_requester", (string)rdr["nik_requester"]);
                    }
                }
                sqlcomm.Dispose();
                con.Close();
                con.Dispose();
            }
            lbIssuedDate.Text = Session["po_date"].ToString();
            lbRequester.Text = Session["Requester"].ToString() + " (" + Session["Dept"].ToString() + ")";
            lbDeliveryDate.Text = Session["delivery_date"].ToString();
            lbAssetType.Text = Session["aset_status"].ToString();
            lbVendorName.Text = Session["Vendor"].ToString();
            lbPaymentTerms.Text = Session["payment_term"].ToString();
            lbPONumber.Text = row.Cells[2].Text;
            txtRfNumber.Value = row.Cells[1].Text;

            GetTableItemPO();
            foreach (GridViewRow grow in TableItemPO.Rows)
            {
                DropDownList ddlList = (DropDownList)grow.FindControl("ddlStatus");
                ddlList.SelectedItem.Text = Session["po_status"].ToString();
            }
            
        }

        protected void TableRequesitionItem_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableRequesitionItem_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }

        protected void TableRequesitionItem_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void btnCloseModalAddItem_Click(object sender, EventArgs e)
        {
            Response.Redirect("create_goods_receipt.aspx");
        }
    }
}