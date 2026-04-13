using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IT_ADMIN
{
    public partial class backup_db_checking : System.Web.UI.Page
    {
        string nik_sys_it_jkt = WebConfigurationManager.AppSettings["nik_sys_it_jkt"];
        string nik_sys_peb_jkt = WebConfigurationManager.AppSettings["nik_sys_peb_jkt"];
        string nik_sys_pib_jkt = WebConfigurationManager.AppSettings["nik_sys_pib_jkt"];
        string nik_sys_manifest_export_jkt = WebConfigurationManager.AppSettings["nik_sys_manifest_export_jkt"];
        string nik_sys_manifest_import_jkt = WebConfigurationManager.AppSettings["nik_sys_manifest_import_jkt"];
        string nik_sys_it_cgk = WebConfigurationManager.AppSettings["nik_sys_it_cgk"];
        string nik_sys_peb_cgk = WebConfigurationManager.AppSettings["nik_sys_peb_cgk"];
        string nik_sys_pib_cgk = WebConfigurationManager.AppSettings["nik_sys_pib_cgk"];
        string nik_sys_manifest_export_cgk = WebConfigurationManager.AppSettings["nik_sys_manifest_export_cgk"];
        string nik_sys_manifest_import_cgk = WebConfigurationManager.AppSettings["nik_sys_manifest_import_cgk"];

        protected void Page_Load(object sender, EventArgs e)
        {
            txtLocation.Value = Session["nama_branch"].ToString();
            hlbnikpic.Value = Session["nik"].ToString();
            txtPIC.Value = Session["fullname"].ToString();
            txtSection.Value = Session["section"].ToString();
        }

        protected void GetTableBackupDBIT_JKT()
        {
            string _Submonth = txtMonth.Value;
            string _getMonth = _Submonth.Substring(0, _Submonth.Length - 5);

            string _Subyears = txtMonth.Value;
            string _getYears = _Subyears.Substring(3, 4);

            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_BackupDBLog";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewJKT");
            sqlcomm.Parameters.AddWithValue("@month", _getMonth);
            sqlcomm.Parameters.AddWithValue("@years", _getYears);

            sqlcomm.Connection = Con;

            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableBackupDBLogJKT.DataSource = dtb;
            TableBackupDBLogJKT.DataBind();

            TableBackupDBLogJKT.Columns[1].Visible = false;

            TableBackupDBLogJKT.UseAccessibleHeader = true;
            TableBackupDBLogJKT.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();
        }

        protected void GetTableBackupDBOFF_PEB()
        {
            string _Submonth = txtMonth.Value;
            string _getMonth = _Submonth.Substring(0, _Submonth.Length - 5);

            string _Subyears = txtMonth.Value;
            string _getYears = _Subyears.Substring(3, 4);

            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_BackupDBLog";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewJKT");
            sqlcomm.Parameters.AddWithValue("@month", _getMonth);
            sqlcomm.Parameters.AddWithValue("@years", _getYears);

            sqlcomm.Connection = Con;

            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableBackupDBLogJKT.DataSource = dtb;
            TableBackupDBLogJKT.DataBind();

            TableBackupDBLogJKT.Columns[1].Visible = false;
            TableBackupDBLogJKT.Columns[3].Visible = false;
            TableBackupDBLogJKT.Columns[4].Visible = false;
            TableBackupDBLogJKT.Columns[5].Visible = false;
            TableBackupDBLogJKT.Columns[6].Visible = false;
            TableBackupDBLogJKT.Columns[7].Visible = false;
            TableBackupDBLogJKT.Columns[8].Visible = false;
            TableBackupDBLogJKT.Columns[9].Visible = false;
            TableBackupDBLogJKT.Columns[10].Visible = false;
            TableBackupDBLogJKT.Columns[13].Visible = false;
            TableBackupDBLogJKT.Columns[14].Visible = false;
            TableBackupDBLogJKT.Columns[15].Visible = false;
            TableBackupDBLogJKT.Columns[16].Visible = false;
            TableBackupDBLogJKT.Columns[17].Visible = false;
            TableBackupDBLogJKT.Columns[18].Visible = false;

            TableBackupDBLogJKT.UseAccessibleHeader = true;
            TableBackupDBLogJKT.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();
        }

        protected void GetTableBackupDBOFF_PIB()
        {
            string _Submonth = txtMonth.Value;
            string _getMonth = _Submonth.Substring(0, _Submonth.Length - 5);

            string _Subyears = txtMonth.Value;
            string _getYears = _Subyears.Substring(3, 4);

            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_BackupDBLog";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewJKT");
            sqlcomm.Parameters.AddWithValue("@month", _getMonth);
            sqlcomm.Parameters.AddWithValue("@years", _getYears);

            sqlcomm.Connection = Con;

            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableBackupDBLogJKT.DataSource = dtb;
            TableBackupDBLogJKT.DataBind();

            TableBackupDBLogJKT.Columns[1].Visible = false;
            TableBackupDBLogJKT.Columns[3].Visible = false;
            TableBackupDBLogJKT.Columns[4].Visible = false;
            TableBackupDBLogJKT.Columns[5].Visible = false;
            TableBackupDBLogJKT.Columns[6].Visible = false;
            TableBackupDBLogJKT.Columns[7].Visible = false;
            TableBackupDBLogJKT.Columns[8].Visible = false;
            TableBackupDBLogJKT.Columns[9].Visible = false;
            TableBackupDBLogJKT.Columns[10].Visible = false;
            TableBackupDBLogJKT.Columns[11].Visible = false;
            TableBackupDBLogJKT.Columns[12].Visible = false;
            TableBackupDBLogJKT.Columns[15].Visible = false;
            TableBackupDBLogJKT.Columns[16].Visible = false;
            TableBackupDBLogJKT.Columns[17].Visible = false;
            TableBackupDBLogJKT.Columns[18].Visible = false;

            TableBackupDBLogJKT.UseAccessibleHeader = true;
            TableBackupDBLogJKT.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();
        }

        protected void GetTableBackupDBOFF_ManifestExport()
        {
            string _Submonth = txtMonth.Value;
            string _getMonth = _Submonth.Substring(0, _Submonth.Length - 5);

            string _Subyears = txtMonth.Value;
            string _getYears = _Subyears.Substring(3, 4);

            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_BackupDBLog";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewJKT");
            sqlcomm.Parameters.AddWithValue("@month", _getMonth);
            sqlcomm.Parameters.AddWithValue("@years", _getYears);

            sqlcomm.Connection = Con;

            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableBackupDBLogJKT.DataSource = dtb;
            TableBackupDBLogJKT.DataBind();

            TableBackupDBLogJKT.Columns[1].Visible = false;
            TableBackupDBLogJKT.Columns[3].Visible = false;
            TableBackupDBLogJKT.Columns[4].Visible = false;
            TableBackupDBLogJKT.Columns[5].Visible = false;
            TableBackupDBLogJKT.Columns[6].Visible = false;
            TableBackupDBLogJKT.Columns[7].Visible = false;
            TableBackupDBLogJKT.Columns[8].Visible = false;
            TableBackupDBLogJKT.Columns[9].Visible = false;
            TableBackupDBLogJKT.Columns[10].Visible = false;
            TableBackupDBLogJKT.Columns[11].Visible = false;
            TableBackupDBLogJKT.Columns[12].Visible = false;
            TableBackupDBLogJKT.Columns[13].Visible = false;
            TableBackupDBLogJKT.Columns[14].Visible = false;
            TableBackupDBLogJKT.Columns[17].Visible = false;
            TableBackupDBLogJKT.Columns[18].Visible = false;

            TableBackupDBLogJKT.UseAccessibleHeader = true;
            TableBackupDBLogJKT.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();
        }

        protected void GetTableBackupDBOFF_ManifestImport()
        {
            string _Submonth = txtMonth.Value;
            string _getMonth = _Submonth.Substring(0, _Submonth.Length - 5);

            string _Subyears = txtMonth.Value;
            string _getYears = _Subyears.Substring(3, 4);

            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_BackupDBLog";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewJKT");
            sqlcomm.Parameters.AddWithValue("@month", _getMonth);
            sqlcomm.Parameters.AddWithValue("@years", _getYears);

            sqlcomm.Connection = Con;

            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableBackupDBLogJKT.DataSource = dtb;
            TableBackupDBLogJKT.DataBind();

            TableBackupDBLogJKT.Columns[1].Visible = false;
            TableBackupDBLogJKT.Columns[3].Visible = false;
            TableBackupDBLogJKT.Columns[4].Visible = false;
            TableBackupDBLogJKT.Columns[5].Visible = false;
            TableBackupDBLogJKT.Columns[6].Visible = false;
            TableBackupDBLogJKT.Columns[7].Visible = false;
            TableBackupDBLogJKT.Columns[8].Visible = false;
            TableBackupDBLogJKT.Columns[9].Visible = false;
            TableBackupDBLogJKT.Columns[10].Visible = false;
            TableBackupDBLogJKT.Columns[11].Visible = false;
            TableBackupDBLogJKT.Columns[12].Visible = false;
            TableBackupDBLogJKT.Columns[13].Visible = false;
            TableBackupDBLogJKT.Columns[14].Visible = false;
            TableBackupDBLogJKT.Columns[15].Visible = false;
            TableBackupDBLogJKT.Columns[16].Visible = false;

            TableBackupDBLogJKT.UseAccessibleHeader = true;
            TableBackupDBLogJKT.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();
        }

        protected void GetTableBackupDBIT_CGK()
        {
            string _Submonth = txtMonth.Value;
            string _getMonth = _Submonth.Substring(0, _Submonth.Length - 5);

            string _Subyears = txtMonth.Value;
            string _getYears = _Subyears.Substring(3, 4);

            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_BackupDBLog";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewCGK");
            sqlcomm.Parameters.AddWithValue("@month", _getMonth);
            sqlcomm.Parameters.AddWithValue("@years", _getYears);

            sqlcomm.Connection = Con;

            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableBackupDBLogCGK.DataSource = dtb;
            TableBackupDBLogCGK.DataBind();

            TableBackupDBLogCGK.Columns[1].Visible = false;

            TableBackupDBLogCGK.UseAccessibleHeader = true;
            TableBackupDBLogCGK.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();
        }

        protected void GetTableBackupDBAFF_PEB()
        {
            string _Submonth = txtMonth.Value;
            string _getMonth = _Submonth.Substring(0, _Submonth.Length - 5);

            string _Subyears = txtMonth.Value;
            string _getYears = _Subyears.Substring(3, 4);

            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_BackupDBLog";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewCGK");
            sqlcomm.Parameters.AddWithValue("@month", _getMonth);
            sqlcomm.Parameters.AddWithValue("@years", _getYears);

            sqlcomm.Connection = Con;

            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableBackupDBLogCGK.DataSource = dtb;
            TableBackupDBLogCGK.DataBind();

            TableBackupDBLogCGK.Columns[1].Visible = false;
            TableBackupDBLogCGK.Columns[3].Visible = false;
            TableBackupDBLogCGK.Columns[4].Visible = false;
            TableBackupDBLogCGK.Columns[5].Visible = false;
            TableBackupDBLogCGK.Columns[6].Visible = false;
            TableBackupDBLogCGK.Columns[7].Visible = false;
            TableBackupDBLogCGK.Columns[8].Visible = false;
            TableBackupDBLogCGK.Columns[9].Visible = false;
            TableBackupDBLogCGK.Columns[10].Visible = false;
            TableBackupDBLogCGK.Columns[13].Visible = false;
            TableBackupDBLogCGK.Columns[14].Visible = false;
            TableBackupDBLogCGK.Columns[15].Visible = false;
            TableBackupDBLogCGK.Columns[16].Visible = false;
            TableBackupDBLogCGK.Columns[17].Visible = false;
            TableBackupDBLogCGK.Columns[18].Visible = false;

            TableBackupDBLogCGK.UseAccessibleHeader = true;
            TableBackupDBLogCGK.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();
        }

        protected void GetTableBackupDBAFF_PIB()
        {
            string _Submonth = txtMonth.Value;
            string _getMonth = _Submonth.Substring(0, _Submonth.Length - 5);

            string _Subyears = txtMonth.Value;
            string _getYears = _Subyears.Substring(3, 4);

            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_BackupDBLog";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewCGK");
            sqlcomm.Parameters.AddWithValue("@month", _getMonth);
            sqlcomm.Parameters.AddWithValue("@years", _getYears);

            sqlcomm.Connection = Con;

            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableBackupDBLogCGK.DataSource = dtb;
            TableBackupDBLogCGK.DataBind();

            TableBackupDBLogCGK.Columns[1].Visible = false;
            TableBackupDBLogCGK.Columns[3].Visible = false;
            TableBackupDBLogCGK.Columns[4].Visible = false;
            TableBackupDBLogCGK.Columns[5].Visible = false;
            TableBackupDBLogCGK.Columns[6].Visible = false;
            TableBackupDBLogCGK.Columns[7].Visible = false;
            TableBackupDBLogCGK.Columns[8].Visible = false;
            TableBackupDBLogCGK.Columns[9].Visible = false;
            TableBackupDBLogCGK.Columns[10].Visible = false;
            TableBackupDBLogCGK.Columns[11].Visible = false;
            TableBackupDBLogCGK.Columns[12].Visible = false;
            TableBackupDBLogCGK.Columns[15].Visible = false;
            TableBackupDBLogCGK.Columns[16].Visible = false;
            TableBackupDBLogCGK.Columns[17].Visible = false;
            TableBackupDBLogCGK.Columns[18].Visible = false;

            TableBackupDBLogCGK.UseAccessibleHeader = true;
            TableBackupDBLogCGK.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();
        }

        protected void GetTableBackupDBAFF_ManifestExport()
        {
            string _Submonth = txtMonth.Value;
            string _getMonth = _Submonth.Substring(0, _Submonth.Length - 5);

            string _Subyears = txtMonth.Value;
            string _getYears = _Subyears.Substring(3, 4);

            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_BackupDBLog";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewCGK");
            sqlcomm.Parameters.AddWithValue("@month", _getMonth);
            sqlcomm.Parameters.AddWithValue("@years", _getYears);

            sqlcomm.Connection = Con;

            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableBackupDBLogCGK.DataSource = dtb;
            TableBackupDBLogCGK.DataBind();

            TableBackupDBLogCGK.Columns[1].Visible = false;
            TableBackupDBLogCGK.Columns[3].Visible = false;
            TableBackupDBLogCGK.Columns[4].Visible = false;
            TableBackupDBLogCGK.Columns[5].Visible = false;
            TableBackupDBLogCGK.Columns[6].Visible = false;
            TableBackupDBLogCGK.Columns[7].Visible = false;
            TableBackupDBLogCGK.Columns[8].Visible = false;
            TableBackupDBLogCGK.Columns[9].Visible = false;
            TableBackupDBLogCGK.Columns[10].Visible = false;
            TableBackupDBLogCGK.Columns[11].Visible = false;
            TableBackupDBLogCGK.Columns[12].Visible = false;
            TableBackupDBLogCGK.Columns[13].Visible = false;
            TableBackupDBLogCGK.Columns[14].Visible = false;
            TableBackupDBLogCGK.Columns[17].Visible = false;
            TableBackupDBLogCGK.Columns[18].Visible = false;

            TableBackupDBLogCGK.UseAccessibleHeader = true;
            TableBackupDBLogCGK.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();
        }

        protected void GetTableBackupDBAFF_ManifestImport()
        {
            string _Submonth = txtMonth.Value;
            string _getMonth = _Submonth.Substring(0, _Submonth.Length - 5);

            string _Subyears = txtMonth.Value;
            string _getYears = _Subyears.Substring(3, 4);

            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_BackupDBLog";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewCGK");
            sqlcomm.Parameters.AddWithValue("@month", _getMonth);
            sqlcomm.Parameters.AddWithValue("@years", _getYears);

            sqlcomm.Connection = Con;

            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableBackupDBLogCGK.DataSource = dtb;
            TableBackupDBLogCGK.DataBind();

            TableBackupDBLogCGK.Columns[1].Visible = false;
            TableBackupDBLogCGK.Columns[3].Visible = false;
            TableBackupDBLogCGK.Columns[4].Visible = false;
            TableBackupDBLogCGK.Columns[5].Visible = false;
            TableBackupDBLogCGK.Columns[6].Visible = false;
            TableBackupDBLogCGK.Columns[7].Visible = false;
            TableBackupDBLogCGK.Columns[8].Visible = false;
            TableBackupDBLogCGK.Columns[9].Visible = false;
            TableBackupDBLogCGK.Columns[10].Visible = false;
            TableBackupDBLogCGK.Columns[11].Visible = false;
            TableBackupDBLogCGK.Columns[12].Visible = false;
            TableBackupDBLogCGK.Columns[13].Visible = false;
            TableBackupDBLogCGK.Columns[14].Visible = false;
            TableBackupDBLogCGK.Columns[15].Visible = false;
            TableBackupDBLogCGK.Columns[16].Visible = false;

            TableBackupDBLogCGK.UseAccessibleHeader = true;
            TableBackupDBLogCGK.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();
        }

        protected void GetCheck()
        {
            if (txtLocation.Value == "YLID-JKT" && Session["nik"].ToString() == nik_sys_it_jkt)
            {
                GetTableBackupDBIT_JKT();
                tblIT_JKT.Visible = true;
                tblIT_CGK.Visible = false;
            }
            else if (txtLocation.Value == "YLID-JKT" && Session["nik"].ToString() == nik_sys_peb_jkt)
            {
                GetTableBackupDBOFF_PEB();
                tblIT_JKT.Visible = true;
                tblIT_CGK.Visible = false;
            }
            else if (txtLocation.Value == "YLID-JKT" && Session["nik"].ToString() == nik_sys_pib_jkt)
            {
                GetTableBackupDBOFF_PIB();
                tblIT_JKT.Visible = true;
                tblIT_CGK.Visible = false;
            }
            else if (txtLocation.Value == "YLID-JKT" && Session["nik"].ToString() == nik_sys_manifest_export_jkt)
            {
                GetTableBackupDBOFF_ManifestExport();
                tblIT_JKT.Visible = true;
                tblIT_CGK.Visible = false;
            }
            else if (txtLocation.Value == "YLID-JKT" && Session["nik"].ToString() == nik_sys_manifest_import_jkt)
            {
                GetTableBackupDBOFF_ManifestImport();
                tblIT_JKT.Visible = true;
                tblIT_CGK.Visible = false;
            }
            else if (txtLocation.Value == "YLID-CGK" && Session["nik"].ToString() == nik_sys_it_cgk)
            {
                GetTableBackupDBIT_CGK();
                tblIT_JKT.Visible = false;
                tblIT_CGK.Visible = true;
            }
            else if (txtLocation.Value == "YLID-CGK" && Session["nik"].ToString() == nik_sys_peb_cgk)
            {
                GetTableBackupDBAFF_PEB();
                tblIT_JKT.Visible = false;
                tblIT_CGK.Visible = true;
            }
            else if (txtLocation.Value == "YLID-CGK" && Session["nik"].ToString() == nik_sys_pib_cgk)
            {
                GetTableBackupDBAFF_PIB();
                tblIT_JKT.Visible = false;
                tblIT_CGK.Visible = true;
            }
            //else if (txtLocation.Value == "YLID-CGK" && Session["nik"].ToString() == nik_sys_manifest_export_cgk)
            //{
            //    GetTableBackupDBAFF_ManifestExport();
            //    tblIT_JKT.Visible = false;
            //    tblIT_CGK.Visible = true;
            //}
            //else if (txtLocation.Value == "YLID-CGK" && Session["nik"].ToString() == nik_sys_manifest_import_cgk)
            //{
            //    GetTableBackupDBAFF_ManifestImport();
            //    tblIT_JKT.Visible = false;
            //    tblIT_CGK.Visible = true;
            //}
        }

        protected void btnCheck_Click(object sender, EventArgs e)
        {
            GetCheck();
        }

        protected void btnNew_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlNewLog').modal();", true);
            if (txtLocation.Value == "YLID-JKT" && Session["nik"].ToString() == nik_sys_it_jkt)
            {
                divHidJKT.Visible = true;
                divHidCGK.Visible = false;
                divFFIS.Visible = true;
                divLMS.Visible = true;
                divITAdmin.Visible = true;
                divHRSystem.Visible = true;
                divPEBOFF.Visible = false;
                divPIBOFF.Visible = false;
                divManifestOFFExport.Visible = false;
                divManifestOFFImport.Visible = false;
            }
            else if (txtLocation.Value == "YLID-JKT" && Session["nik"].ToString() == nik_sys_peb_jkt)
            {
                divHidJKT.Visible = true;
                divHidCGK.Visible = false;
                divFFIS.Visible = false;
                divLMS.Visible = false;
                divITAdmin.Visible = false;
                divHRSystem.Visible = false;
                divPEBOFF.Visible = true;
                divPIBOFF.Visible = false;
                divManifestOFFExport.Visible = false;
                divManifestOFFImport.Visible = false;
            }
            else if (txtLocation.Value == "YLID-JKT" && Session["nik"].ToString() == nik_sys_pib_jkt)
            {
                divHidJKT.Visible = true;
                divHidCGK.Visible = false;
                divFFIS.Visible = false;
                divLMS.Visible = false;
                divITAdmin.Visible = false;
                divHRSystem.Visible = false;
                divPEBOFF.Visible = false;
                divPIBOFF.Visible = true;
                divManifestOFFExport.Visible = false;
                divManifestOFFImport.Visible = false;
            }
            else if (txtLocation.Value == "YLID-JKT" && Session["nik"].ToString() == nik_sys_manifest_export_jkt)
            {
                divHidJKT.Visible = true;
                divHidCGK.Visible = false;
                divFFIS.Visible = false;
                divLMS.Visible = false;
                divITAdmin.Visible = false;
                divHRSystem.Visible = false;
                divPEBOFF.Visible = false;
                divPIBOFF.Visible = false;
                divManifestOFFExport.Visible = true;
                divManifestOFFImport.Visible = false;
            }
            else if (txtLocation.Value == "YLID-JKT" && Session["nik"].ToString() == nik_sys_manifest_import_jkt)
            {
                divHidJKT.Visible = true;
                divHidCGK.Visible = false;
                divFFIS.Visible = false;
                divLMS.Visible = false;
                divITAdmin.Visible = false;
                divHRSystem.Visible = false;
                divPEBOFF.Visible = false;
                divPIBOFF.Visible = false;
                divManifestOFFExport.Visible = false;
                divManifestOFFImport.Visible = true;
            }
            else if (txtLocation.Value == "YLID-CGK" && Session["nik"].ToString() == nik_sys_it_cgk)
            {
                divHidCGK.Visible = true;
                divHidJKT.Visible = false;
                divPDR.Visible = true;
                divPortal.Visible = true;
                divQMS.Visible = true;
                divTPSOnline.Visible = true;
                divPEBAFF.Visible = false;
                divPIBAFF.Visible = false;
                divManifestAFFExport.Visible = true;
                divManifestAFFImport.Visible = true;
            }
            else if (txtLocation.Value == "YLID-CGK" && Session["nik"].ToString() == nik_sys_peb_cgk)
            {
                divHidCGK.Visible = true;
                divHidJKT.Visible = false;
                divPDR.Visible = false;
                divPortal.Visible = false;
                divQMS.Visible = false;
                divTPSOnline.Visible = false;
                divPEBAFF.Visible = true;
                divPIBAFF.Visible = false;
                divManifestAFFExport.Visible = false;
                divManifestAFFImport.Visible = false;
            }
            else if (txtLocation.Value == "YLID-CGK" && Session["nik"].ToString() == nik_sys_pib_cgk)
            {
                divHidCGK.Visible = true;
                divHidJKT.Visible = false;
                divPDR.Visible = false;
                divPortal.Visible = false;
                divQMS.Visible = false;
                divTPSOnline.Visible = false;
                divPEBAFF.Visible = false;
                divPIBAFF.Visible = true;
                divManifestAFFExport.Visible = false;
                divManifestAFFImport.Visible = false;
            }
            //else if (txtLocation.Value == "YLID-CGK" && Session["nik"].ToString() == nik_sys_manifest_export_cgk)
            //{
            //    divHidCGK.Visible = true;
            //    divHidJKT.Visible = false;
            //    divPDR.Visible = false;
            //    divPortal.Visible = false;
            //    divQMS.Visible = false;
            //    divTPSOnline.Visible = false;
            //    divPEBAFF.Visible = false;
            //    divPIBAFF.Visible = false;
            //    divManifestAFFExport.Visible = true;
            //    divManifestAFFImport.Visible = false;
            //}
            //else if (txtLocation.Value == "YLID-CGK" && Session["nik"].ToString() == nik_sys_manifest_import_cgk)
            //{
            //    divHidCGK.Visible = true;
            //    divHidJKT.Visible = false;
            //    divPDR.Visible = false;
            //    divPortal.Visible = false;
            //    divQMS.Visible = false;
            //    divTPSOnline.Visible = false;
            //    divPEBAFF.Visible = false;
            //    divPIBAFF.Visible = false;
            //    divManifestAFFExport.Visible = false;
            //    divManifestAFFImport.Visible = true;
            //}
        }

        protected void btnGeneratePDF_Click(object sender, EventArgs e)
        {

        }

        protected void btnGenerateExcel_Click(object sender, EventArgs e)
        {

        }

        protected void TableBackupDBLogJKT_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }

        protected void TableBackupDBLogJKT_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableBackupDBLogJKT_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void TableBackupDBLogCGK_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }

        protected void TableBackupDBLogCGK_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableBackupDBLogCGK_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void btnEditJKT_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;
        }

        protected void btnEditCGK_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;
        }

        public bool CheckDataInput(string check_date)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_BackupDBLog";
            sqlcomm.CommandType = CommandType.StoredProcedure;

            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "CheckData");
            sqlcomm.Parameters.AddWithValue("@check_date", check_date);
            SqlDataReader dr = null;
            dr = sqlcomm.ExecuteReader();

            if (dr.Read())
            {
                Session.Add("id", (int)dr["id"]);
                Session.Add("check_date", (DateTime)dr["check_date"]);

                return true;
            }
            else
            {
                return false;
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            bool isexistsData = CheckDataInput(txtCheckedDate.Value.ToString());
            if (isexistsData)
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "DuplicateDate();", true);
            }
            else if (txtCheckedDate.Value == "")
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "EmptyDate();", true);
            }
            else
            {
                if (txtLocation.Value == "YLID-JKT" && Session["nik"].ToString() == nik_sys_it_jkt)
                {
                    string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                    SqlConnection Con = new SqlConnection(path);
                    Con.Open();
                    SqlCommand sqlcomm = new SqlCommand();
                    sqlcomm.CommandText = "sp_IT_STOCK_BackupDBLog";
                    sqlcomm.CommandType = CommandType.StoredProcedure;
                    sqlcomm.Connection = Con;
                    sqlcomm.Parameters.AddWithValue("@StatementType", "Save");
                    sqlcomm.Parameters.AddWithValue("@check_date", txtCheckedDate.Value.ToString());
                    sqlcomm.Parameters.AddWithValue("@ffis", chkFFIS.Checked);
                    sqlcomm.Parameters.AddWithValue("@pic_ffis", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@lms", chkLMS.Checked);
                    sqlcomm.Parameters.AddWithValue("@pic_lms", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@it_admin", chkITAdmin.Checked);
                    sqlcomm.Parameters.AddWithValue("@pic_itadmin", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@hr_system", chkHRSystem.Checked);
                    sqlcomm.Parameters.AddWithValue("@pic_hr_system", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@peb_off", chkPEBOFF.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_peb_off", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@pib_off", chkPIBOFF.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_pib_off", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@manifest_off_export", chkManifestOFFExport.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_manifest_off_export", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@manifest_off_import", chkManifestOFFImport.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_manifest_off_import", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@tps_online", chkTPSOnline.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_tps_online", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@pdr", chkPDR.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_pdr", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@portal", chkPortal.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_portal", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@qms", chkQMS.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_qms", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@peb_aff", chkPEBAFF.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_peb_aff", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@pib_aff", chkPIBAFF.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_pib_aff", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@manifest_aff_export", chkManifestAFFExport.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_manifest_aff_export", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@manifest_aff_import", chkManifestAFFImport.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_manifest_aff_import", hlbnikpic.Value.Trim());

                    sqlcomm.ExecuteNonQuery();
                    Con.Close();

                    Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
                }
                else if (txtLocation.Value == "YLID-JKT" && Session["nik"].ToString() == nik_sys_peb_jkt)
                {
                    string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                    SqlConnection Con = new SqlConnection(path);
                    Con.Open();
                    SqlCommand sqlcomm = new SqlCommand();
                    sqlcomm.CommandText = "sp_IT_STOCK_BackupDBLog";
                    sqlcomm.CommandType = CommandType.StoredProcedure;
                    sqlcomm.Connection = Con;
                    sqlcomm.Parameters.AddWithValue("@StatementType", "Save");
                    sqlcomm.Parameters.AddWithValue("@check_date", txtCheckedDate.Value.ToString());
                    sqlcomm.Parameters.AddWithValue("@ffis", chkFFIS.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_ffis", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@lms", chkLMS.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_lms", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@it_admin", chkITAdmin.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_itadmin", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@hr_system", chkHRSystem.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_hr_system", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@peb_off", chkPEBOFF.Checked);
                    sqlcomm.Parameters.AddWithValue("@pic_peb_off", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@pib_off", chkPIBOFF.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_pib_off", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@manifest_off_export", chkManifestOFFExport.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_manifest_off_export", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@manifest_off_import", chkManifestOFFImport.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_manifest_off_import", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@tps_online", chkTPSOnline.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_tps_online", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@pdr", chkPDR.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_pdr", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@portal", chkPortal.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_portal", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@qms", chkQMS.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_qms", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@peb_aff", chkPEBAFF.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_peb_aff", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@pib_aff", chkPIBAFF.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_pib_aff", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@manifest_aff_export", chkManifestAFFExport.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_manifest_aff_export", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@manifest_aff_import", chkManifestAFFImport.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_manifest_aff_import", hlbnikpic.Value.Trim());

                    sqlcomm.ExecuteNonQuery();
                    Con.Close();

                    Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
                }
                else if (txtLocation.Value == "YLID-JKT" && Session["nik"].ToString() == nik_sys_pib_jkt)
                {
                    string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                    SqlConnection Con = new SqlConnection(path);
                    Con.Open();
                    SqlCommand sqlcomm = new SqlCommand();
                    sqlcomm.CommandText = "sp_IT_STOCK_BackupDBLog";
                    sqlcomm.CommandType = CommandType.StoredProcedure;
                    sqlcomm.Connection = Con;
                    sqlcomm.Parameters.AddWithValue("@StatementType", "Save");
                    sqlcomm.Parameters.AddWithValue("@check_date", txtCheckedDate.Value.ToString());
                    sqlcomm.Parameters.AddWithValue("@ffis", chkFFIS.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_ffis", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@lms", chkLMS.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_lms", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@it_admin", chkITAdmin.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_itadmin", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@hr_system", chkHRSystem.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_hr_system", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@peb_off", chkPEBOFF.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_peb_off", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@pib_off", chkPIBOFF.Checked);
                    sqlcomm.Parameters.AddWithValue("@pic_pib_off", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@manifest_off_export", chkManifestOFFExport.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_manifest_off_export", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@manifest_off_import", chkManifestOFFImport.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_manifest_off_import", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@tps_online", chkTPSOnline.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_tps_online", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@pdr", chkPDR.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_pdr", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@portal", chkPortal.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_portal", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@qms", chkQMS.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_qms", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@peb_aff", chkPEBAFF.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_peb_aff", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@pib_aff", chkPIBAFF.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_pib_aff", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@manifest_aff_export", chkManifestAFFExport.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_manifest_aff_export", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@manifest_aff_import", chkManifestAFFImport.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_manifest_aff_import", hlbnikpic.Value.Trim());

                    sqlcomm.ExecuteNonQuery();
                    Con.Close();

                    Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
                }
                else if (txtLocation.Value == "YLID-JKT" && Session["nik"].ToString() == nik_sys_manifest_export_jkt)
                {
                    string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                    SqlConnection Con = new SqlConnection(path);
                    Con.Open();
                    SqlCommand sqlcomm = new SqlCommand();
                    sqlcomm.CommandText = "sp_IT_STOCK_BackupDBLog";
                    sqlcomm.CommandType = CommandType.StoredProcedure;
                    sqlcomm.Connection = Con;
                    sqlcomm.Parameters.AddWithValue("@StatementType", "Save");
                    sqlcomm.Parameters.AddWithValue("@check_date", txtCheckedDate.Value.ToString());
                    sqlcomm.Parameters.AddWithValue("@ffis", chkFFIS.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_ffis", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@lms", chkLMS.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_lms", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@it_admin", chkITAdmin.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_itadmin", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@hr_system", chkHRSystem.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_hr_system", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@peb_off", chkPEBOFF.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_peb_off", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@pib_off", chkPIBOFF.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_pib_off", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@manifest_off_export", chkManifestOFFExport.Checked);
                    sqlcomm.Parameters.AddWithValue("@pic_manifest_off_export", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@manifest_off_import", chkManifestOFFImport.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_manifest_off_import", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@tps_online", chkTPSOnline.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_tps_online", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@pdr", chkPDR.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_pdr", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@portal", chkPortal.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_portal", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@qms", chkQMS.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_qms", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@peb_aff", chkPEBAFF.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_peb_aff", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@pib_aff", chkPIBAFF.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_pib_aff", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@manifest_aff_export", chkManifestAFFExport.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_manifest_aff_export", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@manifest_aff_import", chkManifestAFFImport.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_manifest_aff_import", hlbnikpic.Value.Trim());

                    sqlcomm.ExecuteNonQuery();
                    Con.Close();

                    Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
                }
                else if (txtLocation.Value == "YLID-JKT" && Session["nik"].ToString() == nik_sys_manifest_import_jkt)
                {
                    string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                    SqlConnection Con = new SqlConnection(path);
                    Con.Open();
                    SqlCommand sqlcomm = new SqlCommand();
                    sqlcomm.CommandText = "sp_IT_STOCK_BackupDBLog";
                    sqlcomm.CommandType = CommandType.StoredProcedure;
                    sqlcomm.Connection = Con;
                    sqlcomm.Parameters.AddWithValue("@StatementType", "Save");
                    sqlcomm.Parameters.AddWithValue("@check_date", txtCheckedDate.Value.ToString());
                    sqlcomm.Parameters.AddWithValue("@ffis", chkFFIS.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_ffis", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@lms", chkLMS.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_lms", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@it_admin", chkITAdmin.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_itadmin", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@hr_system", chkHRSystem.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_hr_system", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@peb_off", chkPEBOFF.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_peb_off", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@pib_off", chkPIBOFF.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_pib_off", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@manifest_off_export", chkManifestOFFExport.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_manifest_off_export", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@manifest_off_import", chkManifestOFFImport.Checked);
                    sqlcomm.Parameters.AddWithValue("@pic_manifest_off_import", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@tps_online", chkTPSOnline.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_tps_online", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@pdr", chkPDR.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_pdr", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@portal", chkPortal.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_portal", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@qms", chkQMS.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_qms", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@peb_aff", chkPEBAFF.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_peb_aff", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@pib_aff", chkPIBAFF.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_pib_aff", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@manifest_aff_export", chkManifestAFFExport.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_manifest_aff_export", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@manifest_aff_import", chkManifestAFFImport.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_manifest_aff_import", hlbnikpic.Value.Trim());

                    sqlcomm.ExecuteNonQuery();
                    Con.Close();

                    Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
                }
                else if (txtLocation.Value == "YLID-CGK" && Session["nik"].ToString() == nik_sys_it_cgk)
                {
                    string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                    SqlConnection Con = new SqlConnection(path);
                    Con.Open();
                    SqlCommand sqlcomm = new SqlCommand();
                    sqlcomm.CommandText = "sp_IT_STOCK_BackupDBLog";
                    sqlcomm.CommandType = CommandType.StoredProcedure;
                    sqlcomm.Connection = Con;
                    sqlcomm.Parameters.AddWithValue("@StatementType", "Save");
                    sqlcomm.Parameters.AddWithValue("@check_date", txtCheckedDate.Value.ToString());
                    sqlcomm.Parameters.AddWithValue("@ffis", chkFFIS.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_ffis", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@lms", chkLMS.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_lms", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@it_admin", chkITAdmin.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_itadmin", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@hr_system", chkHRSystem.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_hr_system", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@peb_off", chkPEBOFF.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_peb_off", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@pib_off", chkPIBOFF.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_pib_off", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@manifest_off_export", chkManifestOFFExport.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_manifest_off_export", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@manifest_off_import", chkManifestOFFImport.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_manifest_off_import", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@tps_online", chkTPSOnline.Checked);
                    sqlcomm.Parameters.AddWithValue("@pic_tps_online", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@pdr", chkPDR.Checked);
                    sqlcomm.Parameters.AddWithValue("@pic_pdr", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@portal", chkPortal.Checked);
                    sqlcomm.Parameters.AddWithValue("@pic_portal", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@qms", chkQMS.Checked);
                    sqlcomm.Parameters.AddWithValue("@pic_qms", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@peb_aff", chkPEBAFF.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_peb_aff", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@pib_aff", chkPIBAFF.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_pib_aff", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@manifest_aff_export", chkManifestAFFExport.Checked);
                    sqlcomm.Parameters.AddWithValue("@pic_manifest_aff_export", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@manifest_aff_import", chkManifestAFFImport.Checked);
                    sqlcomm.Parameters.AddWithValue("@pic_manifest_aff_import", hlbnikpic.Value.Trim());

                    sqlcomm.ExecuteNonQuery();
                    Con.Close();

                    Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
                }
                else if (txtLocation.Value == "YLID-CGK" && Session["nik"].ToString() == nik_sys_peb_cgk)
                {
                    string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                    SqlConnection Con = new SqlConnection(path);
                    Con.Open();
                    SqlCommand sqlcomm = new SqlCommand();
                    sqlcomm.CommandText = "sp_IT_STOCK_BackupDBLog";
                    sqlcomm.CommandType = CommandType.StoredProcedure;
                    sqlcomm.Connection = Con;
                    sqlcomm.Parameters.AddWithValue("@StatementType", "Save");
                    sqlcomm.Parameters.AddWithValue("@check_date", txtCheckedDate.Value.ToString());
                    sqlcomm.Parameters.AddWithValue("@ffis", chkFFIS.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_ffis", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@lms", chkLMS.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_lms", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@it_admin", chkITAdmin.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_itadmin", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@hr_system", chkHRSystem.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_hr_system", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@peb_off", chkPEBOFF.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_peb_off", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@pib_off", chkPIBOFF.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_pib_off", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@manifest_off_export", chkManifestOFFExport.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_manifest_off_export", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@manifest_off_import", chkManifestOFFImport.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_manifest_off_import", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@tps_online", chkTPSOnline.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_tps_online", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@pdr", chkPDR.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_pdr", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@portal", chkPortal.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_portal", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@qms", chkQMS.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_qms", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@peb_aff", chkPEBAFF.Checked);
                    sqlcomm.Parameters.AddWithValue("@pic_peb_aff", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@pib_aff", chkPIBAFF.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_pib_aff", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@manifest_aff_export", chkManifestAFFExport.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_manifest_aff_export", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@manifest_aff_import", chkManifestAFFImport.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_manifest_aff_import", hlbnikpic.Value.Trim());

                    sqlcomm.ExecuteNonQuery();
                    Con.Close();

                    Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
                }
                else if (txtLocation.Value == "YLID-CGK" && Session["nik"].ToString() == nik_sys_pib_cgk)
                {
                    string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                    SqlConnection Con = new SqlConnection(path);
                    Con.Open();
                    SqlCommand sqlcomm = new SqlCommand();
                    sqlcomm.CommandText = "sp_IT_STOCK_BackupDBLog";
                    sqlcomm.CommandType = CommandType.StoredProcedure;
                    sqlcomm.Connection = Con;
                    sqlcomm.Parameters.AddWithValue("@StatementType", "Save");
                    sqlcomm.Parameters.AddWithValue("@check_date", txtCheckedDate.Value.ToString());
                    sqlcomm.Parameters.AddWithValue("@ffis", chkFFIS.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_ffis", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@lms", chkLMS.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_lms", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@it_admin", chkITAdmin.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_itadmin", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@hr_system", chkHRSystem.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_hr_system", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@peb_off", chkPEBOFF.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_peb_off", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@pib_off", chkPIBOFF.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_pib_off", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@manifest_off_export", chkManifestOFFExport.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_manifest_off_export", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@manifest_off_import", chkManifestOFFImport.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_manifest_off_import", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@tps_online", chkTPSOnline.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_tps_online", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@pdr", chkPDR.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_pdr", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@portal", chkPortal.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_portal", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@qms", chkQMS.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_qms", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@peb_aff", chkPEBAFF.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_peb_aff", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@pib_aff", chkPIBAFF.Checked);
                    sqlcomm.Parameters.AddWithValue("@pic_pib_aff", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@manifest_aff_export", chkManifestAFFExport.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_manifest_aff_export", hlbnikpic.Value.Trim());
                    sqlcomm.Parameters.AddWithValue("@manifest_aff_import", chkManifestAFFImport.Checked);
                    //sqlcomm.Parameters.AddWithValue("@pic_manifest_aff_import", hlbnikpic.Value.Trim());

                    sqlcomm.ExecuteNonQuery();
                    Con.Close();

                    Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);
                }
                //else if (txtLocation.Value == "YLID-CGK" && Session["nik"].ToString() == nik_sys_manifest_export_cgk)
                //{
                   
                //}
                //else if (txtLocation.Value == "YLID-CGK" && Session["nik"].ToString() == nik_sys_manifest_import_cgk)
                //{
                    
                //}
                
            }
        }

        protected void btnCloseModalAddNew_Click(object sender, EventArgs e)
        {

        }

    }
}