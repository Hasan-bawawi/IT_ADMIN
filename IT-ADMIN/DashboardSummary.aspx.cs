using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IT_ADMIN
{
    public partial class DashboardSummary : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        //protected void GetDataTableSummaryRequestItem()
        //{
        //    string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
        //    SqlConnection Con = new SqlConnection(path);
        //    Con.Open();
        //    SqlCommand sqlcomm = new SqlCommand();
        //    sqlcomm.CommandText = "sp_IT_STOCK_DashboardSummary";
        //    sqlcomm.CommandType = CommandType.StoredProcedure;
        //    sqlcomm.Connection = Con;
        //    sqlcomm.Parameters.AddWithValue("@StatementType", "ViewSummaryRequestItem");
        //    sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);
        //    DataTable dtb = new DataTable();
        //    SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

        //    sda.Fill(dtb);
        //    ViewState["myViewState"] = dtb;
        //    TableRequestItemSummary.DataSource = dtb;
        //    TableRequestItemSummary.DataBind();

        //    TableRequestItemSummary.UseAccessibleHeader = true;
        //    TableRequestItemSummary.HeaderRow.TableSection = TableRowSection.TableHeader;

        //    Con.Close();


        //}

        protected void btnJkt_Click(object sender, EventArgs e)
        {
            lblNamaBranch.Text = "YLID-JKT";
            btnJkt.Attributes.Add("class", "btn mb-1 btn-outline-warning active");
            btnCGK.Attributes.Add("class", "btn mb-1 btn-outline-warning");
            btnSUBSRG.Attributes.Add("class", "btn mb-1 btn-outline-warning");
            //GetDataTableSummaryRequestItem();
            GetTableEmailSummary();
            GetTableFFISSummary();
            GetTableYunasSummary();

        }

        protected void btnCGK_Click(object sender, EventArgs e)
        {
            lblNamaBranch.Text = "YLID-CGK";
            btnJkt.Attributes.Add("class", "btn mb-1 btn-outline-warning");
            btnCGK.Attributes.Add("class", "btn mb-1 btn-outline-warning active");
            btnSUBSRG.Attributes.Add("class", "btn mb-1 btn-outline-warning");
            //GetDataTableSummaryRequestItem();
            GetTableEmailSummary();
            GetTableFFISSummary();
            GetTableYunasSummary();
        }

        protected void btnSUBSRG_Click(object sender, EventArgs e)
        {
            lblNamaBranch.Text = "YLID-SUB";
            btnJkt.Attributes.Add("class", "btn mb-1 btn-outline-warning");
            btnCGK.Attributes.Add("class", "btn mb-1 btn-outline-warning");
            btnSUBSRG.Attributes.Add("class", "btn mb-1 btn-outline-warning active");
            //GetDataTableSummaryRequestItem();
            GetTableEmailSummary();
            GetTableFFISSummary();
            GetTableYunasSummary();
        }

        //protected void TableRequestItemSummary_RowDataBound(object sender, GridViewRowEventArgs e)
        //{

        //}

        //protected void TableRequestItemSummary_RowCommand(object sender, GridViewCommandEventArgs e)
        //{

        //}

        //protected void TableRequestItemSummary_SelectedIndexChanged(object sender, EventArgs e)
        //{
            
        //}

        protected void btGenerateExcel_Click(object sender, EventArgs e)
        {

        }

        protected void GetTableEmailSummary()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_DashboardSummary";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewSummaryEmail");
            sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableSummaryEmail.DataSource = dtb;
            TableSummaryEmail.DataBind();

            TableSummaryEmail.UseAccessibleHeader = true;
            TableSummaryEmail.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();
        }

        protected void GetTableYunasSummary()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_DashboardSummary";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewSummaryYunas");
            sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableSummaryYunas.DataSource = dtb;
            TableSummaryYunas.DataBind();

            TableSummaryYunas.UseAccessibleHeader = true;
            TableSummaryYunas.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();
        }

        protected void GetTableFFISSummary()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_DashboardSummary";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewSummaryFFIS");
            sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableSummaryFFIS.DataSource = dtb;
            TableSummaryFFIS.DataBind();

            TableSummaryFFIS.UseAccessibleHeader = true;
            TableSummaryFFIS.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();
        }

        protected void TableSummaryEmail_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }

        protected void TableSummaryEmail_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableSummaryEmail_SelectedIndexChanged(object sender, EventArgs e)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_DashboardSummary";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewDetailSummaryEmail");
            sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);
            sqlcomm.Parameters.AddWithValue("@request_type", TableSummaryEmail.SelectedRow.Cells[1].Text);


            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);
            using (DataTable dt = new DataTable())
            {
                //string sFileName = "JobListExport-" + System.DateTime.Now.Date + ".xlsx";
                //sFileName = sFileName.Replace("/", "");
                sda.Fill(dt);
                using (XLWorkbook wb = new XLWorkbook())
                {
                    wb.Worksheets.Add(dt, "Email Summary");
                    Response.Clear();
                    Response.Buffer = true;
                    Response.Charset = "";
                    //Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    //Response.AddHeader("content-disposition", "attachment; filename=JoblistExport.xlsx");
                    Response.ClearContent();
                    Response.AppendHeader("content-disposition", "attachment; filename=detail-email-summary.xlsx");
                    Response.ContentType = "application/excel";
                    using (MemoryStream MyMemoryStream = new MemoryStream())
                    {
                        wb.SaveAs(MyMemoryStream);
                        MyMemoryStream.WriteTo(Response.OutputStream);
                        Response.Flush();
                        Response.End();
                    }
                }
            }
        }

        protected void TableSummaryYunas_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }

        protected void TableSummaryYunas_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableSummaryYunas_SelectedIndexChanged(object sender, EventArgs e)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_DashboardSummary";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewDetailSummaryYunas");
            sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);
            sqlcomm.Parameters.AddWithValue("@request_type", TableSummaryEmail.SelectedRow.Cells[1].Text);


            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);
            using (DataTable dt = new DataTable())
            {
                //string sFileName = "JobListExport-" + System.DateTime.Now.Date + ".xlsx";
                //sFileName = sFileName.Replace("/", "");
                sda.Fill(dt);
                using (XLWorkbook wb = new XLWorkbook())
                {
                    wb.Worksheets.Add(dt, "Yunas Summary");
                    Response.Clear();
                    Response.Buffer = true;
                    Response.Charset = "";
                    //Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    //Response.AddHeader("content-disposition", "attachment; filename=JoblistExport.xlsx");
                    Response.ClearContent();
                    Response.AppendHeader("content-disposition", "attachment; filename=detail-yunas-summary.xlsx");
                    Response.ContentType = "application/excel";
                    using (MemoryStream MyMemoryStream = new MemoryStream())
                    {
                        wb.SaveAs(MyMemoryStream);
                        MyMemoryStream.WriteTo(Response.OutputStream);
                        Response.Flush();
                        Response.End();
                    }
                }
            }
        }

        protected void TableSummaryFFIS_SelectedIndexChanged(object sender, EventArgs e)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_DashboardSummary";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewDetailSummaryFFIS");
            sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);
            sqlcomm.Parameters.AddWithValue("@request_type", TableSummaryEmail.SelectedRow.Cells[1].Text);


            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);
            using (DataTable dt = new DataTable())
            {
                //string sFileName = "JobListExport-" + System.DateTime.Now.Date + ".xlsx";
                //sFileName = sFileName.Replace("/", "");
                sda.Fill(dt);
                using (XLWorkbook wb = new XLWorkbook())
                {
                    wb.Worksheets.Add(dt, "FFIS Summary");
                    Response.Clear();
                    Response.Buffer = true;
                    Response.Charset = "";
                    //Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    //Response.AddHeader("content-disposition", "attachment; filename=JoblistExport.xlsx");
                    Response.ClearContent();
                    Response.AppendHeader("content-disposition", "attachment; filename=detail-ffis-summary.xlsx");
                    Response.ContentType = "application/excel";
                    using (MemoryStream MyMemoryStream = new MemoryStream())
                    {
                        wb.SaveAs(MyMemoryStream);
                        MyMemoryStream.WriteTo(Response.OutputStream);
                        Response.Flush();
                        Response.End();
                    }
                }
            }
        }

        protected void TableSummaryFFIS_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableSummaryFFIS_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }

        protected void btnDownloadDoc_Click(object sender, ImageClickEventArgs e)
        {
            ImageButton btn = (ImageButton)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;

            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_DashboardSummary";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewDetailSummaryRequestItem");
            sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);
            sqlcomm.Parameters.AddWithValue("@item", row.Cells[1].Text);


            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);
            using (DataTable dt = new DataTable())
            {
                //string sFileName = "JobListExport-" + System.DateTime.Now.Date + ".xlsx";
                //sFileName = sFileName.Replace("/", "");
                sda.Fill(dt);
                using (XLWorkbook wb = new XLWorkbook())
                {
                    wb.Worksheets.Add(dt, "Item Out Summary");
                    Response.Clear();
                    Response.Buffer = true;
                    Response.Charset = "";
                    //Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    //Response.AddHeader("content-disposition", "attachment; filename=JoblistExport.xlsx");
                    Response.ClearContent();
                    Response.AppendHeader("content-disposition", "attachment; filename=detail-item-out-summary.xlsx");
                    Response.ContentType = "application/excel";
                    using (MemoryStream MyMemoryStream = new MemoryStream())
                    {
                        wb.SaveAs(MyMemoryStream);
                        MyMemoryStream.WriteTo(Response.OutputStream);
                        Response.Flush();
                        Response.End();
                    }
                }
            }
        }

        protected void btnViewDetail_Click(object sender, ImageClickEventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlDetailSummaryPerUser').modal();", true);
            ImageButton btn = (ImageButton)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;

            txtItem.Text= row.Cells[1].Text;
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_DashboardSummary";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewSummaryRequestItemPerRequester");
            sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);
            sqlcomm.Parameters.AddWithValue("@item", row.Cells[1].Text);
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableDetailSummaryPerUser.DataSource = dtb;
            TableDetailSummaryPerUser.DataBind();

            TableDetailSummaryPerUser.UseAccessibleHeader = true;
            TableDetailSummaryPerUser.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();

        }

        protected void TableDetailSummaryPerUser_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }

        protected void TableDetailSummaryPerUser_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableDetailSummaryPerUser_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void btnViewDetailPerUser_Click(object sender, ImageClickEventArgs e)
        {
            ImageButton btn = (ImageButton)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;

            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_DashboardSummary";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewDetailSummaryRequestItemPerRequester");
            sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);
            sqlcomm.Parameters.AddWithValue("@item", txtItem.Text);
            sqlcomm.Parameters.AddWithValue("@nik", row.Cells[1].Text);


            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);
            using (DataTable dt = new DataTable())
            {
                //string sFileName = "JobListExport-" + System.DateTime.Now.Date + ".xlsx";
                //sFileName = sFileName.Replace("/", "");
                sda.Fill(dt);
                using (XLWorkbook wb = new XLWorkbook())
                {
                    wb.Worksheets.Add(dt, "Item Out Summary Per User");
                    Response.Clear();
                    Response.Buffer = true;
                    Response.Charset = "";
                    //Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    //Response.AddHeader("content-disposition", "attachment; filename=JoblistExport.xlsx");
                    Response.ClearContent();
                    Response.AppendHeader("content-disposition", "attachment; filename=detail-item-out-summary-per-user.xlsx");
                    Response.ContentType = "application/excel";
                    using (MemoryStream MyMemoryStream = new MemoryStream())
                    {
                        wb.SaveAs(MyMemoryStream);
                        MyMemoryStream.WriteTo(Response.OutputStream);
                        Response.Flush();
                        Response.End();
                    }
                }
            }
        }

    }
}