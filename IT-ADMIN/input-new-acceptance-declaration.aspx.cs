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
    public partial class input_new_acceptance_declaration : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            
            lblNamaBranch.Text = Session["nama_branch"].ToString();
            


            if (!Page.IsPostBack)
            {
                GetDataPICGiver();
                GetDataAcknowledged();
                
                int a;
                string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                SqlConnection Con = new SqlConnection(path);
                Con.Open();
                string query = "select Max(Cast(id as Int)) from AcceptanceDeclaration";
                SqlCommand cmd = new SqlCommand(query, Con);
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    string val = dr[0].ToString();
                    if (val == "")
                    {
                        txtFormNo.Value = "ITACC-01";
                    }
                    else
                    {
                        a = Convert.ToInt32(dr[0].ToString());
                        a = a + 1;
                        txtFormNo.Value = "ITACC-0" + a.ToString();
                    }
                }
            }

        }

        protected void GetDataPICGiver()
        {
            ddlGivenBy.Items.Clear();
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);

            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Employees";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewITDevelopSystem");


            SqlDataReader dr;


            try
            {
                ListItem newItem = new ListItem();
                newItem.Text = "<Select PIC>";
                newItem.Value = "0";
                ddlGivenBy.Items.Add(newItem);

                Con.Open();
                dr = sqlcomm.ExecuteReader();

                while (dr.Read())
                {
                    newItem = new ListItem();
                    newItem.Text = dr["fullname"].ToString();
                    newItem.Value = dr["nik"].ToString();
                    ddlGivenBy.Items.Add(newItem);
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

        protected void GetDataAcknowledged()
        {
            ddlAcknowledge.Items.Clear();
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);

            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Employees";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewApproverManagerUp");


            SqlDataReader dr;


            try
            {
                ListItem newItem = new ListItem();
                newItem.Text = "<Select PIC>";
                newItem.Value = "0";
                ddlAcknowledge.Items.Add(newItem);

                Con.Open();
                dr = sqlcomm.ExecuteReader();

                while (dr.Read())
                {
                    newItem = new ListItem();
                    newItem.Text = dr["fullname"].ToString();
                    newItem.Value = dr["nik"].ToString();
                    ddlAcknowledge.Items.Add(newItem);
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

       

        protected void btnSave_Click(object sender, EventArgs e)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_RequestAcceptanceDeclaration";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "Save");
            sqlcomm.Parameters.AddWithValue("@id", Convert.ToInt32(hlbID.Value == "" ? "0" : hlbID.Value));
            sqlcomm.Parameters.AddWithValue("@form_no", txtFormNo.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@request_date", txtReqDate.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@nik_received", txtNikRecivied.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@nik_acknowledged", hlbnikapprover.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@nik_itsupport", hlbnikgiven.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@comp_name", txtCompName.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@item", ddlItem.SelectedItem.Text.ToString());
            sqlcomm.Parameters.AddWithValue("@no_asset", txtNoAsset.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@type_merk", txtType.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@processor", txtProcessor.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@memory", txtMemmory.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@harddisk", txtHdd.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@charger", ckCharger.Checked);
            sqlcomm.Parameters.AddWithValue("@bag", ckBag.Checked);
            sqlcomm.Parameters.AddWithValue("@mouse", ckMouse.Checked);
            sqlcomm.Parameters.AddWithValue("@headset", ckheadset.Checked);
            sqlcomm.Parameters.AddWithValue("@remaks", txtRemaks.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@status", "Complete");
            sqlcomm.Parameters.AddWithValue("@status_approve", "APPROVE");
            sqlcomm.Parameters.AddWithValue("@nama_branch", ddlBranch.SelectedItem.Text.ToString());
            sqlcomm.Parameters.AddWithValue("@intune", ckIntune.Checked);
            sqlcomm.Parameters.AddWithValue("@office_365", ckOffice365.Checked);
            sqlcomm.Parameters.AddWithValue("@other", ckOther.Checked);
            sqlcomm.ExecuteNonQuery();
            Con.Close();

            Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "Func();", true);

        }

        protected void ddlItem_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void ddlGivenBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            hlbnikgiven.Value = ddlGivenBy.SelectedItem.Value;
        }

        protected void ddlAcknowledge_SelectedIndexChanged(object sender, EventArgs e)
        {
            hlbnikapprover.Value=ddlAcknowledge.SelectedItem.Value;
        }

        protected void ddlBranch_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}