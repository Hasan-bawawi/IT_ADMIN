<%@ Page Title="" Language="C#" MasterPageFile="~/Layout.Master" AutoEventWireup="true" CodeBehind="Dashboard2.aspx.cs" Inherits="IT_ADMIN.Dashboard2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
    	.page-head {
    		background-color: #06183d; /* Change this to your desired background color */
    		color: white; /* Text color for the header */
    		padding: 33px 2.938rem; /* Optional padding for the header */
    		height: 120px;
    		position: relative;
    		margin-top: 0px; /* Adjust top margin to move the header down */
    		margin-left: 0px; /* Adjust left margin to move the header right */
    	}

    	.custom-card-body {
    		position: relative;
    		top: -99px; /* Adjust the top position to move the card body down */
    	}
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="page-head">
        <div id="page-title">
            <div class="pad-all text-center">
                <h3 style="color: white;">Welcome to IT Admin System - YLID</h3>
                <p1>
                    Version 1.0.2<p></p>
                </p1>
            </div>
        </div>
    </div>
    <asp:Image ID="Image1" runat="server" Width="100%" Height="100%" ImageUrl="~/images/Background_Icon20210401.png" />
    <%--<ol class="breadcrumb">
						<li class="breadcrumb-item"><a href="javascript:void(0)">Dashboard</a></li>
						<li class="breadcrumb-item active"><a>User Request Overview</a></li>
					</ol>
	<div class="container-fluid">
				<div class="row">
						<div class="col-lg-12 col-sm-12">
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
											<h4 class="m-1"><asp:Label runat="server" ID="lblNeedAppPurchase" Text="0"></asp:Label></h4>
											<p class="m-0"><asp:LinkButton runat="server" onclick="ViewNeedApproveReqItem_Click">Need Approve</asp:LinkButton></p>
										</div>
									</div>

									<div class="col-4 border-right">
										<div class="pt-3 pb-3 pl-0 pr-0 text-center">
											<h4 class="m-1"><asp:Label runat="server" ID="lblOnprocessPurchase" Text="0"></asp:Label></h4>
											<p class="m-0"><asp:LinkButton runat="server" onclick="ViewOnprocessReqItem_Click">On Process</asp:LinkButton></p>
										</div>
									</div>
									
									<div class="col-4">
										<div class="pt-3 pb-3 pl-0 pr-0 text-center">
											<h4 class="m-1"><asp:Label runat="server" ID="lblCompletePurchase" Text="0"></asp:Label></h4>
											<p class="m-0"><asp:LinkButton runat="server" onclick="ViewCompleteReqItem_Click">Complete</asp:LinkButton></p>
										</div>
									</div>
								</div>
								</div>
							</div>

						<div class="col-lg-12 col-sm-12">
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
											<h4 class="m-1"><asp:Label runat="server" ID="lblNeedAppDevSystem" Text="0"></asp:Label></h4>
											<p class="m-0"><asp:LinkButton runat="server" onclick="ViewNeedApproveReqDevSystem_Click">Need Approve</asp:LinkButton></p>
										</div>
									</div>

									<div class="col-4 border-right">
										<div class="pt-3 pb-3 pl-0 pr-0 text-center">
											<h4 class="m-1"><asp:Label runat="server" ID="lblOnprocessDevSystem" Text="0"></asp:Label></h4>
											<p class="m-0"><asp:LinkButton runat="server" onclick="ViewOnprocessReqDevSystem_Click">On Process</asp:LinkButton></p>
										</div>
									</div>
									
									<div class="col-4">
										<div class="pt-3 pb-3 pl-0 pr-0 text-center">
											<h4 class="m-1"><asp:Label runat="server" ID="lblCompleteDevSystem" Text="0"></asp:Label></h4>
											<p class="m-0"><asp:LinkButton runat="server" onclick="ViewCompleteReqDevSystem_Click">Complete</asp:LinkButton></p>
										</div>
									</div>
								</div>
								</div>
							</div>

					<div class="col-lg-12 col-sm-12">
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
											<h4 class="m-1"><asp:Label runat="server" ID="lblNeedAppAccess" Text="0"></asp:Label></h4>
											<p class="m-0"><asp:LinkButton runat="server" onclick="ViewNeedApproveReqAccess_Click">Need Approve</asp:LinkButton></p>
										</div>
									</div>

									<div class="col-4 border-right">
										<div class="pt-3 pb-3 pl-0 pr-0 text-center">
											<h4 class="m-1"><asp:Label runat="server" ID="lblOnprocessAcces" Text="0"></asp:Label></h4>
											<p class="m-0"><asp:LinkButton runat="server" onclick="ViewOnprocessReqAccess_Click">On Process</asp:LinkButton></p>
										</div>
									</div>
									
									<div class="col-4">
										<div class="pt-3 pb-3 pl-0 pr-0 text-center">
											<h4 class="m-1"><asp:Label runat="server" ID="lblCompleteAccess" Text="0"></asp:Label></h4>
											<p class="m-0"><asp:LinkButton runat="server" onclick="ViewCompleteReqAccess_Click">Complete</asp:LinkButton></p>
										</div>
									</div>
								</div>
							</div>
						</div>
						

	</div>
</div>--%>
    <%--<asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>--%>
</asp:Content>
