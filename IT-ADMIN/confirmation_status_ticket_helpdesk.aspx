<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="confirmation_status_ticket_helpdesk.aspx.cs" Inherits="IT_ADMIN.confirmation_status_ticket_helpdesk" Async="true" %>
<%@ Register assembly="Microsoft.ReportViewer.WebForms, Version=15.0.0.0, Culture=neutral, PublicKeyToken=89845DCD8080CC91" namespace="Microsoft.Reporting.WebForms" tagprefix="rsweb" %>

<!DOCTYPE html>

<html>
<head runat="server">
	<meta charset="UTF-8" />
	<meta name="viewport" content="width=device-width, initial-scale=1, maximum-scale=1" />
	<title>IT Helpdesk | PT. Yusen Logistics Indonesia </title>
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

	<link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/sweetalert/1.1.3/sweetalert.css" />
	<script src="https://cdnjs.cloudflare.com/ajax/libs/sweetalert/1.1.3/sweetalert.min.js"></script>
	
	<link href="OtherThemes/acorn/scripts/sweetalert.css" rel="stylesheet" />
	
	<script type="text/javascript">
		function Func() {
			swal({
				title: 'SAVE SUCCESS',
				text: 'Confirmation Ticket Successfully',
				timer: '2000',
				type: 'success',
				showConfirmButton: false,
				html: true
			},
				function redirect() {
					window.location.href = 'ITHelpdesk.aspx';
				}
			);
		}
	</script>

	<script type="text/javascript">
		function PICNotSelect() {
			swal('Submit Ticket Failed!', 'Please Select PIC Helpdesk ', 'error');
		}
	</script>

	<script type="text/javascript">
		function TypeNotSelect() {
			swal('Submit Ticket Failed!', 'Please Select Type ', 'error');
		}
	</script>

	<script type="text/javascript">
		function PriorityNotSelect() {
			swal('Submit Ticket Failed!', 'Please Select Priority ', 'error');
		}
	</script>
	<script type="text/javascript">
		function NotifNIKDoesntExist() {
			swal('NIK doesnt exist!', 'Please contact IT Admin ', 'error');
		}
	</script>

	
</head>
<body>
	<form id="form1" runat="server">
		<div hidden="hidden">
		<asp:HiddenField ID="hlbID" runat="server" />
	<asp:Label ID="lblNamaBranch" runat="server" Text=""></asp:Label>
		
		<asp:HiddenField ID="txtType" runat="server" />
		<asp:HiddenField ID="hlbemailreporter" runat="server" />
		<asp:HiddenField ID="txtPriority" runat="server" />
		<asp:ScriptManager ID="ScriptManager1" runat="server">
		</asp:ScriptManager>
		<rsweb:ReportViewer ID="ReportViewerITHelpdesk" runat="server" Width="100%" Height="100%">
		</rsweb:ReportViewer>
	</div>
		<div id="root">
			<div id="nav" class="nav-container d-flex">
		<div class="nav-content d-flex">
		  <!-- Logo Start -->
		  <div class="logo position-relative">
			<a href="#">
			  <!-- Logo can be added directly -->
			  <h1 class="mb-0 pb-0 display-4" id="title" style="color:#ffffff;">IT Helpdesk - Confirmation Ticket</h1>
			</a>
		  </div>
		<div class="col-12 col-sm-6 d-flex align-items-start justify-content-end">
			 <button class="btn btn-quaternary mb-1 hover-scale-up active-scale-down" type="button" onclick="<%=btnCloseTicket.ClientID %>.click()">Close Ticket Here</button>
			<asp:Button runat="server" Style="display: none;" ID="btnCloseTicket" OnClick="btnCloseTicket_Click"></asp:Button>
		</div>
		</div>
		<div class="nav-shadow"></div>
	  </div>
		
	  <main>
		<h2 class="small-title">Information Ticket</h2>
			<div class="card">
				<div class="card-body">
					<div class="row">
					<div class='col-sm-3'>
						Ticket No
						<div class="form-group">
							<div class='input-group'>
								<input runat="server" id="txtTicketNo" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Ticket No" required="required" disabled >
							</div>
						</div>
					</div>
					<div class='col-sm-3'>
						Reporter
						<div class="form-group">
							<div class='input-group'>
								<input runat="server" id="txtReporter" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Reporter" required="required" disabled >
							</div>
						</div>
					</div>
					<div class='col-sm-3'>
						PIC Helpdesk
						<div class="form-group">
							<div class='input-group'>
								<input runat="server" id="txtPICHelpdesk" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="PIC Helpdesk" required="required" disabled >
							</div>
						</div>
					</div>
					<div class='col-sm-3'>
						Category
						<div class="form-group">
							<div class='input-group'>
								<input runat="server" id="txtCategory" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Category" required="required" disabled >
							</div>
						</div>
					</div>
					<div class='col-sm-12'><br /></div>
					<div class='col-sm-3'>
						Date of Report
						<div class="form-group">
							<div class='input-group'>
								<input runat="server" id="txtDateReport" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Date of Report" required="required" disabled >
							</div>
						</div>
					</div>
					<div class='col-sm-3'>
						Start Date
						<div class="form-group">
							<div class='input-group'>
								<input runat="server" id="txtStartDate" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Start Date" required="required" disabled >
							</div>
						</div>
					</div>
					<div class='col-sm-3'>
						Date of Closed
						<div class="form-group">
							<div class='input-group'>
								<input runat="server" id="txtDateClose" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Date of Closed" required="required" disabled >
							</div>
						</div>
					</div>
					<div class='col-sm-3'>
						Ticket Status By IT
						<div class="form-group">
							<div class='input-group'>
								<input runat="server" id="txtStatusTicket" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Ticket Status" required="required" disabled >
							</div>
						</div>
					</div>
					<div class='col-sm-12'><br /></div>
					<div class='col-sm-12'>
					Subject
					<div class="form-group">
						<div class='input-group'>
							<input runat="server" id="txtSubject" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Subject" required="required" disabled>
							
						</div>
					</div>
					</div>
					<div class='col-sm-12'>
					Inquiry
					<div class="form-group">
						<div class='input-group'>
							<textarea class="form-control" id="txtInquiry" runat="server" name="val-inquiry" rows="5" placeholder="What problem you would like to report?" required="required" disabled></textarea>
							
						</div>
					</div>
					</div>
					<div class='col-sm-12'>
					Reply
					<div class="form-group">
						<div class='input-group'>
							<textarea class="form-control" id="txtReply" runat="server" name="val-inquiry" rows="5" placeholder="Respond to the problem..." required="required" disabled></textarea>
							
						</div>
					</div>
					</div>
					<div class='col-sm-12'>
						Administrator Note
						<div class="form-group">
							<div class='input-group'>
								<textarea class="form-control" id="txtAdmNote" runat="server" name="val-inquiry" rows="5" placeholder="Give a note to the Reporter..." required="required" disabled></textarea>
							
							</div>
						</div>
					</div>
				</div>
			</div>
		</div>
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
	<script src="OtherThemes/acorn/scripts/sweetalert.js"></script>
	<script src="OtherThemes/acorn/scripts/sweetalert.min.js"></script>
</body>
</html>
