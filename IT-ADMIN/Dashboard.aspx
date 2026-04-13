<%@ Page Title="" Language="C#" MasterPageFile="~/Layout.Master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="IT_ADMIN.Dashboard" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=15.0.0.0, Culture=neutral, PublicKeyToken=89845DCD8080CC91" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .page-head {
            background-color: #06183d; /* Change this to your desired background color */
            color: white; /* Text color for the header */
            padding: 33px 2.938rem; /* Optional padding for the header */
            height: 160px;
            position: relative;
            margin-top: 0px; /* Adjust top margin to move the header down */
            margin-left: 0px; /* Adjust left margin to move the header right */
        }

        .custom-card-body {
            position: relative;
            top: -99px; /* Adjust the top position to move the card body down */
        }
    </style>
    <script>
        function myPopup(myURL, title, myWidth, myHeight) {
            var left = (screen.width - myWidth) / 2;
            var top = (screen.height - myHeight) / 4;
            var myWindow = window.open(myURL, title, 'toolbar=no, location=no, directories=no, status=no, menubar=no, scrollbars=no, resizable=no, copyhistory=no, width=' + myWidth + ', height=' + myHeight + ', top=' + top + ', left=' + left);
        }
    </script>

    <style>
        fieldset.scheduler-border {
            border: 1px groove #ff6d10 !important;
            padding: 0 1.4em 1.4em 1.4em !important;
            margin: 0 0 1.5em 0 !important;
            -webkit-box-shadow: 0px 0px 0px 0px #000;
            box-shadow: 0px 0px 0px 0px #000;
        }

        legend.scheduler-border {
            width: inherit; /* Or auto */
            padding: 0 10px; /* To give a bit of padding on the left and right */
            border-bottom: none;
            color: #06183d;
        }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="page-head">
        <div id="page-title">
            <div class="pad-all text-center">
                <h3 style="color: white;">Welcome to IT ADMIN System - YLID</h3>
                <p1>
                    Dashboard Overview<p></p>
                </p1>
                <div class="outline-button">
                    <div class="button-group">
                        <div class="btn-group">
                            <asp:Button ID="btnJkt" runat="server" class="btn mb-1 btn-outline-warning" OnClick="btnJkt_Click" Text="YLID-JKT" />
                            <asp:Button ID="btnCGK" runat="server" class="btn mb-1 btn-outline-warning" OnClick="btnCGK_Click" Text="YLID-CGK" />
                            <asp:Button ID="btnSUBSRG" runat="server" class="btn mb-1 btn-outline-warning" OnClick="btnSUBSRG_Click" Text="YLID-SRG & SUB" />
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <div hidden="hidden">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>

        <rsweb:ReportViewer ID="ReportViewerPurchase" runat="server" Width="100%" Height="100%">
        </rsweb:ReportViewer>

        <rsweb:ReportViewer ID="ReportViewerRequestItem" runat="server" Width="100%" Height="100%">
        </rsweb:ReportViewer>

        <rsweb:ReportViewer ID="FinishDevSystem" runat="server" Width="100%" Height="100%" Visible="false">
        </rsweb:ReportViewer>

        <rsweb:ReportViewer ID="ViewRequestAccess" runat="server" Width="100%" Height="100%">
        </rsweb:ReportViewer>

        <rsweb:ReportViewer ID="ReportViewerAcceptanceDeclaration" runat="server" Width="100%" Height="100%">
        </rsweb:ReportViewer>

        <rsweb:ReportViewer ID="ReportViewerOnProcessAcceptanceDeclaration" runat="server" Width="100%" Height="100%">
        </rsweb:ReportViewer>
    </div>
    <div hidden="hidden">

        <asp:Label ID="lblLvlUser" runat="server" Text=""></asp:Label>
        <asp:Label ID="lbNIK" runat="server" Text=""></asp:Label>
        <asp:Label ID="lblnotif" runat="server" Text=""></asp:Label>
        <asp:Label ID="lblKodeUser" runat="server" Text=""></asp:Label>
        <asp:Label ID="lbiduser" runat="server" Text=""></asp:Label>
        <asp:Label ID="lbltitle" runat="server" Text=""></asp:Label>
        <asp:Label ID="lblNamaBranch" runat="server" Text=""></asp:Label>
        <asp:HiddenField ID="txtRequester" runat="server" />
        <asp:HiddenField ID="txtNota" runat="server" />
        <asp:HiddenField ID="txtApprover" runat="server" />
        <asp:HiddenField ID="txtReqDate" runat="server" />
        <asp:HiddenField ID="txtSupportIT" runat="server" />
        <asp:HiddenField ID="txtEmailRequester" runat="server" />
        <asp:HiddenField ID="txtEmailApprover" runat="server" />
        <asp:HiddenField ID="txtEmailsupportIT" runat="server" />
        <asp:HiddenField ID="txtNamaBarang" runat="server" />
        <asp:HiddenField ID="txtSubject" runat="server" />
        <asp:HiddenField ID="txtDevelop" runat="server" />
        <asp:HiddenField ID="txtStartDate" runat="server" />
        <asp:HiddenField ID="txtTarget" runat="server" />
        <asp:HiddenField ID="txtNote" runat="server" />
    </div>
    <div class="container-fluid mt-3">
        <div runat="server" class="row">
            <%--<div class="col-lg-3 col-sm-6">
						<div class="card gradient-4">
							<div class="card-body">
								<h3 class="card-title text-white">System Finish</h3>
								<div class="d-inline-block">
									<h2 class="text-white"><asp:Label runat="server" ID="lblSystemFinish" Text="0"></asp:Label></h2>
									<h4><asp:LinkButton Style="color:white;font-family: Arial,Verdana;" runat="server" onclick="btnSystemFinish_Click">View Detail</asp:LinkButton></h4>
								</div>
								<span class="float-right display-5 opacity-5"><i class="fa fa-check-square-o"></i></span>
							</div>
						</div>
					</div>
					<div class="col-lg-3 col-sm-6">
						<div class="card gradient-4">
							<div class="card-body">
								<h3 class="card-title text-white">System On Progress</h3>
								<div class="d-inline-block">
									<h2 class="text-white"><asp:Label runat="server" ID="lblOnprogress" Text="0"></asp:Label></h2>
									<h4><asp:LinkButton Style="color:white;font-family: Arial,Verdana;" runat="server" onclick="btnOnProgress_Click">View Detail</asp:LinkButton></h4>
								</div>
								<span class="float-right display-5 opacity-5"><i class="fa fa-spinner"></i></span>
							</div>
						</div>
					</div>--%>

            <div class="container-fluid mt-3">

                <fieldset class="scheduler-border">
                    <legend class="scheduler-border">
                        <asp:Label ID="titledashboard" runat="server"></asp:Label></legend>
                    <div class="control-group">
                        <div class="row">
                            <%--<div class='col-sm-3'>
					Request Type
					<div class="input-group">
						
						<asp:DropDownList ID="ddlBranch" class="form-control custom-select mr-sm-2" AppendDataBoundItems="true"
							runat="server" OnSelectedIndexChanged="ddlBranch_SelectedIndexChanged">
								<asp:ListItem Enabled="true" Text="Select Branch" Value="-1"></asp:ListItem>
								<asp:ListItem Text="YLID-CGK" Value="1"></asp:ListItem>
								<asp:ListItem Text="YLID-CBT" Value="2"></asp:ListItem>
								<asp:ListItem Text="YLID-JKT" Value="1"></asp:ListItem>
								<asp:ListItem Text="YLID-SUB" Value="2"></asp:ListItem>
							</asp:DropDownList>
						
						</div>
				</div>--%>

<%--                            <div class="col-lg-4 col-sm-6">

                                <div class="card">
                                    <div class="social-graph-wrapper widget-facebook">
                                        <span class="s-icon"><i class="fa fa-cart-plus"></i></span>
                                        <div class="d-inline-block">
                                            <h3 class="card-title text-white">Request Purchase</h3>
                                        </div>


                                    </div>
                                    <div class="row">
                                        <div class="col-4 border-right">
                                            <div class="pt-3 pb-3 pl-0 pr-0 text-center">
                                                <h4 class="m-1">
                                                    <asp:Label runat="server" ID="lblNeedAppPurchase" Text="0"></asp:Label></h4>
                                                <p class="m-0">
                                                    <asp:LinkButton runat="server" OnClientClick="myPopup('detail-need-approve-request-purchase.aspx','TimeTable', 900, 715);">Need Approve</asp:LinkButton>
                                                </p>
                                            </div>
                                        </div>

                                        <div class="col-4 border-right">
                                            <div class="pt-3 pb-3 pl-0 pr-0 text-center">
                                                <h4 class="m-1">
                                                    <asp:Label runat="server" ID="lblOnprocessPurchase" Text="0"></asp:Label></h4>
                                                <p class="m-0">
                                                    <asp:LinkButton runat="server" OnClientClick="myPopup('detail-onprocess-request-purchase.aspx','TimeTable', 900, 715);">On Process</asp:LinkButton>
                                                </p>
                                            </div>
                                        </div>

                                        <div class="col-4">
                                            <div class="pt-3 pb-3 pl-0 pr-0 text-center">
                                                <h4 class="m-1">
                                                    <asp:Label runat="server" ID="lblCompletePurchase" Text="0"></asp:Label></h4>
                                                <p class="m-0">
                                                    <asp:LinkButton runat="server" OnClientClick="myPopup('detail-completed-request-purchase.aspx','TimeTable', 900, 715);">Completed</asp:LinkButton>
                                                </p>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>--%>
                            <div class="col-lg-4 col-sm-6">
                                <div class="card">
                                    <div class="social-graph-wrapper widget-facebook">
                                        <span class="s-icon"><i class="fa fa-exchange"></i></span>
                                        <div class="d-inline-block">
                                            <h3 class="card-title text-white">Request Item</h3>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-4 border-right">
                                            <div class="pt-3 pb-3 pl-0 pr-0 text-center">
                                                <h4 class="m-1">
                                                    <asp:Label runat="server" ID="lblNeedAppItem" Text="0"></asp:Label></h4>
                                                <p class="m-0">
                                                    <asp:LinkButton runat="server" OnClientClick="myPopup('detail-need-approve-request-item.aspx','TimeTable', 900, 715);">Need Approve</asp:LinkButton>
                                                </p>
                                            </div>
                                        </div>

                                        <div class="col-4 border-right">
                                            <div class="pt-3 pb-3 pl-0 pr-0 text-center">
                                                <h4 class="m-1">
                                                    <asp:Label runat="server" ID="lblOnprocessItem" Text="0"></asp:Label></h4>
                                                <p class="m-0">
                                                    <asp:LinkButton runat="server" OnClientClick="myPopup('detail-onprocess-request-item.aspx','TimeTable', 900, 715);">On Process</asp:LinkButton>
                                                </p>
                                            </div>
                                        </div>

                                        <div class="col-4">
                                            <div class="pt-3 pb-3 pl-0 pr-0 text-center">
                                                <h4 class="m-1">
                                                    <asp:Label runat="server" ID="lblCompleteItem" Text="0"></asp:Label></h4>
                                                <p class="m-0">
                                                    <asp:LinkButton runat="server" OnClientClick="myPopup('detail-completed-request-item.aspx','TimeTable', 900, 715);">Completed</asp:LinkButton>
                                                </p>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="col-lg-4 col-sm-6">
                                <div class="card">
                                    <div class="social-graph-wrapper widget-facebook">
                                        <span class="s-icon"><i class="fa fa-cogs"></i></span>
                                        <div class="d-inline-block">
                                            <h3 class="card-title text-white">Request On System</h3>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-4 border-right">
                                            <div class="pt-3 pb-3 pl-0 pr-0 text-center">
                                                <h4 class="m-1">
                                                    <asp:Label runat="server" ID="lblNeedAppDevSystem" Text="0"></asp:Label></h4>
                                                <p class="m-0">
                                                    <asp:LinkButton runat="server" OnClientClick="myPopup('detail-need-approve-request-onsystem.aspx','TimeTable', 900, 715);">Need Approve</asp:LinkButton>
                                                </p>
                                            </div>
                                        </div>

                                        <div class="col-4 border-right">
                                            <div class="pt-3 pb-3 pl-0 pr-0 text-center">
                                                <h4 class="m-1">
                                                    <asp:Label runat="server" ID="lblOnprocessDevSystem" Text="0"></asp:Label></h4>
                                                <p class="m-0">
                                                    <asp:LinkButton runat="server" OnClientClick="myPopup('detail-onprocess-request-onsystem.aspx','TimeTable', 900, 715);">On Process</asp:LinkButton>
                                                </p>
                                            </div>
                                        </div>

                                        <div class="col-4">
                                            <div class="pt-3 pb-3 pl-0 pr-0 text-center">
                                                <h4 class="m-1">
                                                    <asp:Label runat="server" ID="lblCompleteDevSystem" Text="0"></asp:Label></h4>
                                                <p class="m-0">
                                                    <asp:LinkButton runat="server" OnClientClick="myPopup('detail-completed-request-onsystem.aspx','TimeTable', 900, 715);">Completed</asp:LinkButton>
                                                </p>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="col-lg-4 col-sm-6">
                                <div class="card">
                                    <div class="social-graph-wrapper widget-facebook">
                                        <span class="s-icon"><i class="fa fa-user-plus"></i></span>
                                        <div class="d-inline-block">
                                            <h3 class="card-title text-white">Request Access</h3>
                                        </div>


                                    </div>
                                    <div class="row">
                                        <div class="col-4 border-right">
                                            <div class="pt-3 pb-3 pl-0 pr-0 text-center">
                                                <h4 class="m-1">
                                                    <asp:Label runat="server" ID="lblNeedAppAccess" Text="0"></asp:Label></h4>
                                                <p class="m-0">
                                                    <asp:LinkButton runat="server" OnClientClick="myPopup('detail-need-approve-request-access.aspx','TimeTable', 900, 715);">Need Approve</asp:LinkButton>
                                                </p>
                                            </div>
                                        </div>

                                        <div class="col-4 border-right">
                                            <div class="pt-3 pb-3 pl-0 pr-0 text-center">
                                                <h4 class="m-1">
                                                    <asp:Label runat="server" ID="lblOnprocessAcces" Text="0"></asp:Label></h4>
                                                <p class="m-0">
                                                    <asp:LinkButton runat="server" OnClientClick="myPopup('detail-onprocess-request-access.aspx','TimeTable', 900, 715);">On Process</asp:LinkButton>
                                                </p>
                                            </div>
                                        </div>

                                        <div class="col-4">
                                            <div class="pt-3 pb-3 pl-0 pr-0 text-center">
                                                <h4 class="m-1">
                                                    <asp:Label runat="server" ID="lblCompleteAccess" Text="0"></asp:Label></h4>
                                                <p class="m-0">
                                                    <asp:LinkButton runat="server" OnClientClick="myPopup('detail-completed-request-access.aspx','TimeTable', 900, 715);">Completed</asp:LinkButton>
                                                </p>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="col-lg-4 col-sm-6">
                                <div class="card">
                                    <div class="social-graph-wrapper widget-facebook">
                                        <span class="s-icon"><i class="fa fa-pencil-square-o"></i></span>
                                        <div class="d-inline-block">
                                            <h3 class="card-title text-white">Acceptance Declaration</h3>
                                        </div>


                                    </div>
                                    <div class="row">
                                        <div class="col-4 border-right">
                                            <div class="pt-3 pb-3 pl-0 pr-0 text-center">
                                                <h4 class="m-1">
                                                    <asp:Label runat="server" ID="lbNeedUserSign" Text="0"></asp:Label></h4>
                                                <p class="m-0">
                                                    <asp:LinkButton runat="server" OnClientClick="myPopup('detail-need-user-sign-acceptance-declaration.aspx','TimeTable', 900, 715);">Need User Sign</asp:LinkButton>
                                                </p>
                                            </div>
                                        </div>

                                        <div class="col-4 border-right">
                                            <div class="pt-3 pb-3 pl-0 pr-0 text-center">
                                                <h4 class="m-1">
                                                    <asp:Label runat="server" ID="lbNeedSuperiorSign" Text="0"></asp:Label></h4>
                                                <p class="m-0">
                                                    <asp:LinkButton runat="server" OnClientClick="myPopup('detail-need-superior-sign-acceptance-declaration.aspx','TimeTable', 900, 715);">Need Superior Sign</asp:LinkButton>
                                                </p>
                                            </div>
                                        </div>

                                        <div class="col-4">
                                            <div class="pt-3 pb-3 pl-0 pr-0 text-center">
                                                <h4 class="m-1">
                                                    <asp:Label runat="server" ID="lbCompleteAcceptance" Text="0"></asp:Label></h4>
                                                <p class="m-0">
                                                    <asp:LinkButton runat="server" OnClientClick="myPopup('detail-completed-acceptance-declaration.aspx','TimeTable', 900, 715);">Completed</asp:LinkButton>
                                                </p>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <div class="col-lg-4 col-sm-6">
                                <div class="card">
                                    <div class="social-graph-wrapper widget-facebook">
                                        <span class="s-icon"><i class="fa fa-gear"></i></span>
                                        <div class="d-inline-block">
                                            <h3 class="card-title text-white">Request Access Configuration</h3>
                                        </div>


                                    </div>
                                    <div class="row">
                                        <div class="col-4 border-right">
                                            <div class="pt-3 pb-3 pl-0 pr-0 text-center">
                                                <h4 class="m-1">
                                                    <asp:Label runat="server" ID="lblNeedAppAccessConfig" Text="0"></asp:Label></h4>
                                                <p class="m-0">
                                                    <asp:LinkButton runat="server" OnClientClick="myPopup('detail-need-approve-access-configuration.aspx','TimeTable', 900, 715);">Need Approve</asp:LinkButton>
                                                </p>
                                            </div>
                                        </div>

                                        <div class="col-4 border-right">
                                            <div class="pt-3 pb-3 pl-0 pr-0 text-center">
                                                <h4 class="m-1">
                                                    <asp:Label runat="server" ID="lblOnprocessAccesConfig" Text="0"></asp:Label></h4>
                                                <p class="m-0">
                                                    <asp:LinkButton runat="server" OnClientClick="myPopup('detail-onprocess-access-configuration.aspx','TimeTable', 900, 715);">On Process</asp:LinkButton>
                                                </p>
                                            </div>
                                        </div>

                                        <div class="col-4">
                                            <div class="pt-3 pb-3 pl-0 pr-0 text-center">
                                                <h4 class="m-1">
                                                    <asp:Label runat="server" ID="lblCompleteAccessConfig" Text="0"></asp:Label></h4>
                                                <p class="m-0">
                                                    <asp:LinkButton runat="server" OnClientClick="myPopup('detail-completed-access-configuration.aspx','TimeTable', 900, 715);">Completed</asp:LinkButton>
                                                </p>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>



                            <%--<div class="col-lg-3 col-sm-6">
							<div class="card">
								<div class="social-graph-wrapper widget-facebook">
									<span class="s-icon"><i class="fa fa-check-square-o"></i></span>
									<div class="d-inline-block">
									<h3 class="card-title text-white">Request Return Item</h3>
									</div>
									
									
								</div>
								<div class="row">
									<div class="col-4 border-right">
										<div class="pt-3 pb-3 pl-0 pr-0 text-center">
											<h4 class="m-1"><asp:Label runat="server" ID="lbNeedUserSignReturn" Text="0"></asp:Label></h4>
											<p class="m-0"><asp:LinkButton runat="server" onclick="ViewNeedUserSignReturn_Click">Need User Sign</asp:LinkButton></p>
										</div>
									</div>

									<div class="col-4 border-right">
										<div class="pt-3 pb-3 pl-0 pr-0 text-center">
											<h4 class="m-1"><asp:Label runat="server" ID="lbNeedSuperiorSignReturn" Text="0"></asp:Label></h4>
											<p class="m-0"><asp:LinkButton runat="server" onclick="ViewNeedSuperiorSignReturn_Click">Need Superior Sign</asp:LinkButton></p>
										</div>
									</div>
									
									<div class="col-4">
										<div class="pt-3 pb-3 pl-0 pr-0 text-center">
											<h4 class="m-1"><asp:Label runat="server" ID="lbCompleteReturn" Text="0"></asp:Label></h4>
											<p class="m-0"><asp:LinkButton runat="server" onclick="ViewCompleteReturn_Click">Complete</asp:LinkButton></p>
										</div>
									</div>
								</div>
							</div>
						</div>--%>

                            <div class="col-lg-4 col-sm-6">
                                <div class="card">
                                    <div class="social-graph-wrapper widget-facebook">
                                        <span class="s-icon"><i class="fa fa-info-circle"></i></span>
                                        <div class="d-inline-block">
                                            <h3 class="card-title text-white">Info Status</h3>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-4 border-right">
                                            <div class="pt-3 pb-3 pl-0 pr-0 text-center">
                                                <h4 class="m-1">Request New Items</h4>
                                                <p class="m-0">
                                                    <asp:Label runat="server" ID="lblNewItemReq" Text="0"></asp:Label>
                                                </p>
                                                <p class="m-0">
                                                    <asp:LinkButton runat="server" OnClick="ViewNewItemReq_Click">Item</asp:LinkButton>
                                                </p>
                                            </div>
                                        </div>
                                        <div class="col-4 border-right">
                                            <div class="pt-3 pb-3 pl-0 pr-0 text-center">
                                                <h4 class="m-1">Purchase Orders</h4>
                                                <p class="m-0">
                                                    <asp:Label runat="server" ID="lblNewOrder" Text="0"></asp:Label>
                                                </p>
                                                <p class="m-0">
                                                    <asp:LinkButton runat="server" OnClick="ViewOrderOnProcess_Click">Orders on Process</asp:LinkButton>
                                                </p>
                                            </div>
                                        </div>

                                        <div class="col-4 border-right">
                                            <div class="pt-3 pb-3 pl-0 pr-0 text-center">
                                                <h4 class="m-1">Request Access</h4>
                                                <p class="m-0">
                                                    <asp:Label runat="server" ID="lbExecutionAccessForm" Text="0"></asp:Label>
                                                </p>
                                                <p class="m-0">
                                                    <asp:LinkButton runat="server" OnClick="ViewExecutionAccessForm_Click">Execution Needed</asp:LinkButton>
                                                </p>
                                            </div>
                                        </div>

                                    </div>
                                </div>
                            </div>

                            <div class="col-lg-8 col-sm-12">
                                <div class="card">
                                    <div class="social-graph-wrapper widget-facebook">
                                        <span class="s-icon"><i class="fa fa-users"></i></span>
                                        <div class="d-inline-block">
                                            <h3 class="card-title text-white">Members</h3>
                                        </div>


                                    </div>
                                    <div class="row">

                                        <div class="col-3 border-right">
                                            <div class="pt-3 pb-3 pl-0 pr-0 text-center">
                                                <h4 class="m-1">JKT</h4>
                                                <p class="m-0">
                                                    <asp:Label runat="server" ID="lbMemberRegisteredJKT" Text="0"></asp:Label>
                                                </p>
                                                <p class="m-0">
                                                    <asp:LinkButton runat="server" OnClientClick="myPopup('DetailRegisteredMembersJKT.aspx','TimeTable', 900, 715);">Registered Members</asp:LinkButton>
                                                </p>
                                            </div>
                                        </div>
                                        <div class="col-3 border-right">
                                            <div class="pt-3 pb-3 pl-0 pr-0 text-center">
                                                <h4 class="m-1">CGK </h4>
                                                <p class="m-0">
                                                    <asp:Label runat="server" ID="lbMemberRegisteredCGK" Text="0"></asp:Label>
                                                </p>
                                                <p class="m-0">
                                                    <asp:LinkButton runat="server" OnClientClick="myPopup('DetailRegisteredMembersCGK.aspx','TimeTable', 900, 715);">Registered Members</asp:LinkButton>
                                                </p>
                                            </div>
                                        </div>
                                        <div class="col-3 border-right">
                                            <div class="pt-3 pb-3 pl-0 pr-0 text-center">
                                                <h4 class="m-1">SUB & SRG</h4>
                                                <p class="m-0">
                                                    <asp:Label runat="server" ID="lbMemberRegisteredSUBSRG" Text="0"></asp:Label>
                                                </p>
                                                <p class="m-0">
                                                    <asp:LinkButton runat="server" OnClientClick="myPopup('DetailRegisteredMembersSUBSRG.aspx','TimeTable', 900, 715);">Registered Members</asp:LinkButton>
                                                </p>
                                            </div>
                                        </div>
                                        <div class="col-3 border-right">
                                            <div class="pt-3 pb-3 pl-0 pr-0 text-center">
                                                <h4 class="m-1">CBT </h4>
                                                <p class="m-0">
                                                    <asp:Label runat="server" ID="lbMemberRegisteredCBT" Text="0"></asp:Label>
                                                </p>
                                                <p class="m-0">
                                                    <asp:LinkButton runat="server" OnClientClick="myPopup('DetailRegisteredMembersCBT.aspx','TimeTable', 900, 715);">Registered Members</asp:LinkButton>
                                                </p>
                                            </div>
                                        </div>

                                    </div>
                                </div>
                            </div>


                            <%--<div class="col-lg-3 col-sm-6">
						<div class="card gradient-4">
							<div class="card-body">
								<h3 class="card-title text-white">Order Item On Process</h3>
								<div runat="server" class="d-inline-block">
									<h2 class="text-white"><asp:Label runat="server" ID="lblNewOrder" Text="0"></asp:Label>&nbsp;&nbsp;<asp:Label runat="server" ID="Label1" Text="Unit"></asp:Label></h2>
									<h4><asp:LinkButton Style="color:white;font-family: Arial,Verdana;" runat="server" onclick="btnDetailNewOrder_Click">View Detail</asp:LinkButton></h4>
						
								</div>
								<span class="float-right display-5 opacity-5"><i class="fa fa-shopping-bag"></i></span>
							</div>
						</div>
					</div>--%>

                            <div class="container-fluid">
                                <div class="row">

                                    <%--TABLE INFO STOK --%>
<%--                                    <div class="col-lg-12 col-md-12">
                                        <div class="card">
                                            <div class="card-body">
                                                <h4 class="card-title">Table Info Stock</h4>
                                                <div class="table-responsive">
                                                    <asp:GridView ID="TableInfoStock" runat="server" CssClass="table table-striped table-bordered zero-configuration text-nowrap" AutoGenerateColumns="False" Style="width: 100%"
                                                        ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowDataBound="TableInfoStock_RowDataBound" OnRowCommand="TableInfoStock_RowCommand" OnSelectedIndexChanged="TableInfoStock_SelectedIndexChanged">
                                                        <HeaderStyle BackColor="#06183d" ForeColor="White" />
                                                        <Columns>

                                                            <asp:BoundField DataField="Status Item" HeaderText="Status Item" />
                                                            <asp:BoundField DataField="Code" HeaderText="Code" />
                                                            <asp:BoundField DataField="Item" HeaderText="Item" />
                                                            <asp:BoundField DataField="Categories" HeaderText="Categories" />
                                                            <asp:BoundField DataField="Merk" HeaderText="Merk" />
                                                            <asp:BoundField DataField="Type" HeaderText="Type" />
                                                            <asp:BoundField DataField="Total Stock" HeaderText="Total Stock Regular" />
                                                            <asp:BoundField DataField="Total Stock Return" HeaderText="Total Stock Return" />
                                                            <asp:BoundField DataField="Stock Criteria" HeaderText="Stock Criteria" />


                                                        </Columns>
                                                    </asp:GridView>
                                                </div>
                                            </div>
                                        </div>

                                    </div>--%>
                                    <%--<div class="col-lg-12 col-md-12">
							<div class="card card-widget">
								<div class="card-body">
								   <h4 class="card-title">Order Summary</h4>
									<asp:DropDownList ID="ddlYears" CssClass="form-control my_select_box" AppendDataBoundItems="true" AutoPostBack = "true"
									runat="server" OnSelectedIndexChanged="ddlYears_SelectedIndexChanged">
										<asp:ListItem Text="2021" Value="2021"></asp:ListItem>
										<asp:ListItem Text="2022" Value="2022"></asp:ListItem>
										<asp:ListItem Text="2023" Value="2023"></asp:ListItem>
									</asp:DropDownList>
									
									<canvas id="myChart" style="width:100%;max-width:100%"></canvas>

								</div>
							</div>
							
						</div>--%>
                                </div>
                            </div>
                            <%--<div class="col-lg-3 col-sm-6">
						<div class="card gradient-4">
							<div class="card-body">
								<h3 class="card-title text-white">Out Of Stock</h3>
								<div class="d-inline-block">
									<h2 class="text-white"><asp:Label runat="server" ID="lblOutOfStock" Text="0"></asp:Label>&nbsp;&nbsp;<asp:Label runat="server" ID="Label2" Text="Unit"></asp:Label></h2>
									<h4><asp:LinkButton Style="color:white;font-family: Arial,Verdana;" runat="server" onclick="btnDetailOutOfStock_Click">View Detail</asp:LinkButton></h4>
								</div>
								<span class="float-right display-5 opacity-5"><i class="fa fa-hourglass-o"></i></span>
							</div>
						</div>
					</div>

					<div class="col-lg-3 col-sm-6">
						
					</div>--%>
                        </div>
                    </div>
                </fieldset>

            </div>


            <%--<div class="container-fluid">
				<div class="row">
					
					</div>
				</div>--%>
        </div>
    </div>

    <%--MODAL OUT STOCK--%>
    <div class="modal fade bs-example-modal-lg" id="mdlOutOfStock" tabindex="-1" role="dialog" aria-hidden="true">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">

                <div class="modal-header">
                    <h4 class="modal-title" id="mdOutStock">List Item Out Of Stock</h4>
                    <button type="button" class="close" data-dismiss="modal">
                        <span aria-hidden="true">×</span>
                    </button>
                </div>
                <div class="modal-body">
                    <div class="row">
                        <div class="col-sm-12">
                            <div runat="server" class="card-box table-responsive">
                                <div class="row no-print">
                                </div>

                                <asp:GridView ID="TableOutOfStock" runat="server" CssClass="table table-striped table-bordered zero-configuration text-nowrap" AutoGenerateColumns="False" Style="width: 100%"
                                    ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowDataBound="TableOutOfStock_RowDataBound" OnRowCommand="TableOutOfStock_RowCommand" OnSelectedIndexChanged="TableOutOfStock_SelectedIndexChanged">
                                    <HeaderStyle BackColor="#007acc" ForeColor="White" />
                                    <Columns>

                                        <asp:BoundField DataField="Code" HeaderText="Code" />
                                        <asp:BoundField DataField="Item" HeaderText="Item" />
                                        <asp:BoundField DataField="Categories" HeaderText="Categories" />
                                        <asp:BoundField DataField="Merk" HeaderText="Merk" />
                                        <asp:BoundField DataField="Type" HeaderText="Type" />
                                        <asp:BoundField DataField="Total Stock" HeaderText="Total Stock" />

                                    </Columns>
                                </asp:GridView>

                            </div>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-dismiss="modal">Close</button>

                </div>

            </div>
        </div>
    </div>

    <%--MODAL SYSTEM FINISH--%>
    <div class="modal fade bs-example-modal-lg" id="mdlSystemFinish" tabindex="-1" role="dialog" aria-hidden="true">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">

                <div class="modal-header">
                    <h4 class="modal-title" id="mdFinishSys">List Status Finish System</h4>
                    <button type="button" class="close" data-dismiss="modal">
                        <span aria-hidden="true">×</span>
                    </button>
                </div>
                <div class="modal-body">
                    <div class="row">
                        <div class="col-sm-12">
                            <div runat="server" class="card-box table-responsive">
                                <div class="row no-print">
                                </div>

                                <asp:GridView ID="TableSystemFinish" runat="server" CssClass="table table-striped table-bordered zero-configuration text-nowrap" AutoGenerateColumns="False" Style="width: 100%"
                                    ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowDataBound="TableSystemFinish_RowDataBound" OnRowCommand="TableSystemFinish_RowCommand" OnSelectedIndexChanged="TableSystemFinish_SelectedIndexChanged">
                                    <HeaderStyle BackColor="#007acc" ForeColor="White" />
                                    <Columns>

                                        <asp:BoundField DataField="Fullname" HeaderText="Fullname" />
                                        <asp:BoundField DataField="Request For" HeaderText="Request For" />
                                        <asp:BoundField DataField="Request Date" HeaderText="Request Date" />
                                        <asp:BoundField DataField="Finish Date" HeaderText="Finish Date" />
                                        <asp:BoundField DataField="Go Live" HeaderText="Go Live" />
                                        <asp:BoundField DataField="Status Request" HeaderText="Status Request" />
                                        <asp:BoundField DataField="Branch" HeaderText="Branch" />
                                    </Columns>
                                </asp:GridView>

                            </div>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-dismiss="modal">Close</button>

                </div>

            </div>
        </div>
    </div>

    <%--MODAL SYSTEM ON PROGRESS--%>
    <div class="modal fade bs-example-modal-lg" id="mdlSystemOnProgress" tabindex="-1" role="dialog" aria-hidden="true">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">

                <div class="modal-header">
                    <h4 class="modal-title" id="mdSysOnProgress">List Status System On Progress</h4>
                    <button type="button" class="close" data-dismiss="modal">
                        <span aria-hidden="true">×</span>
                    </button>
                </div>
                <div class="modal-body">
                    <div class="row">
                        <div class="col-sm-12">
                            <div runat="server" class="card-box table-responsive">
                                <div class="row no-print">
                                </div>

                                <asp:GridView ID="TableOnProgress" runat="server" CssClass="table table-striped table-bordered zero-configuration text-nowrap" AutoGenerateColumns="False" Style="width: 100%"
                                    ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowDataBound="TableOnProgress_RowDataBound" OnRowCommand="TableOnProgress_RowCommand" OnSelectedIndexChanged="TableOnProgress_SelectedIndexChanged">
                                    <HeaderStyle BackColor="#007acc" ForeColor="White" />
                                    <Columns>

                                        <asp:BoundField DataField="request_no" HeaderText="Req.No" />
                                        <asp:BoundField DataField="Request By" HeaderText="Request By" />
                                        <asp:BoundField DataField="Approver By" HeaderText="Approver By" />
                                        <asp:BoundField DataField="subject" HeaderText="Subject" />
                                        <asp:BoundField DataField="detail_req" HeaderText="Detail Req." />
                                        <asp:BoundField DataField="request_date" HeaderText="Req. Date" />
                                        <asp:BoundField DataField="target_date" HeaderText="Target Date" />
                                        <asp:BoundField DataField="finish_date" HeaderText="Finish Date" />
                                        <asp:BoundField DataField="go_live" HeaderText="Go live" />
                                        <asp:BoundField DataField="attachment" HeaderText="Attachment" />
                                        <asp:BoundField DataField="format" HeaderText="Format" />
                                        <asp:BoundField DataField="upload" HeaderText="Upload" />
                                        <asp:BoundField DataField="status" HeaderText="Status" />
                                        <asp:BoundField DataField="status_approve" HeaderText="Status Approval" />
                                        <asp:BoundField DataField="remaks" HeaderText="Remaks" />
                                    </Columns>
                                </asp:GridView>

                            </div>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-dismiss="modal">Close</button>

                </div>

            </div>
        </div>
    </div>


    <script type="text/javascript" src="vendors/date/JS/jquery-1.10.2.min.js"></script>
    <link href="css/style.css" rel="stylesheet">


    <%--<script src="https://cdnjs.cloudflare.com/ajax/libs/Chart.js/2.8.0/Chart.js"></script>--%>
    <%--<script type="text/javascript">
	window.onload = function () {
		var dataitem = [];
		var totalitem = [];
		
		$.ajax({
			type: "POST",
			url: "Dashboard.aspx/GetBarData",
			contentType: "application/json;charset=utf-8",
			dataType: "json",
			success: function (result) {
				$(result.d).find("Bar").each(function () {
					var item = $(this).find('nama_barang').text();
					var count = parseInt($(this).find('jumlah_beli').text());
					dataitem.push(item);
					totalitem.push(count);
				});

				var ctx = document.getElementById("myChart");
				var myChart = new Chart(ctx, {

					type: 'horizontalBar',
					responsive: true,
					data: {
						labels: dataitem,//x
						datalabels: {
							display: true,
						},
						datasets: [
							{
								label: 'TotalItems',
								backgroundColor: '#007acc',
								hoverBackgroundColor: '#007acc',
								data: totalitem,//y
							}
						]
					},
					options: {
						legend: {
							display: false,
						},
						scales: {
							xAxes: [{
								gridLines: {
									display: false,
									drawBorder: false
								},
								ticks: {
									maxTicksLimit: 6
								},
								maxBarThickness: 25,
							}],
							yAxes: [{
								ticks: {
									min: 0,
									max: 15000,
									maxTicksLimit: 5,
									padding: 10,
								},
								gridLines: {
									color: "rgb(234, 236, 244)",
									zeroLineColor: "rgb(234, 236, 244)",
									drawBorder: false,
									borderDash: [2],
									zeroLineBorderDash: [2]
								}
							}],
						},
					}
				});
			},
		});

	}
</script>--%>
</asp:Content>
