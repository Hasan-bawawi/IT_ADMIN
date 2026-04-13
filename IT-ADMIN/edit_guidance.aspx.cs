using Newtonsoft.Json;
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
    public partial class edit_guidance : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            lblNamaBranch.Text = Session["nama_branch"].ToString();
            hlbNIK.Text = Session["nik"].ToString();

            if (!IsPostBack)
            {
                GetKategoriData();
                string kode_guidance = Request.QueryString["kode_guidance"];
                string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                using (SqlConnection con = new SqlConnection(path))
                {
                    SqlCommand sqlcomm = new SqlCommand();
                    sqlcomm.CommandText = "sp_IT_STOCK_Guidance_View";
                    sqlcomm.CommandType = CommandType.StoredProcedure;
                    sqlcomm.Connection = con;
                    sqlcomm.Parameters.AddWithValue("@StatementType", "view_detail_edit");
                    sqlcomm.Parameters.AddWithValue("@kode_guidance", kode_guidance);
                    con.Open();
                    using (SqlDataReader rdr = sqlcomm.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            Session.Add("id_kategori_edit", (string)rdr["id_kategori_edit"].ToString());
                            Session.Add("nama_kategori_edit", (string)rdr["nama_kategori_edit"].ToString());
                            Session.Add("keyword_edit", (string)rdr["keyword_edit"].ToString());
                            Session.Add("tittle_edit", (string)rdr["tittle_edit"].ToString());
                            Session.Add("kode_guidance_edit", (string)rdr["kode_guidance_edit"].ToString());
                            Session.Add("isi_guidance_edit", (string)rdr["isi_guidance_edit"].ToString());
                        }
                    }
                    sqlcomm.Dispose();
                    con.Close();
                    con.Dispose();
                }
                ddlKategori.SelectedValue = Session["id_kategori_edit"].ToString();
                ddlKategori.SelectedItem.Text = Session["nama_kategori_edit"].ToString();
                KeywordGuidance.Value = Session["keyword_edit"].ToString();
                TitleGuidance.Value = Session["tittle_edit"].ToString();
                lbkodeGuidance.Text = Session["kode_guidance_edit"].ToString();
                string retrievedValue = Session["isi_guidance_edit"].ToString();
                summernoteEditor.Value = retrievedValue;
            }

            

        }

        protected void GetKategoriData()
        {
            ddlKategori.Items.Clear();
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);

            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_GUIKategori_AddKategori";
            sqlcomm.CommandType = CommandType.StoredProcedure;

            sqlcomm.Connection = Con;

            SqlDataReader dr;


            try
            {
                ListItem newItem = new ListItem();
                newItem.Text = "<Select Categories>";
                newItem.Value = "0";
                ddlKategori.Items.Add(newItem);

                Con.Open();
                dr = sqlcomm.ExecuteReader();

                while (dr.Read())
                {
                    newItem = new ListItem();
                    newItem.Text = dr["gui_kategori"].ToString();
                    newItem.Value = dr["id_GuiKategori"].ToString();
                    ddlKategori.Items.Add(newItem);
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

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            string kode_guidance = Request.QueryString["kode_guidance"];
            if (TitleGuidance.Value == "" && KeywordGuidance.Value == "")
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "EmptyData();", true);
            }
            else
            {
                //string updatedContent = Request.Form["updatedContent"];
                string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                SqlConnection Con = new SqlConnection(path);
                Con.Open();
                SqlCommand sqlcomm = new SqlCommand();
                sqlcomm.CommandText = "sp_IT_STOCK_Guidance_View";
                sqlcomm.CommandType = CommandType.StoredProcedure;
                sqlcomm.Connection = Con;
                sqlcomm.Parameters.AddWithValue("@StatementType", "update");
                sqlcomm.Parameters.AddWithValue("@kode_guidance", kode_guidance);
                sqlcomm.Parameters.AddWithValue("@tittle", TitleGuidance.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@isi_guidance", summernoteEditor.Value);
                sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);
                sqlcomm.Parameters.AddWithValue("@kategori", ddlKategori.SelectedValue);
                sqlcomm.Parameters.AddWithValue("@keyword", KeywordGuidance.Value);
                sqlcomm.Parameters.AddWithValue("@modifiedby", hlbNIK.Text);
                sqlcomm.ExecuteNonQuery();
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncUpdate();", true);
                Con.Close();
            }
        }

        protected void ddlKategori_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}