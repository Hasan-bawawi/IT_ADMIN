<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="detail-completed-request-item.aspx.cs" Inherits="IT_ADMIN.detail_completed_request_item" %>

<!DOCTYPE html>

<html>
<head runat="server">
	<meta charset="UTF-8" />
	<meta name="viewport" content="width=device-width, initial-scale=1, maximum-scale=1" />
	<title>IT Admin System | PT. Yusen Logistics Indonesia </title>
	<meta name="description" content="Home screen that contains stats, charts, call to action buttons and various listing elements." />
	<!-- Favicon Tags Start -->
	<%--<link rel="apple-touch-icon-precomposed" sizes="57x57" href="OtherThemes/acorn/img/favicon/apple-touch-icon-57x57.png" />
	<link rel="apple-touch-icon-precomposed" sizes="114x114" href="OtherThemes/acorn/img/favicon/apple-touch-icon-114x114.png" />
	<link rel="apple-touch-icon-precomposed" sizes="72x72" href="OtherThemes/acorn/img/favicon/apple-touch-icon-72x72.png" />
	<link rel="apple-touch-icon-precomposed" sizes="144x144" href="OtherThemes/acorn/img/favicon/apple-touch-icon-144x144.png" />
	<link rel="apple-touch-icon-precomposed" sizes="60x60" href="OtherThemes/acorn/img/favicon/apple-touch-icon-60x60.png" />
	<link rel="apple-touch-icon-precomposed" sizes="120x120" href="OtherThemes/acorn/img/favicon/apple-touch-icon-120x120.png" />
	<link rel="apple-touch-icon-precomposed" sizes="76x76" href="OtherThemes/acorn/img/favicon/apple-touch-icon-76x76.png" />
	<link rel="apple-touch-icon-precomposed" sizes="152x152" href="OtherThemes/acorn/img/favicon/apple-touch-icon-152x152.png" />--%>
	<link rel="icon" type="image/png" href="OtherThemes/acorn/img/favicon/favicon.ico" sizes="196x196" />
	<%--<link rel="icon" type="image/png" href="OtherThemes/acorn/img/favicon/favicon-96x96.png" sizes="96x96" />
	<link rel="icon" type="image/png" href="OtherThemes/acorn/img/favicon/favicon-32x32.png" sizes="32x32" />
	<link rel="icon" type="image/png" href="OtherThemes/acorn/img/favicon/favicon-16x16.png" sizes="16x16" />
	<link rel="icon" type="image/png" href="OtherThemes/acorn/img/favicon/favicon-128.png" sizes="128x128" />--%>
	<meta name="application-name" content="&nbsp;" />
	<meta name="msapplication-TileColor" content="#FFFFFF" />
	<meta name="msapplication-TileImage" content="OtherThemes/acorn/img/favicon/mstile-144x144.png" />
	<meta name="msapplication-square70x70logo" content="OtherThemes/acorn/img/favicon/mstile-70x70.png" />
	<meta name="msapplication-square150x150logo" content="OtherThemes/acorn/img/favicon/mstile-150x150.png" />
	<meta name="msapplication-wide310x150logo" content="OtherThemes/acorn/img/favicon/mstile-310x150.png" />
	<meta name="msapplication-square310x310logo" content="OtherThemes/acorn/img/favicon/mstile-310x310.png" />
	<!-- Favicon Tags End -->
	<!-- Font Tags Start -->
	<link rel="preconnect" href="https://fonts.gstatic.com" />
	<link href="https://fonts.googleapis.com/css2?family=Nunito+Sans:wght@300;400;600&display=swap" rel="stylesheet" />
	<link href="https://fonts.googleapis.com/css2?family=Montserrat:wght@300;400;700&display=swap" rel="stylesheet" />
	<link rel="stylesheet" href="OtherThemes/acorn/font/OtherThemes/acorn/CS-Interface/style.css" />
	<!-- Font Tags End -->
	<!-- Vendor Styles Start -->
	<link rel="stylesheet" href="OtherThemes/acorn/css/vendor/bootstrap.min.css" />
	<link rel="stylesheet" href="OtherThemes/acorn/css/vendor/OverlayScrollbars.min.css" />
	<link rel="stylesheet" href="OtherThemes/acorn/css/vendor/glide.core.min.css" />
	<link rel="stylesheet" href="OtherThemes/acorn/css/vendor/glide.core.min.css" />
	<link rel="stylesheet" href="OtherThemes/acorn/css/vendor/introjs.min.css" />
	<link rel="stylesheet" href="OtherThemes/acorn/css/vendor/select2.min.css" />
	<link rel="stylesheet" href="OtherThemes/acorn/css/vendor/select2-bootstrap4.min.css" />
	<link rel="stylesheet" href="OtherThemes/acorn/css/vendor/plyr.css" />
	<link rel="stylesheet" href="OtherThemes/acorn/css/vendor/datatables.min.css" />
	<!-- Vendor Styles End -->
	<!-- Template Base Styles Start -->
	<link rel="stylesheet" href="OtherThemes/acorn/css/styles.css" />
	<!-- Template Base Styles End -->

	<link rel="stylesheet" href="OtherThemes/acorn/css/main.css" />
	<script src="OtherThemes/acorn/js/base/loader.js"></script>
	
	
</head>
<body>
	<form id="form1" runat="server">
		<div hidden="hidden">
			<asp:Label ID="lblNamaBranch" runat="server" Text=""></asp:Label>
			<asp:Label ID="lblLvlUser" runat="server" Text=""></asp:Label>
			<asp:Label ID="lblFullname" runat="server" Text=""></asp:Label>
			<asp:Label ID="lbNIK" runat="server" Text=""></asp:Label>
			<asp:Label ID="lblnotif" runat="server" Text=""></asp:Label>
			<asp:Label ID="lblKodeUser" runat="server" Text=""></asp:Label>
			<asp:Label ID="lbiduser" runat="server" Text=""></asp:Label>
			<asp:Label ID="lbltitle" runat="server" Text=""></asp:Label>
			<asp:Label ID="lblnotifPurchase" runat="server" Text=""></asp:Label>
			<asp:Label ID="lblnotifRequestItem" runat="server" Text=""></asp:Label>
			<asp:Label ID="lblnotifRequestOnsystem" runat="server" Text=""></asp:Label>
			<asp:Label ID="lblnotifRequestAcces" runat="server" Text=""></asp:Label>
			<asp:Label ID="lblnotifAcceptance" runat="server" Text=""></asp:Label>
			<asp:Label ID="lblnotifApprovalAcceptance" runat="server" Text=""></asp:Label>
			<asp:Label ID="lblnotifApprovalAccessConfig" runat="server" Text=""></asp:Label>
			<asp:Label ID="lblnotifITHelpdesk" runat="server" Text=""></asp:Label>
			<asp:Label ID="lblEmail" runat="server" Text=""></asp:Label>
			<asp:Label ID="lblYunasApp" runat="server" Text=""></asp:Label>
			<asp:Label ID="lblReqOnSysytem" runat="server" Text=""></asp:Label>
			</div>
		<div id="root">
			<div id="nav" class="nav-container d-flex">
		<div class="nav-content d-flex">
		  <!-- Logo Start -->
		  <div class="logo position-relative">
			<a href="#">
			  <!-- Logo can be added directly -->
			 <h1 class="mb-0 pb-0 display-4" id="title" style="color:#ffffff;">List User Request Item - Completed</h1>
			</a>
		  </div>
		</div>
		<div class="nav-shadow"></div>
	  </div>
	  <main>
		  
		  <br />
		  <!-- Content Start -->
		  <div class="card mb-2">
			<div class="card-body h-100">
				<div>
					<div runat="server" class="card-box table-responsive">
								<div class="row no-print">
					  </div>

							<asp:GridView ID="TableCompleteRequestItem" runat="server" CssClass="table table-striped table-bordered zero-configuration text-nowrap" AutoGenerateColumns="False" style="width:100%"
								ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowDataBound="TableCompleteRequestItem_RowDataBound" OnRowCommand="TableCompleteRequestItem_RowCommand" OnSelectedIndexChanged="TableCompleteRequestItem_SelectedIndexChanged">
							<%--<HeaderStyle BackColor="#f1f2f4" ForeColor="#f5f8fa"/>--%>
								<Columns>
									<%--<asp:TemplateField>
									<ItemTemplate>
									<a href="JavaScript:expandcollapse('<%# Eval("ticket_no") %>');">
									<img src="images/plus.png" border="0" id='img<%#Eval("ticket_no") %>' />


									</ItemTemplate>


									</asp:TemplateField>--%>

								<asp:BoundField DataField="ticket_no" HeaderText="Ticket No." />
								<asp:BoundField DataField="RequestBy" HeaderText="Request By" />
								<asp:BoundField DataField="ApproveBy" HeaderText="Approve By" />
								<asp:BoundField DataField="SupportBy" HeaderText="Support By" />
								<asp:BoundField DataField="computer_name" HeaderText="Comp. Name" />
								<asp:BoundField DataField="request_description" HeaderText="Descriptions" />
								<asp:BoundField DataField="note" HeaderText="Note" />
								<asp:BoundField DataField="request_date" HeaderText="Request Date" />
								<asp:BoundField DataField="finish_date" HeaderText="Finish Date" />
								<asp:BoundField DataField="kode_barang" HeaderText="Code Item" />
								<asp:BoundField DataField="item" HeaderText="Item" />
								<asp:BoundField DataField="jumlah_item" HeaderText="Quantity" />
								<asp:BoundField DataField="status_req" HeaderText="Status Request" />
								<asp:BoundField DataField="status_approve" HeaderText="Status Approve" />
								<asp:BoundField DataField="nama_branch" HeaderText="Branch" />


									<%--<asp:TemplateField>
									<ItemTemplate>
									<tr>
									<td colspan="100%">
									<div id='<%# Eval("ticket_no") %>' style="display:none" />

									<asp:GridView ID="TableDetail" DataKeyNames="ticket_no" runat="server" AutoGenerateColumns="false" GridLines="Horizontal">
									<Columns>
									 <asp:TemplateField>
										<ItemTemplate>
											<tr>
												<td style="text-align:left; vertical-align:top; color:#933f24">
													<span style="color:#ffffff;">Ticket No: </span> <br />
													<%#Eval("ticket_no") %>
												</td>

												<td style="text-align:right; vertical-align:top; color:#933f24">
													<span style="color:#ffffff;">RequestBy: </span> <br />
													<%#Eval("RequestBy")%>
												</td>
											</tr>
											<tr>
												<td style="text-align:left; vertical-align:top; color:#933f24">
													<span style="color:#ffffff;">ApproveBy: </span> <br />
													<%#Eval("ApproveBy") %>
												</td>

												<td style="text-align:right; vertical-align:top; color:#933f24">
													<span style="color:#ffffff;">SupportBy: </span> <br />
													<%#Eval("SupportBy")%>
												</td>

												<td style="text-align:right; vertical-align:top; color:#933f24">
													<span style="color:#ffffff;">computer_name: </span> <br />
													<%#Eval("computer_name")%>
												</td>
											</tr>
											
												
										
										</ItemTemplate>
									</asp:TemplateField>--%>
									

									<%--</Columns>

									</asp:GridView>

									</td>


									</tr>


									</ItemTemplate>


									</asp:TemplateField>--%>
							</Columns>
							</asp:GridView>
								   
					  </div>
				</div>
			</div>
		  </div>
		  <!-- Content End -->
	  </main>
	  
	</div>
	   
	</form>
	
	

	<!-- Vendor Scripts Start -->
	
	<script src="OtherThemes/acorn/js/vendor/jquery-3.5.1.min.js"></script>
	<script src="OtherThemes/acorn/js/vendor/bootstrap.bundle.min.js"></script>
	<script src="OtherThemes/acorn/js/vendor/OverlayScrollbars.min.js"></script>
	<script src="OtherThemes/acorn/js/vendor/autoComplete.min.js"></script>
	<script src="OtherThemes/acorn/js/vendor/clamp.min.js"></script>
	<script src="OtherThemes/acorn/js/vendor/Chart.bundle.min.js"></script>
	<script src="OtherThemes/acorn/js/vendor/chartjs-plugin-datalabels.js"></script>
	<script src="OtherThemes/acorn/js/vendor/chartjs-plugin-rounded-bar.min.js"></script>
	<script src="OtherThemes/acorn/js/vendor/glide.min.js"></script>
	<script src="OtherThemes/acorn/js/vendor/intro.min.js"></script>
	<script src="OtherThemes/acorn/js/vendor/select2.full.min.js"></script>
	<script src="OtherThemes/acorn/js/vendor/plyr.min.js"></script>
	<script src="OtherThemes/acorn/js/vendor/bootstrap-submenu.js"></script>
	<script src="OtherThemes/acorn/js/vendor/datatables.min.js"></script>
	<script src="OtherThemes/acorn/js/vendor/mousetrap.min.js"></script>
	<script src="OtherThemes/acorn/js/vendor/jquery.barrating.min.js"></script>
	<!-- Vendor Scripts End -->

	<!-- Template Base Scripts Start -->
	<script src="OtherThemes/acorn/font/CS-Line/csicons.min.js"></script>
	<script src="OtherThemes/acorn/js/base/helpers.js"></script>
	<script src="OtherThemes/acorn/js/base/globals.js"></script>
	<script src="OtherThemes/acorn/js/base/nav.js"></script>
	<script src="OtherThemes/acorn/js/base/search.js"></script>
	<script src="OtherThemes/acorn/js/base/settings.js"></script>
	<script src="OtherThemes/acorn/js/base/init.js"></script>
	<!-- Template Base Scripts End -->
	<!-- Page Specific Scripts Start -->
	<script src="OtherThemes/acorn/js/cs/glide.custom.js"></script>
	<script src="OtherThemes/acorn/js/cs/charts.extend.js"></script>
	<script src="OtherThemes/acorn/js/pages/dashboard.analytic.js"></script>
	<script src="OtherThemes/acorn/js/common.js"></script>
	<script src="OtherThemes/acorn/js/scripts.js"></script>
	<script src="OtherThemes/acorn/js/cs/datatable.extend.js"></script>
	<script src="OtherThemes/acorn/js/plugins/datatable.editableboxed.js"></script>
	<script src="OtherThemes/acorn/js/plugins/datatable.boxedvariations.js"></script>
	<script src="OtherThemes/acorn/js/pages/dashboard.visual.js"></script>
	<script src="OtherThemes/acorn/js/plugins/datatable.serverside.js"></script>
	<script type="text/javascript" src="vendors/date/JS/jquery-1.10.2.min.js"></script>
	<!-- Page Specific Scripts End -->
	
	<link href="OtherThemes/acorn/scripts/tables/css/datatable/dataTables.bootstrap4.min.css" rel="stylesheet">
	<script src="OtherThemes/acorn/scripts/tables/js/jquery.dataTables.min.js"></script>
	<script src="OtherThemes/acorn/scripts/tables/js/datatable/dataTables.bootstrap4.min.js"></script>
	<script src="OtherThemes/acorn/scripts/tables/js/datatable-init/datatable-basic.min.js"></script>

	<script type="text/javascript">
		//function expandcollapse(name) {
		//	var div = document.getElementById(name);
		//	var img = document.getElementById('images' + name);
		//	if (div.style.display == 'none') {
		//		div.style.display = "inline";
		//		img.src = "minus.png";
		//	}
		//	else {
		//		div.style.display = "none";
		//		img.src = "plus.png";
		//	}
		//}
		function expandcollapse(divname) {
			var img = "img" + divname;
			if ($("#" + img).attr("src") == "images/plus.png") {
				$("#" + img)
					.closest("tr")
					.after("<tr><td></td><td colspan = '100%'>" + $("#" + divname)
						.html() + "</td></tr>");
				$("#" + img).attr("src", "images/minus.png");
			} else {
				$("#" + img).closest("tr").next().remove();
				$("#" + img).attr("src", "images/plus.png");
			}
		}

	</script>
	
</body>
</html>
