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
    public partial class input_new_request_item : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            lblNamaBranch.Value = Session["nama_branch"].ToString();

            if (!Page.IsPostBack)
            {
                GetDataApprover();
                GetDataITSupport();

                int a;
                string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                SqlConnection Con = new SqlConnection(path);
                Con.Open();
                string query = "select Max(Cast(id as Int)) from RequestItem";
                SqlCommand cmd = new SqlCommand(query, Con);
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    string val = dr[0].ToString();
                    if (val == "")
                    {
                        txtTicketNo.Value = "REQITEM-01";
                    }
                    else
                    {
                        a = Convert.ToInt32(dr[0].ToString());
                        a = a + 1;
                        txtTicketNo.Value = "REQITEM-0" + a.ToString();
                    }
                }
            }
        }

        protected void GetDataITSupport()
        {
            ddlITSupport.Items.Clear();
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
                ddlITSupport.Items.Add(newItem);

                Con.Open();
                dr = sqlcomm.ExecuteReader();

                while (dr.Read())
                {
                    newItem = new ListItem();
                    newItem.Text = dr["fullname"].ToString();
                    newItem.Value = dr["nik"].ToString();
                    ddlITSupport.Items.Add(newItem);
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

        protected void GetDataApprover()
        {
            ddlApproved.Items.Clear();
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);

            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Employees";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewApprover");


            SqlDataReader dr;


            try
            {
                ListItem newItem = new ListItem();
                newItem.Text = "<Select PIC>";
                newItem.Value = "0";
                ddlApproved.Items.Add(newItem);

                Con.Open();
                dr = sqlcomm.ExecuteReader();

                while (dr.Read())
                {
                    newItem = new ListItem();
                    newItem.Text = dr["fullname"].ToString();
                    newItem.Value = dr["nik"].ToString();
                    ddlApproved.Items.Add(newItem);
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

        protected void ddlDescription_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void btnItemNew_Click(object sender, EventArgs e)
        {

        }

        protected void btnSave_Click(object sender, EventArgs e)
        {

        }

        protected void btnApp_Click(object sender, EventArgs e)
        {

        }

        protected void btnITsupport_Click(object sender, EventArgs e)
        {

        }

        protected void ddlApproved_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void ddlITSupport_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void ddlRequester_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}