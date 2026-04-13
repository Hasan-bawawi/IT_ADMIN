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
    public partial class PhaseType : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            lblNamaBranch.Text = Session["nama_branch"].ToString();
            BindDataTablePhaseType();
        }

        protected void BindDataTablePhaseType()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Master_PhaseType";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "View");
            sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TablePhaseType.DataSource = dtb;
            TablePhaseType.DataBind();
            TablePhaseType.UseAccessibleHeader = true;
            TablePhaseType.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Master_PhaseType";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@id", Convert.ToInt32(txtCode.Value == "" ? "0" : txtCode.Value));
            sqlcomm.Parameters.AddWithValue("@phase_type_name", txtPhaseTypeName.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);
            sqlcomm.Parameters.AddWithValue("@StatementType", "Add");


            sqlcomm.ExecuteNonQuery();
            Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
            Con.Close();
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Master_PhaseType";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@id", txtCode.Value);
            sqlcomm.Parameters.AddWithValue("@phase_type_name", txtPhaseTypeName.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@StatementType", "Update");


            sqlcomm.ExecuteNonQuery();
            Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncUpdate();", true);
            Con.Close();
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Master_PhaseType";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@id", txtCode.Value);
            sqlcomm.Parameters.AddWithValue("@StatementType", "Delete");


            sqlcomm.ExecuteNonQuery();
            Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncDelete();", true);
            Con.Close();
        }

        protected void TablePhaseType_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TablePhaseType_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtPhaseTypeName.Value = TablePhaseType.SelectedRow.Cells[2].Text.ToString();
            txtCode.Value = TablePhaseType.SelectedRow.Cells[1].Text.ToString();
            BindDataTablePhaseType();
        }
    }
}