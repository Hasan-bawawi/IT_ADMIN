using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IT_ADMIN
{
    public partial class Layout : System.Web.UI.MasterPage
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

        protected void Page_Init(object sender, EventArgs e)
        {
            if (Session["fullname"] == null || Session["nik"].ToString() == "")
            {
                Session.Clear();
                Session.RemoveAll();
                //Response.Redirect("ExpiredPage.aspx?url=" + Server.UrlEncode(Request.Url.AbsoluteUri));
                //Response.Redirect("ExpiredPage.aspx?url=" + Request.Url.AbsolutePath.ToString());
                Response.Redirect("ExpiredPage.aspx?url=" + Request.Url.AbsoluteUri.ToString());
                
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            
                lbFullname.InnerText = Session["fullname"].ToString();
                lbNIK.Text = Session["nik"].ToString();
                lblLvlUser.Text = Session["level_user"].ToString();
                lblNamaBranch.Text = Session["nama_branch"].ToString();
                lbltitle.Text = Session["tittle"].ToString();
                lblEmail.Text = Session["email_karyawan"].ToString();
                lblYunasApp.Text = Session["user_approval_yunas"].ToString();
                lblReqOnSysytem.Text = Session["user_request_system"].ToString();
                lblsection.Text = Session["section"].ToString();

                //GetDataNotifPurchaseNeedApprove();
                //lblnotifPurchase.Text = Session["NeedApproveNotifPurchase"].ToString();
                GetDataNotifRequastItemNeedApprove();
                lblnotifRequestItem.Text = Session["NeedApproveNotifRequestItem"].ToString();
                GetDataNotifRequastDevSysNeedApprove();
                lblnotifRequestOnsystem.Text = Session["NeedApproveNotifRequestDevSystem"].ToString();
                GetDataNotifRequastDevSysNeedApproveIT();
                lblnotifRequestOnsystemApproveIT.Text= Session["NeedApproveNotifRequestDevSystemIT"].ToString();
                GetDataNotifRequastDevSysNeedApproveDeveloper();
                lblnotifRequestOnsystemDeveloper.Text = Session["NeedApproveNotifRequestDevSystemDeveloper"].ToString();
                GetDataNotifRequestAccessNeedApprove();
                lblnotifRequestAcces.Text = Session["NeedApproveNotifRequestAccess"].ToString();
                GetDataNotifReqAcceptanceNeedSign();
                lblnotifAcceptance.Text = Session["NeedUserSignNotification"].ToString();
                GetDataNotifApprovalAcceptance();
                lblnotifApprovalAcceptance.Text = Session["NeedSuperiorSignNotification"].ToString();
                GetDataNotifRequestAccessConfigNeedApprove();
                lblnotifApprovalAccessConfig.Text = Session["NeedApproveNotifRequestAccessConfig"].ToString();
                GetDataNotifITHelpdeskOpen();
                lblnotifITHelpdesk.Text = Session["TicketHelpdeskOpen"].ToString();
                GetDataNotifPasswordExpired();
                lblnotifPasswordExpired.Text = Session["Total_PasswordExpired"].ToString();

                //BindDataPurchaseNotif();
                GetDataNotifRequastItemNeedApproveView();
                GetDataNotifRequastDevSystemNeedApproveView();
                GetDataNotifRequastAccessNeedApproveView();
                GetDataNotifReqAcceptanceNeedSignView();
                GetDataNotifApprovalAcceptanceView();
                GetDataNotifRequastAccessConfigNeedApproveView();
                GetDataNotifTicketHelpdeskView();
                GetDataNotifRequastDevSystemNeedApproveViewIT();
                GetDataNotifRequastDevSystemNeedApproveViewDeveloper();
                GetDataNotifPasswordExpiredView();

                int notif = /*Convert.ToInt32(lblnotifPurchase.Text) + */Convert.ToInt32(lblnotifRequestItem.Text) + Convert.ToInt32(lblnotifRequestOnsystem.Text) + Convert.ToInt32(lblnotifRequestAcces.Text)
                    + Convert.ToInt32(lblnotifAcceptance.Text) + Convert.ToInt32(lblnotifApprovalAcceptance.Text) + Convert.ToInt32(lblnotifApprovalAccessConfig.Text) + Convert.ToInt32(lblnotifITHelpdesk.Text)
                    + Convert.ToInt32(lblnotifRequestOnsystemApproveIT.Text) + Convert.ToInt32(lblnotifRequestOnsystemDeveloper.Text) + Convert.ToInt32(lblnotifPasswordExpired.Text);
                lblnotif.Text = notif.ToString();
                lblShowTotalNotif.Text = notif.ToString();
                if (notif == 0)
                {
                    numberNotif.Visible = false;
                    ViewReqItemNotif.Visible = false;
                    //ViewPurchaseNotif.Visible = false;
                    ViewReqDevSystemNotif.Visible = false;
                    ViewReqAccessNotif.Visible = false;
                    ViewReqAcceptanceNotif.Visible = false;
                    ViewApprovalAcceptanceNotif.Visible = false;
                    ViewReqAccessConfigNotif.Visible = false;
                    ViewITHelpdeskNotif.Visible = false;
                    ViewReqDevSystemNotifApproveIT.Visible = false;
                    ViewReqDevSystemNotifDeveloper.Visible = false;
                    ViewExpiredPasswordNotif.Visible = false;
                }
                else
                {
                    numberNotif.Visible = true;
                    ViewReqItemNotif.Visible = true;
                    //ViewPurchaseNotif.Visible = true;
                    ViewReqDevSystemNotif.Visible = true;
                    ViewReqAccessNotif.Visible = true;
                    ViewReqAcceptanceNotif.Visible = true;
                    ViewApprovalAcceptanceNotif.Visible = true;
                    ViewReqAccessConfigNotif.Visible = true;
                    ViewITHelpdeskNotif.Visible = true;
                    ViewReqDevSystemNotifApproveIT.Visible = true;
                    ViewReqDevSystemNotifDeveloper.Visible = true;
                    ViewExpiredPasswordNotif.Visible = true;
                    txtNotif.Text = lblnotif.Text.ToString();
                }

                //if (Convert.ToInt32(lblnotifPurchase.Text) == 0)
                //{
                //    ViewPurchaseNotif.Visible = false;
                //}
                //else
                //{
                //    ViewPurchaseNotif.Visible = true;
                //}

                if (Convert.ToInt32(lblnotifRequestItem.Text) == 0)
                {
                    ViewReqItemNotif.Visible = false;

                }
                else
                {
                    ViewReqItemNotif.Visible = true;
                }

                if (Convert.ToInt32(lblnotifRequestOnsystem.Text) == 0)
                {
                    ViewReqDevSystemNotif.Visible = false;

                }
                else
                {
                    ViewReqDevSystemNotif.Visible = true;
                }

                if (Convert.ToInt32(lblnotifRequestAcces.Text) == 0)
                {
                    ViewReqAccessNotif.Visible = false;
                }
                else
                {
                    ViewReqAccessNotif.Visible = true;
                }

                if (Convert.ToInt32(lblnotifAcceptance.Text) == 0)
                {
                    ViewReqAcceptanceNotif.Visible = false;
                }
                else
                {
                    ViewReqAcceptanceNotif.Visible = true;
                }

                if (Convert.ToInt32(lblnotifApprovalAcceptance.Text) == 0)
                {
                    ViewApprovalAcceptanceNotif.Visible = false;
                }
                else
                {
                    ViewApprovalAcceptanceNotif.Visible = true;
                }

                if (Convert.ToInt32(lblnotifApprovalAccessConfig.Text) == 0)
                {
                    ViewReqAccessConfigNotif.Visible = false;
                }
                else
                {
                    ViewReqAccessConfigNotif.Visible = true;
                }

                if (Convert.ToInt32(lblnotifITHelpdesk.Text) == 0)
                {
                    ViewITHelpdeskNotif.Visible = false;
                }
                else
                {
                    ViewITHelpdeskNotif.Visible = true;
                }

                if (Convert.ToInt32(lblnotifRequestOnsystemApproveIT.Text) == 0)
                {
                    ViewReqDevSystemNotifApproveIT.Visible = false;
                }
                else
                {
                    ViewReqDevSystemNotifApproveIT.Visible = true;
                }

                if (Convert.ToInt32(lblnotifRequestOnsystemDeveloper.Text) == 0)
                {
                    ViewReqDevSystemNotifDeveloper.Visible = false;
                }
                else
                {
                    ViewReqDevSystemNotifDeveloper.Visible = true;
                }

                if (Convert.ToInt32(lblnotifPasswordExpired.Text) == 0)
                {
                    ViewExpiredPasswordNotif.Visible = false;
                }
                else
                {
                    ViewExpiredPasswordNotif.Visible = true;
                }


            if (!IsPostBack)
                   {

                    //String title = lbltitle.Text;
                    String lvluser = lblLvlUser.Text;
                    String nikuser = lbNIK.Text;
                    String yunasApp = lblYunasApp.Text;
                    String reqsystem = lblReqOnSysytem.Text;
                if (lvluser.Contains("SUPER ADMIN"))
                    {
                    home_user.Visible = false;
                    dashboard_admin.Visible = true;
                    dashboard_all.Visible = true;
                    dashboard_item.Visible = true;
                    user_management.Visible = true;
                    employeess.Visible = true;
                    manageroles.Visible = true;
                    sendmassemail.Visible = true;
                    //ITGoodsStock.Visible = true;
                    //master_data_it_goods_stock.Visible = true;
                    //categories.Visible = true;
                    //item.Visible = true;
                    //unitofmeasurement.Visible = true;
                    //openstockdefault.Visible = true;
                    //vendor_menu.Visible = true;
                    //vendor_category.Visible = true;
                    //vendor_name.Visible = true;
                    //orders.Visible = true;
                    //purchase.Visible = true;
                    //statusorder.Visible = true;
                    //inputstock.Visible = true;
                    //purchasing.Visible = true;
                    //requesition_form.Visible = true;
                    //purchase_order.Visible = true;
                    form.Visible = true;
                    requestaccess.Visible = true;
                    requestitem.Visible = true;
                    requestonsystem.Visible = true;
                    acceptanceadm.Visible = true;
                    acceptanceuser.Visible = true;
                    requestaccessconfig.Visible = true;
                    returnitem.Visible = true;
                    fixedassettransferform.Visible = true;
                    approval.Visible = true;
                    apprequestaccess.Visible = true;
                    apprequestitems.Visible = true;
                    apprequestonsystem.Visible = true;
                    apprequestonsystemUser.Visible = true;
                    //apprequisitionform.Visible = true;
                    //apppurchaseorder.Visible = true;
                    appacceptancedeclaration.Visible = true;
                    apprequestaccessconfig.Visible = true;
                    apprequestaccessyunas.Visible = true;
                    requeststatus.Visible = true;
                    //statusrequestaccess.Visible = true;
                    //ExecutionRequestAccessForm.Visible = true;
                    ExecutionReqAccessIT.Visible = true;
                    statusacceptancedeclaration.Visible = true;
                    statusrequestitem.Visible = true;
                    statusrequestonsystem.Visible = true;
                    statusrequestaccessconfig.Visible = true;
                    statusithelpdesk.Visible = true;
                    statusreqnewitems.Visible = true;
                    projecttimetable.Visible = true;
                    logbook.Visible = true;
                    incident.Visible = true;
                    networkingcheck.Visible = true;
                    managepassword.Visible = true;
                    others.Visible = true;
                    phasetype.Visible = true;
                    phaseactivity.Visible = true;
                    encryptpdf.Visible = true;
                    allreports.Visible = true;
                    //stock.Visible = true;
                    it_guidance.Visible=true;
                    //goods_receipt.Visible = true;
                    backup_db_checking.Visible = true;

                }
                    else if (lvluser.Contains("ADMIN"))
                    {
                    home_user.Visible = false;
                    dashboard_admin.Visible = true;
                    dashboard_all.Visible = true;
                    dashboard_item.Visible = true;
                    user_management.Visible = true;
                    employeess.Visible = true;
                    manageroles.Visible = false;
                    sendmassemail.Visible = true;
                    //ITGoodsStock.Visible = true;
                    //master_data_it_goods_stock.Visible = true;
                    //categories.Visible = true;
                    //item.Visible = true;
                    //unitofmeasurement.Visible = true;
                    //openstockdefault.Visible = true;
                    //vendor_menu.Visible = true;
                    //vendor_category.Visible = true;
                    //vendor_name.Visible = true;
                    //orders.Visible = true;
                    //purchase.Visible = true;
                    //statusorder.Visible = true;
                    //inputstock.Visible = true;
                    //purchasing.Visible = false;
                    //requesition_form.Visible = false;
                    //purchase_order.Visible = false;
                    form.Visible = true;
                    requestaccess.Visible = true;
                    requestitem.Visible = true;
                    requestonsystem.Visible = true;
                    acceptanceadm.Visible = true;
                    acceptanceuser.Visible = true;
                    requestaccessconfig.Visible = true;
                    returnitem.Visible = true;
                    fixedassettransferform.Visible = true;
                    approval.Visible = true;
                    apprequestaccess.Visible = true;
                    apprequestitems.Visible = true;
                    apprequestonsystem.Visible = true;
                    apprequestonsystemUser.Visible = false;
                    //apprequisitionform.Visible = true;
                    //apppurchaseorder.Visible = true;
                    appacceptancedeclaration.Visible = true;
                    apprequestaccessconfig.Visible = true;
                    apprequestaccessyunas.Visible = true;
                    requeststatus.Visible = true;
                    //statusrequestaccess.Visible = true;
                    //ExecutionRequestAccessForm.Visible = true;
                    ExecutionReqAccessIT.Visible = true;
                    statusacceptancedeclaration.Visible = true;
                    statusrequestitem.Visible = true;
                    statusrequestonsystem.Visible = true;
                    statusrequestaccessconfig.Visible = true;
                    statusithelpdesk.Visible = true;
                    statusreqnewitems.Visible = true;
                    projecttimetable.Visible = true;
                    logbook.Visible = true;
                    incident.Visible = true;
                    networkingcheck.Visible = true;
                    managepassword.Visible = true;
                    others.Visible = false;
                    phasetype.Visible = false;
                    phaseactivity.Visible = false;
                    encryptpdf.Visible = false;
                    allreports.Visible = true;
                    //stock.Visible = true;
                    it_guidance.Visible = true;
                    //goods_receipt.Visible = true;
                    backup_db_checking.Visible = true;
                }
                    else if (lvluser.Contains("USER") && yunasApp.Contains("True"))
                    {
                    home_user.Visible = true;
                    dashboard_admin.Visible = false;
                    dashboard_all.Visible = false;
                    dashboard_item.Visible = false;
                    user_management.Visible = false;
                    employeess.Visible = false;
                    manageroles.Visible = false;
                    sendmassemail.Visible = false;
                    //ITGoodsStock.Visible = false;
                    //master_data_it_goods_stock.Visible = false;
                    //categories.Visible = false;
                    //item.Visible = false;
                    //unitofmeasurement.Visible = false;
                    //openstockdefault.Visible = false;
                    //vendor_menu.Visible = false;
                    //vendor_category.Visible = false;
                    //vendor_name.Visible = false;
                    //orders.Visible = false;
                    //purchase.Visible = false;
                    //statusorder.Visible = false;
                    //inputstock.Visible = false;
                    //purchasing.Visible = false;
                    //requesition_form.Visible = false;
                    //purchase_order.Visible = false;
                    form.Visible = true;
                    requestaccess.Visible = true;
                    requestitem.Visible = true;
                    requestonsystem.Visible = true;
                    acceptanceadm.Visible = false;
                    acceptanceuser.Visible = true;
                    requestaccessconfig.Visible = false;
                    returnitem.Visible = false;
                    fixedassettransferform.Visible = false;
                    approval.Visible = true;
                    apprequestaccess.Visible = true;
                    apprequestitems.Visible = true;
                    apprequestonsystem.Visible = false;
                    apprequestonsystemUser.Visible = false;
                    //apprequisitionform.Visible = false;
                    //apppurchaseorder.Visible = true;
                    appacceptancedeclaration.Visible = true;
                    apprequestaccessconfig.Visible = false;
                    apprequestaccessyunas.Visible = true;
                    requeststatus.Visible = false;
                    //statusrequestaccess.Visible = false;
                    //ExecutionRequestAccessForm.Visible = false;
                    ExecutionReqAccessIT.Visible = false;
                    statusacceptancedeclaration.Visible = false;
                    statusrequestitem.Visible = false;
                    statusrequestonsystem.Visible = false;
                    statusrequestaccessconfig.Visible = false;
                    statusithelpdesk.Visible = false;
                    statusreqnewitems.Visible = false;
                    projecttimetable.Visible = false;
                    logbook.Visible = false;
                    incident.Visible = false;
                    networkingcheck.Visible = false;
                    managepassword.Visible = false;
                    others.Visible = false;
                    phasetype.Visible = false;
                    phaseactivity.Visible = false;
                    encryptpdf.Visible = false;
                    allreports.Visible = false;
                    //stock.Visible = false;
                    it_guidance.Visible = false;
                    //goods_receipt.Visible = false;
                    backup_db_checking.Visible = false;
                }
                    else if (lvluser.Contains("USER") && reqsystem.Contains("True"))
                    {
                    home_user.Visible = true;
                    dashboard_admin.Visible = false;
                    dashboard_all.Visible = false;
                    dashboard_item.Visible = false;
                    user_management.Visible = false;
                    employeess.Visible = false;
                    manageroles.Visible = false;
                    sendmassemail.Visible = false;
                    //ITGoodsStock.Visible = false;
                    //master_data_it_goods_stock.Visible = false;
                    //categories.Visible = false;
                    //item.Visible = false;
                    //unitofmeasurement.Visible = false;
                    //openstockdefault.Visible = false;
                    //vendor_menu.Visible = false;
                    //vendor_category.Visible = false;
                    //vendor_name.Visible = false;
                    //orders.Visible = false;
                    //purchase.Visible = false;
                    //statusorder.Visible = false;
                    //inputstock.Visible = false;
                    //purchasing.Visible = false;
                    //requesition_form.Visible = false;
                    //purchase_order.Visible = false;
                    form.Visible = true;
                    requestaccess.Visible = true;
                    requestitem.Visible = true;
                    requestonsystem.Visible = true;
                    acceptanceadm.Visible = false;
                    acceptanceuser.Visible = true;
                    requestaccessconfig.Visible = false;
                    returnitem.Visible = false;
                    fixedassettransferform.Visible = false;
                    approval.Visible = true;
                    apprequestaccess.Visible = true;
                    apprequestitems.Visible = true;
                    apprequestonsystem.Visible = false;
                    apprequestonsystemUser.Visible = true;
                    //apprequisitionform.Visible = true;
                    //apppurchaseorder.Visible = true;
                    appacceptancedeclaration.Visible = true;
                    apprequestaccessconfig.Visible = false;
                    apprequestaccessyunas.Visible = true;
                    requeststatus.Visible = false;
                    //statusrequestaccess.Visible = false;
                    //ExecutionRequestAccessForm.Visible = false;
                    ExecutionReqAccessIT.Visible = false;
                    statusacceptancedeclaration.Visible = false;
                    statusrequestitem.Visible = false;
                    statusrequestonsystem.Visible = false;
                    statusrequestaccessconfig.Visible = false;
                    statusithelpdesk.Visible = false;
                    statusreqnewitems.Visible = false;
                    projecttimetable.Visible = false;
                    logbook.Visible = false;
                    incident.Visible = false;
                    networkingcheck.Visible = false;
                    managepassword.Visible = false;
                    others.Visible = false;
                    phasetype.Visible = false;
                    phaseactivity.Visible = false;
                    encryptpdf.Visible = false;
                    allreports.Visible = false;
                    //stock.Visible = false;
                    it_guidance.Visible = false;
                    //goods_receipt.Visible = false;
                    backup_db_checking.Visible = false;
                }
                else if (lvluser.Contains("USER") && nikuser.Contains("891011"))
                {
                    home_user.Visible = true;
                    dashboard_admin.Visible = false;
                    dashboard_all.Visible = false;
                    dashboard_item.Visible = false;
                    user_management.Visible = false;
                    employeess.Visible = false;
                    manageroles.Visible = false;
                    sendmassemail.Visible = false;
                
                    //ITGoodsStock.Visible = false;
                    //master_data_it_goods_stock.Visible = false;
                    //categories.Visible = false;
                    //item.Visible = false;
                    
                    //unitofmeasurement.Visible = false;
                    //openstockdefault.Visible = false;
                    //vendor_menu.Visible = false;
                    //vendor_category.Visible = false;
                    //vendor_name.Visible = false;
                    //orders.Visible = false;
                    //purchase.Visible = false;
                    //statusorder.Visible = false;
                    //inputstock.Visible = false;
                    //purchasing.Visible = true;
                    //requesition_form.Visible = true;
                    //purchase_order.Visible = true;
                    form.Visible = true;
                    requestaccess.Visible = true;
                    requestitem.Visible = true;
                    requestonsystem.Visible = true;
                    acceptanceadm.Visible = false;
                    acceptanceuser.Visible = true;
                    requestaccessconfig.Visible = false;
                    returnitem.Visible = false;
                    fixedassettransferform.Visible = false;
                    approval.Visible = true;
                    apprequestaccess.Visible = true;
                    apprequestitems.Visible = true;
                    apprequestonsystem.Visible = false;
                    apprequestonsystemUser.Visible = true;
                    //apprequisitionform.Visible = true;
                    //apppurchaseorder.Visible = true;
                    appacceptancedeclaration.Visible = true;
                    apprequestaccessconfig.Visible = false;
                    apprequestaccessyunas.Visible = true;
                    requeststatus.Visible = false;
                    //statusrequestaccess.Visible = false;
                    //ExecutionRequestAccessForm.Visible = false;

                    ExecutionReqAccessIT.Visible = false;
                    statusacceptancedeclaration.Visible = false;
                    statusrequestitem.Visible = false;
                    statusrequestonsystem.Visible = false;
                    statusrequestaccessconfig.Visible = false;
                    statusithelpdesk.Visible = false;
                    statusreqnewitems.Visible = false;
                    projecttimetable.Visible = false;
                    logbook.Visible = false;
                    incident.Visible = false;
                    networkingcheck.Visible = false;
                    managepassword.Visible = false;
                    others.Visible = false;
                    phasetype.Visible = false;
                    phaseactivity.Visible = false;
                    encryptpdf.Visible = false;
                    allreports.Visible = false;
                    //stock.Visible = false;
                    it_guidance.Visible = false;
                    //goods_receipt.Visible = false;
                    backup_db_checking.Visible = false;
                }
                else if (lvluser.Contains("USER") && (nikuser.Contains(nik_sys_peb_jkt) || nikuser.Contains(nik_sys_pib_jkt) || nikuser.Contains(nik_sys_manifest_export_jkt) || nikuser.Contains(nik_sys_manifest_import_jkt) 
                    || nikuser.Contains(nik_sys_peb_cgk) || nikuser.Contains(nik_sys_pib_cgk) || nikuser.Contains(nik_sys_manifest_export_cgk) || nikuser.Contains(nik_sys_manifest_import_cgk)))
                {
                    home_user.Visible = true;
                    dashboard_admin.Visible = false;
                    dashboard_all.Visible = false;
                    dashboard_item.Visible = false;
                    user_management.Visible = false;
                    employeess.Visible = false;
                    manageroles.Visible = false;
                    sendmassemail.Visible = false;

                    //ITGoodsStock.Visible = false;
                    //master_data_it_goods_stock.Visible = false;
                    //categories.Visible = false;
                    //item.Visible = false;
                    //openstockdefault.Visible = false;
                    //orders.Visible = false;
                    //purchase.Visible = false;
                    //statusorder.Visible = false;
                    //inputstock.Visible = false;

                    form.Visible = true;
                    requestaccess.Visible = true;
                    requestitem.Visible = true;
                    requestonsystem.Visible = false;
                    acceptanceadm.Visible = false;
                    acceptanceuser.Visible = true;
                    requestaccessconfig.Visible = false;
                    returnitem.Visible = false;
                    fixedassettransferform.Visible = false;
                    approval.Visible = true;
                    apprequestaccess.Visible = true;
                    apprequestitems.Visible = true;
                    apprequestonsystem.Visible = false;
                    apprequestonsystemUser.Visible = false;
                    //apprequisitionform.Visible = true;
                    appacceptancedeclaration.Visible = true;
                    apprequestaccessconfig.Visible = false;
                    apprequestaccessyunas.Visible = false;
                    requeststatus.Visible = false;
                    //statusrequestaccess.Visible = false;
                    //ExecutionRequestAccessForm.Visible = false;
                    ExecutionReqAccessIT.Visible = false;
                    statusacceptancedeclaration.Visible = false;
                    statusrequestitem.Visible = false;
                    statusrequestonsystem.Visible = false;
                    statusrequestaccessconfig.Visible = false;
                    statusithelpdesk.Visible = false;
                    statusreqnewitems.Visible = false;
                    projecttimetable.Visible = false;
                    logbook.Visible = true;
                    incident.Visible = false;
                    networkingcheck.Visible = false;
                    managepassword.Visible = false;
                    others.Visible = false;
                    phasetype.Visible = false;
                    phaseactivity.Visible = false;
                    encryptpdf.Visible = false;
                    allreports.Visible = false;
                    //stock.Visible = false;
                    it_guidance.Visible = false;
                    backup_db_checking.Visible = true;
                    //purchasing.Visible = false;
                    //requesition_form.Visible = false;
                    //purchase_order.Visible = false;
                }
                else 
                    {
                    home_user.Visible = true;
                    dashboard_admin.Visible = false;
                    dashboard_all.Visible = false;
                    dashboard_item.Visible = false;
                    user_management.Visible = false;
                    employeess.Visible = false;
                    manageroles.Visible = false;
                    sendmassemail.Visible = false;
                   
                    //ITGoodsStock.Visible = false;
                    //master_data_it_goods_stock.Visible = false;
                    //categories.Visible = false;
                    //item.Visible = false;
                    //unitofmeasurement.Visible = false;
                    //openstockdefault.Visible = false;
                    //vendor_menu.Visible = false;
                    //vendor_category.Visible = false;
                    //vendor_name.Visible = false;
                    //orders.Visible = false;
                    //purchase.Visible = false;
                    //statusorder.Visible = false;
                    //inputstock.Visible = false;
                    //purchasing.Visible = false;
                    //requesition_form.Visible = false;
                    //purchase_order.Visible = false;
                    form.Visible = true;
                    requestaccess.Visible = true;
                    requestitem.Visible = true;
                    requestonsystem.Visible = false;
                    acceptanceadm.Visible = false;
                    acceptanceuser.Visible = true;
                    requestaccessconfig.Visible = false;
                    returnitem.Visible = false;
                    fixedassettransferform.Visible = false;
                    approval.Visible = true;
                    apprequestaccess.Visible = true;
                    apprequestitems.Visible = true;
                    apprequestonsystem.Visible = false;
                    apprequestonsystemUser.Visible = false;
                    //apprequisitionform.Visible = true;
                    //apppurchaseorder.Visible = true;
                    appacceptancedeclaration.Visible = true;
                    apprequestaccessconfig.Visible = false;
                    apprequestaccessyunas.Visible = false;
                    requeststatus.Visible = false;
                    //statusrequestaccess.Visible = false;
                    //ExecutionRequestAccessForm.Visible = false;
                    ExecutionReqAccessIT.Visible = false;
                    statusacceptancedeclaration.Visible = false;
                    statusrequestitem.Visible = false;
                    statusrequestonsystem.Visible = false;
                    statusrequestaccessconfig.Visible = false;
                    statusithelpdesk.Visible = false;
                    statusreqnewitems.Visible = false;
                    projecttimetable.Visible = false;
                    logbook.Visible = false;
                    incident.Visible = false;
                    networkingcheck.Visible = false;
                    managepassword.Visible = false;
                    others.Visible = false;
                    phasetype.Visible = false;
                    phaseactivity.Visible = false;
                    encryptpdf.Visible = false;
                    allreports.Visible = false;
                    //stock.Visible = false;
                    it_guidance.Visible = false;
                    //goods_receipt.Visible = false;
                    backup_db_checking.Visible = false;
                }

                }
            }

        //private void CheckSessionTimeout()
        //{
        //    string msgSession = "Warning: Within next 3 minutes, if you do not do anything, " +
        //        " our system will redirect to the login page. Please save changed data.";

        //    //time to remind, 3 minutes before session ends
        //    int int_MilliSecondsTimeReminder = (this.Session.Timeout * 200);

        //    //time to redirect, 5 milliseconds before session ends
        //    int int_MilliSecondsTimeOut = (this.Session.Timeout * 200) - 5;

        //    string str_Script = @" var myTimeReminder, myTimeOut; " +
        //        " clearTimeout(myTimeReminder); " +
        //        " clearTimeout(myTimeOut); " +
        //        "var sessionTimeReminder = " + int_MilliSecondsTimeReminder.ToString() + "; " +
        //        "var sessionTimeout = " + int_MilliSecondsTimeOut.ToString() + ";" +
        //        "function doReminder(){ alert('" + msgSession + "'); }" +
        //        "function doRedirect(){ window.location.href='../Login.aspx'; }" +
        //        " myTimeReminder=setTimeout('doReminder()', sessionTimeReminder); myTimeOut=setTimeout('doRedirect()',sessionTimeout); ";

        //    ScriptManager.RegisterClientScriptBlock(this.Page, this.GetType(), "CheckSessionOut", str_Script, true);
        //}

        protected void GetDataNotifITHelpdeskOpen()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Dashboard";
            sqlcomm.CommandType = CommandType.StoredProcedure;

            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "TicketHelpdesk_Open");
            sqlcomm.Parameters.AddWithValue("@nik_support", lbNIK.Text);
            SqlDataReader dr = null;
            dr = sqlcomm.ExecuteReader();

            if (dr.Read())
            {
                Session.Add("TicketHelpdeskOpen", (Int32)dr["TicketHelpdeskOpen"]);
            }

        }

        protected void GetDataNotifPasswordExpired()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_ManagementPassword";
            sqlcomm.CommandType = CommandType.StoredProcedure;

            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "NotifPasswordExpired");
            sqlcomm.Parameters.AddWithValue("@section", lblsection.Text);

            SqlDataReader dr = null;
            dr = sqlcomm.ExecuteReader();

            if (dr.Read())
            {
                Session.Add("Total_PasswordExpired", (Int32)dr["Total_PasswordExpired"]);
            }

        }

        //protected void GetDataNotifPurchaseNeedApprove()
        //{
        //    string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
        //    SqlConnection Con = new SqlConnection(path);
        //    Con.Open();
        //    SqlCommand sqlcomm = new SqlCommand();
        //    sqlcomm.CommandText = "sp_IT_STOCK_Dashboard";
        //    sqlcomm.CommandType = CommandType.StoredProcedure;

        //    sqlcomm.Connection = Con;
        //    sqlcomm.Parameters.AddWithValue("@StatementType", "Notification_RequestPurchase_NeedApprove");
        //    sqlcomm.Parameters.AddWithValue("@nik_approver", lbNIK.Text);
        //    SqlDataReader dr = null;
        //    dr = sqlcomm.ExecuteReader();

        //    if (dr.Read())
        //    {
        //        Session.Add("NeedApproveNotifPurchase", (Int32)dr["NeedApproveNotifPurchase"]);
        //    }

        //}

        protected void GetDataNotifRequastItemNeedApprove()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Dashboard";
            sqlcomm.CommandType = CommandType.StoredProcedure;

            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "Notification_RequestItem_NeedApprove");
            sqlcomm.Parameters.AddWithValue("@nik_approver", lbNIK.Text);

            SqlDataReader dr = null;
            dr = sqlcomm.ExecuteReader();

            if (dr.Read())
            {
                Session.Add("NeedApproveNotifRequestItem", (Int32)dr["NeedApproveNotifRequestItem"]);
            }

        }

        protected void GetDataNotifRequastDevSysNeedApprove()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Dashboard";
            sqlcomm.CommandType = CommandType.StoredProcedure;

            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "Notification_RequestDevSystem_NeedApprove");
            sqlcomm.Parameters.AddWithValue("@nik_acknowledged", lbNIK.Text);

            SqlDataReader dr = null;
            dr = sqlcomm.ExecuteReader();

            if (dr.Read())
            {
                Session.Add("NeedApproveNotifRequestDevSystem", (Int32)dr["NeedApproveNotifRequestDevSystem"]);
            }

        }

        protected void GetDataNotifRequastDevSysNeedApproveIT()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Dashboard";
            sqlcomm.CommandType = CommandType.StoredProcedure;

            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "Notification_RequestDevSystem_NeedApproveIT");
            sqlcomm.Parameters.AddWithValue("@nik_approver", lbNIK.Text);

            SqlDataReader dr = null;
            dr = sqlcomm.ExecuteReader();

            if (dr.Read())
            {
                Session.Add("NeedApproveNotifRequestDevSystemIT", (Int32)dr["NeedApproveNotifRequestDevSystemIT"]);
            }

        }

        protected void GetDataNotifRequastDevSysNeedApproveDeveloper()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Dashboard";
            sqlcomm.CommandType = CommandType.StoredProcedure;

            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "Notification_RequestDevSystem_Developer");
            sqlcomm.Parameters.AddWithValue("@nik_pic_develop", lbNIK.Text);

            SqlDataReader dr = null;
            dr = sqlcomm.ExecuteReader();

            if (dr.Read())
            {
                Session.Add("NeedApproveNotifRequestDevSystemDeveloper", (Int32)dr["NeedApproveNotifRequestDevSystemDeveloper"]);
            }

        }

        protected void GetDataNotifRequestAccessNeedApprove()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Dashboard";
            sqlcomm.CommandType = CommandType.StoredProcedure;

            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "Notification_RequestAccess_NeedApprove");
            sqlcomm.Parameters.AddWithValue("@nik_approver", lbNIK.Text);

            SqlDataReader dr = null;
            dr = sqlcomm.ExecuteReader();

            if (dr.Read())
            {
                Session.Add("NeedApproveNotifRequestAccess", (Int32)dr["NeedApproveNotifRequestAccess"]);
            }

        }

        protected void GetDataNotifReqAcceptanceNeedSign()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Dashboard";
            sqlcomm.CommandType = CommandType.StoredProcedure;

            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "Notification_RequestAcceptance_NeedSignUser");
            sqlcomm.Parameters.AddWithValue("@nik_received", lbNIK.Text);

            SqlDataReader dr = null;
            dr = sqlcomm.ExecuteReader();

            if (dr.Read())
            {
                Session.Add("NeedUserSignNotification", (Int32)dr["NeedUserSignNotification"]);
            }

        }

        protected void GetDataNotifApprovalAcceptance()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Dashboard";
            sqlcomm.CommandType = CommandType.StoredProcedure;

            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "Notification_RequestAcceptance_NeedSuperiorSign");
            sqlcomm.Parameters.AddWithValue("@nik_acknowledged", lbNIK.Text);

            SqlDataReader dr = null;
            dr = sqlcomm.ExecuteReader();

            if (dr.Read())
            {
                Session.Add("NeedSuperiorSignNotification", (Int32)dr["NeedSuperiorSignNotification"]);
            }

        }

        protected void GetDataNotifRequestAccessConfigNeedApprove()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_RequestAccessConfiguration";
            sqlcomm.CommandType = CommandType.StoredProcedure;

            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "NeedApproveNotif");
            sqlcomm.Parameters.AddWithValue("@nik_approver", lbNIK.Text);
            SqlDataReader dr = null;
            dr = sqlcomm.ExecuteReader();

            if (dr.Read())
            {
                Session.Add("NeedApproveNotifRequestAccessConfig", (Int32)dr["NeedApproveNotifRequestAccessConfig"]);
            }

        }

        protected void GetDataNotifRequastItemNeedApproveView()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Dashboard";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewNotif_RequestItem_NeedApprove");
            sqlcomm.Parameters.AddWithValue("@nik_approver", lbNIK.Text);

            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            StringBuilder sb = new StringBuilder();
            sb.Append("<table table table-striped table-bordered>");

            foreach (DataRow dr in dtb.Rows)
            {
                sb.Append("<tr>");
                foreach (DataColumn dc in dtb.Columns)
                {
                    sb.Append("<th>");
                    sb.Append(dr[dc.ColumnName].ToString());
                    sb.Append("</th>");
                }
            }
            sb.Append("</table>");
            PanelNotifReqItem.Controls.Add(new Label { Text = sb.ToString() });
            Con.Close();

        }

        //protected void BindDataPurchaseNotif()
        //{
        //    string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
        //    SqlConnection Con = new SqlConnection(path);
        //    Con.Open();
        //    SqlCommand sqlcomm = new SqlCommand();
        //    sqlcomm.CommandText = "sp_IT_STOCK_Dashboard";
        //    sqlcomm.CommandType = CommandType.StoredProcedure;
        //    sqlcomm.Connection = Con;
        //    sqlcomm.Parameters.AddWithValue("@StatementType", "ViewNotif_RequestPurchase_NeedApprove");
        //    sqlcomm.Parameters.AddWithValue("@nik_approver", lbNIK.Text);

        //    DataTable dtb = new DataTable();
        //    SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

        //    sda.Fill(dtb);
        //    StringBuilder sb = new StringBuilder();
        //    sb.Append("<table table table-striped table-bordered>");

        //    foreach (DataRow dr in dtb.Rows)
        //    {
        //        sb.Append("<tr>");
        //        foreach (DataColumn dc in dtb.Columns)
        //        {
        //            sb.Append("<th>");
        //            sb.Append(dr[dc.ColumnName].ToString());
        //            sb.Append("</th>");
        //        }
        //    }
        //    sb.Append("</table>");
        //    PanelNotifPurchase.Controls.Add(new Label { Text = sb.ToString() });
        //    Con.Close();


        //}

        protected void GetDataNotifRequastDevSystemNeedApproveView()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Dashboard";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewNotif_RequestDevelopSystem_NeedApprove");
            sqlcomm.Parameters.AddWithValue("@nik_acknowledged", lbNIK.Text);

            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            StringBuilder sb = new StringBuilder();
            sb.Append("<table table table-striped table-bordered>");

            foreach (DataRow dr in dtb.Rows)
            {
                sb.Append("<tr>");
                foreach (DataColumn dc in dtb.Columns)
                {
                    sb.Append("<th>");
                    sb.Append(dr[dc.ColumnName].ToString());
                    sb.Append("</th>");
                }
            }
            sb.Append("</table>");
            PanelNotifReqDevSystem.Controls.Add(new Label { Text = sb.ToString() });
            Con.Close();

        }

        protected void GetDataNotifRequastDevSystemNeedApproveViewIT()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Dashboard";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewNotif_RequestDevelopSystem_NeedApproveIT");
            sqlcomm.Parameters.AddWithValue("@nik_approver", lbNIK.Text);

            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            StringBuilder sb = new StringBuilder();
            sb.Append("<table table table-striped table-bordered>");

            foreach (DataRow dr in dtb.Rows)
            {
                sb.Append("<tr>");
                foreach (DataColumn dc in dtb.Columns)
                {
                    sb.Append("<th>");
                    sb.Append(dr[dc.ColumnName].ToString());
                    sb.Append("</th>");
                }
            }
            sb.Append("</table>");
            PanelNotifReqDevSystemApproveIT.Controls.Add(new Label { Text = sb.ToString() });
            Con.Close();

        }

        protected void GetDataNotifRequastDevSystemNeedApproveViewDeveloper()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Dashboard";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewNotif_RequestDevelopSystem_NeedApproveDeveloper");
            sqlcomm.Parameters.AddWithValue("@nik_pic_develop", lbNIK.Text);

            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            StringBuilder sb = new StringBuilder();
            sb.Append("<table table table-striped table-bordered>");

            foreach (DataRow dr in dtb.Rows)
            {
                sb.Append("<tr>");
                foreach (DataColumn dc in dtb.Columns)
                {
                    sb.Append("<th>");
                    sb.Append(dr[dc.ColumnName].ToString());
                    sb.Append("</th>");
                }
            }
            sb.Append("</table>");
            PanelNotifReqDevSystemDeveloper.Controls.Add(new Label { Text = sb.ToString() });
            Con.Close();

        }

        protected void GetDataNotifRequastAccessNeedApproveView()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Dashboard";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewNotif_RequestUserAccess_NeedApprove");
            sqlcomm.Parameters.AddWithValue("@nik_approver", lbNIK.Text);

            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            StringBuilder sb = new StringBuilder();
            sb.Append("<table table table-striped table-bordered>");

            foreach (DataRow dr in dtb.Rows)
            {
                sb.Append("<tr>");
                foreach (DataColumn dc in dtb.Columns)
                {
                    sb.Append("<th>");
                    sb.Append(dr[dc.ColumnName].ToString());
                    sb.Append("</th>");
                }
            }
            sb.Append("</table>");
            PanelNotifReqAccess.Controls.Add(new Label { Text = sb.ToString() });
            Con.Close();

        }

        protected void GetDataNotifReqAcceptanceNeedSignView()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Dashboard";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewNotif_AcceptanceDeclaration_NeedSignUser");
            sqlcomm.Parameters.AddWithValue("@nik_received", lbNIK.Text);

            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            StringBuilder sb = new StringBuilder();
            sb.Append("<table table table-striped table-bordered>");

            foreach (DataRow dr in dtb.Rows)
            {
                sb.Append("<tr>");
                foreach (DataColumn dc in dtb.Columns)
                {
                    sb.Append("<th>");
                    sb.Append(dr[dc.ColumnName].ToString());
                    sb.Append("</th>");
                }
            }
            sb.Append("</table>");
            PanelNotifReqAcceptance.Controls.Add(new Label { Text = sb.ToString() });
            Con.Close();

        }

        protected void GetDataNotifApprovalAcceptanceView()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Dashboard";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewNotif_AcceptanceDeclaration_NeedSuperiorSign");
            sqlcomm.Parameters.AddWithValue("@nik_acknowledged", lbNIK.Text);

            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            StringBuilder sb = new StringBuilder();
            sb.Append("<table table table-striped table-bordered>");

            foreach (DataRow dr in dtb.Rows)
            {
                sb.Append("<tr>");
                foreach (DataColumn dc in dtb.Columns)
                {
                    sb.Append("<th>");
                    sb.Append(dr[dc.ColumnName].ToString());
                    sb.Append("</th>");
                }
            }
            sb.Append("</table>");
            PanelNotifApprovalAcceptance.Controls.Add(new Label { Text = sb.ToString() });
            Con.Close();

        }

        protected void GetDataNotifRequastAccessConfigNeedApproveView()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_RequestAccessConfiguration";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewNeedApproveNotif");
            sqlcomm.Parameters.AddWithValue("@nik_approver", lbNIK.Text);
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            StringBuilder sb = new StringBuilder();
            sb.Append("<table table table-striped table-bordered>");

            foreach (DataRow dr in dtb.Rows)
            {
                sb.Append("<tr>");
                foreach (DataColumn dc in dtb.Columns)
                {
                    sb.Append("<th>");
                    sb.Append(dr[dc.ColumnName].ToString());
                    sb.Append("</th>");
                }
            }
            sb.Append("</table>");
            PanelNotifReqAccessConfig.Controls.Add(new Label { Text = sb.ToString() });
            Con.Close();

        }

        protected void GetDataNotifTicketHelpdeskView()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_Dashboard";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewNotif_Ticket_ITHelpdesk");
            sqlcomm.Parameters.AddWithValue("@nik_support", lbNIK.Text);
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            StringBuilder sb = new StringBuilder();
            sb.Append("<table table table-striped table-bordered>");

            foreach (DataRow dr in dtb.Rows)
            {
                sb.Append("<tr>");
                foreach (DataColumn dc in dtb.Columns)
                {
                    sb.Append("<th>");
                    sb.Append(dr[dc.ColumnName].ToString());
                    sb.Append("</th>");
                }
            }
            sb.Append("</table>");
            PanelNotifITHelpdesk.Controls.Add(new Label { Text = sb.ToString() });
            Con.Close();

        }

        protected void GetDataNotifPasswordExpiredView()
        {
            string path = ConfigurationManager.ConnectionStrings["dbpath"].ConnectionString;
            SqlConnection Con = new SqlConnection(path);
            Con.Open();
            SqlCommand sqlcomm = new SqlCommand();
            sqlcomm.CommandText = "sp_IT_STOCK_ManagementPassword";
            sqlcomm.CommandType = CommandType.StoredProcedure;
            sqlcomm.Connection = Con;
            sqlcomm.Parameters.AddWithValue("@StatementType", "ViewNotifPasswordExpired");
            sqlcomm.Parameters.AddWithValue("@section", lblsection.Text);
            DataTable dtb = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(sqlcomm);

            sda.Fill(dtb);
            StringBuilder sb = new StringBuilder();
            sb.Append("<table table table-striped table-bordered>");

            foreach (DataRow dr in dtb.Rows)
            {
                sb.Append("<tr>");
                foreach (DataColumn dc in dtb.Columns)
                {
                    sb.Append("<th>");
                    sb.Append(dr[dc.ColumnName].ToString());
                    sb.Append("</th>");
                }
            }
            sb.Append("</table>");
            PanelNotifPasswordExpired.Controls.Add(new Label { Text = sb.ToString() });
            Con.Close();

        }

        protected void Logout(object sender, EventArgs e)
        {
            Session.Clear();
            Session.RemoveAll();
            Response.Redirect("Login.aspx");
        }

    }
}