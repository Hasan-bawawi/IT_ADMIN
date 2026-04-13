using DocumentFormat.OpenXml.Bibliography;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IT_ADMIN
{
    public partial class it_guidance_create : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            lblNamaBranch.Text = Session["nama_branch"].ToString();
            hlbNIK.Text = Session["nik"].ToString();
            if (!IsPostBack)
            {
                GetKategoriData();
                int a;
                string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                SqlConnection Con = new SqlConnection(path);
                Con.Open();
                string query = "select Max(Cast(no as Int)) from Guidance";
                SqlCommand cmd = new SqlCommand(query, Con);
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    string val = dr[0].ToString();
                    if (val == "")
                    {
                        lbkodeGuidance.Text = "GUI-01";
                    }
                    else
                    {
                        a = Convert.ToInt32(dr[0].ToString());
                        a = a + 1;
                        lbkodeGuidance.Text = "GUI-0" + a.ToString();
                    }
                }
            }
        }

        protected void SaveData()
        {
            if (TitleGuidance.Value == "" && KeywordGuidance.Value == "")
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "EmptyData();", true);
            }
            else
            {
                string value = Request.Form["txtTest"];
                string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                SqlConnection Con = new SqlConnection(path);
                Con.Open();
                SqlCommand sqlcomm = new SqlCommand();
                sqlcomm.CommandText = "sp_IT_STOCK_Guidance_Add";
                sqlcomm.CommandType = CommandType.StoredProcedure;
                sqlcomm.Connection = Con;
                sqlcomm.Parameters.AddWithValue("@no", Convert.ToInt32(hlbID.Text == "" ? "0" : hlbID.Text));
                sqlcomm.Parameters.AddWithValue("@kode_guidance", lbkodeGuidance.Text);
                sqlcomm.Parameters.AddWithValue("@tittle", TitleGuidance.Value.Trim());
                sqlcomm.Parameters.AddWithValue("@isi_guidance", value);
                sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);
                sqlcomm.Parameters.AddWithValue("@kategori", ddlKategori.SelectedValue);
                sqlcomm.Parameters.AddWithValue("@keyword", KeywordGuidance.Value);
                sqlcomm.Parameters.AddWithValue("@createby", hlbNIK.Text);
                sqlcomm.Parameters.AddWithValue("@modifiedby", hlbNIK.Text);
                //sqlcomm.Parameters.AddWithValue("@file_guidance", SqlDbType.VarChar).Value = filename1;
                //sqlcomm.Parameters.AddWithValue("@FileFormat", SqlDbType.VarChar).Value = type;
                //sqlcomm.Parameters.AddWithValue("@FileUpload", SqlDbType.Binary).Value = bytes;

                sqlcomm.ExecuteNonQuery();
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
                Con.Close();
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

        protected void ddlKategori_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            SaveData();
        }
    }
}