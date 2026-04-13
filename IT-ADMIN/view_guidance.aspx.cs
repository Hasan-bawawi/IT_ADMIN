using DocumentFormat.OpenXml.Spreadsheet;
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
    public partial class view_guidance : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string tittle = Request.QueryString["tittle"];
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Guidance_View";
            sqlcomm.CommandType = CommandType.StoredProcedure;

            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "view_detail");
            sqlcomm.Parameters.AddWithValue("@tittle", tittle);

            SqlDataReader dr = sqlcomm.ExecuteReader();
            if (dr.Read())
            {
                lbTittle.Text = dr["tittle"].ToString();
                txtIsi.Text = dr["isi_guidance"].ToString();
                txtCreateBy.Text = dr["createby"].ToString();
                txtCreateDate.Text = dr["create_date"].ToString();
                txtModifby.Text = dr["modifiedby"].ToString();
                txtModifDate.Text = dr["modified_date"].ToString();
                lbkodeGuidance.Text = dr["kode_guidance"].ToString();
            }
            Con.Close();
        }

        protected void btnEditForm_Click(object sender, EventArgs e)
        {
            if (lbkodeGuidance.Text == "")
            {
                Response.Redirect("edit_guidance.aspx?kode_guidance=" + 0);
            }
            else
            {
                Response.Redirect("edit_guidance.aspx?kode_guidance=" + (lbkodeGuidance.Text));
            }
        }

    }
}