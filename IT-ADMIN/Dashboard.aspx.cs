using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Web;
using System.Web.Configuration;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.DataVisualization.Charting;
using System.Web.UI.WebControls;

namespace IT_ADMIN
{
    public partial class Dashboard : System.Web.UI.Page
    {
        //string _SMTPPassword = WebConfigurationManager.AppSettings["SMTPPassword"];
        //string _SMTPHost = WebConfigurationManager.AppSettings["SMTPHost"];
        //string _SMTPCredential = WebConfigurationManager.AppSettings["SMTPCredential"];
        //int _SMTPPort = Convert.ToInt16(WebConfigurationManager.AppSettings["SMTPPort"]);
        //string _SMTPServer = WebConfigurationManager.AppSettings["SMTPServer"];.

        string _clientId = WebConfigurationManager.AppSettings["clientId"];
        string _clientSecret = WebConfigurationManager.AppSettings["clientSecret"];
        string _tenantId = WebConfigurationManager.AppSettings["tenantId"];
        string itsystem_endpoint = WebConfigurationManager.AppSettings["itsystem_endpoint"];

        protected void Page_Load(object sender, EventArgs e)
        {

            lblNamaBranch.Text = Session["nama_branch"].ToString();
           
            
            //lbllvluser.Text = Session["level_user"].ToString();
            //GetDataOutOfStock();
            //lblOutOfStock.Text = Session["Out Of Stock"].ToString();

            //GetDataSystemFinish();
            //lblSystemFinish.Text = Session["System Finish"].ToString();

            //GetDataSystemOnProgress();
            //lblOnprogress.Text = Session["System Progress"].ToString();



        }



        protected void GetDataAcceptanceDeclarationNeedUserSign()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Dashboard";
            sqlcomm.CommandType = CommandType.StoredProcedure;

            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "NeedUserSign_AcceptanceDeclaration");
            sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);
            SqlDataReader dr = null;
            dr = sqlcomm.ExecuteReader();

            if (dr.Read())
            {
                Session.Add("NeedUserSignAcceptanceDeclaration", (Int32)dr["NeedUserSignAcceptanceDeclaration"]);
            }
            else
            {

            }
        }

        protected void GetDataAcceptanceDeclarationNeedSupperiorSign()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Dashboard";
            sqlcomm.CommandType = CommandType.StoredProcedure;

            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "NeedSupperiorSign_AcceptanceDeclaration");
            sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);
            SqlDataReader dr = null;
            dr = sqlcomm.ExecuteReader();

            if (dr.Read())
            {
                Session.Add("NeedSupperiorSignAcceptanceDeclaration", (Int32)dr["NeedSupperiorSignAcceptanceDeclaration"]);
            }
            else
            {

            }
        }

        protected void GetDataAcceptanceDeclarationComplete()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Dashboard";
            sqlcomm.CommandType = CommandType.StoredProcedure;

            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "Complete_AcceptanceDeclaration");
            sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);
            SqlDataReader dr = null;
            dr = sqlcomm.ExecuteReader();

            if (dr.Read())
            {
                Session.Add("CompleteAcceptanceDeclaration", (Int32)dr["CompleteAcceptanceDeclaration"]);
            }
            else
            {

            }
        }

        protected void GetDataStatusItems()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Dashboard";
            sqlcomm.CommandType = CommandType.StoredProcedure;

            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "StatusOrder");
            sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);
            SqlDataReader dr = null;
            dr = sqlcomm.ExecuteReader();

            if (dr.Read())
            {
                Session.Add("Status Order", (Int32)dr["Status Order"]);
            }
            else
            {

            }
        }

        protected void GetDataNewItemsReq()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Dashboard";
            sqlcomm.CommandType = CommandType.StoredProcedure;

            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "NewtItemRequest");

            SqlDataReader dr = null;
            dr = sqlcomm.ExecuteReader();

            if (dr.Read())
            {
                Session.Add("StatusOpenNewItemRequest", (Int32)dr["StatusOpenNewItemRequest"]);
            }
            else
            {

            }
        }

        protected void GetDataSystemFinish()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_SystemFinish";
            sqlcomm.CommandType = CommandType.StoredProcedure;

            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);
            SqlDataReader dr = null;
            dr = sqlcomm.ExecuteReader();

            if (dr.Read())
            {
                Session.Add("System Finish", (Int32)dr["System Finish"]);
            }
            else
            {

            }
        }

        protected void GetDataSystemOnProgress()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_DevSystemOnProgress";
            sqlcomm.CommandType = CommandType.StoredProcedure;

            sqlcomm.Connection = Con;
            //sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);
            SqlDataReader dr = null;
            dr = sqlcomm.ExecuteReader();

            if (dr.Read())
            {
                Session.Add("System Progress", (Int32)dr["System Progress"]);
            }
            else
            {

            }
        }

        protected void GetDataOutOfStock()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_OutOfStock";
            sqlcomm.CommandType = CommandType.StoredProcedure;

            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);
            SqlDataReader dr = null;
            dr = sqlcomm.ExecuteReader();

            if (dr.Read())
            {

                Session.Add("Out Of Stock", (Int32)dr["Out Of Stock"]);

            }
            else
            {

            }
        }

        protected void GetDataPurchaseOnProcess()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Dashboard";
            sqlcomm.CommandType = CommandType.StoredProcedure;

            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "OnProcess_Purchase");
            sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);
            SqlDataReader dr = null;
            dr = sqlcomm.ExecuteReader();

            if (dr.Read())
            {
                Session.Add("Purchase Progress", (Int32)dr["Purchase Progress"]);
            }
            else
            {

            }
        }

        protected void GetDataPurchaseNeedApprove()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Dashboard";
            sqlcomm.CommandType = CommandType.StoredProcedure;

            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "NeedApprove_Purchase");
            sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);
            SqlDataReader dr = null;
            dr = sqlcomm.ExecuteReader();

            if (dr.Read())
            {
                Session.Add("NeedApprove", (Int32)dr["NeedApprove"]);
            }
            else
            {

            }
        }

        protected void GetDataPurchaseComplete()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Dashboard";
            sqlcomm.CommandType = CommandType.StoredProcedure;

            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "Complete_Purchase");
            sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);
            SqlDataReader dr = null;
            dr = sqlcomm.ExecuteReader();

            if (dr.Read())
            {
                Session.Add("PurchaseComplete", (Int32)dr["PurchaseComplete"]);
            }
            else
            {

            }
        }

        protected void GetDataRequestItemNeedApprove()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Dashboard";
            sqlcomm.CommandType = CommandType.StoredProcedure;

            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "NeedApprove_RequestItem");
            sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);
            SqlDataReader dr = null;
            dr = sqlcomm.ExecuteReader();

            if (dr.Read())
            {
                Session.Add("NeedApproveRequestItem", (Int32)dr["NeedApproveRequestItem"]);
            }
            else
            {

            }
        }

        protected void GetDataRequestItemOnProcess()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Dashboard";
            sqlcomm.CommandType = CommandType.StoredProcedure;

            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "OnProcess_RequestItem");
            sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);
            SqlDataReader dr = null;
            dr = sqlcomm.ExecuteReader();

            if (dr.Read())
            {
                Session.Add("OnProcessRequestItem", (Int32)dr["OnProcessRequestItem"]);
            }
            else
            {

            }
        }

        protected void GetDataRequestItemComplete()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Dashboard";
            sqlcomm.CommandType = CommandType.StoredProcedure;

            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "Complete_RequestItem");
            sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);
            SqlDataReader dr = null;
            dr = sqlcomm.ExecuteReader();

            if (dr.Read())
            {
                Session.Add("CompleteRequestItem", (Int32)dr["CompleteRequestItem"]);
            }
            else
            {

            }
        }

        protected void GetDataRequestDevSystemNeedApprove()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Dashboard";
            sqlcomm.CommandType = CommandType.StoredProcedure;

            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "NeedApprove_RequestDevSystem");
            //sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);
            SqlDataReader dr = null;
            dr = sqlcomm.ExecuteReader();

            if (dr.Read())
            {
                Session.Add("NeedApproveRequestDevSystem", (Int32)dr["NeedApproveRequestDevSystem"]);
            }
            else
            {

            }
        }

        protected void GetDataRequestDevSystemOnProcess()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Dashboard";
            sqlcomm.CommandType = CommandType.StoredProcedure;

            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "OnProcess_RequestDevSystem");
            //sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);
            SqlDataReader dr = null;
            dr = sqlcomm.ExecuteReader();

            if (dr.Read())
            {
                Session.Add("OnProcessRequestDevSystem", (Int32)dr["OnProcessRequestDevSystem"]);
            }
            else
            {

            }
        }

        protected void GetDataRequestDevSystemComplete()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Dashboard";
            sqlcomm.CommandType = CommandType.StoredProcedure;

            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "Complete_RequestDevSystem");
            //sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);
            SqlDataReader dr = null;
            dr = sqlcomm.ExecuteReader();

            if (dr.Read())
            {
                Session.Add("CompleteRequestDevSystem", (Int32)dr["CompleteRequestDevSystem"]);
            }
            else
            {

            }
        }

        protected void GetDataRequestAccessNeedApprove()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Dashboard";
            sqlcomm.CommandType = CommandType.StoredProcedure;

            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "NeedApprove_RequestAccess");
            sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);
            SqlDataReader dr = null;
            dr = sqlcomm.ExecuteReader();

            if (dr.Read())
            {
                Session.Add("NeedApproveRequestAccess", (Int32)dr["NeedApproveRequestAccess"]);
            }
            else
            {

            }
        }

        protected void GetDataRequestAccessOnProcess()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Dashboard";
            sqlcomm.CommandType = CommandType.StoredProcedure;

            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "OnProcess_RequestAccess");
            sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);
            SqlDataReader dr = null;
            dr = sqlcomm.ExecuteReader();

            if (dr.Read())
            {
                Session.Add("OnProcessRequestAccess", (Int32)dr["OnProcessRequestAccess"]);
            }
            else
            {

            }
        }

        protected void GetDataRequestAccessComplete()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Dashboard";
            sqlcomm.CommandType = CommandType.StoredProcedure;

            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "Complete_RequestAccess");
            sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);
            SqlDataReader dr = null;
            dr = sqlcomm.ExecuteReader();

            if (dr.Read())
            {
                Session.Add("CompleteRequestAccessFinished", (Int32)dr["CompleteRequestAccessFinished"]);
            }
            else
            {

            }
        }

        protected void GetDataMemberRegistered_JKT()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Dashboard";
            sqlcomm.CommandType = CommandType.StoredProcedure;

            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "RegisteredMembers_JKT");
            SqlDataReader dr = null;
            dr = sqlcomm.ExecuteReader();

            if (dr.Read())
            {
                Session.Add("MemberRegistered_JKT", (Int32)dr["MemberRegistered_JKT"]);
            }
            else
            {

            }
        }

        protected void GetDataMemberRegistered_CGK()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Dashboard";
            sqlcomm.CommandType = CommandType.StoredProcedure;

            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "RegisteredMembers_CGK");
            SqlDataReader dr = null;
            dr = sqlcomm.ExecuteReader();

            if (dr.Read())
            {
                Session.Add("MemberRegistered_CGK", (Int32)dr["MemberRegistered_CGK"]);
            }
            else
            {

            }
        }

        protected void GetDataMemberRegistered_SUBSRG()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Dashboard";
            sqlcomm.CommandType = CommandType.StoredProcedure;

            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "RegisteredMembers_SUBSRG");
            SqlDataReader dr = null;
            dr = sqlcomm.ExecuteReader();

            if (dr.Read())
            {
                Session.Add("MemberRegistered_SUBSRG", (Int32)dr["MemberRegistered_SUBSRG"]);
            }
            else
            {

            }
        }

        protected void GetDataMemberRegistered_CBT()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Dashboard";
            sqlcomm.CommandType = CommandType.StoredProcedure;

            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "RegisteredMembers_CBT");
            SqlDataReader dr = null;
            dr = sqlcomm.ExecuteReader();

            if (dr.Read())
            {
                Session.Add("MemberRegistered_CBT", (Int32)dr["MemberRegistered_CBT"]);
            }
            else
            {

            }
        }

        protected void GetDataNeedExecutionReqAccess()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Dashboard";
            sqlcomm.CommandType = CommandType.StoredProcedure;

            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "RequestAccess_NeedExecution");
            SqlDataReader dr = null;
            dr = sqlcomm.ExecuteReader();

            if (dr.Read())
            {
                Session.Add("NeedExecution", (Int32)dr["NeedExecution"]);
            }
            else
            {

            }
        }

        //protected void GetDataTableStock()
        //{
        //    string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
        //    SqlConnection Con = new SqlConnection(path);
        //    Con.Open();
        //    SqlCommand sqlcomm = new SqlCommand();
        //    sqlcomm.CommandText = "sp_IT_STOCK_Items";
        //    sqlcomm.CommandType = CommandType.StoredProcedure;
        //    sqlcomm.Connection = Con;
        //    sqlcomm.Parameters.AddWithValue("@StatementType", "ViewStock");
        //    sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);
        //    DataTable dtb = new DataTable();
        //    SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

        //    sda.Fill(dtb);
        //    ViewState["myViewState"] = dtb;
        //    TableInfoStock.DataSource = dtb;
        //    TableInfoStock.DataBind();

        //    TableInfoStock.UseAccessibleHeader = true;
        //    TableInfoStock.HeaderRow.TableSection = TableRowSection.TableHeader;

        //    Con.Close();


        //}

        protected void GetTableOutOfStock()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Dashboard_OutOfStock";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableOutOfStock.DataSource = dtb;
            TableOutOfStock.DataBind();

            TableOutOfStock.UseAccessibleHeader = true;
            TableOutOfStock.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();
        }

        protected void GetTableSystemFinish()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_SystemFinish_View";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableSystemFinish.DataSource = dtb;
            TableSystemFinish.DataBind();

            TableSystemFinish.UseAccessibleHeader = true;
            TableSystemFinish.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();
        }

        protected void GetTableSystemOnProgress()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_DevSystemOnProgress_View";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            //sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableOnProgress.DataSource = dtb;
            TableOnProgress.DataBind();
            TableOnProgress.UseAccessibleHeader = true;
            TableOnProgress.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();
        }



        protected void GetDataRequestAccessConfigNeedApprove()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Dashboard";
            sqlcomm.CommandType = CommandType.StoredProcedure;

            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "NeedApprove_RequestAccessConfig");
            sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);
            SqlDataReader dr = null;
            dr = sqlcomm.ExecuteReader();

            if (dr.Read())
            {
                Session.Add("NeedApproveRequestAccessConfig", (Int32)dr["NeedApproveRequestAccessConfig"]);
            }
            else
            {

            }
        }

        protected void GetDataRequestAccessConfigOnProcess()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Dashboard";
            sqlcomm.CommandType = CommandType.StoredProcedure;

            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "OnProcess_RequestAccessConfig");
            sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);
            SqlDataReader dr = null;
            dr = sqlcomm.ExecuteReader();

            if (dr.Read())
            {
                Session.Add("OnProcessRequestAccessConfig", (Int32)dr["OnProcessRequestAccessConfig"]);
            }
            else
            {

            }
        }

        protected void GetDataRequestAccessConfigComplete()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Dashboard";
            sqlcomm.CommandType = CommandType.StoredProcedure;

            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "Complete_RequestAccessConfig");
            sqlcomm.Parameters.AddWithValue("@nama_branch", lblNamaBranch.Text);
            SqlDataReader dr = null;
            dr = sqlcomm.ExecuteReader();

            if (dr.Read())
            {
                Session.Add("CompleteRequestAccessConfig", (Int32)dr["CompleteRequestAccessConfig"]);
            }
            else
            {

            }
        }

        //protected void btnDetailNewOrder_Click(object sender, EventArgs e)
        //{
        //    Response.Redirect("StatusOrder.aspx");
        //}

        protected void btnDetailOutOfStock_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlOutOfStock').modal();", true);
            GetTableOutOfStock();
        }

        protected void btnSystemFinish_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlSystemFinish').modal();", true);
            GetTableSystemFinish();
        }

        protected void btnOnProgress_Click(object sender, EventArgs e)
        {
            Response.Redirect("OnProgressDevSystem.aspx");
        }

        //protected void TableInfoStock_RowDataBound(object sender, GridViewRowEventArgs e)
        //{
        //    if (e.Row.RowType == DataControlRowType.DataRow)
        //    {
        //        //change it according your cell number or find element
        //        Int32 stok;
        //        stok = Convert.ToInt32(e.Row.Cells[6].Text.ToString());
        //        TableCell statusCell = e.Row.Cells[0];
        //        if (stok > 5)
        //        {
        //            // e.Row.BackColor = System.Drawing.Color.White;
        //            statusCell.Text = "Aman";
        //            statusCell.ControlStyle.Font.Bold = true;
        //            statusCell.BackColor = System.Drawing.Color.White;
        //        }
        //        else if (stok <= 2 && stok != 0)
        //        {
        //            // e.Row.Cells[5].BackColor = System.Drawing.Color.Red;
        //            statusCell.Text = "Kurang";
        //            statusCell.ControlStyle.Font.Bold = true;

        //            statusCell.BackColor = System.Drawing.Color.Yellow;
        //            e.Row.Cells[1].BackColor = System.Drawing.Color.Yellow;
        //            e.Row.Cells[2].BackColor = System.Drawing.Color.Yellow;
        //            e.Row.Cells[3].BackColor = System.Drawing.Color.Yellow;
        //            e.Row.Cells[4].BackColor = System.Drawing.Color.Yellow;
        //            e.Row.Cells[5].BackColor = System.Drawing.Color.Yellow;
        //            e.Row.Cells[6].BackColor = System.Drawing.Color.Yellow;
        //            e.Row.Cells[7].BackColor = System.Drawing.Color.Yellow;
        //            e.Row.Cells[8].BackColor = System.Drawing.Color.Yellow;

        //        }
        //        else if (stok == 0)
        //        {
        //            // e.Row.Cells[5].BackColor = System.Drawing.Color.Red;
        //            statusCell.Text = "Habis";
        //            statusCell.ControlStyle.Font.Bold = true;
        //            statusCell.ControlStyle.ForeColor = System.Drawing.Color.White;
        //            statusCell.BackColor = System.Drawing.Color.Red;
        //            e.Row.Cells[1].BackColor = System.Drawing.Color.Red;
        //            e.Row.Cells[2].BackColor = System.Drawing.Color.Red;
        //            e.Row.Cells[3].BackColor = System.Drawing.Color.Red;
        //            e.Row.Cells[4].BackColor = System.Drawing.Color.Red;
        //            e.Row.Cells[5].BackColor = System.Drawing.Color.Red;
        //            e.Row.Cells[6].BackColor = System.Drawing.Color.Red;
        //            e.Row.Cells[7].BackColor = System.Drawing.Color.Red;
        //            e.Row.Cells[8].BackColor = System.Drawing.Color.Red;

        //            e.Row.Cells[1].ControlStyle.ForeColor = System.Drawing.Color.White;
        //            e.Row.Cells[2].ControlStyle.ForeColor = System.Drawing.Color.White;
        //            e.Row.Cells[3].ControlStyle.ForeColor = System.Drawing.Color.White;
        //            e.Row.Cells[4].ControlStyle.ForeColor = System.Drawing.Color.White;
        //            e.Row.Cells[5].ControlStyle.ForeColor = System.Drawing.Color.White;
        //            e.Row.Cells[6].ControlStyle.ForeColor = System.Drawing.Color.White;
        //            e.Row.Cells[7].ControlStyle.ForeColor = System.Drawing.Color.White;
        //            e.Row.Cells[8].ControlStyle.ForeColor = System.Drawing.Color.White;
        //        }
        //        else
        //        {
        //            // e.Row.Cells[5].BackColor = System.Drawing.Color.Yellow;
        //            statusCell.Text = "Cukup";
        //            statusCell.ControlStyle.Font.Bold = true;
        //            statusCell.ControlStyle.ForeColor = System.Drawing.Color.White;
        //            statusCell.BackColor = System.Drawing.Color.Green;
        //            e.Row.Cells[1].BackColor = System.Drawing.Color.Green;
        //            e.Row.Cells[2].BackColor = System.Drawing.Color.Green;
        //            e.Row.Cells[3].BackColor = System.Drawing.Color.Green;
        //            e.Row.Cells[4].BackColor = System.Drawing.Color.Green;
        //            e.Row.Cells[5].BackColor = System.Drawing.Color.Green;
        //            e.Row.Cells[6].BackColor = System.Drawing.Color.Green;
        //            e.Row.Cells[7].BackColor = System.Drawing.Color.Green;
        //            e.Row.Cells[8].BackColor = System.Drawing.Color.Green;

        //            e.Row.Cells[1].ControlStyle.ForeColor = System.Drawing.Color.White;
        //            e.Row.Cells[2].ControlStyle.ForeColor = System.Drawing.Color.White;
        //            e.Row.Cells[3].ControlStyle.ForeColor = System.Drawing.Color.White;
        //            e.Row.Cells[4].ControlStyle.ForeColor = System.Drawing.Color.White;
        //            e.Row.Cells[5].ControlStyle.ForeColor = System.Drawing.Color.White;
        //            e.Row.Cells[6].ControlStyle.ForeColor = System.Drawing.Color.White;
        //            e.Row.Cells[7].ControlStyle.ForeColor = System.Drawing.Color.White;
        //            e.Row.Cells[8].ControlStyle.ForeColor = System.Drawing.Color.White;
        //        }
        //    }
        //}

        //protected void TableInfoStock_RowCommand(object sender, GridViewCommandEventArgs e)
        //{

        //}

        //protected void TableInfoStock_SelectedIndexChanged(object sender, EventArgs e)
        //{

        //}

        protected void TableOutOfStock_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }

        protected void TableOutOfStock_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableOutOfStock_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void TableSystemFinish_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }

        protected void TableSystemFinish_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableSystemFinish_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void TableOnProgress_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }

        protected void TableOnProgress_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableOnProgress_SelectedIndexChanged(object sender, EventArgs e)
        {

        }



        protected void ViewOrderOnProcess_Click(object sender, EventArgs e)
        {
            Response.Redirect("StatusOrder.aspx");
        }

        protected void ViewExecutionAccessForm_Click(object sender, EventArgs e)
        {
            Response.Redirect("ExecutionRequestAccessForm.aspx");
        }

        protected void ViewNewItemReq_Click(object sender, EventArgs e)
        {
            Response.Redirect("StatusRequestNewItems.aspx");
        }

        protected void ddlBranch_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void btnJkt_Click(object sender, EventArgs e)
        {
            lblNamaBranch.Text = "YLID-JKT";
            titledashboard.Text = "YLID-JKT";
            btnJkt.Attributes.Add("class", "btn mb-1 btn-outline-warning active");
            btnCGK.Attributes.Add("class", "btn mb-1 btn-outline-warning");
            btnSUBSRG.Attributes.Add("class", "btn mb-1 btn-outline-warning");


            //GetDataTableStock();

            GetDataStatusItems();
            lblNewOrder.Text = Session["Status Order"].ToString();

            GetDataNewItemsReq();
            lblNewItemReq.Text = Session["StatusOpenNewItemRequest"].ToString();

            //GetDataPurchaseOnProcess();
            //lblOnprocessPurchase.Text = Session["Purchase Progress"].ToString();

            //GetDataPurchaseNeedApprove();
            //lblNeedAppPurchase.Text = Session["NeedApprove"].ToString();

            //GetDataPurchaseComplete();
            //lblCompletePurchase.Text = Session["PurchaseComplete"].ToString();

            GetDataRequestItemNeedApprove();
            lblNeedAppItem.Text = Session["NeedApproveRequestItem"].ToString();

            GetDataRequestItemOnProcess();
            lblOnprocessItem.Text = Session["OnProcessRequestItem"].ToString();

            GetDataRequestItemComplete();
            lblCompleteItem.Text = Session["CompleteRequestItem"].ToString();

            GetDataRequestDevSystemNeedApprove();
            lblNeedAppDevSystem.Text = Session["NeedApproveRequestDevSystem"].ToString();

            GetDataRequestDevSystemOnProcess();
            lblOnprocessDevSystem.Text = Session["OnProcessRequestDevSystem"].ToString();

            GetDataRequestDevSystemComplete();
            lblCompleteDevSystem.Text = Session["CompleteRequestDevSystem"].ToString();

            GetDataRequestAccessNeedApprove();
            lblNeedAppAccess.Text = Session["NeedApproveRequestAccess"].ToString();

            GetDataRequestAccessOnProcess();
            lblOnprocessAcces.Text = Session["OnProcessRequestAccess"].ToString();

            GetDataRequestAccessComplete();
            lblCompleteAccess.Text = Session["CompleteRequestAccessFinished"].ToString();

            GetDataAcceptanceDeclarationNeedUserSign();
            lbNeedUserSign.Text = Session["NeedUserSignAcceptanceDeclaration"].ToString();

            GetDataAcceptanceDeclarationNeedSupperiorSign();
            lbNeedSuperiorSign.Text = Session["NeedSupperiorSignAcceptanceDeclaration"].ToString();

            GetDataAcceptanceDeclarationComplete();
            lbCompleteAcceptance.Text = Session["CompleteAcceptanceDeclaration"].ToString();

            GetDataRequestAccessConfigNeedApprove();
            lblNeedAppAccessConfig.Text = Session["NeedApproveRequestAccessConfig"].ToString();

            GetDataRequestAccessConfigOnProcess();
            lblOnprocessAccesConfig.Text = Session["OnProcessRequestAccessConfig"].ToString();

            GetDataRequestAccessConfigComplete();
            lblCompleteAccessConfig.Text = Session["CompleteRequestAccessConfig"].ToString();

            GetDataMemberRegistered_JKT();
            lbMemberRegisteredJKT.Text = Session["MemberRegistered_JKT"].ToString();

            GetDataMemberRegistered_CGK();
            lbMemberRegisteredCGK.Text = Session["MemberRegistered_CGK"].ToString();

            GetDataMemberRegistered_SUBSRG();
            lbMemberRegisteredSUBSRG.Text = Session["MemberRegistered_SUBSRG"].ToString();

            GetDataMemberRegistered_CBT();
            lbMemberRegisteredCBT.Text = Session["MemberRegistered_CBT"].ToString();

            GetDataNeedExecutionReqAccess();
            lbExecutionAccessForm.Text = Session["NeedExecution"].ToString();
        }

        protected void btnCGK_Click(object sender, EventArgs e)
        {
            lblNamaBranch.Text = "YLID-CGK";
            titledashboard.Text = "YLID-CGK";
            
            btnJkt.Attributes.Add("class", "btn mb-1 btn-outline-warning");
            btnCGK.Attributes.Add("class", "btn mb-1 btn-outline-warning active");
            btnSUBSRG.Attributes.Add("class", "btn mb-1 btn-outline-warning");

            //GetDataTableStock();

            GetDataStatusItems();
            lblNewOrder.Text = Session["Status Order"].ToString();

            GetDataNewItemsReq();
            lblNewItemReq.Text = Session["StatusOpenNewItemRequest"].ToString();

            //GetDataPurchaseOnProcess();
            //lblOnprocessPurchase.Text = Session["Purchase Progress"].ToString();

            //GetDataPurchaseNeedApprove();
            //lblNeedAppPurchase.Text = Session["NeedApprove"].ToString();

            //GetDataPurchaseComplete();
            //lblCompletePurchase.Text = Session["PurchaseComplete"].ToString();

            GetDataRequestItemNeedApprove();
            lblNeedAppItem.Text = Session["NeedApproveRequestItem"].ToString();

            GetDataRequestItemOnProcess();
            lblOnprocessItem.Text = Session["OnProcessRequestItem"].ToString();

            GetDataRequestItemComplete();
            lblCompleteItem.Text = Session["CompleteRequestItem"].ToString();

            GetDataRequestDevSystemNeedApprove();
            lblNeedAppDevSystem.Text = Session["NeedApproveRequestDevSystem"].ToString();

            GetDataRequestDevSystemOnProcess();
            lblOnprocessDevSystem.Text = Session["OnProcessRequestDevSystem"].ToString();

            GetDataRequestDevSystemComplete();
            lblCompleteDevSystem.Text = Session["CompleteRequestDevSystem"].ToString();

            GetDataRequestAccessNeedApprove();
            lblNeedAppAccess.Text = Session["NeedApproveRequestAccess"].ToString();

            GetDataRequestAccessOnProcess();
            lblOnprocessAcces.Text = Session["OnProcessRequestAccess"].ToString();

            GetDataRequestAccessComplete();
            lblCompleteAccess.Text = Session["CompleteRequestAccessFinished"].ToString();

            GetDataAcceptanceDeclarationNeedUserSign();
            lbNeedUserSign.Text = Session["NeedUserSignAcceptanceDeclaration"].ToString();

            GetDataAcceptanceDeclarationNeedSupperiorSign();
            lbNeedSuperiorSign.Text = Session["NeedSupperiorSignAcceptanceDeclaration"].ToString();

            GetDataAcceptanceDeclarationComplete();
            lbCompleteAcceptance.Text = Session["CompleteAcceptanceDeclaration"].ToString();

            GetDataRequestAccessConfigNeedApprove();
            lblNeedAppAccessConfig.Text = Session["NeedApproveRequestAccessConfig"].ToString();

            GetDataRequestAccessConfigOnProcess();
            lblOnprocessAccesConfig.Text = Session["OnProcessRequestAccessConfig"].ToString();

            GetDataRequestAccessConfigComplete();
            lblCompleteAccessConfig.Text = Session["CompleteRequestAccessConfig"].ToString();

            GetDataMemberRegistered_JKT();
            lbMemberRegisteredJKT.Text = Session["MemberRegistered_JKT"].ToString();

            GetDataMemberRegistered_CGK();
            lbMemberRegisteredCGK.Text = Session["MemberRegistered_CGK"].ToString();

            GetDataMemberRegistered_SUBSRG();
            lbMemberRegisteredSUBSRG.Text = Session["MemberRegistered_SUBSRG"].ToString();

            GetDataMemberRegistered_CBT();
            lbMemberRegisteredCBT.Text = Session["MemberRegistered_CBT"].ToString();

            GetDataNeedExecutionReqAccess();
            lbExecutionAccessForm.Text = Session["NeedExecution"].ToString();
        }

        protected void btnSUBSRG_Click(object sender, EventArgs e)
        {
            lblNamaBranch.Text = "YLID-SUB";
            titledashboard.Text = "YLID-SRG & SUB";

            btnJkt.Attributes.Add("class", "btn mb-1 btn-outline-warning");
            btnCGK.Attributes.Add("class", "btn mb-1 btn-outline-warning");
            btnSUBSRG.Attributes.Add("class", "btn mb-1 btn-outline-warning active");

            //GetDataTableStock();

            GetDataStatusItems();
            lblNewOrder.Text = Session["Status Order"].ToString();

            GetDataNewItemsReq();
            lblNewItemReq.Text = Session["StatusOpenNewItemRequest"].ToString();

            //GetDataPurchaseOnProcess();
            //lblOnprocessPurchase.Text = Session["Purchase Progress"].ToString();

            //GetDataPurchaseNeedApprove();
            //lblNeedAppPurchase.Text = Session["NeedApprove"].ToString();

            //GetDataPurchaseComplete();
            //lblCompletePurchase.Text = Session["PurchaseComplete"].ToString();

            GetDataRequestItemNeedApprove();
            lblNeedAppItem.Text = Session["NeedApproveRequestItem"].ToString();

            GetDataRequestItemOnProcess();
            lblOnprocessItem.Text = Session["OnProcessRequestItem"].ToString();

            GetDataRequestItemComplete();
            lblCompleteItem.Text = Session["CompleteRequestItem"].ToString();

            GetDataRequestDevSystemNeedApprove();
            lblNeedAppDevSystem.Text = Session["NeedApproveRequestDevSystem"].ToString();

            GetDataRequestDevSystemOnProcess();
            lblOnprocessDevSystem.Text = Session["OnProcessRequestDevSystem"].ToString();

            GetDataRequestDevSystemComplete();
            lblCompleteDevSystem.Text = Session["CompleteRequestDevSystem"].ToString();

            GetDataRequestAccessNeedApprove();
            lblNeedAppAccess.Text = Session["NeedApproveRequestAccess"].ToString();

            GetDataRequestAccessOnProcess();
            lblOnprocessAcces.Text = Session["OnProcessRequestAccess"].ToString();

            GetDataRequestAccessComplete();
            lblCompleteAccess.Text = Session["CompleteRequestAccessFinished"].ToString();

            GetDataAcceptanceDeclarationNeedUserSign();
            lbNeedUserSign.Text = Session["NeedUserSignAcceptanceDeclaration"].ToString();

            GetDataAcceptanceDeclarationNeedSupperiorSign();
            lbNeedSuperiorSign.Text = Session["NeedSupperiorSignAcceptanceDeclaration"].ToString();

            GetDataAcceptanceDeclarationComplete();
            lbCompleteAcceptance.Text = Session["CompleteAcceptanceDeclaration"].ToString();

            GetDataRequestAccessConfigNeedApprove();
            lblNeedAppAccessConfig.Text = Session["NeedApproveRequestAccessConfig"].ToString();

            GetDataRequestAccessConfigOnProcess();
            lblOnprocessAccesConfig.Text = Session["OnProcessRequestAccessConfig"].ToString();

            GetDataRequestAccessConfigComplete();
            lblCompleteAccessConfig.Text = Session["CompleteRequestAccessConfig"].ToString();

            GetDataMemberRegistered_JKT();
            lbMemberRegisteredJKT.Text = Session["MemberRegistered_JKT"].ToString();

            GetDataMemberRegistered_CGK();
            lbMemberRegisteredCGK.Text = Session["MemberRegistered_CGK"].ToString();

            GetDataMemberRegistered_SUBSRG();
            lbMemberRegisteredSUBSRG.Text = Session["MemberRegistered_SUBSRG"].ToString();

            GetDataMemberRegistered_CBT();
            lbMemberRegisteredCBT.Text = Session["MemberRegistered_CBT"].ToString();

            GetDataNeedExecutionReqAccess();
            lbExecutionAccessForm.Text = Session["NeedExecution"].ToString();
        }


        //public static DataTable BindData()
        //{



        //    string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
        //    SqlConnection Con = new SqlConnection(path);
        //    Con.Open();
        //    SqlCommand sqlcomm = new SqlCommand();
        //    sqlcomm.CommandText = "sp_IT_STOCK_Dashboard";
        //    sqlcomm.CommandType = CommandType.StoredProcedure;
        //    sqlcomm.Connection = Con;
        //    sqlcomm.Parameters.AddWithValue("@StatementType", "Chart_OrderSummary");
        //    sqlcomm.Parameters.AddWithValue("@nama_branch", "YLID-JKT");
        //    sqlcomm.Parameters.AddWithValue("@years", "2022");
        //    DataTable dtb = new DataTable();
        //    SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);
        //    DataSet ds = new DataSet();
        //    sda.Fill(ds);
        //    dtb = ds.Tables[0];
        //    Con.Close();

        //    return dtb;
        //}

        //[WebMethod]
        //public static string GetBarData()
        //{
        //    DataTable dt = BindData();
        //    dt.TableName = "Bar";
        //    string result;
        //    using (StringWriter sw = new StringWriter())
        //    {
        //        dt.WriteXml(sw);
        //        result = sw.ToString();
        //    }
        //    return result;
        //}

        //protected void ddlYears_SelectedIndexChanged(object sender, EventArgs e)
        //{

        //}


    }
}