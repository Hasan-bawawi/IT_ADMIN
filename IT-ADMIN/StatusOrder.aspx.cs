using Microsoft.Reporting.WebForms;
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
    public partial class StatusOrder : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            
            if (string.IsNullOrEmpty(Convert.ToString(Session["nik"])))
            {
                Response.Redirect("Login.aspx?url=" + Server.UrlEncode(Request.Url.AbsoluteUri));
            }
            lblNamaBranch.Text = Session["nama_branch"].ToString();
            //lblNamaBranch.Text = Session["nama_branch"].ToString();
           
            //hlbiduser.Value = Session["kode_approval_superior"].ToString();
            //GetTableStatusPR();
            if (!Page.IsPostBack)
            {
                hblNIK.Value = Session["nik"].ToString();
                lblNamaBranch.Text = Session["nama_branch"].ToString();
                GetTableStatusPR();
                BindDataTableBarang();
                //btnRemove.Attributes.Add("onclick", "javascript:return DeleteConfirm()");
            }
        }

        protected void GetTableStatusPR()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Purchase";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewStatusBeli");
            sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableStatusPR.DataSource = dtb;
            TableStatusPR.DataBind();
            TableStatusPR.Columns[0].Visible = false;
            TableStatusPR.Columns[1].Visible = false;
            //TableStatusPR.Columns[3].Visible = false;
            TableStatusPR.Columns[4].Visible = false;
            //TableStatusPR.Columns[24].Visible = false;
            TableStatusPR.UseAccessibleHeader = true;
            TableStatusPR.HeaderRow.TableSection = TableRowSection.TableHeader;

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

        protected void TableStatusPR_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableStatusPR_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void btnEdit_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;
            GetTableStatusPR();
            if (row.Cells[22].Text == "&nbsp;" || row.Cells[22].Text == "")
            {
                if (row.Cells[3].Text == "")
                {
                    Response.Redirect("add_item_request_purchase.aspx?nota=" + 0);
                }
                else
                {
                    Response.Redirect("add_item_request_purchase.aspx?nota=" + (row.Cells[3].Text));
                }
            }
            else
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "CannotEdit();", true);
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Purchase";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "UpdateNotaPurchase");
            sqlcomm.Parameters.AddWithValue("@nota", txtNoTicket.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@kode_barang", txtKodeBarang.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@jumlah_beli", txtJumlahItem.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@remaks", txtRemaks.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@description", txtDescription.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@id", hlbIDBarang.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@idDetailPurchase", hlbID.Value.Trim());
            sqlcomm.ExecuteNonQuery();
            Con.Close();
            Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
        }

        protected void btnEditItem_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlBarang').modal();", true);
            BindDataTableBarang();
            GetTableStatusPR();
        }

        protected void btnDownload_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;
            GetTableStatusPR();

            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Attachment_ApproveGMPurchase";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Parameters.AddWithValue("@nota", row.Cells[3].Text);

            sqlcomm.Connection = Con;
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ReportViewerRequestPurchase.ProcessingMode = ProcessingMode.Local;
            ReportViewerRequestPurchase.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormFullApprovePurchase.rdlc");
            ReportViewerRequestPurchase.LocalReport.DataSources.Clear();
            ReportViewerRequestPurchase.LocalReport.DataSources.Add(new ReportDataSource("DataSetFullApprovalRequestPurchase", dtb));
            ReportViewerRequestPurchase.LocalReport.Refresh();

            string FileName = "RequesitionForm_" + row.Cells[3].Text + ".pdf";
            string extension;
            string encoding;
            string mimeType;
            string[] streams;
            Warning[] warnings;
            Byte[] mybytes = ReportViewerRequestPurchase.LocalReport.Render("PDF", null,
                            out extension, out encoding,
                            out mimeType, out streams, out warnings);
            Response.Buffer = true;
            Response.Clear();
            Response.ContentType = mimeType;
            Response.AddHeader("content-disposition", "attachment; filename=" + FileName);
            Response.BinaryWrite(mybytes); // create the file
            Response.Flush();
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
            GetTableStatusPR();
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlProcessRequestPurchase').modal();", true);
            txtItem.Value = TableBarang.SelectedRow.Cells[2].Text.ToString();
            txtKodeBarang.Value = TableBarang.SelectedRow.Cells[1].Text.ToString();
            txtMerk.Value = TableBarang.SelectedRow.Cells[4].Text.ToString();
            
        }

        //protected void DeleteRecord(int idbarang,int kdbarang)
        //{
        //    string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
        //    SqlConnection Con = new SqlConnection(path);
        //    Con.Open();
        //    SqlCommand sqlcomm = new SqlCommand();
        //    sqlcomm.CommandText = "sp_IT_STOCK_Purchase";
        //    sqlcomm.CommandType = CommandType.StoredProcedure;
        //    sqlcomm.Connection = Con;
        //    sqlcomm.Parameters.AddWithValue("@StatementType", "RemoveItem");
        //    sqlcomm.Parameters.AddWithValue("@kode_barang", kdbarang);
        //    sqlcomm.Parameters.AddWithValue("@id", idbarang);

        //    sqlcomm.ExecuteNonQuery();
        //    Con.Close();
        //}

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            //foreach (GridViewRow grow in TableStatusPR.Rows)
            //{
            //    //Searching CheckBox("chkSelect") in an individual row of Grid  
            //    CheckBox chkdel = (CheckBox)grow.FindControl("chkSelect");
            //    //If CheckBox is checked than delete the record with particular empid  
            //    if (chkdel.Checked)
            //    {
            //        int idbarang = Convert.ToInt32(grow.Cells[23].Text);
            //        int kdbarang = Convert.ToInt32(grow.Cells[6].Text);
            //        DeleteRecord(idbarang, kdbarang);
            //    }
            //}
            ////Displaying the Data in GridView 
            LinkButton btn = (LinkButton)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;
            GetTableStatusPR();
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Purchase";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "RemoveItem");
            sqlcomm.Parameters.AddWithValue("@kode_barang", row.Cells[7].Text);
            sqlcomm.Parameters.AddWithValue("@id", row.Cells[24].Text);

            sqlcomm.ExecuteNonQuery();
            Con.Close();
            Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncDelete();", true);
        }

        protected void btnCloseEdit_Click(object sender, EventArgs e)
        {
            Response.Redirect("StatusOrder.aspx");
        }
    }
}