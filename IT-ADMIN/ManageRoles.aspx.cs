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
    public partial class ManageRoles : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            lblNamaBranch.Value = Session["nama_branch"].ToString();
            
        }
        
        protected void GetDataEmploye()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Employees";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewEmployeeRegistered");
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableEmployees.DataSource = dtb;
            TableEmployees.DataBind();

            TableEmployees.UseAccessibleHeader = true;
            TableEmployees.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();
        }

        protected void TableEmployees_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }

        protected void TableEmployees_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableEmployees_SelectedIndexChanged(object sender, EventArgs e)
        {
                txtNIK.Value = TableEmployees.SelectedRow.Cells[3].Text.ToString();
                txtFullname.Value = TableEmployees.SelectedRow.Cells[2].Text.ToString();
                txtSection.Value = TableEmployees.SelectedRow.Cells[6].Text.ToString();
                txtDivision.Value = TableEmployees.SelectedRow.Cells[5].Text.ToString();
                ddlLevelAccess.SelectedItem.Text = TableEmployees.SelectedRow.Cells[10].Text.ToString();
                ckUserYunas.Checked = Convert.ToBoolean(TableEmployees.SelectedRow.Cells[11].Text.ToString());
                ckUserReqDevSystem.Checked = Convert.ToBoolean(TableEmployees.SelectedRow.Cells[12].Text.ToString());
        }

        protected void ddlAccessRole_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void ddlLevelAccess_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void ddlStatusRole_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void btnUser_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlEmployees').modal();", true);
            GetDataEmploye();
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Employees";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "UpdateRole");
            sqlcomm.Parameters.AddWithValue("@level_user", ddlLevelAccess.SelectedItem.Text);
            sqlcomm.Parameters.AddWithValue("@user_approval_yunas", ckUserYunas.Checked);
            sqlcomm.Parameters.AddWithValue("@user_request_system", ckUserReqDevSystem.Checked);
            sqlcomm.Parameters.AddWithValue("@nik", txtNIK.Value);

            sqlcomm.ExecuteNonQuery();
            Con.Close();

            Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
        }
    }
}