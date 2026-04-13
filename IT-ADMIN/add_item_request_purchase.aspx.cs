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
    public partial class add_item_request_purchase : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            lblNamaBranch.Text = Session["nama_branch"].ToString();
            //hblNIK.Value = Session["nik"].ToString();
            //txtRequester.Value = Session["fullname"].ToString();
            txtPosition.Value = Session["tittle"].ToString();
            txtSection.Value = Session["section"].ToString();
            if (!IsPostBack)
            {
                GetDataTableBeli();
                BindDataTableBarang();
                GetDetailPurchase();
                divBtnAddCart.Visible = false;
                divBtnSave.Visible = false;
                divBtnUpdate.Visible = false;
                divBtnDelete.Visible = false;

                txtNota.Value = Request.QueryString["nota"];
                txtReqDate.Value = Session["tanggal_beli"].ToString();
                
                txtDescription.Disabled = false;
                txtJumlahBeli.Disabled = false;
                txtRemaks.Disabled = false;
                hblNIK.Value = Session["nik_requester"].ToString();
                txtRequester.Value = Session["Request By"].ToString();
                txtReqType.Value = Session["type_request"].ToString();
                hlbStatusApprove.Value = Session["status_approve"].ToString();
                hlbStatus.Value = Session["status"].ToString();
            }
        }

        protected void GetDataTableBeli()
        {
            string id = Request.QueryString["nota"];
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Purchase";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewPurchase");
            sqlcomm.Parameters.AddWithValue("@nota",id);
            sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableItemPurchase.DataSource = dtb;
            TableItemPurchase.DataBind();
            TableItemPurchase.UseAccessibleHeader = true;
            TableItemPurchase.HeaderRow.TableSection = TableRowSection.TableHeader;
            Con.Close();


        }

        protected void BindDataTableBarang()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Items";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewAllStock");
            sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableBarang.DataSource = dtb;
            TableBarang.DataBind();

            TableBarang.UseAccessibleHeader = true;
            TableBarang.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();


        }

        protected void GetDetailPurchase()
        {
            string id = Request.QueryString["nota"];
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Purchase";
            sqlcomm.CommandType = CommandType.StoredProcedure;

            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewPurchase");
            sqlcomm.Parameters.AddWithValue("@nota", id);
            sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);

            SqlDataReader dr = null;
            dr = sqlcomm.ExecuteReader();

            if (dr.Read())
            {
                Session.Add("nota", (string)dr["nota"]);
                Session.Add("nik_requester", (string)dr["nik_requester"]);
                Session.Add("Request By", (string)dr["Request By"]);
                Session.Add("kode_barang", (string)dr["kode_barang"]);
                Session.Add("tanggal_beli", (DateTime)dr["tanggal_beli"]); 
                Session.Add("type_request", (string)dr["type_request"]);
                Session.Add("status", (string)dr["status"]);
                Session.Add("status_approve", (string)dr["status_approve"]);
                Session.Add("nik_approver", (string)dr["nik_approver"]);
            }
            else
            {

            }
        }

        protected void SaveBarangMasuk()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Purchase";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "SaveDetailBarangMasuk");
            sqlcomm.Parameters.AddWithValue("@id", Convert.ToInt32(hlbID.Value == "" ? "0" : hlbID.Value));
            sqlcomm.Parameters.AddWithValue("@kode_barang", txtKodeBarang.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@nota", txtNota.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@tanggal_input", txtReqDate.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@quantity_input", "0");
            sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);

            sqlcomm.ExecuteNonQuery();
            Con.Close();

        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            SaveBarangMasuk();
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Purchase";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "SaveDetailPurchase");
            sqlcomm.Parameters.AddWithValue("@id", Convert.ToInt32(hlbID.Value == "" ? "0" : hlbID.Value));
            sqlcomm.Parameters.AddWithValue("@nota", txtNota.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@nik_requester", hblNIK.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@kode_barang", txtKodeBarang.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@jumlah_beli", txtJumlahBeli.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@tanggal_beli", txtReqDate.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@remaks", txtRemaks.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@status", hlbStatus.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@type_request", txtReqType.Value.ToString());
            sqlcomm.Parameters.AddWithValue("@status_approve", hlbStatusApprove.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@description", txtDescription.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@nik_approver", "880123");
            sqlcomm.Parameters.AddWithValue("@nik_gm_approver", "890556");
            sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);
            sqlcomm.ExecuteNonQuery();

            GetDataTableBeli();
            BindDataTableBarang();
            txtDescription.Disabled = false;
            txtJumlahBeli.Disabled = false;
            txtRemaks.Disabled = false;

            divBtnAddCart.Visible = false;
            divBtnSave.Visible = true;
            divBtnUpdate.Visible = false;
            divBtnDelete.Visible = false;


            txtJumlahBeli.Value = "0";
            txtMerk.Value = "-";
            txtNamaBarangBeli.Value = "-";
            txtTipe.Value = "-";
            txtDescription.Value = "-";
            txtRemaks.Value = "-";
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Purchase";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "Update");
            sqlcomm.Parameters.AddWithValue("@kode_barang", txtKodeBarang.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@jumlah_beli", txtJumlahBeli.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@tanggal_beli", txtReqDate.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@remaks", txtRemaks.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@description", txtDescription.Value.Trim());

            sqlcomm.ExecuteNonQuery();

            GetDataTableBeli();
            BindDataTableBarang();
            ClearData();
            divBtnAddCart.Visible = false;
            divBtnSave.Visible = true;
            divBtnUpdate.Visible = false;
            divBtnDelete.Visible = false;

            txtJumlahBeli.Value = "0";
            txtMerk.Value = "-";
            txtNamaBarangBeli.Value = "-";
            txtTipe.Value = "-";
            txtDescription.Value = "-";
            txtRemaks.Value = "-";
        }

        protected void ClearData()
        {
            txtJumlahBeli.Value = "";
            txtMerk.Value = "";
            txtNamaBarangBeli.Value = "";
            txtTipe.Value = "";
            txtKodeBarang.Value = "";
            txtDescription.Value = "";
            txtRemaks.Value = "";
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Purchase";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "Delete");
            sqlcomm.Parameters.AddWithValue("@kode_barang", txtKodeBarang.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@nota", txtKodeBarang.Value.Trim());

            sqlcomm.ExecuteNonQuery();

            GetDataTableBeli();
            BindDataTableBarang();
            ClearData();
            divBtnAddCart.Visible = false;
            divBtnSave.Visible = true;
            divBtnUpdate.Visible = false;
            divBtnDelete.Visible = false;

            txtJumlahBeli.Value = "0";
            txtMerk.Value = "-";
            txtNamaBarangBeli.Value = "-";
            txtTipe.Value = "-";
            txtDescription.Value = "-";
            txtRemaks.Value = "-";
        }

        protected void TableItemPurchase_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableItemPurchase_SelectedIndexChanged(object sender, EventArgs e)
        {
            divBtnAddCart.Visible = false;
            divBtnSave.Visible = false;
            divBtnUpdate.Visible = true;
            divBtnDelete.Visible = true;
            txtNamaBarangBeli.Value = TableItemPurchase.SelectedRow.Cells[5].Text.ToString();
            txtKodeBarang.Value = TableItemPurchase.SelectedRow.Cells[4].Text.ToString();
            txtMerk.Value = TableItemPurchase.SelectedRow.Cells[6].Text.ToString();
            //txtTipe.Value = TableItemPurchase.SelectedRow.Cells[5].Text.ToString();
            txtDescription.Value = TableItemPurchase.SelectedRow.Cells[7].Text.ToString();
            txtJumlahBeli.Value = TableItemPurchase.SelectedRow.Cells[8].Text.ToString();
            txtRemaks.Value = TableItemPurchase.SelectedRow.Cells[10].Text.ToString();
            txtReqDate.Value = TableItemPurchase.SelectedRow.Cells[9].Text.ToString();
            txtApprover.Value = TableItemPurchase.SelectedRow.Cells[15].Text.ToString();
            GetDataTableBeli();
            BindDataTableBarang();
        }

        protected void TableBarang_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                //change it according your cell number or find element
                Int32 stok;
                stok = Convert.ToInt32(e.Row.Cells[6].Text.ToString());
                TableCell statusCell = e.Row.Cells[7];
                if (stok > 5)
                {
                    // e.Row.BackColor = System.Drawing.Color.White;
                    statusCell.Text = "Aman";
                    statusCell.ControlStyle.Font.Bold = true;
                    statusCell.BackColor = System.Drawing.Color.White;
                }
                else if (stok <= 2 && stok != 0)
                {
                    // e.Row.Cells[5].BackColor = System.Drawing.Color.Red;
                    statusCell.Text = "Kurang";
                    statusCell.ControlStyle.Font.Bold = true;

                    statusCell.BackColor = System.Drawing.Color.Yellow;
                }
                else if (stok == 0)
                {
                    // e.Row.Cells[5].BackColor = System.Drawing.Color.Red;
                    statusCell.Text = "Habis";
                    statusCell.ControlStyle.Font.Bold = true;
                    statusCell.ControlStyle.ForeColor = System.Drawing.Color.White;
                    statusCell.BackColor = System.Drawing.Color.Red;
                }
                else
                {
                    // e.Row.Cells[5].BackColor = System.Drawing.Color.Yellow;
                    statusCell.Text = "Cukup";
                    statusCell.ControlStyle.Font.Bold = true;
                    statusCell.ControlStyle.ForeColor = System.Drawing.Color.White;
                    statusCell.BackColor = System.Drawing.Color.Green;
                }
            }
        }

        protected void TableBarang_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableBarang_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtNamaBarangBeli.Value = TableBarang.SelectedRow.Cells[2].Text.ToString();
            txtKodeBarang.Value = TableBarang.SelectedRow.Cells[1].Text.ToString();
            txtMerk.Value = TableBarang.SelectedRow.Cells[4].Text.ToString();
            txtTipe.Value = TableBarang.SelectedRow.Cells[5].Text.ToString();
            BindDataTableBarang();
            GetDataTableBeli();
            divBtnAddCart.Visible = true;
            divBtnSave.Visible = false;
            divBtnUpdate.Visible = false;
            divBtnDelete.Visible = false;
        }
    }
}