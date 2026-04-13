using ClosedXML.Excel;
using Microsoft.Reporting.WebForms;
using Org.BouncyCastle.Asn1.X509;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ZXing;

namespace IT_ADMIN
{
    public partial class Reports : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)    
        {
            lblNamaBranch.Value = Session["nama_branch"].ToString();
            reqtype.Visible = false;
        }

        protected void btnReportReqAccess_Click(object sender, EventArgs e)
        {
            titledashboard.Text = btnReportReqAccess.Text;
            btnReportReqAccess.Attributes.Add("class", "btn mb-1 btn-outline-warning active");
            btnReportReqItem.Attributes.Add("class", "btn mb-1 btn-outline-warning");
            btnReportReqOnSystem.Attributes.Add("class", "btn mb-1 btn-outline-warning");
            btnReportPurchase.Attributes.Add("class", "btn mb-1 btn-outline-warning");
            btnReportAcceptanceDeclaration.Attributes.Add("class", "btn mb-1 btn-outline-warning");
            btnReportAccessConfig.Attributes.Add("class", "btn mb-1 btn-outline-warning");
            btnReportITHelpdesk.Attributes.Add("class", "btn mb-1 btn-outline-warning");
            btnReportReturn.Attributes.Add("class", "btn mb-1 btn-outline-warning");
            //btnReportNetworkingCheck.Attributes.Add("class", "btn mb-1 btn-outline-warning");

            checkReqAccess.Visible = true;
            generateReqAccess.Visible = true;
            checkReqItem.Visible = false;
            generateReqItem.Visible = false;
            checkReqOnSystem.Visible = false;
            generateReqOnSystem.Visible = false;
            checkPurchase.Visible = false;
            generatePurchase.Visible = false;
            checkAcceptanceDeclaration.Visible = false;
            generateAcceptanceDeclaration.Visible = false;
            checkAccessConfig.Visible = false;
            generateAccessConfig.Visible = false;
            checkITHelpdesk.Visible = false;
            generateITHelpdesk.Visible = false;
            generateITHelpdeskOnlyThirdParty.Visible = false;
            checkNetworkingCheck.Visible = false;
            generateNetworkingCheck.Visible = false;
            checkReqReturn.Visible = false;
            generateReqReturn.Visible = false;
            TypeFil.Visible = false;
            Branch2.Visible = false;

            TableReportRequestItem.Visible = false;
            TableReportRequestOnSystem.Visible = false;
            TableReportRequestPurchase.Visible = false;
            TableReportAcceptanceDeclaration.Visible = false;
            TableReportRequestAccessConfig.Visible = false;
            TableReportITHelpdesk.Visible = false;
            TableFormAcceptanceReturn.Visible = false;
            TableRequestItemReturn.Visible = false;

            divRequestType.Visible = true;
            divEmail.Visible = true;
            divYunas.Visible = true;
            divFFIS.Visible = true;
            divNetworkAccess.Visible = true;
            divRequestStatus.Visible = true;
            branch.Visible = true;
            reqtype.Visible = false;
            datefrom.Visible = true;
            dateto.Visible = true;
        }

        protected void btnReportReqItem_Click(object sender, EventArgs e)
        {
            titledashboard.Text = btnReportReqItem.Text;
            btnReportReqAccess.Attributes.Add("class", "btn mb-1 btn-outline-warning");
            btnReportReqItem.Attributes.Add("class", "btn mb-1 btn-outline-warning active");
            btnReportReqOnSystem.Attributes.Add("class", "btn mb-1 btn-outline-warning");
            btnReportPurchase.Attributes.Add("class", "btn mb-1 btn-outline-warning");
            btnReportAcceptanceDeclaration.Attributes.Add("class", "btn mb-1 btn-outline-warning");
            btnReportAccessConfig.Attributes.Add("class", "btn mb-1 btn-outline-warning");
            btnReportITHelpdesk.Attributes.Add("class", "btn mb-1 btn-outline-warning");
            btnReportReturn.Attributes.Add("class", "btn mb-1 btn-outline-warning");
            //btnReportNetworkingCheck.Attributes.Add("class", "btn mb-1 btn-outline-warning");

            checkReqItem.Visible = true;
            generateReqItem.Visible = true;
            checkReqAccess.Visible = false;
            generateReqAccess.Visible = false;
            checkReqOnSystem.Visible = false;
            generateReqOnSystem.Visible = false;
            checkPurchase.Visible = false;
            generatePurchase.Visible = false;
            checkAcceptanceDeclaration.Visible = false;
            generateAcceptanceDeclaration.Visible = false;
            checkAccessConfig.Visible = false;
            generateAccessConfig.Visible = false;
            checkITHelpdesk.Visible = false;
            generateITHelpdesk.Visible = false;
            generateITHelpdeskOnlyThirdParty.Visible = false;
            checkNetworkingCheck.Visible = false;
            generateNetworkingCheck.Visible = false;
            checkReqReturn.Visible = false;
            generateReqReturn.Visible = false;

            TableReportRequestAccess.Visible = false;
            TableReportRequestOnSystem.Visible = false;
            TableReportRequestPurchase.Visible = false;
            TableReportAcceptanceDeclaration.Visible = false;
            TableReportRequestAccessConfig.Visible = false;
            TableReportITHelpdesk.Visible = false;
            TableFormAcceptanceReturn.Visible = false;
            TableRequestItemReturn.Visible = false;

            TypeFil.Visible = false;
            Branch2.Visible = false;
            divRequestType.Visible = false;
            divEmail.Visible = false;
            divYunas.Visible = false;
            divFFIS.Visible = false;
            divNetworkAccess.Visible = false;
            divRequestStatus.Visible = false;
            branch.Visible = true;
            reqtype.Visible = false;
            datefrom.Visible = true;
            dateto.Visible = true;
        }

        protected void btnReportReqOnSystem_Click(object sender, EventArgs e)
        {
            titledashboard.Text = btnReportReqOnSystem.Text;
            btnReportReqAccess.Attributes.Add("class", "btn mb-1 btn-outline-warning");
            btnReportReqItem.Attributes.Add("class", "btn mb-1 btn-outline-warning");
            btnReportReqOnSystem.Attributes.Add("class", "btn mb-1 btn-outline-warning active");
            btnReportPurchase.Attributes.Add("class", "btn mb-1 btn-outline-warning");
            btnReportAcceptanceDeclaration.Attributes.Add("class", "btn mb-1 btn-outline-warning");
            btnReportAccessConfig.Attributes.Add("class", "btn mb-1 btn-outline-warning");
            btnReportITHelpdesk.Attributes.Add("class", "btn mb-1 btn-outline-warning");
            btnReportReturn.Attributes.Add("class", "btn mb-1 btn-outline-warning");
            //btnReportNetworkingCheck.Attributes.Add("class", "btn mb-1 btn-outline-warning");

            checkReqOnSystem.Visible = true;
            generateReqOnSystem.Visible = true;
            checkReqAccess.Visible = false;
            generateReqAccess.Visible = false;
            checkReqItem.Visible = false;
            generateReqItem.Visible = false;
            checkPurchase.Visible = false;
            generatePurchase.Visible = false;
            checkAcceptanceDeclaration.Visible = false;
            generateAcceptanceDeclaration.Visible = false;
            checkAccessConfig.Visible = false;
            generateAccessConfig.Visible = false;
            checkITHelpdesk.Visible = false;
            generateITHelpdesk.Visible = false;
            generateITHelpdeskOnlyThirdParty.Visible = false;
            checkNetworkingCheck.Visible = false;
            generateNetworkingCheck.Visible = false;
            checkReqReturn.Visible = false;
            generateReqReturn.Visible = false;
            TypeFil.Visible = true;
            branch.Visible = false;
            Branch2.Visible = true;

            TableReportRequestAccess.Visible = false;
            TableReportRequestItem.Visible = false;
            TableReportRequestPurchase.Visible = false;
            TableReportAcceptanceDeclaration.Visible = false;
            TableReportRequestAccessConfig.Visible = false;
            TableReportITHelpdesk.Visible = false;
            TableFormAcceptanceReturn.Visible = false;
            TableRequestItemReturn.Visible = false;

            
            divRequestType.Visible = false;
            divEmail.Visible = false;
            divYunas.Visible = false;
            divFFIS.Visible = false;
            divNetworkAccess.Visible = false;
            divRequestStatus.Visible = false;
            //branch.Visible = true;
            reqtype.Visible = false;
            datefrom.Visible = true;
            dateto.Visible = true;
        }

        protected void btnReportPurchase_Click(object sender, EventArgs e)
        {
            titledashboard.Text = btnReportPurchase.Text;
            btnReportReqAccess.Attributes.Add("class", "btn mb-1 btn-outline-warning");
            btnReportReqItem.Attributes.Add("class", "btn mb-1 btn-outline-warning");
            btnReportReqOnSystem.Attributes.Add("class", "btn mb-1 btn-outline-warning");
            btnReportPurchase.Attributes.Add("class", "btn mb-1 btn-outline-warning active");
            btnReportAcceptanceDeclaration.Attributes.Add("class", "btn mb-1 btn-outline-warning");
            btnReportAccessConfig.Attributes.Add("class", "btn mb-1 btn-outline-warning");
            btnReportITHelpdesk.Attributes.Add("class", "btn mb-1 btn-outline-warning");
            btnReportReturn.Attributes.Add("class", "btn mb-1 btn-outline-warning");
            //btnReportNetworkingCheck.Attributes.Add("class", "btn mb-1 btn-outline-warning");

            checkPurchase.Visible = true;
            generatePurchase.Visible = true;
            checkReqAccess.Visible = false;
            generateReqAccess.Visible = false;
            checkReqItem.Visible = false;
            generateReqItem.Visible = false;
            checkReqOnSystem.Visible = false;
            generateReqOnSystem.Visible = false;
            checkAcceptanceDeclaration.Visible = false;
            generateAcceptanceDeclaration.Visible = false;
            checkAccessConfig.Visible = false;
            generateAccessConfig.Visible = false;
            checkITHelpdesk.Visible = false;
            generateITHelpdesk.Visible = false;
            generateITHelpdeskOnlyThirdParty.Visible = false;
            checkNetworkingCheck.Visible = false;
            generateNetworkingCheck.Visible = false;
            checkReqReturn.Visible = false;
            generateReqReturn.Visible = false;

            TableReportRequestAccess.Visible = false;
            TableReportRequestItem.Visible = false;
            TableReportRequestOnSystem.Visible = false;
            TableReportAcceptanceDeclaration.Visible = false;
            TableReportRequestAccessConfig.Visible = false;
            TableReportITHelpdesk.Visible = false;
            TableFormAcceptanceReturn.Visible = false;
            TableRequestItemReturn.Visible = false;

            divRequestType.Visible = false;
            divEmail.Visible = false;
            divYunas.Visible = false;
            divFFIS.Visible = false;
            divNetworkAccess.Visible = false;
            divRequestStatus.Visible = false;
            branch.Visible = true;
            reqtype.Visible = false;
            datefrom.Visible = true;
            dateto.Visible = true;
            TypeFil.Visible = false;
            Branch2.Visible = false;
        }

        protected void btnReportAcceptanceDeclaration_Click(object sender, EventArgs e)
        {
            titledashboard.Text = btnReportAcceptanceDeclaration.Text;
            btnReportReqAccess.Attributes.Add("class", "btn mb-1 btn-outline-warning");
            btnReportReqItem.Attributes.Add("class", "btn mb-1 btn-outline-warning");
            btnReportReqOnSystem.Attributes.Add("class", "btn mb-1 btn-outline-warning");
            btnReportPurchase.Attributes.Add("class", "btn mb-1 btn-outline-warning");
            btnReportAcceptanceDeclaration.Attributes.Add("class", "btn mb-1 btn-outline-warning active");
            btnReportAccessConfig.Attributes.Add("class", "btn mb-1 btn-outline-warning");
            btnReportITHelpdesk.Attributes.Add("class", "btn mb-1 btn-outline-warning");
            btnReportReturn.Attributes.Add("class", "btn mb-1 btn-outline-warning");
            //btnReportNetworkingCheck.Attributes.Add("class", "btn mb-1 btn-outline-warning");

            checkAcceptanceDeclaration.Visible = true;
            generateAcceptanceDeclaration.Visible = true;
            checkReqAccess.Visible = false;
            generateReqAccess.Visible = false;
            checkReqItem.Visible = false;
            generateReqItem.Visible = false;
            checkReqOnSystem.Visible = false;
            generateReqOnSystem.Visible = false;
            checkPurchase.Visible = false;
            generatePurchase.Visible = false;
            checkAccessConfig.Visible = false;
            generateAccessConfig.Visible = false;
            checkITHelpdesk.Visible = false;
            generateITHelpdesk.Visible = false;
            generateITHelpdeskOnlyThirdParty.Visible = false;
            checkReqReturn.Visible = false;
            generateReqReturn.Visible = false;

            TableReportRequestAccess.Visible = false;
            TableReportRequestItem.Visible = false;
            TableReportRequestOnSystem.Visible = false;
            TableReportRequestPurchase.Visible = false;
            TableReportRequestAccessConfig.Visible = false;
            TableReportITHelpdesk.Visible = false;
            TableFormAcceptanceReturn.Visible = false;
            TableRequestItemReturn.Visible = false;

            divRequestType.Visible = false;
            divEmail.Visible = false;
            divYunas.Visible = false;
            divFFIS.Visible = false;
            divNetworkAccess.Visible = false;
            divRequestStatus.Visible = false;
            branch.Visible = true;
            reqtype.Visible = false;
            datefrom.Visible = true;
            dateto.Visible = true;
            TypeFil.Visible = false;
            Branch2.Visible = false;
        }

        protected void btnReportAccessConfig_Click(object sender, EventArgs e)
        {
            titledashboard.Text = btnReportAccessConfig.Text;
            btnReportReqAccess.Attributes.Add("class", "btn mb-1 btn-outline-warning");
            btnReportReqItem.Attributes.Add("class", "btn mb-1 btn-outline-warning");
            btnReportReqOnSystem.Attributes.Add("class", "btn mb-1 btn-outline-warning");
            btnReportPurchase.Attributes.Add("class", "btn mb-1 btn-outline-warning");
            btnReportAcceptanceDeclaration.Attributes.Add("class", "btn mb-1 btn-outline-warning");
            btnReportAccessConfig.Attributes.Add("class", "btn mb-1 btn-outline-warning active");
            btnReportITHelpdesk.Attributes.Add("class", "btn mb-1 btn-outline-warning");
            btnReportReturn.Attributes.Add("class", "btn mb-1 btn-outline-warning");
            ///btnReportNetworkingCheck.Attributes.Add("class", "btn mb-1 btn-outline-warning");

            checkAccessConfig.Visible = true;
            generateAccessConfig.Visible = true;
            checkReqAccess.Visible = false;
            generateReqAccess.Visible = false;
            checkReqItem.Visible = false;
            generateReqItem.Visible = false;
            checkReqOnSystem.Visible = false;
            generateReqOnSystem.Visible = false;
            checkPurchase.Visible = false;
            generatePurchase.Visible = false;
            checkAcceptanceDeclaration.Visible = false;
            generateAcceptanceDeclaration.Visible = false;
            checkITHelpdesk.Visible = false;
            generateITHelpdesk.Visible = false;
            generateITHelpdeskOnlyThirdParty.Visible = false;
            checkNetworkingCheck.Visible = false;
            generateNetworkingCheck.Visible = false;
            checkReqReturn.Visible = false;
            generateReqReturn.Visible = false;

            TableReportRequestAccess.Visible = false;
            TableReportRequestItem.Visible = false;
            TableReportRequestOnSystem.Visible = false;
            TableReportRequestPurchase.Visible = false;
            TableReportAcceptanceDeclaration.Visible = false;
            TableReportITHelpdesk.Visible = false;
            TableFormAcceptanceReturn.Visible = false;
            TableRequestItemReturn.Visible = false;

            divRequestType.Visible = false;
            divEmail.Visible = false;
            divYunas.Visible = false;
            divFFIS.Visible = false;
            divNetworkAccess.Visible = false;
            divRequestStatus.Visible = false;
            branch.Visible = true;
            reqtype.Visible = false;
            datefrom.Visible = true;
            dateto.Visible = true;
            TypeFil.Visible = false;
            Branch2.Visible = false;
        }

        protected void btnReportITHelpdesk_Click(object sender, EventArgs e)
        {
            titledashboard.Text = btnReportITHelpdesk.Text;
            btnReportReqAccess.Attributes.Add("class", "btn mb-1 btn-outline-warning");
            btnReportReqItem.Attributes.Add("class", "btn mb-1 btn-outline-warning");
            btnReportReqOnSystem.Attributes.Add("class", "btn mb-1 btn-outline-warning");
            btnReportPurchase.Attributes.Add("class", "btn mb-1 btn-outline-warning");
            btnReportAcceptanceDeclaration.Attributes.Add("class", "btn mb-1 btn-outline-warning");
            btnReportAccessConfig.Attributes.Add("class", "btn mb-1 btn-outline-warning");
            btnReportITHelpdesk.Attributes.Add("class", "btn mb-1 btn-outline-warning active");
            btnReportReturn.Attributes.Add("class", "btn mb-1 btn-outline-warning");
            //btnReportNetworkingCheck.Attributes.Add("class", "btn mb-1 btn-outline-warning");

            checkITHelpdesk.Visible = true;
            generateITHelpdesk.Visible = true;
            generateITHelpdeskOnlyThirdParty.Visible = true;
            checkReqAccess.Visible = false;
            generateReqAccess.Visible = false;
            checkReqItem.Visible = false;
            generateReqItem.Visible = false;
            checkReqOnSystem.Visible = false;
            generateReqOnSystem.Visible = false;
            checkPurchase.Visible = false;
            generatePurchase.Visible = false;
            checkAcceptanceDeclaration.Visible = false;
            generateAcceptanceDeclaration.Visible = false;
            checkAccessConfig.Visible = false;
            generateAccessConfig.Visible = false;
            checkNetworkingCheck.Visible = false;
            generateNetworkingCheck.Visible = false;
            checkReqReturn.Visible = false;
            generateReqReturn.Visible = false;

            TableReportRequestAccess.Visible = false;
            TableReportRequestItem.Visible = false;
            TableReportRequestOnSystem.Visible = false;
            TableReportRequestPurchase.Visible = false;
            TableReportAcceptanceDeclaration.Visible = false;
            TableReportRequestAccessConfig.Visible = false;
            TableFormAcceptanceReturn.Visible = false;
            TableRequestItemReturn.Visible = false;

            divRequestType.Visible = false;
            divEmail.Visible = false;
            divYunas.Visible = false;
            divFFIS.Visible = false;
            divNetworkAccess.Visible = false;
            divRequestStatus.Visible = false;
            branch.Visible = false;
            reqtype.Visible = false;
            datefrom.Visible = true;
            dateto.Visible = true;
            TypeFil.Visible = false;
            Branch2.Visible = false;
        }

        protected void btnReportReturn_Click(object sender, EventArgs e)
        {
            titledashboard.Text = btnReportReturn.Text;
            btnReportReturn.Attributes.Add("class", "btn mb-1 btn-outline-warning active");
            btnReportReqAccess.Attributes.Add("class", "btn mb-1 btn-outline-warning");
            btnReportReqItem.Attributes.Add("class", "btn mb-1 btn-outline-warning");
            btnReportReqOnSystem.Attributes.Add("class", "btn mb-1 btn-outline-warning");
            btnReportPurchase.Attributes.Add("class", "btn mb-1 btn-outline-warning");
            btnReportAcceptanceDeclaration.Attributes.Add("class", "btn mb-1 btn-outline-warning");
            btnReportAccessConfig.Attributes.Add("class", "btn mb-1 btn-outline-warning");
            btnReportITHelpdesk.Attributes.Add("class", "btn mb-1 btn-outline-warning");
            //btnReportNetworkingCheck.Attributes.Add("class", "btn mb-1 btn-outline-warning");

            checkReqReturn.Visible = true;
            generateReqReturn.Visible = true;
            checkReqAccess.Visible = false;
            generateReqAccess.Visible = false;
            checkReqItem.Visible = false;
            generateReqItem.Visible = false;
            checkReqOnSystem.Visible = false;
            generateReqOnSystem.Visible = false;
            checkPurchase.Visible = false;
            generatePurchase.Visible = false;
            checkAcceptanceDeclaration.Visible = false;
            generateAcceptanceDeclaration.Visible = false;
            checkAccessConfig.Visible = false;
            generateAccessConfig.Visible = false;
            checkITHelpdesk.Visible = false;
            generateITHelpdesk.Visible = false;
            generateITHelpdeskOnlyThirdParty.Visible = false;
            checkNetworkingCheck.Visible = false;
            generateNetworkingCheck.Visible = false;

            TableReportRequestAccess.Visible = false;
            TableReportRequestItem.Visible = false;
            TableReportRequestOnSystem.Visible = false;
            TableReportRequestPurchase.Visible = false;
            TableReportAcceptanceDeclaration.Visible = false;
            TableReportRequestAccessConfig.Visible = false;
            TableReportITHelpdesk.Visible = false;

            divRequestType.Visible = false;
            divEmail.Visible = false;
            divYunas.Visible = false;
            divFFIS.Visible = false;
            divNetworkAccess.Visible = false;
            divRequestStatus.Visible = false;
            branch.Visible = true;
            reqtype.Visible = true;
            datefrom.Visible = false;
            dateto.Visible = false;
            TypeFil.Visible = false;
            Branch2.Visible = false;
        }

        //protected void btnReportNetworkingCheck_Click(object sender, EventArgs e)
        //{
        //    //titledashboard.Text = btnReportNetworkingCheck.Text;
        //    btnReportReqAccess.Attributes.Add("class", "btn mb-1 btn-outline-warning");
        //    btnReportReqItem.Attributes.Add("class", "btn mb-1 btn-outline-warning");
        //    btnReportReqOnSystem.Attributes.Add("class", "btn mb-1 btn-outline-warning");
        //    btnReportPurchase.Attributes.Add("class", "btn mb-1 btn-outline-warning");
        //    btnReportAcceptanceDeclaration.Attributes.Add("class", "btn mb-1 btn-outline-warning");
        //    btnReportAccessConfig.Attributes.Add("class", "btn mb-1 btn-outline-warning");
        //    btnReportITHelpdesk.Attributes.Add("class", "btn mb-1 btn-outline-warning");
        //    //btnReportNetworkingCheck.Attributes.Add("class", "btn mb-1 btn-outline-warning active");

        //    checkNetworkingCheck.Visible = true;
        //    generateNetworkingCheck.Visible = true;
        //    checkReqAccess.Visible = false;
        //    generateReqAccess.Visible = false;
        //    checkReqItem.Visible = false;
        //    generateReqItem.Visible = false;
        //    checkReqOnSystem.Visible = false;
        //    generateReqOnSystem.Visible = false;
        //    checkPurchase.Visible = false;
        //    generatePurchase.Visible = false;
        //    checkAcceptanceDeclaration.Visible = false;
        //    generateAcceptanceDeclaration.Visible = false;
        //    checkAccessConfig.Visible = false;
        //    generateAccessConfig.Visible = false;
        //    checkITHelpdesk.Visible = false;
        //    generateITHelpdesk.Visible = false;

        //    TableReportRequestAccess.Visible = false;
        //    TableReportRequestItem.Visible = false;
        //    TableReportRequestOnSystem.Visible = false;
        //    TableReportRequestPurchase.Visible = false;
        //    TableReportAcceptanceDeclaration.Visible = false;
        //    TableReportRequestAccessConfig.Visible = false;
        //    TableReportITHelpdesk.Visible = false;
        //}

        protected void ddlBranch_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        protected void ddlBranch2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        protected void ddlTypefill_SelectedIndexChanged(object sender, EventArgs e)
        {

        }



        #region RequestAccess
        protected void btnCheckReqAccess_Click(object sender, EventArgs e)
        {
            if (txtDateFrom.Value=="" || txtDateTo.Value=="" )
            {
                string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                SqlConnection Con = new SqlConnection(path);
                Con.Open();
                SqlCommand sqlcomm = new SqlCommand();
                sqlcomm.CommandText = "sp_IT_STOCK_Report";
                sqlcomm.CommandType = CommandType.StoredProcedure;

                sqlcomm.Connection = Con;
                sqlcomm.Parameters.AddWithValue("@StatementType", "View_RequestAccessALL");
                sqlcomm.Parameters.AddWithValue("@status_request", ddlRequestStatus.SelectedItem.Text);
                sqlcomm.Parameters.AddWithValue("@request_type", ddlRequestType.SelectedItem.Text);
                sqlcomm.Parameters.AddWithValue("@yunas", ddlYunas.SelectedValue);
                sqlcomm.Parameters.AddWithValue("@email", ddlEmail.SelectedValue);
                sqlcomm.Parameters.AddWithValue("@ffis", ddlFFIS.SelectedValue);
                sqlcomm.Parameters.AddWithValue("@network_access", ddlNetworkAccess.SelectedValue);
                sqlcomm.Parameters.AddWithValue("@nama_branch", ddlBranch.SelectedItem.Text);
                DataTable dtb = new DataTable();
                SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

                sda.Fill(dtb);
                ViewState["myViewState"] = dtb;
                TableReportRequestAccess.DataSource = dtb;
                TableReportRequestAccess.DataBind();

                TableReportRequestAccess.UseAccessibleHeader = true;
                TableReportRequestAccess.HeaderRow.TableSection = TableRowSection.TableHeader;

                Con.Close();
                TableReportRequestAccess.Visible = true;
                TableReportRequestItem.Visible = false;
                TableReportRequestOnSystem.Visible = false;
                TableReportRequestPurchase.Visible = false;
                TableReportAcceptanceDeclaration.Visible = false;
                TableReportRequestAccessConfig.Visible = false;
                TableReportITHelpdesk.Visible = false;
            }
            else
            {
                string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                SqlConnection Con = new SqlConnection(path);
                Con.Open();
                SqlCommand sqlcomm = new SqlCommand();
                sqlcomm.CommandText = "sp_IT_STOCK_Report";
                sqlcomm.CommandType = CommandType.StoredProcedure;

                sqlcomm.Connection = Con;
                sqlcomm.Parameters.AddWithValue("@StatementType", "View_RequestAccess");
                sqlcomm.Parameters.AddWithValue("@status_request", ddlRequestStatus.SelectedItem.Text);
                sqlcomm.Parameters.AddWithValue("@request_type", ddlRequestType.SelectedItem.Text);
                sqlcomm.Parameters.AddWithValue("@yunas", ddlYunas.SelectedValue);
                sqlcomm.Parameters.AddWithValue("@email", ddlEmail.SelectedValue);
                sqlcomm.Parameters.AddWithValue("@ffis", ddlFFIS.SelectedValue);
                sqlcomm.Parameters.AddWithValue("@network_access", ddlNetworkAccess.SelectedValue);
                sqlcomm.Parameters.AddWithValue("@nama_branch", ddlBranch.SelectedItem.Text);
                sqlcomm.Parameters.AddWithValue("@DateFrom", txtDateFrom.Value + " 00:00:00.000");
                sqlcomm.Parameters.AddWithValue("@DateTo", txtDateTo.Value + " 23:59:59.000");
                DataTable dtb = new DataTable();
                SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

                sda.Fill(dtb);
                ViewState["myViewState"] = dtb;
                TableReportRequestAccess.DataSource = dtb;
                TableReportRequestAccess.DataBind();

                TableReportRequestAccess.UseAccessibleHeader = true;
                TableReportRequestAccess.HeaderRow.TableSection = TableRowSection.TableHeader;

                Con.Close();
                TableReportRequestAccess.Visible = true;
                TableReportRequestItem.Visible = false;
                TableReportRequestOnSystem.Visible = false;
                TableReportRequestPurchase.Visible = false;
                TableReportAcceptanceDeclaration.Visible = false;
                TableReportRequestAccessConfig.Visible = false;
                TableReportITHelpdesk.Visible = false;
            }
            
        }

        protected void btnGenerateReportReqAccess_Click(object sender, EventArgs e)
        {
            if (txtDateFrom.Value == "" || txtDateTo.Value == "")
            {
                string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                SqlConnection Con = new SqlConnection(path);
                Con.Open();
                SqlCommand sqlcomm = new SqlCommand();
                sqlcomm.CommandText = "sp_IT_STOCK_Report";
                sqlcomm.CommandType = CommandType.StoredProcedure;
                sqlcomm.Connection = Con;
                sqlcomm.Parameters.AddWithValue("@StatementType", "GenerateExcel_RequestAccess_ALL");
                sqlcomm.Parameters.AddWithValue("@status_request", ddlRequestStatus.SelectedItem.Text);
                sqlcomm.Parameters.AddWithValue("@request_type", ddlRequestType.SelectedItem.Text);
                sqlcomm.Parameters.AddWithValue("@yunas", ddlYunas.SelectedValue);
                sqlcomm.Parameters.AddWithValue("@email", ddlEmail.SelectedValue);
                sqlcomm.Parameters.AddWithValue("@ffis", ddlFFIS.SelectedValue);
                sqlcomm.Parameters.AddWithValue("@network_access", ddlNetworkAccess.SelectedValue);
                sqlcomm.Parameters.AddWithValue("@nama_branch", ddlBranch.SelectedItem.Text);

                SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);
                using (DataTable dt = new DataTable())
                {
                    //string sFileName = "JobListExport-" + System.DateTime.Now.Date + ".xlsx";
                    //sFileName = sFileName.Replace("/", "");
                    sda.Fill(dt);
                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        wb.Worksheets.Add(dt, "Report_Request_Access");
                        Response.Clear();
                        Response.Buffer = true;
                        Response.Charset = "";
                        //Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                        //Response.AddHeader("content-disposition", "attachment; filename=JoblistExport.xlsx");
                        Response.ClearContent();
                        Response.AppendHeader("content-disposition", "attachment; filename=Report_Request_Access.xlsx");
                        Response.ContentType = "application/excel";
                        using (MemoryStream MyMemoryStream = new MemoryStream())
                        {
                            wb.SaveAs(MyMemoryStream);
                            MyMemoryStream.WriteTo(Response.OutputStream);
                            Response.Flush();
                            Response.End();
                        }
                    }
                }
            }
            else
            {
                string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                SqlConnection Con = new SqlConnection(path);
                Con.Open();
                SqlCommand sqlcomm = new SqlCommand();
                sqlcomm.CommandText = "sp_IT_STOCK_Report";
                sqlcomm.CommandType = CommandType.StoredProcedure;
                sqlcomm.Connection = Con;
                sqlcomm.Parameters.AddWithValue("@StatementType", "GenerateExcel_RequestAccess");
                sqlcomm.Parameters.AddWithValue("@status_request", ddlRequestStatus.SelectedItem.Text);
                sqlcomm.Parameters.AddWithValue("@request_type", ddlRequestType.SelectedItem.Text);
                sqlcomm.Parameters.AddWithValue("@yunas", ddlYunas.SelectedValue);
                sqlcomm.Parameters.AddWithValue("@email", ddlEmail.SelectedValue);
                sqlcomm.Parameters.AddWithValue("@ffis", ddlFFIS.SelectedValue);
                sqlcomm.Parameters.AddWithValue("@network_access", ddlNetworkAccess.SelectedValue);
                sqlcomm.Parameters.AddWithValue("@nama_branch", ddlBranch.SelectedItem.Text);
                sqlcomm.Parameters.AddWithValue("@DateFrom", txtDateFrom.Value + " 00:00:00.000");
                sqlcomm.Parameters.AddWithValue("@DateTo", txtDateTo.Value + " 23:59:59.000");

                SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);
                using (DataTable dt = new DataTable())
                {
                    //string sFileName = "JobListExport-" + System.DateTime.Now.Date + ".xlsx";
                    //sFileName = sFileName.Replace("/", "");
                    sda.Fill(dt);
                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        wb.Worksheets.Add(dt, "Report_Request_Access");
                        Response.Clear();
                        Response.Buffer = true;
                        Response.Charset = "";
                        //Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                        //Response.AddHeader("content-disposition", "attachment; filename=JoblistExport.xlsx");
                        Response.ClearContent();
                        Response.AppendHeader("content-disposition", "attachment; filename=Report_Request_Access.xlsx");
                        Response.ContentType = "application/excel";
                        using (MemoryStream MyMemoryStream = new MemoryStream())
                        {
                            wb.SaveAs(MyMemoryStream);
                            MyMemoryStream.WriteTo(Response.OutputStream);
                            Response.Flush();
                            Response.End();
                        }
                    }
                }
            }
                
        }

        protected void TableReportRequestAccess_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableReportRequestAccess_SelectedIndexChanged(object sender, EventArgs e)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Attachment_ExecutionRequestAccess";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Parameters.AddWithValue("@ticket_no", TableReportRequestAccess.SelectedRow.Cells[1].Text);

            sqlcomm.Connection = Con;
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);

            foreach (DataRow row in dtb.Rows)
            {
                if (row["note"] != DBNull.Value)
                {
                    row["note"] = HttpUtility.HtmlDecode(row["note"].ToString());
                }
            }


            ReportViewerRequestAccess.ProcessingMode = ProcessingMode.Local;
            ReportViewerRequestAccess.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormRequestAccessExecutionFinish.rdlc");
            ReportViewerRequestAccess.LocalReport.DataSources.Clear();
            ReportViewerRequestAccess.LocalReport.DataSources.Add(new ReportDataSource("DataSetReqUserAccessExecutionFinish", dtb));
            ReportViewerRequestAccess.LocalReport.Refresh();

            string FileName = "Request_Access_" + TableReportRequestAccess.SelectedRow.Cells[1].Text + ".pdf";
            string extension;
            string encoding;
            string mimeType;
            string[] streams;
            Warning[] warnings;
            Byte[] mybytes = ReportViewerRequestAccess.LocalReport.Render("PDF", null,
                            out extension, out encoding,
                            out mimeType, out streams, out warnings);
            Response.Buffer = true;
            Response.Clear();
            Response.ContentType = mimeType;
            Response.AddHeader("content-disposition", "attachment; filename=" + FileName);
            Response.BinaryWrite(mybytes); // create the file
            Response.Flush();
        }
        #endregion

        #region RequestItem
        protected void btnCheckReqItem_Click(object sender, EventArgs e)
        {
            if (txtDateFrom.Value == "" || txtDateTo.Value == "" || ddlBranch.SelectedItem.Text.ToString() == "Select Branch")
            {
                string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                SqlConnection Con = new SqlConnection(path);
                Con.Open();
                SqlCommand sqlcomm = new SqlCommand();
                sqlcomm.CommandText = "sp_IT_STOCK_Report";
                sqlcomm.CommandType = CommandType.StoredProcedure;
                sqlcomm.Connection = Con;
                sqlcomm.Parameters.AddWithValue("@StatementType", "View_RequestItemALL");
                DataTable dtb = new DataTable();
                SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

                sda.Fill(dtb);
                ViewState["myViewState"] = dtb;
                TableReportRequestItem.DataSource = dtb;
                TableReportRequestItem.DataBind();

                TableReportRequestItem.Columns[19].Visible = false;
                TableReportRequestItem.Columns[20].Visible = false;
                TableReportRequestItem.Columns[21].Visible = false;

                TableReportRequestItem.UseAccessibleHeader = true;
                TableReportRequestItem.HeaderRow.TableSection = TableRowSection.TableHeader;

                Con.Close();

                TableReportRequestItem.Visible = true;
                TableReportRequestAccess.Visible = false;
                TableReportRequestOnSystem.Visible = false;
                TableReportRequestPurchase.Visible = false;
                TableReportAcceptanceDeclaration.Visible = false;
                TableReportRequestAccessConfig.Visible = false;
                TableReportITHelpdesk.Visible = false;
            }
            else
            {
                string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                SqlConnection Con = new SqlConnection(path);
                Con.Open();
                SqlCommand sqlcomm = new SqlCommand();
                sqlcomm.CommandText = "sp_IT_STOCK_Report";
                sqlcomm.CommandType = CommandType.StoredProcedure;
                sqlcomm.Connection = Con;
                sqlcomm.Parameters.AddWithValue("@StatementType", "View_RequestItem");
                sqlcomm.Parameters.AddWithValue("@nama_branch", ddlBranch.SelectedItem.Text.ToString());
                sqlcomm.Parameters.AddWithValue("@DateFrom", txtDateFrom.Value + " 00:00:00.000");
                sqlcomm.Parameters.AddWithValue("@DateTo", txtDateTo.Value + " 23:59:59.000");
                DataTable dtb = new DataTable();
                SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

                sda.Fill(dtb);
                ViewState["myViewState"] = dtb;
                TableReportRequestItem.DataSource = dtb;
                TableReportRequestItem.DataBind();

                TableReportRequestItem.Columns[19].Visible = false;
                TableReportRequestItem.Columns[20].Visible = false;
                TableReportRequestItem.Columns[21].Visible = false;

                TableReportRequestItem.UseAccessibleHeader = true;
                TableReportRequestItem.HeaderRow.TableSection = TableRowSection.TableHeader;

                Con.Close();

                TableReportRequestItem.Visible = true;
                TableReportRequestAccess.Visible = false;
                TableReportRequestOnSystem.Visible = false;
                TableReportRequestPurchase.Visible = false;
                TableReportAcceptanceDeclaration.Visible = false;
                TableReportRequestAccessConfig.Visible = false;
                TableReportITHelpdesk.Visible = false;
            }
        }

        protected void btnGenerateReportReqItem_Click(object sender, EventArgs e)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Report";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "GenerateExcel_RequestItem");
            sqlcomm.Parameters.AddWithValue("@nama_branch", ddlBranch.SelectedItem.Text.ToString());
            sqlcomm.Parameters.AddWithValue("@DateFrom", txtDateFrom.Value + " 00:00:00.000");
            sqlcomm.Parameters.AddWithValue("@DateTo", txtDateTo.Value + " 23:59:59.000");

            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);
            using (DataTable dt = new DataTable())
            {
                //string sFileName = "JobListExport-" + System.DateTime.Now.Date + ".xlsx";
                //sFileName = sFileName.Replace("/", "");
                sda.Fill(dt);
                using (XLWorkbook wb = new XLWorkbook())
                {
                    wb.Worksheets.Add(dt, "Report_Request_Item");
                    Response.Clear();
                    Response.Buffer = true;
                    Response.Charset = "";
                    //Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    //Response.AddHeader("content-disposition", "attachment; filename=JoblistExport.xlsx");
                    Response.ClearContent();
                    Response.AppendHeader("content-disposition", "attachment; filename=Report_Request_Item.xlsx");
                    Response.ContentType = "application/excel";
                    using (MemoryStream MyMemoryStream = new MemoryStream())
                    {
                        wb.SaveAs(MyMemoryStream);
                        MyMemoryStream.WriteTo(Response.OutputStream);
                        Response.Flush();
                        Response.End();
                    }
                }
            }
        }

        protected void TableReportRequestItem_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        private void GenerateAndDisplayBarcode()
        {
            // Generate barcode

            string baseUrl = "http://172.19.160.3:8686/it-admin-system/document_validation.aspx";
            string id = hlbTicketNo.Value; // Replace with the actual value for 'id'
            string nik = hlbNIKRequester.Value; // Replace with the actual value for 'name'

            // Constructing the URL with parameters
            string data = $"{baseUrl}?id={Uri.EscapeDataString(id)}&nik={Uri.EscapeDataString(nik)}";

            System.Drawing.Image barcodeImage = GenerateBarcodeImage(data);

            // Save the barcode image to a folder
            string folderPath = Server.MapPath("~/Barcode/ReqItem");
            SaveBarcodeImage(barcodeImage, folderPath);

            // Display the barcode image on the page
            DisplayImageOnPage(barcodeImage);
        }

        private void SaveBarcodeImage(System.Drawing.Image barcodeImage, string folderPath)
        {
            // Create the folder if it doesn't exist
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            // Save the barcode image to the folder
            string fileName = "barcode_request_item.png";  // You can customize the file name
            string filePath = Path.Combine(folderPath, fileName);
            barcodeImage.Save(filePath, System.Drawing.Imaging.ImageFormat.Png);
        }

        private System.Drawing.Image GenerateBarcodeImage(string data)
        {
            BarcodeWriter barcodeWriter = new BarcodeWriter();
            barcodeWriter.Format = BarcodeFormat.QR_CODE;
            barcodeWriter.Options = new ZXing.Common.EncodingOptions
            {
                Width = 100,
                Height = 100
            };

            return barcodeWriter.Write(data);
        }

        private void DisplayImageOnPage(System.Drawing.Image barcodeImage)
        {
            // Save the barcode image to a MemoryStream
            using (MemoryStream stream = new MemoryStream())
            {
                barcodeImage.Save(stream, System.Drawing.Imaging.ImageFormat.Png);

                // Set the Image control's properties
                imgQRCode.ImageUrl = "data:image/png;base64," + Convert.ToBase64String(stream.ToArray());
            }
        }


        private void GenerateAndDisplayBarcodeApproval()
        {
            // Generate barcode

            string baseUrl = "http://172.19.160.3:8686/it-admin-system/document_validation.aspx";
            string id = hlbTicketNo.Value; // Replace with the actual value for 'id'
            string nik = hlbNIKApprover.Value; // Replace with the actual value for 'name'

            // Constructing the URL with parameters
            string data = $"{baseUrl}?id={Uri.EscapeDataString(id)}&nik={Uri.EscapeDataString(nik)}";

            System.Drawing.Image barcodeImage = GenerateBarcodeImageApproval(data);

            // Save the barcode image to a folder
            string folderPath = Server.MapPath("~/Barcode/ReqItem");
            SaveBarcodeImageApproval(barcodeImage, folderPath);

            // Display the barcode image on the page
            DisplayImageOnPageApproval(barcodeImage);
        }

        private void SaveBarcodeImageApproval(System.Drawing.Image barcodeImage, string folderPath)
        {
            // Create the folder if it doesn't exist
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            // Save the barcode image to the folder
            string fileName = "barcode_request_item_approval.png";  // You can customize the file name
            string filePath = Path.Combine(folderPath, fileName);
            barcodeImage.Save(filePath, System.Drawing.Imaging.ImageFormat.Png);
        }

        private System.Drawing.Image GenerateBarcodeImageApproval(string data)
        {
            BarcodeWriter barcodeWriter = new BarcodeWriter();
            barcodeWriter.Format = BarcodeFormat.QR_CODE;
            barcodeWriter.Options = new ZXing.Common.EncodingOptions
            {
                Width = 100,
                Height = 100
            };

            return barcodeWriter.Write(data);
        }

        private void DisplayImageOnPageApproval(System.Drawing.Image barcodeImage)
        {
            // Save the barcode image to a MemoryStream
            using (MemoryStream stream = new MemoryStream())
            {
                barcodeImage.Save(stream, System.Drawing.Imaging.ImageFormat.Png);

                // Set the Image control's properties
                imgQRCode.ImageUrl = "data:image/png;base64," + Convert.ToBase64String(stream.ToArray());
            }
        }


        private void GenerateAndDisplayBarcodeITSupport()
        {
            // Generate barcode

            string baseUrl = "http://172.19.160.3:8686/it-admin-system/document_validation.aspx";
            string id = hlbTicketNo.Value; // Replace with the actual value for 'id'
            string nik = hlbNIKITSupport.Value; // Replace with the actual value for 'name'

            // Constructing the URL with parameters
            string data = $"{baseUrl}?id={Uri.EscapeDataString(id)}&nik={Uri.EscapeDataString(nik)}";

            System.Drawing.Image barcodeImage = GenerateBarcodeImageITSupport(data);

            // Save the barcode image to a folder
            string folderPath = Server.MapPath("~/Barcode/ReqItem");
            SaveBarcodeImageITSupport(barcodeImage, folderPath);

            // Display the barcode image on the page
            DisplayImageOnPageITSupport(barcodeImage);
        }

        private void SaveBarcodeImageITSupport(System.Drawing.Image barcodeImage, string folderPath)
        {
            // Create the folder if it doesn't exist
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            // Save the barcode image to the folder
            string fileName = "barcode_request_item_ITSupport.png";  // You can customize the file name
            string filePath = Path.Combine(folderPath, fileName);
            barcodeImage.Save(filePath, System.Drawing.Imaging.ImageFormat.Png);
        }

        private System.Drawing.Image GenerateBarcodeImageITSupport(string data)
        {
            BarcodeWriter barcodeWriter = new BarcodeWriter();
            barcodeWriter.Format = BarcodeFormat.QR_CODE;
            barcodeWriter.Options = new ZXing.Common.EncodingOptions
            {
                Width = 100,
                Height = 100
            };

            return barcodeWriter.Write(data);
        }

        private void DisplayImageOnPageITSupport(System.Drawing.Image barcodeImage)
        {
            // Save the barcode image to a MemoryStream
            using (MemoryStream stream = new MemoryStream())
            {
                barcodeImage.Save(stream, System.Drawing.Imaging.ImageFormat.Png);

                // Set the Image control's properties
                imgQRCode.ImageUrl = "data:image/png;base64," + Convert.ToBase64String(stream.ToArray());
            }
        }

        protected void TableReportRequestItem_SelectedIndexChanged(object sender, EventArgs e)
        {
            hlbTicketNo.Value = TableReportRequestItem.SelectedRow.Cells[1].Text;
            hlbNIKRequester.Value = TableReportRequestItem.SelectedRow.Cells[19].Text;
            hlbNIKApprover.Value = TableReportRequestItem.SelectedRow.Cells[20].Text;
            hlbNIKITSupport.Value = TableReportRequestItem.SelectedRow.Cells[21].Text;

            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "[sp_IT_STOCK_Attachment_RequestItemFinish]";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Parameters.AddWithValue("@ticket_no", TableReportRequestItem.SelectedRow.Cells[1].Text);

            sqlcomm.Connection = Con;
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);

            dtb.Columns.Add("Lang", typeof(string));
            string lang = "ID";
            foreach (DataRow row in dtb.Rows)
            {
                row["Lang"] = lang;
            }

            string agreement = "";
            string statement = "";


            if (lang == "EN")
            {
                agreement = GetGlobalResourceObject("ReportText", "AgreementEN")?.ToString();
                statement = GetGlobalResourceObject("ReportText", "StatementEN")?.ToString();
            }
            else
            {
                agreement = GetGlobalResourceObject("ReportText", "AgreementID")?.ToString();
                statement = GetGlobalResourceObject("ReportText", "StatementID")?.ToString();

            }


            GenerateAndDisplayBarcode();
            GenerateAndDisplayBarcodeApproval();
            GenerateAndDisplayBarcodeITSupport();
            ReportViewerRequestItem.ProcessingMode = ProcessingMode.Local;
            ReportViewerRequestItem.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormRequestItemFinish.rdlc");
            ReportViewerRequestItem.LocalReport.EnableExternalImages = true;
            ReportViewerRequestItem.LocalReport.DataSources.Clear();
            ReportViewerRequestItem.LocalReport.DataSources.Add(new ReportDataSource("DataSetRequestItemFinish", dtb));
            ReportViewerRequestItem.LocalReport.Refresh();

            string FileName = "Request_Item_" + TableReportRequestItem.SelectedRow.Cells[1].Text + ".pdf";
            string extension;
            string encoding;
            string mimeType;
            string[] streams;
            Warning[] warnings;
            Byte[] mybytes = ReportViewerRequestItem.LocalReport.Render("PDF", null,
                          out extension, out encoding,
                          out mimeType, out streams, out warnings);
            //using (FileStream fs = File.Create(Server.MapPath("~/Prints/" + FileName)))
            //{
            //    fs.Write(mybytes, 0, mybytes.Length);
            //}
            Response.Buffer = true;
            Response.Clear();
            Response.ContentType = mimeType;
            Response.AddHeader("content-disposition", "attachment; filename=" + FileName);
            Response.BinaryWrite(mybytes); // create the file
            Response.Flush();
        }
        #endregion

        #region RequestOnSystem
        protected void btnCheckReqOnSystem_Click(object sender, EventArgs e)
        {
            if (txtDateFrom.Value == "" || txtDateTo.Value == "" || ddlBranch.SelectedItem.Text.ToString() == "Select Branch")
            {
                string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                SqlConnection Con = new SqlConnection(path);
                Con.Open();
                SqlCommand sqlcomm = new SqlCommand();
                sqlcomm.CommandText = "sp_IT_STOCK_Report";
                sqlcomm.CommandType = CommandType.StoredProcedure;
                sqlcomm.Connection = Con;
                sqlcomm.Parameters.AddWithValue("@StatementType", "View_RequestOnSystemALL");
                DataTable dtb = new DataTable();
                SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

                sda.Fill(dtb);
                ViewState["myViewState"] = dtb;
                TableReportRequestOnSystem.DataSource = dtb;
                TableReportRequestOnSystem.DataBind();

                TableReportRequestOnSystem.UseAccessibleHeader = true;
                TableReportRequestOnSystem.HeaderRow.TableSection = TableRowSection.TableHeader;

                Con.Close();
                TableReportRequestOnSystem.Visible = true;
                TableReportRequestItem.Visible = false;
                TableReportRequestAccess.Visible = false;
                TableReportRequestPurchase.Visible = false;
                TableReportAcceptanceDeclaration.Visible = false;
                TableReportRequestAccessConfig.Visible = false;
                TableReportITHelpdesk.Visible = false;
            }
            else
            {
                //var a = txtDateTo.Value;

                //DateTime dateFrom = DateTime.ParseExact(txtDateFrom.Value, "MM/dd/yyyy", CultureInfo.InvariantCulture);
                //DateTime dateTo = DateTime.ParseExact(txtDateTo.Value, "MM/dd/yyyy", CultureInfo.InvariantCulture).AddDays(1).AddTicks(-1); // otomatis jadi 23:59:59.999



                string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                SqlConnection Con = new SqlConnection(path);
                Con.Open();
                SqlCommand sqlcomm = new SqlCommand();
                sqlcomm.CommandText = "sp_IT_STOCK_Report";
                sqlcomm.CommandType = CommandType.StoredProcedure;
                sqlcomm.Connection = Con;
                sqlcomm.Parameters.AddWithValue("@StatementType", "View_RequestOnSystem");
                sqlcomm.Parameters.AddWithValue("@nama_branch", ddlBranch2.SelectedItem.Text.ToString());
                sqlcomm.Parameters.AddWithValue("@DateFrom", txtDateFrom.Value + " 00:00:00.000");
                sqlcomm.Parameters.AddWithValue("@DateTo", txtDateTo.Value + " 23:59:59.000");
                //sqlcomm.Parameters.Add("@DateFrom", SqlDbType.DateTime).Value = dateFrom;
                //sqlcomm.Parameters.Add("@DateTo", SqlDbType.DateTime).Value = dateTo;
                sqlcomm.Parameters.AddWithValue("@Typefilter", ddlTypefil.SelectedItem.Value.ToString());
                DataTable dtb = new DataTable();
                SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

                sda.Fill(dtb);
                ViewState["myViewState"] = dtb;
                TableReportRequestOnSystem.DataSource = dtb;
                TableReportRequestOnSystem.DataBind();

                TableReportRequestOnSystem.UseAccessibleHeader = true;
                TableReportRequestOnSystem.HeaderRow.TableSection = TableRowSection.TableHeader;

                Con.Close();
                TableReportRequestOnSystem.Visible = true;
                TableReportRequestItem.Visible = false;
                TableReportRequestAccess.Visible = false;
                TableReportRequestPurchase.Visible = false;
                TableReportAcceptanceDeclaration.Visible = false;
                TableReportRequestAccessConfig.Visible = false;
                TableReportITHelpdesk.Visible = false;
            }
                
        }

        protected void btnGenerateReportReqOnSystem_Click(object sender, EventArgs e)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Report";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "GenerateExcel_RequestOnSystem");
            sqlcomm.Parameters.AddWithValue("@nama_branch", ddlBranch.SelectedItem.Text.ToString());
            sqlcomm.Parameters.AddWithValue("@DateFrom", txtDateFrom.Value + " 00:00:00.000");
            sqlcomm.Parameters.AddWithValue("@DateTo", txtDateTo.Value + " 23:59:59.000");

            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);
            using (DataTable dt = new DataTable())
            {
                //string sFileName = "JobListExport-" + System.DateTime.Now.Date + ".xlsx";
                //sFileName = sFileName.Replace("/", "");
                sda.Fill(dt);
                using (XLWorkbook wb = new XLWorkbook())
                {
                    wb.Worksheets.Add(dt, "Report_Request_OnSystem");
                    Response.Clear();
                    Response.Buffer = true;
                    Response.Charset = "";
                    //Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    //Response.AddHeader("content-disposition", "attachment; filename=JoblistExport.xlsx");
                    Response.ClearContent();
                    Response.AppendHeader("content-disposition", "attachment; filename=Report_Request_OnSystem.xlsx");
                    Response.ContentType = "application/excel";
                    using (MemoryStream MyMemoryStream = new MemoryStream())
                    {
                        wb.SaveAs(MyMemoryStream);
                        MyMemoryStream.WriteTo(Response.OutputStream);
                        Response.Flush();
                        Response.End();
                    }
                }
            }
        }

        protected void TableReportRequestOnSystem_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableReportRequestOnSystem_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void DownloadForm_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;

            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Attachment_ReqDevSystemFinish";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Parameters.AddWithValue("@request_no", row.Cells[3].Text);

            sqlcomm.Connection = Con;
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ReportViewerRequestOnSystem.ProcessingMode = ProcessingMode.Local;
            ReportViewerRequestOnSystem.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormReqDevelopSystemFinish.rdlc");
            ReportViewerRequestOnSystem.LocalReport.DataSources.Clear();
            ReportViewerRequestOnSystem.LocalReport.DataSources.Add(new ReportDataSource("DataSetReqDevelopSystemFinish", dtb));
            ReportViewerRequestOnSystem.LocalReport.Refresh();

            string FileName = "RequestOnSystem_" + row.Cells[3].Text + ".pdf";
            string extension;
            string encoding;
            string mimeType;
            string[] streams;
            Warning[] warnings;
            Byte[] mybytes = ReportViewerRequestOnSystem.LocalReport.Render("PDF", null,
                          out extension, out encoding,
                          out mimeType, out streams, out warnings);
            Response.Buffer = true;
            Response.Clear();
            Response.ContentType = mimeType;
            Response.AddHeader("content-disposition", "attachment; filename=" + FileName);
            Response.BinaryWrite(mybytes); // create the file
            Response.Flush();

        }

        protected void DownloadTimeTable_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;

            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "[sp_IT_STOCK_GenerateExcel_DetailProjectTimeTable]";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Parameters.AddWithValue("@request_no", row.Cells[3].Text);

            sqlcomm.Connection = Con;
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ReportViewerDetailProjectTimeTable.ProcessingMode = ProcessingMode.Local;
            ReportViewerDetailProjectTimeTable.LocalReport.ReportPath = Server.MapPath("~/Prints/ReportProjectTimeTable.rdlc");
            ReportViewerDetailProjectTimeTable.LocalReport.DataSources.Clear();
            ReportViewerDetailProjectTimeTable.LocalReport.DataSources.Add(new ReportDataSource("DataSetGenerateDetailProjectTimeTable", dtb));
            ReportViewerDetailProjectTimeTable.LocalReport.Refresh();

            string FileName = "Project_Time_Table_" + row.Cells[3].Text + ".xlsx";
            string extension;
            string encoding;
            string mimeType;
            string[] streams;
            Warning[] warnings;
            string renderFormat = (FileName.EndsWith(".xlsx") ? "EXCELOPENXML" : "Excel");
            Byte[] mybytes = ReportViewerDetailProjectTimeTable.LocalReport.Render(renderFormat, null,
                          out extension, out encoding,
                          out mimeType, out streams, out warnings);
            using (FileStream fs = File.Create(Server.MapPath("~/Prints/" + FileName)))
            {
                fs.Write(mybytes, 0, mybytes.Length);
            }
            Response.Buffer = true;
            Response.Clear();
            Response.ContentType = mimeType;
            Response.AddHeader("content-disposition", "attachment; filename=" + FileName);
            Response.BinaryWrite(mybytes); // create the file
            Response.Flush();

        }

        protected void DownloadAttachmentReqDev_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;

            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "[sp_IT_STOCK_RequestDevelopSystem]";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Parameters.AddWithValue("@request_no", row.Cells[3].Text);
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewAll");
            sqlcomm.Connection = Con;
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            foreach (DataRow _dr in dtb.Rows)
            {
                if (_dr["attachment"].ToString() != "")
                {
                    Response.Clear();
                    Response.Buffer = true;
                    Response.ContentType = _dr["format"].ToString();
                    Response.AddHeader("content-disposition", "attachment;filename=" + _dr["attachment"].ToString()); // to open file prompt Box open or Save file  
                    Response.Charset = "";
                    Response.Cache.SetCacheability(HttpCacheability.NoCache);
                    if (_dr["upload"] != null)
                    {
                        Response.BinaryWrite((byte[])_dr["upload"]);
                    }
                }

                else
                {

                    Response.Write("<script>alert('Download Failed, Attachment Not Found!'),window.location.href = 'Reports.aspx';</script>");
                    //Response.Redirect("ReportRequestAccessConfiguration.aspx");
                }

                Response.End();
            }
        }

        protected void TableReportRequestOnSystem_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }
        #endregion

        #region Purchase
        protected void btnCheckPurchase_Click(object sender, EventArgs e)
        {
            if (txtDateFrom.Value == "" || txtDateTo.Value == "" || ddlBranch.SelectedItem.Text.ToString() == "Select Branch")
            {
                string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                SqlConnection Con = new SqlConnection(path);
                Con.Open();
                SqlCommand sqlcomm = new SqlCommand();
                sqlcomm.CommandText = "sp_IT_STOCK_Report";
                sqlcomm.CommandType = CommandType.StoredProcedure;
                sqlcomm.Connection = Con;
                sqlcomm.Parameters.AddWithValue("@StatementType", "View_PurchaseALL");

                DataTable dtb = new DataTable();
                SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

                sda.Fill(dtb);
                ViewState["myViewState"] = dtb;
                TableReportRequestPurchase.DataSource = dtb;
                TableReportRequestPurchase.DataBind();

                TableReportRequestPurchase.UseAccessibleHeader = true;
                TableReportRequestPurchase.HeaderRow.TableSection = TableRowSection.TableHeader;

                Con.Close();

                TableReportRequestPurchase.Visible = true;
                TableReportRequestOnSystem.Visible = false;
                TableReportRequestItem.Visible = false;
                TableReportRequestAccess.Visible = false;
                TableReportAcceptanceDeclaration.Visible = false;
                TableReportRequestAccessConfig.Visible = false;
                TableReportITHelpdesk.Visible = false;
            }
            else
            {
                string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                SqlConnection Con = new SqlConnection(path);
                Con.Open();
                SqlCommand sqlcomm = new SqlCommand();
                sqlcomm.CommandText = "sp_IT_STOCK_Report";
                sqlcomm.CommandType = CommandType.StoredProcedure;
                sqlcomm.Connection = Con;
                sqlcomm.Parameters.AddWithValue("@StatementType", "View_Purchase");
                sqlcomm.Parameters.AddWithValue("@nama_branch", ddlBranch.SelectedItem.Text.ToString());
                sqlcomm.Parameters.AddWithValue("@DateFrom", txtDateFrom.Value + " 00:00:00.000");
                sqlcomm.Parameters.AddWithValue("@DateTo", txtDateTo.Value + " 23:59:59.000");

                DataTable dtb = new DataTable();
                SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

                sda.Fill(dtb);
                ViewState["myViewState"] = dtb;
                TableReportRequestPurchase.DataSource = dtb;
                TableReportRequestPurchase.DataBind();

                TableReportRequestPurchase.UseAccessibleHeader = true;
                TableReportRequestPurchase.HeaderRow.TableSection = TableRowSection.TableHeader;

                Con.Close();

                TableReportRequestPurchase.Visible = true;
                TableReportRequestOnSystem.Visible = false;
                TableReportRequestItem.Visible = false;
                TableReportRequestAccess.Visible = false;
                TableReportAcceptanceDeclaration.Visible = false;
                TableReportRequestAccessConfig.Visible = false;
                TableReportITHelpdesk.Visible = false;
            }
                
        }

        protected void btnGenerateReportPurchase_Click(object sender, EventArgs e)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Report";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "GenerateExcel_Purchase");
            sqlcomm.Parameters.AddWithValue("@nama_branch", ddlBranch.SelectedItem.Text.ToString());
            sqlcomm.Parameters.AddWithValue("@DateFrom", txtDateFrom.Value + " 00:00:00.000");
            sqlcomm.Parameters.AddWithValue("@DateTo", txtDateTo.Value + " 23:59:59.000");

            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);
            using (DataTable dt = new DataTable())
            {
                //string sFileName = "JobListExport-" + System.DateTime.Now.Date + ".xlsx";
                //sFileName = sFileName.Replace("/", "");
                sda.Fill(dt);
                using (XLWorkbook wb = new XLWorkbook())
                {
                    wb.Worksheets.Add(dt, "Report_RFPurchase");
                    Response.Clear();
                    Response.Buffer = true;
                    Response.Charset = "";
                    //Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    //Response.AddHeader("content-disposition", "attachment; filename=JoblistExport.xlsx");
                    Response.ClearContent();
                    Response.AppendHeader("content-disposition", "attachment; filename=Report_RFPurchase.xlsx");
                    Response.ContentType = "application/excel";
                    using (MemoryStream MyMemoryStream = new MemoryStream())
                    {
                        wb.SaveAs(MyMemoryStream);
                        MyMemoryStream.WriteTo(Response.OutputStream);
                        Response.Flush();
                        Response.End();
                    }
                }
            }
        }

        protected void TableReportRequestPurchase_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableReportRequestPurchase_SelectedIndexChanged(object sender, EventArgs e)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Attachment_ApproveGMPurchase";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Parameters.AddWithValue("@nota", TableReportRequestPurchase.SelectedRow.Cells[1].Text);

            sqlcomm.Connection = Con;
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ReportViewerRequestPurchase.ProcessingMode = ProcessingMode.Local;
            ReportViewerRequestPurchase.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormFullApprovePurchase.rdlc");
            ReportViewerRequestPurchase.LocalReport.DataSources.Clear();
            ReportViewerRequestPurchase.LocalReport.DataSources.Add(new ReportDataSource("DataSetFullApprovalRequestPurchase", dtb));
            ReportViewerRequestPurchase.LocalReport.Refresh();

            string FileName = "RequesitionForm_" + TableReportRequestPurchase.SelectedRow.Cells[1].Text + ".pdf";
            string extension;
            string encoding;
            string mimeType;
            string[] streams;
            Warning[] warnings;
            Byte[] mybytes = ReportViewerRequestPurchase.LocalReport.Render("PDF", null,
                            out extension, out encoding,
                            out mimeType, out streams, out warnings);
            Response.Buffer = true;
            Response.Clear();
            Response.ContentType = mimeType;
            Response.AddHeader("content-disposition", "attachment; filename=" + FileName);
            Response.BinaryWrite(mybytes); // create the file
            Response.Flush();
        }
        #endregion

        #region AcceptanceDeclaration
        protected void btnCheckAcceptanceDeclaration_Click(object sender, EventArgs e)
        {
            if (txtDateFrom.Value == "" || txtDateTo.Value == "" || ddlBranch.SelectedItem.Text.ToString() == "Select Branch")
            {
                string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                SqlConnection Con = new SqlConnection(path);
                Con.Open();
                SqlCommand sqlcomm = new SqlCommand();
                sqlcomm.CommandText = "sp_IT_STOCK_Report";
                sqlcomm.CommandType = CommandType.StoredProcedure;
                sqlcomm.Connection = Con;
                sqlcomm.Parameters.AddWithValue("@StatementType", "View_AcceptanceDeclarationALL");
                DataTable dtb = new DataTable();
                SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

                sda.Fill(dtb);
                ViewState["myViewState"] = dtb;
                TableReportAcceptanceDeclaration.DataSource = dtb;
                TableReportAcceptanceDeclaration.DataBind();

                TableReportAcceptanceDeclaration.UseAccessibleHeader = true;
                TableReportAcceptanceDeclaration.HeaderRow.TableSection = TableRowSection.TableHeader;

                Con.Close();
                TableReportAcceptanceDeclaration.Visible = true;
                TableReportRequestPurchase.Visible = false;
                TableReportRequestOnSystem.Visible = false;
                TableReportRequestItem.Visible = false;
                TableReportRequestAccess.Visible = false;
                TableReportRequestAccessConfig.Visible = false;
                TableReportITHelpdesk.Visible = false;
            }
            else
            {
                string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                SqlConnection Con = new SqlConnection(path);
                Con.Open();
                SqlCommand sqlcomm = new SqlCommand();
                sqlcomm.CommandText = "sp_IT_STOCK_Report";
                sqlcomm.CommandType = CommandType.StoredProcedure;
                sqlcomm.Connection = Con;
                sqlcomm.Parameters.AddWithValue("@StatementType", "View_AcceptanceDeclaration");
                sqlcomm.Parameters.AddWithValue("@nama_branch", ddlBranch.SelectedItem.Text.ToString());
                sqlcomm.Parameters.AddWithValue("@DateFrom", txtDateFrom.Value + " 00:00:00.000");
                sqlcomm.Parameters.AddWithValue("@DateTo", txtDateTo.Value + " 23:59:59.000");
                DataTable dtb = new DataTable();
                SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

                sda.Fill(dtb);
                ViewState["myViewState"] = dtb;
                TableReportAcceptanceDeclaration.DataSource = dtb;
                TableReportAcceptanceDeclaration.DataBind();

                TableReportAcceptanceDeclaration.UseAccessibleHeader = true;
                TableReportAcceptanceDeclaration.HeaderRow.TableSection = TableRowSection.TableHeader;

                Con.Close();
                TableReportAcceptanceDeclaration.Visible = true;
                TableReportRequestPurchase.Visible = false;
                TableReportRequestOnSystem.Visible = false;
                TableReportRequestItem.Visible = false;
                TableReportRequestAccess.Visible = false;
                TableReportRequestAccessConfig.Visible = false;
                TableReportITHelpdesk.Visible = false;
            }
                
        }

        protected void btnGenerateAcceptanceDeclaration_Click(object sender, EventArgs e)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Report";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "GenerateExcel_AcceptanceDeclaration");
            sqlcomm.Parameters.AddWithValue("@nama_branch", ddlBranch.SelectedItem.Text.ToString());
            sqlcomm.Parameters.AddWithValue("@DateFrom", txtDateFrom.Value + " 00:00:00.000");
            sqlcomm.Parameters.AddWithValue("@DateTo", txtDateTo.Value + " 23:59:59.000");

            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);
            using (DataTable dt = new DataTable())
            {
                //string sFileName = "JobListExport-" + System.DateTime.Now.Date + ".xlsx";
                //sFileName = sFileName.Replace("/", "");
                sda.Fill(dt);
                using (XLWorkbook wb = new XLWorkbook())
                {
                    wb.Worksheets.Add(dt, "Report_Request_Acceptance");
                    Response.Clear();
                    Response.Buffer = true;
                    Response.Charset = "";
                    //Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    //Response.AddHeader("content-disposition", "attachment; filename=JoblistExport.xlsx");
                    Response.ClearContent();
                    Response.AppendHeader("content-disposition", "attachment; filename=Report_Request_Acceptance.xlsx");
                    Response.ContentType = "application/excel";
                    using (MemoryStream MyMemoryStream = new MemoryStream())
                    {
                        wb.SaveAs(MyMemoryStream);
                        MyMemoryStream.WriteTo(Response.OutputStream);
                        Response.Flush();
                        Response.End();
                    }
                }
            }
        }

        protected void TableReportAcceptanceDeclaration_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableReportAcceptanceDeclaration_SelectedIndexChanged(object sender, EventArgs e)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "[sp_IT_STOCK_Attachment_ApprovalRequestAcceptanceDeclaration]";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Parameters.AddWithValue("@form_no", TableReportAcceptanceDeclaration.SelectedRow.Cells[1].Text);

            sqlcomm.Connection = Con;
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ReportViewerAcceptanceDeclaration.ProcessingMode = ProcessingMode.Local;
            ReportViewerAcceptanceDeclaration.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormApprovalAcceptanceDeclaration.rdlc");
            ReportViewerAcceptanceDeclaration.LocalReport.DataSources.Clear();
            ReportViewerAcceptanceDeclaration.LocalReport.DataSources.Add(new ReportDataSource("DataSetApprovalAcceptanceDeclaration", dtb));
            ReportViewerAcceptanceDeclaration.LocalReport.Refresh();

            string FileName = "Request_Acceptance_" + TableReportAcceptanceDeclaration.SelectedRow.Cells[1].Text + ".pdf";
            string extension;
            string encoding;
            string mimeType;
            string[] streams;
            Warning[] warnings;
            Byte[] mybytes = ReportViewerAcceptanceDeclaration.LocalReport.Render("PDF", null,
                          out extension, out encoding,
                          out mimeType, out streams, out warnings);
            //using (FileStream fs = File.Create(Server.MapPath("~/Prints/" + FileName)))
            //{
            //    fs.Write(mybytes, 0, mybytes.Length);
            //}
            Response.Buffer = true;
            Response.Clear();
            Response.ContentType = mimeType;
            Response.AddHeader("content-disposition", "attachment; filename=" + FileName);
            Response.BinaryWrite(mybytes); // create the file
            Response.Flush();
        }
        #endregion

        #region AccessConfig
        protected void btnCheckAccessConfig_Click(object sender, EventArgs e)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_RequestAccessConfiguration";
            sqlcomm.CommandType = CommandType.StoredProcedure;

            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewReport");
            sqlcomm.Parameters.AddWithValue("@location", ddlBranch.SelectedItem.Text.ToString());
            sqlcomm.Parameters.AddWithValue("@DateFrom", txtDateFrom.Value + " 00:00:00.000");
            sqlcomm.Parameters.AddWithValue("@DateTo", txtDateTo.Value + " 23:59:59.000");
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableReportRequestAccessConfig.DataSource = dtb;
            TableReportRequestAccessConfig.DataBind();

            TableReportRequestAccessConfig.UseAccessibleHeader = true;
            TableReportRequestAccessConfig.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();

            TableReportRequestAccessConfig.Visible = true;
            TableReportAcceptanceDeclaration.Visible = false;
            TableReportRequestPurchase.Visible = false;
            TableReportRequestOnSystem.Visible = false;
            TableReportRequestItem.Visible = false;
            TableReportRequestAccess.Visible = false;
            TableReportITHelpdesk.Visible = false;
        }

        protected void btnGenerateReportAccessConfig_Click(object sender, EventArgs e)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_RequestAccessConfiguration";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "GenerateReportExcel");
            sqlcomm.Parameters.AddWithValue("@location", ddlBranch.SelectedItem.Text.ToString());
            sqlcomm.Parameters.AddWithValue("@DateFrom", txtDateFrom.Value + " 00:00:00.000");
            sqlcomm.Parameters.AddWithValue("@DateTo", txtDateTo.Value + " 23:59:59.000");

            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);
            using (DataTable dt = new DataTable())
            {
                //string sFileName = "JobListExport-" + System.DateTime.Now.Date + ".xlsx";
                //sFileName = sFileName.Replace("/", "");
                sda.Fill(dt);
                using (XLWorkbook wb = new XLWorkbook())
                {
                    wb.Worksheets.Add(dt, "Report_List_Access_Config");
                    Response.Clear();
                    Response.Buffer = true;
                    Response.Charset = "";
                    //Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    //Response.AddHeader("content-disposition", "attachment; filename=JoblistExport.xlsx");
                    Response.ClearContent();
                    Response.AppendHeader("content-disposition", "attachment; filename=Report_List_Access_Config.xlsx");
                    Response.ContentType = "application/excel";
                    using (MemoryStream MyMemoryStream = new MemoryStream())
                    {
                        wb.SaveAs(MyMemoryStream);
                        MyMemoryStream.WriteTo(Response.OutputStream);
                        Response.Flush();
                        Response.End();
                    }
                }
            }
        }

        protected void TableReportRequestAccessConfig_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableReportRequestAccessConfig_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void DownloadFormAccessConfig_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;

            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "[sp_IT_STOCK_Attachment_RequestAccessConfigurationFinish]";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Parameters.AddWithValue("@ticket_no", row.Cells[2].Text);

            sqlcomm.Connection = Con;
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ReportViewerRequestAccessConfig.ProcessingMode = ProcessingMode.Local;
            ReportViewerRequestAccessConfig.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormStatusAccessConfigurationFinish.rdlc");
            ReportViewerRequestAccessConfig.LocalReport.DataSources.Clear();
            ReportViewerRequestAccessConfig.LocalReport.DataSources.Add(new ReportDataSource("DataSetStatusAccessConfigFinish", dtb));
            ReportViewerRequestAccessConfig.LocalReport.Refresh();

            string FileName = "Form_Access_Configuration" + row.Cells[2].Text + ".pdf";
            string extension;
            string encoding;
            string mimeType;
            string[] streams;
            Warning[] warnings;
            Byte[] mybytes = ReportViewerRequestAccessConfig.LocalReport.Render("PDF", null,
                            out extension, out encoding,
                            out mimeType, out streams, out warnings);
            Response.Buffer = true;
            Response.Clear();
            Response.ContentType = mimeType;
            Response.AddHeader("content-disposition", "attachment; filename=" + FileName);
            Response.BinaryWrite(mybytes); // create the file
            Response.Flush();
        }

        protected void DownloadAttachment_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;

            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "[sp_IT_STOCK_RequestAccessConfiguration]";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Parameters.AddWithValue("@ticket_no", row.Cells[2].Text);
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewAll");
            sqlcomm.Connection = Con;
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            foreach (DataRow _dr in dtb.Rows)
            {
                if (_dr["AttachmentName"].ToString() != "")
                {
                    Response.Clear();
                    Response.Buffer = true;
                    Response.ContentType = _dr["FileFormat"].ToString();
                    Response.AddHeader("content-disposition", "attachment;filename=" + _dr["AttachmentName"].ToString()); // to open file prompt Box open or Save file  
                    Response.Charset = "";
                    Response.Cache.SetCacheability(HttpCacheability.NoCache);
                    if (_dr["FileUpload"] != null)
                    {
                        Response.BinaryWrite((byte[])_dr["FileUpload"]);
                    }
                }

                else
                {

                    Response.Write("<script>alert('Download Failed, Attachment Not Found!'),window.location.href = 'Reports.aspx';</script>");
                    //Response.Redirect("ReportRequestAccessConfiguration.aspx");
                }

                Response.End();
            }
        }

        protected void TableReportRequestAccessConfig_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }
        #endregion

        #region ITHelpdesk
        protected void btnCheckITHelpdesk_Click(object sender, EventArgs e)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Report_ITHelpdesk_ALL";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            //sqlcomm.Parameters.AddWithValue("@StatementType", "ViewReport");
            //sqlcomm.Parameters.AddWithValue("@nama_branch", ddlBranch.SelectedItem.Text.ToString());
            sqlcomm.Parameters.AddWithValue("@DateFrom", txtDateFrom.Value + " 00:00:00.000");
            sqlcomm.Parameters.AddWithValue("@DateTo", txtDateTo.Value + " 23:59:59.000");
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableReportITHelpdesk.DataSource = dtb;
            TableReportITHelpdesk.DataBind();

            TableReportITHelpdesk.UseAccessibleHeader = true;
            TableReportITHelpdesk.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();

            TableReportITHelpdesk.Visible = true;
            TableReportRequestAccessConfig.Visible = false;
            TableReportAcceptanceDeclaration.Visible = false;
            TableReportRequestPurchase.Visible = false;
            TableReportRequestOnSystem.Visible = false;
            TableReportRequestItem.Visible = false;
            TableReportRequestAccess.Visible = false;

        }

        protected void TableReportITHelpdesk_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                if (e.Row.Cells[2].Text.ToString() == "On Target")
                {
                    //e.Row.BackColor = System.Drawing.Color.Green;
                    e.Row.Cells[2].ControlStyle.Font.Bold = true;
                    e.Row.Cells[2].ControlStyle.ForeColor = System.Drawing.Color.White;
                    e.Row.Cells[2].BackColor = System.Drawing.Color.Green;
                }
                else
                {
                    // e.Row.Cells[5].BackColor = System.Drawing.Color.Red;
                    e.Row.Cells[2].ControlStyle.Font.Bold = true;
                    e.Row.Cells[2].ControlStyle.ForeColor = System.Drawing.Color.White;
                    e.Row.Cells[2].BackColor = System.Drawing.Color.Red;
                }
            }
        }

        protected void btnGenerateReportITHelpdesk_Click(object sender, EventArgs e)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Report_ITHelpdesk";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            
            sqlcomm.Parameters.AddWithValue("@DateFrom", txtDateFrom.Value + " 00:00:00.000");
            sqlcomm.Parameters.AddWithValue("@DateTo", txtDateTo.Value + " 23:59:59.000");

            sqlcomm.Connection = Con;
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ReportViewerReportITHelpdesk.ProcessingMode = ProcessingMode.Local;
            ReportViewerReportITHelpdesk.LocalReport.ReportPath = Server.MapPath("~/Prints/ReportITHelpdesk.rdlc");
            ReportViewerReportITHelpdesk.LocalReport.DataSources.Clear();
            ReportViewerReportITHelpdesk.LocalReport.DataSources.Add(new ReportDataSource("DataSetReportITHelpdesk", dtb));
            ReportViewerReportITHelpdesk.LocalReport.Refresh();

            string FileName = "helpdesk_it_report_" + ".pdf";
            string extension;
            string encoding;
            string mimeType;
            string[] streams;
            Warning[] warnings;
            Byte[] mybytes = ReportViewerReportITHelpdesk.LocalReport.Render("PDF", null,
                            out extension, out encoding,
                            out mimeType, out streams, out warnings);
            Response.Buffer = true;
            Response.Clear();
            Response.ContentType = mimeType;
            Response.AddHeader("content-disposition", "attachment; filename=" + FileName);
            Response.BinaryWrite(mybytes); // create the file
            Response.Flush();

        }

        protected void btnGenerateReportITHelpdeskTP_Click(object sender, EventArgs e)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Report_ITHelpdeskThirdParty";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;

            sqlcomm.Parameters.AddWithValue("@DateFrom", txtDateFrom.Value + " 00:00:00.000");
            sqlcomm.Parameters.AddWithValue("@DateTo", txtDateTo.Value + " 23:59:59.000");

            sqlcomm.Connection = Con;
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ReportViewerReportITHelpdeskThirdParty.ProcessingMode = ProcessingMode.Local;
            ReportViewerReportITHelpdeskThirdParty.LocalReport.ReportPath = Server.MapPath("~/Prints/ReportITHelpdeskThirdParty.rdlc");
            ReportViewerReportITHelpdeskThirdParty.LocalReport.DataSources.Clear();
            ReportViewerReportITHelpdeskThirdParty.LocalReport.DataSources.Add(new ReportDataSource("DataSetReportITHelpdeskThirdParty", dtb));
            ReportViewerReportITHelpdeskThirdParty.LocalReport.Refresh();

            string FileName = "helpdesk_it_report_third_party_only" + ".pdf";
            string extension;
            string encoding;
            string mimeType;
            string[] streams;
            Warning[] warnings;
            Byte[] mybytes = ReportViewerReportITHelpdeskThirdParty.LocalReport.Render("PDF", null,
                            out extension, out encoding,
                            out mimeType, out streams, out warnings);
            Response.Buffer = true;
            Response.Clear();
            Response.ContentType = mimeType;
            Response.AddHeader("content-disposition", "attachment; filename=" + FileName);
            Response.BinaryWrite(mybytes); // create the file
            Response.Flush();
        }

        protected void ddlCategory_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void LoadCategories()
        {
            ddlCategory.Items.Clear();
            ddlCategory.AppendDataBoundItems = true;
            ddlCategory.Items.Add(new ListItem("Select Category", "0"));
            ddlCategory.Items.Add(new ListItem("User Unknow", "1"));
            ddlCategory.Items.Add(new ListItem("User Request", "2"));
            ddlCategory.Items.Add(new ListItem("Networking", "3"));
            ddlCategory.Items.Add(new ListItem("Email", "4"));
            ddlCategory.Items.Add(new ListItem("Hardware", "5"));
            ddlCategory.Items.Add(new ListItem("Software", "6"));
            ddlCategory.Items.Add(new ListItem("YUNAS", "7"));
            ddlCategory.Items.Add(new ListItem("Local System", "8"));
            ddlCategory.Items.Add(new ListItem("GRIFFIN", "9"));
            ddlCategory.Items.Add(new ListItem("Third Party", "10"));
            ddlCategory.Items.Add(new ListItem("Other Problem", "11"));
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_ITHelpdesk";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "UpdateInReport");
            sqlcomm.Parameters.AddWithValue("@ticket_no", txtTicketNo.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@category", ddlCategory.SelectedItem.Text.ToString());
            sqlcomm.Parameters.AddWithValue("@inquiry", txtInquiry.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@date_start", txtStartDate.Value.Trim());
            sqlcomm.Parameters.AddWithValue("@date_close", txtDateClose.Value.Trim());

            sqlcomm.ExecuteNonQuery();
            Con.Close();
            Page.ClientScript.RegisterStartupScript(this.GetType(), "text", "FuncSave();", true);

            string path1 = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con1 = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm1 = new SqlCommand();
            sqlcomm1.CommandText = "sp_IT_STOCK_Report_ITHelpdesk_ALL";
            sqlcomm1.CommandType = CommandType.StoredProcedure;
            sqlcomm1.Connection = Con;
            //sqlcomm.Parameters.AddWithValue("@StatementType", "ViewReport");
            //sqlcomm.Parameters.AddWithValue("@nama_branch", ddlBranch.SelectedItem.Text.ToString());
            sqlcomm1.Parameters.AddWithValue("@DateFrom", txtDateFrom.Value + " 00:00:00.000");
            sqlcomm1.Parameters.AddWithValue("@DateTo", txtDateTo.Value + " 23:59:59.000");
            DataTable dtb1 = new DataTable();
            SqlDataAdapter sda1 = new SqlDataAdapter(sqlcomm1);

            sda1.Fill(dtb1);
            ViewState["myViewState"] = dtb1;
            TableReportITHelpdesk.DataSource = dtb1;
            TableReportITHelpdesk.DataBind();

            TableReportITHelpdesk.UseAccessibleHeader = true;
            TableReportITHelpdesk.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();

            TableReportITHelpdesk.Visible = true;
            TableReportRequestAccessConfig.Visible = false;
            TableReportAcceptanceDeclaration.Visible = false;
            TableReportRequestPurchase.Visible = false;
            TableReportRequestOnSystem.Visible = false;
            TableReportRequestItem.Visible = false;
            TableReportRequestAccess.Visible = false;
            LoadCategories();
        }

        protected void btnCloseModalNew_Click(object sender, EventArgs e)
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Report_ITHelpdesk_ALL";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            //sqlcomm.Parameters.AddWithValue("@StatementType", "ViewReport");
            //sqlcomm.Parameters.AddWithValue("@nama_branch", ddlBranch.SelectedItem.Text.ToString());
            sqlcomm.Parameters.AddWithValue("@DateFrom", txtDateFrom.Value + " 00:00:00.000");
            sqlcomm.Parameters.AddWithValue("@DateTo", txtDateTo.Value + " 23:59:59.000");
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableReportITHelpdesk.DataSource = dtb;
            TableReportITHelpdesk.DataBind();

            TableReportITHelpdesk.UseAccessibleHeader = true;
            TableReportITHelpdesk.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();

            TableReportITHelpdesk.Visible = true;
            TableReportRequestAccessConfig.Visible = false;
            TableReportAcceptanceDeclaration.Visible = false;
            TableReportRequestPurchase.Visible = false;
            TableReportRequestOnSystem.Visible = false;
            TableReportRequestItem.Visible = false;
            TableReportRequestAccess.Visible = false;

            titledashboard.Text = btnReportITHelpdesk.Text;
            btnReportReqAccess.Attributes.Add("class", "btn mb-1 btn-outline-warning");
            btnReportReqItem.Attributes.Add("class", "btn mb-1 btn-outline-warning");
            btnReportReqOnSystem.Attributes.Add("class", "btn mb-1 btn-outline-warning");
            btnReportPurchase.Attributes.Add("class", "btn mb-1 btn-outline-warning");
            btnReportAcceptanceDeclaration.Attributes.Add("class", "btn mb-1 btn-outline-warning");
            btnReportAccessConfig.Attributes.Add("class", "btn mb-1 btn-outline-warning");
            btnReportITHelpdesk.Attributes.Add("class", "btn mb-1 btn-outline-warning active");
            btnReportReturn.Attributes.Add("class", "btn mb-1 btn-outline-warning");
            //btnReportNetworkingCheck.Attributes.Add("class", "btn mb-1 btn-outline-warning");

            checkITHelpdesk.Visible = true;
            generateITHelpdesk.Visible = true;
            generateITHelpdeskOnlyThirdParty.Visible = true;
            checkReqAccess.Visible = false;
            generateReqAccess.Visible = false;
            checkReqItem.Visible = false;
            generateReqItem.Visible = false;
            checkReqOnSystem.Visible = false;
            generateReqOnSystem.Visible = false;
            checkPurchase.Visible = false;
            generatePurchase.Visible = false;
            checkAcceptanceDeclaration.Visible = false;
            generateAcceptanceDeclaration.Visible = false;
            checkAccessConfig.Visible = false;
            generateAccessConfig.Visible = false;
            checkNetworkingCheck.Visible = false;
            generateNetworkingCheck.Visible = false;
            checkReqReturn.Visible = false;
            generateReqReturn.Visible = false;

            TableReportRequestAccess.Visible = false;
            TableReportRequestItem.Visible = false;
            TableReportRequestOnSystem.Visible = false;
            TableReportRequestPurchase.Visible = false;
            TableReportAcceptanceDeclaration.Visible = false;
            TableReportRequestAccessConfig.Visible = false;
            TableFormAcceptanceReturn.Visible = false;
            TableRequestItemReturn.Visible = false;

            branch.Visible = false;
            reqtype.Visible = false;
            LoadCategories();
        }

        protected void btnEditItHelpdesk_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;

            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "modal", "$('#mdlEditITHelpdesk').modal();", true);
            txtTicketNo.Value = row.Cells[1].Text.ToString();
            txtInquiry.Value = row.Cells[11].Text.ToString();
            ddlCategory.SelectedItem.Text = row.Cells[9].Text.ToString();
            txtStartDate.Value = row.Cells[15].Text.ToString();
            txtDateClose.Value = row.Cells[16].Text.ToString();

            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Report_ITHelpdesk_ALL";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            //sqlcomm.Parameters.AddWithValue("@StatementType", "ViewReport");
            //sqlcomm.Parameters.AddWithValue("@nama_branch", ddlBranch.SelectedItem.Text.ToString());
            sqlcomm.Parameters.AddWithValue("@DateFrom", txtDateFrom.Value + " 00:00:00.000");
            sqlcomm.Parameters.AddWithValue("@DateTo", txtDateTo.Value + " 23:59:59.000");
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableReportITHelpdesk.DataSource = dtb;
            TableReportITHelpdesk.DataBind();

            TableReportITHelpdesk.UseAccessibleHeader = true;
            TableReportITHelpdesk.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();

            TableReportITHelpdesk.Visible = true;
            TableReportRequestAccessConfig.Visible = false;
            TableReportAcceptanceDeclaration.Visible = false;
            TableReportRequestPurchase.Visible = false;
            TableReportRequestOnSystem.Visible = false;
            TableReportRequestItem.Visible = false;
            TableReportRequestAccess.Visible = false;
            //LoadCategories();
        }

        protected void TableReportITHelpdesk_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableReportITHelpdesk_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        #endregion

        #region NetworkingCheck
        protected void btnCheckNetworkingCheck_Click(object sender, EventArgs e)
        {

        }

        protected void btnGenerateReportNetworkingCheck_Click(object sender, EventArgs e)
        {

        }



        #endregion

        #region RequestReturn
        protected void BindDataTableRequestItemReturn()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_ReturnItem";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewUserRequestItemReturn");
            sqlcomm.Parameters.AddWithValue("@nama_branch", ddlBranch.SelectedItem.Text.ToString());
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableRequestItemReturn.DataSource = dtb;
            TableRequestItemReturn.DataBind();

            TableRequestItemReturn.UseAccessibleHeader = true;
            TableRequestItemReturn.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();


        }

        protected void BindDataTableRequestAcceptanceDeclarationReturn()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_ReturnItem";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewUserAcceptanceDeclarationReturn");
            sqlcomm.Parameters.AddWithValue("@nama_branch", ddlBranch.SelectedItem.Text.ToString());
            sqlcomm.Connection = Con;

            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ViewState["myViewState"] = dtb;
            TableFormAcceptanceReturn.DataSource = dtb;
            TableFormAcceptanceReturn.DataBind();

            TableFormAcceptanceReturn.UseAccessibleHeader = true;
            TableFormAcceptanceReturn.HeaderRow.TableSection = TableRowSection.TableHeader;

            Con.Close();


        }

        protected void btnCheckReqReturn_Click(object sender, EventArgs e)
        {
            if (ddlReqType.SelectedItem.Text.ToString() == "Request Item Form")
            {
                BindDataTableRequestItemReturn();
                TableFormAcceptanceReturn.Visible = false;
                TableRequestItemReturn.Visible = true;
                TableReportRequestAccess.Visible = false;
                TableReportRequestItem.Visible = false;
                TableReportRequestOnSystem.Visible = false;
                TableReportRequestPurchase.Visible = false;
                TableReportAcceptanceDeclaration.Visible = false;
                TableReportRequestAccessConfig.Visible = false;
                TableReportITHelpdesk.Visible = false; 
                reqtype.Visible = true;
                datefrom.Visible = false;
                dateto.Visible = false;
            }
            else if (ddlReqType.SelectedItem.Text.ToString() == "Acceptance Declaration Form")
            {
                BindDataTableRequestAcceptanceDeclarationReturn();
                TableFormAcceptanceReturn.Visible = true;
                TableRequestItemReturn.Visible = false;
                TableReportRequestAccess.Visible = false;
                TableReportRequestItem.Visible = false;
                TableReportRequestOnSystem.Visible = false;
                TableReportRequestPurchase.Visible = false;
                TableReportAcceptanceDeclaration.Visible = false;
                TableReportRequestAccessConfig.Visible = false;
                TableReportITHelpdesk.Visible = false;
                reqtype.Visible = true;
                datefrom.Visible = false;
                dateto.Visible = false;
            }
            else
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "CallMyFunction", "showError();", true);
                TableReportRequestAccess.Visible = false;
                TableReportRequestItem.Visible = false;
                TableReportRequestOnSystem.Visible = false;
                TableReportRequestPurchase.Visible = false;
                TableReportAcceptanceDeclaration.Visible = false;
                TableReportRequestAccessConfig.Visible = false;
                TableReportITHelpdesk.Visible = false;
                TableFormAcceptanceReturn.Visible = false;
                TableRequestItemReturn.Visible = false;
                reqtype.Visible = true;
                datefrom.Visible = false;
                dateto.Visible = false;
            }
        }

        protected void btnGenerateReportReqReturn_Click(object sender, EventArgs e)
        {
            if (ddlReqType.SelectedItem.Text.ToString() == "Request Item Form")
            {
                string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                SqlConnection Con = new SqlConnection(path);
                Con.Open();
                SqlCommand sqlcomm = new SqlCommand();
                sqlcomm.CommandText = "sp_IT_STOCK_ReturnItem";
                sqlcomm.CommandType = CommandType.StoredProcedure;
                sqlcomm.Connection = Con;
                sqlcomm.Parameters.AddWithValue("@StatementType", "ViewUserRequestItemReturn");
                sqlcomm.Parameters.AddWithValue("@nama_branch", ddlBranch.SelectedItem.Text.ToString());
                SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);
                using (DataTable dt = new DataTable())
                {
                    //string sFileName = "JobListExport-" + System.DateTime.Now.Date + ".xlsx";
                    //sFileName = sFileName.Replace("/", "");
                    sda.Fill(dt);
                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        wb.Worksheets.Add(dt, "Report_Return_Request_Item");
                        Response.Clear();
                        Response.Buffer = true;
                        Response.Charset = "";
                        //Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                        //Response.AddHeader("content-disposition", "attachment; filename=JoblistExport.xlsx");
                        Response.ClearContent();
                        Response.AppendHeader("content-disposition", "attachment; filename=Report_Return_Request_Item.xlsx");
                        Response.ContentType = "application/excel";
                        using (MemoryStream MyMemoryStream = new MemoryStream())
                        {
                            wb.SaveAs(MyMemoryStream);
                            MyMemoryStream.WriteTo(Response.OutputStream);
                            Response.Flush();
                            Response.End();
                        }
                    }
                }
                TableFormAcceptanceReturn.Visible = false;
                TableRequestItemReturn.Visible = true;
                TableReportRequestAccess.Visible = false;
                TableReportRequestItem.Visible = false;
                TableReportRequestOnSystem.Visible = false;
                TableReportRequestPurchase.Visible = false;
                TableReportAcceptanceDeclaration.Visible = false;
                TableReportRequestAccessConfig.Visible = false;
                TableReportITHelpdesk.Visible = false;
                reqtype.Visible = true;
                datefrom.Visible = false;
                dateto.Visible = false;
            }
            else if (ddlReqType.SelectedItem.Text.ToString() == "Acceptance Declaration Form")
            {
                string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
                SqlConnection Con = new SqlConnection(path);
                Con.Open();
                SqlCommand sqlcomm = new SqlCommand();
                sqlcomm.CommandText = "sp_IT_STOCK_ReturnItem";
                sqlcomm.CommandType = CommandType.StoredProcedure;
                sqlcomm.Connection = Con;
                sqlcomm.Parameters.AddWithValue("@StatementType", "ViewUserAcceptanceDeclarationReturn");
                sqlcomm.Parameters.AddWithValue("@nama_branch", ddlBranch.SelectedItem.Text.ToString());
                SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);
                using (DataTable dt = new DataTable())
                {
                    //string sFileName = "JobListExport-" + System.DateTime.Now.Date + ".xlsx";
                    //sFileName = sFileName.Replace("/", "");
                    sda.Fill(dt);
                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        wb.Worksheets.Add(dt, "Report_Return_Acceptance");
                        Response.Clear();
                        Response.Buffer = true;
                        Response.Charset = "";
                        //Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                        //Response.AddHeader("content-disposition", "attachment; filename=JoblistExport.xlsx");
                        Response.ClearContent();
                        Response.AppendHeader("content-disposition", "attachment; filename=Report_Return_Acceptance.xlsx");
                        Response.ContentType = "application/excel";
                        using (MemoryStream MyMemoryStream = new MemoryStream())
                        {
                            wb.SaveAs(MyMemoryStream);
                            MyMemoryStream.WriteTo(Response.OutputStream);
                            Response.Flush();
                            Response.End();
                        }
                    }
                }
                TableFormAcceptanceReturn.Visible = true;
                TableRequestItemReturn.Visible = false;
                TableReportRequestAccess.Visible = false;
                TableReportRequestItem.Visible = false;
                TableReportRequestOnSystem.Visible = false;
                TableReportRequestPurchase.Visible = false;
                TableReportAcceptanceDeclaration.Visible = false;
                TableReportRequestAccessConfig.Visible = false;
                TableReportITHelpdesk.Visible = false;
                reqtype.Visible = true;
                datefrom.Visible = false;
                dateto.Visible = false;
            }
            else
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "CallMyFunction", "showError();", true);
                TableReportRequestAccess.Visible = false;
                TableReportRequestItem.Visible = false;
                TableReportRequestOnSystem.Visible = false;
                TableReportRequestPurchase.Visible = false;
                TableReportAcceptanceDeclaration.Visible = false;
                TableReportRequestAccessConfig.Visible = false;
                TableReportITHelpdesk.Visible = false;
                TableFormAcceptanceReturn.Visible = false;
                TableRequestItemReturn.Visible = false;
                reqtype.Visible = true;
                datefrom.Visible = false;
                dateto.Visible = false;
            }

            
        }

        protected void TableFormAcceptanceReturn_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableFormAcceptanceReturn_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }

        protected void TableFormAcceptanceReturn_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void btnDownloadFormAcceptance_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;

            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "[sp_IT_STOCK_Attachment_ReturnRequestAcceptanceDeclaration]";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Parameters.AddWithValue("@form_no", row.Cells[1].Text);

            sqlcomm.Connection = Con;
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ReportViewerAcceptanceDeclaration.ProcessingMode = ProcessingMode.Local;
            ReportViewerAcceptanceDeclaration.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormReturnRequestAcceptanceDeclaration.rdlc");
            ReportViewerAcceptanceDeclaration.LocalReport.DataSources.Clear();
            ReportViewerAcceptanceDeclaration.LocalReport.DataSources.Add(new ReportDataSource("DataSetReturnRequestAcceptanceDelaration", dtb));
            ReportViewerAcceptanceDeclaration.LocalReport.Refresh();

            string FileName = "Request_Acceptance_" + row.Cells[1].Text + ".pdf";
            string extension;
            string encoding;
            string mimeType;
            string[] streams;
            Warning[] warnings;
            Byte[] mybytes = ReportViewerAcceptanceDeclaration.LocalReport.Render("PDF", null,
                          out extension, out encoding,
                          out mimeType, out streams, out warnings);
            //using (FileStream fs = File.Create(Server.MapPath("~/Prints/" + FileName)))
            //{
            //    fs.Write(mybytes, 0, mybytes.Length);
            //}
            Response.Buffer = true;
            Response.Clear();
            Response.ContentType = mimeType;
            Response.AddHeader("content-disposition", "attachment; filename=" + FileName);
            Response.BinaryWrite(mybytes); // create the file
            Response.Flush();

        }

        protected void btnDownloadFormItem_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;

            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "[sp_IT_STOCK_Attachment_ReturnRequestItem]";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Parameters.AddWithValue("@ticket_no", row.Cells[1].Text);

            sqlcomm.Connection = Con;
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            ReportViewerRequestItem.ProcessingMode = ProcessingMode.Local;
            ReportViewerRequestItem.LocalReport.ReportPath = Server.MapPath("~/Prints/PrintFormReturnRequestItem.rdlc");
            ReportViewerRequestItem.LocalReport.DataSources.Clear();
            ReportViewerRequestItem.LocalReport.DataSources.Add(new ReportDataSource("DataSetReturnRequestItem", dtb));
            ReportViewerRequestItem.LocalReport.Refresh();

            string FileName = "Request_Item_" + row.Cells[1].Text + ".pdf";
            string extension;
            string encoding;
            string mimeType;
            string[] streams;
            Warning[] warnings;
            Byte[] mybytes = ReportViewerRequestItem.LocalReport.Render("PDF", null,
                          out extension, out encoding,
                          out mimeType, out streams, out warnings);
            //using (FileStream fs = File.Create(Server.MapPath("~/Prints/" + FileName)))
            //{
            //    fs.Write(mybytes, 0, mybytes.Length);
            //}
            Response.Buffer = true;
            Response.Clear();
            Response.ContentType = mimeType;
            Response.AddHeader("content-disposition", "attachment; filename=" + FileName);
            Response.BinaryWrite(mybytes); // create the file
            Response.Flush();
        }

        protected void TableRequestItemReturn_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void TableRequestItemReturn_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void ddlReqType_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        #endregion

        protected void ddlRequestType_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void ddlYunas_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void ddlEmail_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void ddlFFIS_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void ddlNetworkAccess_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void ddlRequestStatus_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}