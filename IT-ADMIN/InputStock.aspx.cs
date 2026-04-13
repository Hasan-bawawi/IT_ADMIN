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
    public partial class InputStock : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            txtDateInputStock.Value = DateTime.Now.ToString();
            btnSave.Enabled = true;
            lblNamaBranch.Text = Session["nama_branch"].ToString();
            GetTableBarangMasuk();
            GetTableStatusOrder();
            if (!Page.IsPostBack)
            {

                lblNamaBranch.Text = Session["nama_branch"].ToString();
                GetTableBarangMasuk();
                GetTableStatusOrder();
            }
        }

        protected void GetTableStatusOrder()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Stock";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewStatusBeli");
            sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableStatusOrder.DataSource = dtb;
            TableStatusOrder.DataBind();
            TableStatusOrder.UseAccessibleHeader = true;
            TableStatusOrder.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();
        }

        protected void GetTableBarangMasuk()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Stock";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewBarangMasuk");
            sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableBarangMasuk.DataSource = dtb;
            TableBarangMasuk.DataBind();
            TableBarangMasuk.UseAccessibleHeader = true;
            TableBarangMasuk.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();
        }

        protected void SaveBarangMasuk()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Stock";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "UpdateDetailBarangMasuk");
            sqlcomm.Parameters.AddWithValue("@id", Convert.ToInt32(hlbID.Value == "" ? "0" : hlbID.Value));
            sqlcomm.Parameters.AddWithValue("@kode_barang", txtKodeBarang.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@nota", txtNota.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@tanggal_input", txtDateInputStock.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@quantity_input", txtJmlInput.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);
            sqlcomm.Parameters.AddWithValue("@status", ddlStatus.SelectedItem.Text.ToString());

            sqlcomm.ExecuteNonQuery();
            Con.Close();
        }

        protected void UpdateStokBarang()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Stock";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "UpdateStock");
            sqlcomm.Parameters.AddWithValue("@kode_barang", txtKodeBarang.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@jumlah_masuk", txtJmlInput.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);

            sqlcomm.ExecuteNonQuery();
            Con.Close();

        }

        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            Int32 jml_input;
            Int32 jml_beli;
            jml_input = Convert.ToInt32(txtJmlInput.Value);
            jml_beli = Convert.ToInt32(txtJumlahBeli.Value);
            if (txtJmlInput.Value == "" || jml_input > jml_beli)
            {
                ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "text", "Func3()", true);
            }
            else
            if (txtNota.Value == "" && txtKodeBarang.Value == "")
            {
                ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "text", "Func1()", true);
            }
            else
            {
                SaveBarangMasuk();
                UpdateStokBarang();
                GetTableBarangMasuk();
                GetTableStatusOrder();
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
            }
        }

        protected void TableBarangMasuk_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableBarangMasuk_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void TableStatusOrder_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }

        protected void TableStatusOrder_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableStatusOrder_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtNota.Value = TableStatusOrder.SelectedRow.Cells[1].Text.ToString();
            txtKodeBarang.Value = TableStatusOrder.SelectedRow.Cells[4].Text.ToString();
            txtNamaBarangBeli.Value = TableStatusOrder.SelectedRow.Cells[5].Text.ToString();
            txtMerk.Value = TableStatusOrder.SelectedRow.Cells[6].Text.ToString();
            txtJumlahBeli.Value = TableStatusOrder.SelectedRow.Cells[8].Text.ToString();
            ddlStatus.SelectedItem.Text = TableStatusOrder.SelectedRow.Cells[13].Text.ToString();
        }
    }
}