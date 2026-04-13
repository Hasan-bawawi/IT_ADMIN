using ClosedXML.Excel;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Wordprocessing;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Tab;

namespace IT_ADMIN
{
    public partial class detail_requesition_form : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string id = Request.QueryString["nota"];
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            using (SqlConnection con = new SqlConnection(path))
            {
                SqlCommand sqlcomm = new SqlCommand();
                sqlcomm.CommandText = "sp_IT_STOCK_Purchase";
                sqlcomm.CommandType = CommandType.StoredProcedure;
                sqlcomm.Connection = con;
                sqlcomm.Parameters.AddWithValue("@StatementType", "ViewDetailPurchase");
                sqlcomm.Parameters.AddWithValue("@nota", id);
                con.Open();
                using (SqlDataReader rdr = sqlcomm.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        Session.Add("nota", (string)rdr["nota"]);
                        Session.Add("nik_requester", (string)rdr["nik_requester"]);
                        Session.Add("RequestBy", (string)rdr["RequestBy"]);
                        Session.Add("Division", (string)rdr["Division"]);
                        Session.Add("Section", (string)rdr["Section"]);
                        Session.Add("kode_barang", (string)rdr["kode_barang"]);
                        Session.Add("nama_barang", (string)rdr["nama_barang"]);
                        Session.Add("merk", (string)rdr["merk"]);
                        Session.Add("description", (string)rdr["description"]);
                        Session.Add("jumlah_beli", (int)rdr["jumlah_beli"]);
                        Session.Add("tanggal_beli", (DateTime)rdr["tanggal_beli"]);
                        Session.Add("remaks", (string)rdr["remaks"]);
                        Session.Add("status", (string)rdr["status"]);
                        Session.Add("type_request", (string)rdr["type_request"]);
                        Session.Add("status_approve", (string)rdr["status_approve"]);
                        Session.Add("nik_approver", (string)rdr["nik_approver"]);
                        Session.Add("ApproveBy", (string)rdr["ApproveBy"]);
                        Session.Add("nik_gm_approver", (string)rdr["nik_gm_approver"]);
                        Session.Add("GMApprover", (string)rdr["GMApprover"]);
                        Session.Add("nama_branch", (string)rdr["nama_branch"]);
                    }
                }
                sqlcomm.Dispose();
                con.Close();
                con.Dispose();
            }
            lbNotaBreadcrumb.Text = Session["nota"].ToString();
            lbNotaHeader.Text = Session["nota"].ToString();
            lbRequestDate.Text = Session["tanggal_beli"].ToString();
            lbDivision.Text = Session["Division"].ToString();
            lbSection.Text = Session["Section"].ToString();
            lbRequester.Text = Session["RequestBy"].ToString();
            lbApprovedBy.Text = Session["ApproveBy"].ToString();
            lbAcknowledgeBy.Text = Session["GMApprover"].ToString();
            lbLocation.Text = Session["nama_branch"].ToString();
            if (!IsPostBack)
            {
                GetDataTableRF();
                GetVendorData();
                GetUnitData();
                foreach (GridViewRow grow in TableDetailsRF.Rows)
                {
                    DropDownList ddlList = (DropDownList)grow.FindControl("ddlVendor");
                    DropDownList ddlListUnit = (DropDownList)grow.FindControl("ddlUnit");
                    if (grow.Cells[7].Text != "&nbsp;")
                    {
                        ddlList.SelectedItem.Text = grow.Cells[7].Text;
                    }
                    else
                    {
                        ddlList.SelectedItem.Text = "";
                    }
                    if (grow.Cells[8].Text != "&nbsp;")
                    {
                        ddlList.SelectedValue = grow.Cells[8].Text;
                    }
                    else
                    {
                        ddlList.SelectedValue = "00000000-0000-0000-0000-000000000000";
                    }

                    if (grow.Cells[11].Text != "&nbsp;")
                    {
                        ddlListUnit.SelectedItem.Text = grow.Cells[11].Text;
                    }
                    else
                    {
                        ddlListUnit.SelectedItem.Text = "";
                    }
                    if (grow.Cells[10].Text != "&nbsp;")
                    {
                        ddlListUnit.SelectedValue = grow.Cells[10].Text;
                    }
                    else
                    {
                        ddlList.SelectedValue = "00000000-0000-0000-0000-000000000000";
                    }
                }
            }
                
        }

        protected void GetDataTableRF()
        {
            string id = Request.QueryString["nota"];
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Purchase";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewDetailPurchase");
            sqlcomm.Parameters.AddWithValue("@nota", id);
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableDetailsRF.DataSource = dtb;
            TableDetailsRF.DataBind();

            TableDetailsRF.Columns[7].Visible = false;
            TableDetailsRF.Columns[8].Visible = false;
            TableDetailsRF.Columns[10].Visible = false;
            TableDetailsRF.Columns[11].Visible = false;

            TableDetailsRF.UseAccessibleHeader = true;
            TableDetailsRF.HeaderRow.TableSection = TableRowSection.TableHeader;
            sqlcomm.Dispose();
            Con.Close();
            Con.Dispose();


        }

        protected void TableDetailsRF_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableDetailsRF_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                if (e.Row.Cells[9].Text.ToString() == "&nbsp;")
                {
                    HtmlInputText price = (HtmlInputText)e.Row.FindControl("txtPrice");
                    DropDownList vendor = (DropDownList)e.Row.FindControl("ddlVendor");
                    DropDownList unit = (DropDownList)e.Row.FindControl("ddlUnit");
                    price.Disabled = false;
                    vendor.Enabled = true;
                    unit.Enabled = true;
                }
                else
                {
                    HtmlInputText price = (HtmlInputText)e.Row.FindControl("txtPrice");
                    DropDownList vendor = (DropDownList)e.Row.FindControl("ddlVendor");
                    DropDownList unit = (DropDownList)e.Row.FindControl("ddlUnit");
                    price.Disabled = true;
                    vendor.Enabled = false;
                    unit.Enabled = false;
                }
            }
        }

        protected void TableDetailsRF_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void GetVendorData()
        {
            foreach (GridViewRow grow in TableDetailsRF.Rows)
            {
                DropDownList ddlList = (DropDownList)grow.FindControl("ddlVendor");
                ddlList.Items.Clear();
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
                    System.Web.UI.WebControls.ListItem newItem = new System.Web.UI.WebControls.ListItem();
                    newItem.Text = "";
                    newItem.Value = "00000000-0000-0000-0000-000000000000";
                    ddlList.Items.Add(newItem);

                    Con.Open();
                    dr = sqlcomm.ExecuteReader();

                    while (dr.Read())
                    {
                        newItem = new System.Web.UI.WebControls.ListItem();
                        newItem.Text = dr["vendor_name"].ToString();
                        newItem.Value = dr["id"].ToString();
                        ddlList.Items.Add(newItem);
                    }
                    dr.Close();
                }
                catch (Exception err)
                {
                    //TODO
                }
                finally
                {
                    sqlcomm.Dispose();
                    Con.Close();
                    Con.Dispose();
                }
            }
              
        }

        protected void GetUnitData()
        {
            foreach (GridViewRow grow in TableDetailsRF.Rows)
            {
                DropDownList ddlListUnit = (DropDownList)grow.FindControl("ddlUnit");
                ddlListUnit.Items.Clear();
                string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                SqlConnection Con = new SqlConnection(path);

                SqlCommand sqlcomm = new SqlCommand();
                sqlcomm.CommandText = "sp_IT_STOCK_Purchase";
                sqlcomm.CommandType = CommandType.StoredProcedure;
                sqlcomm.Connection = Con;
                sqlcomm.Parameters.AddWithValue("@StatementType", "AddUnit");

                SqlDataReader dr;


                try
                {
                    System.Web.UI.WebControls.ListItem newItem = new System.Web.UI.WebControls.ListItem();
                    newItem.Text = "";
                    newItem.Value = "00000000-0000-0000-0000-000000000000";
                    ddlListUnit.Items.Add(newItem);

                    Con.Open();
                    dr = sqlcomm.ExecuteReader();

                    while (dr.Read())
                    {
                        newItem = new System.Web.UI.WebControls.ListItem();
                        newItem.Text = dr["unit_name"].ToString();
                        newItem.Value = dr["id"].ToString();
                        ddlListUnit.Items.Add(newItem);
                    }
                    dr.Close();
                }
                catch (Exception err)
                {
                    //TODO
                }
                finally
                {
                    sqlcomm.Dispose();
                    Con.Close();
                    Con.Dispose();
                }
            }

        }

        protected void btnEdit_Click(object sender, EventArgs e)
        {

        }

        protected void btn_Update_Click(object sender, EventArgs e)
        {

        }

        protected void btn_Cancel_Click(object sender, EventArgs e)
        {

        }

        protected void ddlVendor_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            foreach (GridViewRow grow in TableDetailsRF.Rows)
            {
                DropDownList dlList = (DropDownList)grow.FindControl("ddlVendor");
                DropDownList dlListUnit = (DropDownList)grow.FindControl("ddlUnit");
                string selectedvalue = dlList.SelectedItem.Value;
                string selectedvalueUnit = dlListUnit.SelectedItem.Value;
                HtmlInputText price = (HtmlInputText)grow.FindControl("txtPrice");
                decimal parsedValue = decimal.Parse(price.Value, NumberStyles.Currency);
                int getprice= Convert.ToInt32(parsedValue);
                string kodebarang = grow.Cells[0].Text;
                submitrow(selectedvalue, selectedvalueUnit, getprice, kodebarang);
            }
        }

        protected void submitrow(string vendor, string selectedvalueUnit, int getprice,string kodebarang)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Purchase";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "UpdateRF");
            sqlcomm.Parameters.AddWithValue("@id_vendor", vendor);
            sqlcomm.Parameters.AddWithValue("@price", getprice);
            sqlcomm.Parameters.AddWithValue("@nota", lbNotaHeader.Text);
            sqlcomm.Parameters.AddWithValue("@kode_barang", kodebarang);
            sqlcomm.Parameters.AddWithValue("@id_unit", selectedvalueUnit);

            sqlcomm.ExecuteNonQuery();

            Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
            sqlcomm.Dispose();
            Con.Close();
            Con.Dispose();
        }

        protected void ddlUnit_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}