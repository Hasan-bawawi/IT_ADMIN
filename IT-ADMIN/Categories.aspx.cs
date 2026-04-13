using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


namespace IT_ADMIN
{
    public partial class Categories : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            lblNamaBranch.Text = Session["nama_branch"].ToString();
            if (!IsPostBack)
            {
                BindDataTableCategories();
                divBtnSave.Visible = false;
                divBtnUpdate.Visible = false;
                txtCategory.Disabled = true;

                btnDelete.Attributes.Add("onclick", "javascript:return DeleteConfirm()");
            }
        }

        protected void BindDataTableCategories()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Categories";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "View");
            
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableCategories.DataSource = dtb;
            TableCategories.DataBind();
            TableCategories.UseAccessibleHeader = true;
            TableCategories.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Categories";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "Save");
            sqlcomm.Parameters.AddWithValue("@id_kategori", Convert.ToInt32(txtCode.Value == "" ? "0" : txtCode.Value));
            sqlcomm.Parameters.AddWithValue("@nama_kategori", txtCategory.Value.Trim());
            
            sqlcomm.ExecuteNonQuery();
            Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
            Con.Close();
            divBtnSave.Visible = true;
            divBtnUpdate.Visible = false;
            txtCategory.Disabled = true;
            BindDataTableCategories();
            
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Categories";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "Update");
            sqlcomm.Parameters.AddWithValue("@id_kategori", txtCode.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@nama_kategori", txtCategory.Value.Trim());
            
            sqlcomm.ExecuteNonQuery();
            Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncUpdate();", true);
            Con.Close();
            divBtnSave.Visible = true;
            divBtnUpdate.Visible = false;
            txtCategory.Disabled = true;
            BindDataTableCategories();
        }

        protected void TableCategories_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableCategories_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        protected void btnEdit_Click(object sender, EventArgs e)
        {
            divBtnSave.Visible = false;
            divBtnUpdate.Visible = true;
            txtCategory.Disabled = false;

            LinkButton btn = (LinkButton)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;

            txtCategory.Value = row.Cells[2].Text.ToString();
            txtCode.Value = row.Cells[1].Text.ToString();

            BindDataTableCategories();
        }

        protected void btnNew_Click(object sender, EventArgs e)
        {
            txtCategory.Disabled = false;
            divBtnSave.Visible = true;
            divBtnUpdate.Visible = false;
            BindDataTableCategories();
        }

        protected void DeleteRecord(int empid)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Categories";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "Delete");
            sqlcomm.Parameters.AddWithValue("@id_kategori", empid);

            sqlcomm.ExecuteNonQuery();
            Con.Close();
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            foreach (GridViewRow grow in TableCategories.Rows)
            {
                //Searching CheckBox("chkSelect") in an individual row of Grid  
                CheckBox chkdel = (CheckBox)grow.FindControl("chkSelect");
                //If CheckBox is checked than delete the record with particular empid  
                if (chkdel.Checked)
                {
                    int empid = Convert.ToInt32(grow.Cells[1].Text);
                    DeleteRecord(empid);
                }
            }
            //Displaying the Data in GridView  
            BindDataTableCategories();
            Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncDelete();", true);
        }
    }
}