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
    public partial class PhaseActivity : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            lblNamaBranch.Text = Session["nama_branch"].ToString();
            btnSave.Enabled = true;
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
            if (!IsPostBack)
            {
                GetPhaseTypeData();
                BindDataTableActivity();
            }
        }

        protected void GetPhaseTypeData()
        {
            ddlPhaseType.Items.Clear();
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);

            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Master_PhaseType";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "View");
            sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);
            SqlDataReader dr;


            try
            {
                ListItem newItem = new ListItem();
                newItem.Text = "<Select Phase>";
                newItem.Value = "0";
                ddlPhaseType.Items.Add(newItem);

                Con.Open();
                dr = sqlcomm.ExecuteReader();

                while (dr.Read())
                {
                    newItem = new ListItem();
                    newItem.Text = dr["phase_type_name"].ToString();
                    newItem.Value = dr["id"].ToString();
                    ddlPhaseType.Items.Add(newItem);
                }
                dr.Close();
            }
            catch (Exception err)
            {
                //TODO
            }
            finally
            {
                Con.Close();
            }
        }

        protected void BindDataTableActivity()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Master_PhaseActivity";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "View");
            sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TablePhaseActivity.DataSource = dtb;
            TablePhaseActivity.DataBind();
            TablePhaseActivity.UseAccessibleHeader = true;
            TablePhaseActivity.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();
        }

        protected void ddlPhaseType_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Master_PhaseActivity";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@id", Convert.ToInt32(hlbID.Value == "" ? "0" : hlbID.Value));
            sqlcomm.Parameters.AddWithValue("@activities_name", txtActivityName.Value);
            sqlcomm.Parameters.AddWithValue("@phase_type_name", ddlPhaseType.SelectedItem.Text.ToString());
            sqlcomm.Parameters.AddWithValue("@StatementType", "Add");
            sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);

            sqlcomm.ExecuteNonQuery();
            ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "text", "Func()", true);
            BindDataTableActivity();
            GetPhaseTypeData();
            btnSave.Enabled = true;
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
            Response.Redirect("PhaseActivity.aspx");
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Master_PhaseActivity";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@id", hlbID.Value);
            sqlcomm.Parameters.AddWithValue("@activities_name", txtActivityName.Value);
            sqlcomm.Parameters.AddWithValue("@phase_type_name", ddlPhaseType.SelectedItem.Text.ToString());
            sqlcomm.Parameters.AddWithValue("@StatementType", "Update");


            sqlcomm.ExecuteNonQuery();
            ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "text", "Func2()", true);
            BindDataTableActivity();
            btnSave.Enabled = true;
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
            Response.Redirect("PhaseActivity.aspx");
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Master_PhaseActivity";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@id", hlbID.Value);
            sqlcomm.Parameters.AddWithValue("@StatementType", "Delete");


            sqlcomm.ExecuteNonQuery();
            ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "text", "Func3()", true);
            BindDataTableActivity();
            btnSave.Enabled = true;
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
            Response.Redirect("PhaseActivity.aspx");
        }

        protected void TablePhaseActivity_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TablePhaseActivity_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlPhaseType.SelectedItem.Text = TablePhaseActivity.SelectedRow.Cells[3].Text.ToString();
            hlbID.Value = TablePhaseActivity.SelectedRow.Cells[1].Text.ToString();
            txtActivityName.Value = TablePhaseActivity.SelectedRow.Cells[2].Text.ToString();
            BindDataTableActivity();
        }
    }
}