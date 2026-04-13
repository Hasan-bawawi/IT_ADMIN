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
    public partial class Item : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            
            lblNamaBranch.Text = Session["nama_branch"].ToString();
            if (!IsPostBack)
            {
                divBtnSave.Visible = false;
                divBtnUpdate.Visible = false;

                txtType.Disabled = true;

                GetKategoriData();
                GetItemNameData();
                GetMerkData();
                BindDataTableBarang();
                btnDelete.Attributes.Add("onclick", "javascript:return DeleteConfirm()");

                if (lblNamaBranch.Text == "YLID-JKT")
                {
                    int a;
                    string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                    SqlConnection Con = new SqlConnection(path);
                    Con.Open();
                    string query = "select Max(Cast(id_barang as Int)) from Barang";
                    SqlCommand cmd = new SqlCommand(query, Con);
                    SqlDataReader dr = cmd.ExecuteReader();
                    if (dr.Read())
                    {
                        string val = dr[0].ToString();
                        if (val == "")
                        {
                            txtCode.Value = "YIDOFF-01";
                        }
                        else
                        {
                            a = Convert.ToInt32(dr[0].ToString());
                            a = a + 1;
                            txtCode.Value = "YIDOFF-0" + a.ToString();
                        }
                    }
                }
                else if(lblNamaBranch.Text == "YLID-CGK")
                {
                    int a;
                    string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                    SqlConnection Con = new SqlConnection(path);
                    Con.Open();
                    string query = "select Max(Cast(id_barang as Int)) from Barang";
                    SqlCommand cmd = new SqlCommand(query, Con);
                    SqlDataReader dr = cmd.ExecuteReader();
                    if (dr.Read())
                    {
                        string val = dr[0].ToString();
                        if (val == "")
                        {
                            txtCode.Value = "YIDCGK-01";
                        }
                        else
                        {
                            a = Convert.ToInt32(dr[0].ToString());
                            a = a + 1;
                            txtCode.Value = "YIDCGK-0" + a.ToString();
                        }
                    }
                }
                else
                {
                    int a;
                    string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                    SqlConnection Con = new SqlConnection(path);
                    Con.Open();
                    string query = "select Max(Cast(id_barang as Int)) from Barang";
                    SqlCommand cmd = new SqlCommand(query, Con);
                    SqlDataReader dr = cmd.ExecuteReader();
                    if (dr.Read())
                    {
                        string val = dr[0].ToString();
                        if (val == "")
                        {
                            txtCode.Value = "YIDSUB-01";
                        }
                        else
                        {
                            a = Convert.ToInt32(dr[0].ToString());
                            a = a + 1;
                            txtCode.Value = "YIDSUB-0" + a.ToString();
                        }
                    }
                }
                
            }
        }

        protected void GetKodeItem()
        {

        }

        protected void BindDataTableBarang()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Items";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "View");
            sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableItem.DataSource = dtb;
            TableItem.DataBind();

            TableItem.UseAccessibleHeader = true;
            TableItem.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();


        }

        protected void GetKategoriData()
        {
            ddlKategori.Items.Clear();
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);

            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Items";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "AddCategories");
            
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
                    newItem.Text = dr["nama_kategori"].ToString();
                    newItem.Value = dr["id_kategori"].ToString();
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

        protected void GetItemNameData()
        {
            ddlItemName.Items.Clear();
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);

            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Items";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "AddItemName");

            SqlDataReader dr;


            try
            {
                ListItem newItem = new ListItem();
                newItem.Text = "<Select Item>";
                newItem.Value = "0";
                ddlItemName.Items.Add(newItem);

                Con.Open();
                dr = sqlcomm.ExecuteReader();

                while (dr.Read())
                {
                    newItem = new ListItem();
                    newItem.Text = dr["item_name"].ToString();
                    newItem.Value = dr["id"].ToString();
                    ddlItemName.Items.Add(newItem);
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

        protected void GetMerkData()
        {
            ddlMerk.Items.Clear();
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);

            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Items";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "AddMerk");

            SqlDataReader dr;


            try
            {
                ListItem newItem = new ListItem();
                newItem.Text = "NO BRAND";
                newItem.Value = "0";
                ddlMerk.Items.Add(newItem);

                Con.Open();
                dr = sqlcomm.ExecuteReader();

                while (dr.Read())
                {
                    newItem = new ListItem();
                    newItem.Text = dr["merk_name"].ToString();
                    newItem.Value = dr["id"].ToString();
                    ddlMerk.Items.Add(newItem);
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

        protected void SaveDataBarang()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Items";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "Save");
            sqlcomm.Parameters.AddWithValue("@id_barang", Convert.ToInt32(hlbID.Value == "" ? "0" : hlbID.Value));
            sqlcomm.Parameters.AddWithValue("@kode_barang", txtCode.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@merk", ddlMerk.SelectedItem.Text.ToString());
            sqlcomm.Parameters.AddWithValue("@tipe", txtType.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@kategori", ddlKategori.SelectedItem.Text.ToString());
            sqlcomm.Parameters.AddWithValue("@nama_barang", ddlItemName.SelectedItem.Text.ToString());
            sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);
            sqlcomm.Parameters.AddWithValue("@stock_criteria", ddlCriteria.SelectedItem.Text.ToString());

            sqlcomm.ExecuteNonQuery();

            Con.Close();
        }

        protected void SaveDataStok()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Items";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "AddNewStock");
            sqlcomm.Parameters.AddWithValue("@id", Convert.ToInt32(hlbID.Value == "" ? "0" : hlbID.Value));
            sqlcomm.Parameters.AddWithValue("@kode_barang", txtCode.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@jumlah_stok", "0");
            sqlcomm.Parameters.AddWithValue("@jumlah_stok_return", "0");
            sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);
            sqlcomm.ExecuteNonQuery();
            Con.Close();
        }

        protected void ddlKategori_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            SaveDataBarang();
            SaveDataStok();
            Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
            divBtnSave.Visible = false;
            divBtnUpdate.Visible = false;
            BindDataTableBarang();
           
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Items";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "Update");
            sqlcomm.Parameters.AddWithValue("@kode_barang", txtCode.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@merk", ddlMerk.SelectedItem.Text.ToString());
            sqlcomm.Parameters.AddWithValue("@tipe", txtType.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@kategori", ddlKategori.SelectedItem.Text.ToString());
            sqlcomm.Parameters.AddWithValue("@nama_barang", ddlItemName.SelectedItem.Text.ToString());
            sqlcomm.Parameters.AddWithValue("@stock_criteria", ddlCriteria.SelectedItem.Text.ToString());

            sqlcomm.ExecuteNonQuery();
            Con.Close();
            Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
            divBtnSave.Visible = false;
            divBtnUpdate.Visible = false;
            BindDataTableBarang();
        }

        protected void DeleteRecord(string empid)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Items";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "Delete");
            sqlcomm.Parameters.AddWithValue("@kode_barang", empid);

            sqlcomm.ExecuteNonQuery();
            Con.Close();
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            foreach (GridViewRow grow in TableItem.Rows)
            {
                //Searching CheckBox("chkSelect") in an individual row of Grid  
                CheckBox chkdel = (CheckBox)grow.FindControl("chkSelect");
                //If CheckBox is checked than delete the record with particular empid  
                if (chkdel.Checked)
                {
                    string empid = grow.Cells[1].Text;
                    DeleteRecord(empid);
                }
            }
            //Displaying the Data in GridView  
            BindDataTableBarang();
            Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncDelete();", true);
        }

        protected void TableItem_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableItem_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        protected void ddlItemName_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void ddlMerk_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void ddlCriteria_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void btnNew_Click(object sender, EventArgs e)
        {
            divBtnSave.Visible = true;
            divBtnUpdate.Visible = false;

            txtType.Disabled = false;
            BindDataTableBarang();
        }

        protected void btnEdit_Click(object sender, EventArgs e)
        {
            divBtnSave.Visible = false;
            divBtnUpdate.Visible = true;
            txtType.Disabled = false;
            LinkButton btn = (LinkButton)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;

            ddlItemName.SelectedItem.Text = row.Cells[2].Text.ToString();
            txtCode.Value = row.Cells[1].Text.ToString();
            ddlMerk.SelectedItem.Text = row.Cells[3].Text.ToString();
            txtType.Value = row.Cells[4].Text.ToString();
            ddlKategori.SelectedItem.Text = row.Cells[5].Text.ToString();
            ddlCriteria.SelectedItem.Text = row.Cells[7].Text.ToString();
            BindDataTableBarang();


        }
    }
}