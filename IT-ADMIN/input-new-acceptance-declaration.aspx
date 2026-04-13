<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="input-new-acceptance-declaration.aspx.cs" Inherits="IT_ADMIN.input_new_acceptance_declaration" %>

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
	<link href="./plugins/bootstrap-material-datetimepicker/css/bootstrap-material-datetimepicker.css" rel="stylesheet">
	 <!-- Pignose Calender -->
	<link href="./plugins/pg-calendar/css/pignose.calendar.min.css" rel="stylesheet">
	<!-- Page plugins css -->
	<link href="./plugins/clockpicker/dist/jquery-clockpicker.min.css" rel="stylesheet">
	<!-- Color picker plugins css -->
	<link href="./plugins/jquery-asColorPicker-master/css/asColorPicker.css" rel="stylesheet">
	<!-- Date picker plugins css -->
	<link href="./plugins/bootstrap-datepicker/bootstrap-datepicker.min.css" rel="stylesheet">
	<!-- Daterange picker plugins css -->
	<link href="./plugins/timepicker/bootstrap-timepicker.min.css" rel="stylesheet">
	<link href="./plugins/bootstrap-daterangepicker/daterangepicker.css" rel="stylesheet">

	<link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/sweetalert/1.1.3/sweetalert.css" />
	<script src="https://cdnjs.cloudflare.com/ajax/libs/sweetalert/1.1.3/sweetalert.min.js"></script>
	
	<link href="OtherThemes/acorn/scripts/sweetalert.css" rel="stylesheet" />

	<script type="text/javascript">
		function Func() {
			swal({
				title: 'Save Success',
				text: 'Acceptance Declaration Successfully Created',
				timer: '2000',
				type: 'success',
				showConfirmButton: false,
				html: true
			},
				function redirect() {
					window.close();
				}
			);
		}
	</script>
	
</head>
<body>
	<form id="form1" runat="server">
		<div hidden="hidden">
			<asp:Label ID="lblNamaBranch" runat="server" Text=""></asp:Label>
			<asp:HiddenField ID="HiddenField2" runat="server" />
			<asp:HiddenField ID="hlbID" runat="server" />
			<asp:HiddenField ID="hlbnikreceived" runat="server" />
			<asp:HiddenField ID="hlbnikapprover" runat="server" />
			<asp:HiddenField ID="hlbnikgiven" runat="server" />
			<asp:HiddenField ID="hlbemailapprover" runat="server" />
			<asp:HiddenField ID="hlbJmlStock" runat="server" />
			<asp:HiddenField ID="hlbStatusItem" runat="server" />
			<asp:HiddenField ID="hlbEmailreceivedr" runat="server" />
			<asp:HiddenField ID="hlbemailgiven" runat="server" />
			<asp:HiddenField ID="hlbTittle" runat="server" />
			<asp:HiddenField ID="hlbBranch" runat="server" />
		</div>
		<div id="root">
			<div id="nav" class="nav-container d-flex">
		<div class="nav-content d-flex">
		  <!-- Logo Start -->
		  <div class="logo position-relative">
			<a href="#">
			  <!-- Logo can be added directly -->
			  <h1 class="mb-0 pb-0 display-4" id="title" style="color:#ffffff;">Create Acceptance Declaration</h1>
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
				<div runat="server" class="card-box">
					<div class="row no-print">
						<div class='col-sm-3'>
						Form No
						<div class="form-group">
							<div class='input-group'>
								<input runat="server" id="txtFormNo" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Form No" required="required" disabled >
								
							</div>
						</div>
						</div>
	
						<div class='col-sm-3'>
							Request Date
							<div class="form-group">
								<div class='input-group'>
										<%--<input type="text" id="" data-validate-length-range="5,15" runat="server" class="form-control input-rounded datepicker1" placeholder="Request Date" >--%>
										<input type="text" id="txtReqDate" data-validate-length-range="5,15" runat="server" class="form-control input-rounded datepicker1" placeholder="Request Date" >
									</div>
							</div>
						</div>
	
						<div class='col-sm-6'>
						
							<div class="form-group">
								<div class='input-group'>
									
									</div>
							</div>
						</div>

						<div>
							<br />
						</div>

						<div class='col-sm-3'>
						NIK
						<div class="form-group">
							<div class='input-group'>
								<input runat="server" id="txtNikRecivied" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Enter NIK" required="required" >
							</div>
						</div>
						</div>

						<div class='col-sm-3'>
							Branch
							<div class="form-group">
								<div class='input-group'>
									<asp:DropDownList ID="ddlBranch" class="form-control select2" AppendDataBoundItems="true"
									runat="server" OnSelectedIndexChanged="ddlBranch_SelectedIndexChanged">
										<asp:ListItem Enabled="true" Text="Select Branch" Value="-1"></asp:ListItem>
										<asp:ListItem Text="YLID-JKT" Value="1"></asp:ListItem>
										<asp:ListItem Text="YLID-CGK" Value="2"></asp:ListItem>
										<asp:ListItem Text="YLID-SUB" Value="3"></asp:ListItem>
										<asp:ListItem Text="YLID-SRG" Value="4"></asp:ListItem>
										<asp:ListItem Text="YLID-CBT" Value="5"></asp:ListItem>
									</asp:DropDownList>
								</div>
							</div>
						</div>

						<div class='col-sm-6'>
						
							<div class="form-group">
								<div class='input-group'>
									
									</div>
							</div>
						</div>

						<div>
							<br />
						</div>
	
						<div class='col-sm-3'>
							Item
							<div class="form-group">
								<div class='input-group'>
									<asp:DropDownList ID="ddlItem" class="form-control custom-select mr-sm-2" AppendDataBoundItems="true"
									runat="server" OnSelectedIndexChanged="ddlItem_SelectedIndexChanged">
										<asp:ListItem Enabled="true" Text="Select Item" Value="-1"></asp:ListItem>
										<asp:ListItem Text="LAPTOP" Value="1"></asp:ListItem>
										<asp:ListItem Text="PC" Value="2"></asp:ListItem>
										<asp:ListItem Text="PHONE" Value="3"></asp:ListItem>
										<asp:ListItem Text="PRINTER" Value="4"></asp:ListItem>
										<asp:ListItem Text="MODEM" Value="4"></asp:ListItem>
					
									</asp:DropDownList>
								</div>
							</div>
						</div>
	
						<div class='col-sm-3'>
							Computer Name/IMEI
							<div class="form-group">
								<div class='input-group'>
									<input runat="server" id="txtCompName" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Computer Name/IMEI" required="required" >
								
								</div>
							</div>
						</div>
	
						<div class='col-sm-3'>
							No.Asset/SN
							<div class="form-group">
								<div class='input-group'>
									<input runat="server" id="txtNoAsset" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="No.Asset/SN" required="required" >
								
								</div>
							</div>
						</div>
	
						<div class='col-sm-3'>
							Type/Merk
							<div class="form-group">
								<div class='input-group'>
									<input runat="server" id="txtType" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Type/Merk" required="required" >
								
								</div>
							</div>
						</div>

						<div>
							<br />
						</div>
	
						<div class='col-sm-3'>
							Processor
							<div class="form-group">
								<div class='input-group'>
									<input runat="server" id="txtProcessor" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Processor" required="required" >
								
								</div>
							</div>
						</div>
	
						<div class='col-sm-3'>
							Memory/RAM
							<div class="form-group">
								<div class='input-group'>
									<input runat="server" id="txtMemmory" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Memory/RAM" required="required" >
								
								</div>
							</div>
						</div>

						<div class='col-sm-3'>
							Harddisk/SSD
							<div class="form-group">
								<div class='input-group'>
									<input runat="server" id="txtHdd" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Harddisk/SSD" required="required" >
								
								</div>
							</div>
						</div>
					
						<div class='col-sm-3'>
							Type of Accessoriess
							<div class="form-group">
								<div class='input-group'>
									<div class="form-check mb-3">
										<label><asp:CheckBox runat="server" ID="ckCharger"/>CHARGER</label>
									</div>
									<div class="form-check mb-3">
										<label><asp:CheckBox runat="server" ID="ckBag"/>BAG</label>
									</div>
									<div class="form-check mb-3">
										<label><asp:CheckBox runat="server" ID="ckMouse"/>MOUSE</label>
									</div>
									<div class="form-check mb-3">
										<label><asp:CheckBox runat="server" ID="ckheadset"/>HEADSET</label>
									</div>
								
								</div>				
								</div>
					   </div>
						<div class='col-sm-4'>
							Additional Aplication
							<div class="form-group">
								<div class='input-group'>
									<div class="form-check mb-3">
										<label><asp:CheckBox runat="server" ID="ckIntune"/>INTUNE</label>
									</div>
									<div class="form-check mb-3">
										<label><asp:CheckBox runat="server" ID="ckOffice365"/>OFFICE 365</label>
									</div>
									<div class="form-check mb-3">
										<label><asp:CheckBox runat="server" ID="ckOther"/>OTHER</label>
									</div>
							
								</div>				
								</div>
					   </div>

						<div>
							<br />
						</div>
	
						<div class='col-sm-12'>
							Remaks
							<div class="form-group">
								<div class='input-group'>
									<input runat="server" id="txtRemaks" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Remaks" required="required" >
								
								</div>
							</div>
						</div>

						<div>
							<br />
						</div>
	

					<div class='col-sm-3'>
						Acknowledged by
						<div class="input-group">
							<asp:DropDownList ID="ddlAcknowledge" CssClass="form-control my_select_box" AppendDataBoundItems="true" AutoPostBack = "true"
							runat="server" OnSelectedIndexChanged="ddlAcknowledge_SelectedIndexChanged">
							<asp:ListItem Text="" Value=""></asp:ListItem>
							</asp:DropDownList>
							</div>
					</div>

					<div class='col-sm-3'>
					Given By
					<div class="form-group">
						<div class='input-group'>
							<asp:DropDownList ID="ddlGivenBy" CssClass="form-control my_select_box" AppendDataBoundItems="true" AutoPostBack = "true"
							runat="server" OnSelectedIndexChanged="ddlGivenBy_SelectedIndexChanged">
							<asp:ListItem Text="" Value=""></asp:ListItem>
							</asp:DropDownList>
						</div>
					</div>
					</div>
	
					

					<div>
						<br />
						<br />
					</div>
					
					<div class='col-sm-3'>
							
					<button type="button" onclick="<%=btnSave.ClientID %>.click()" class="btn mb-1 btn-rounded btn-success">
					<span class="btn-icon-left"><i class="fa fa-save color-success"></i> </span>Save</button>
					<asp:Button runat="server" Style="display: none;" ID="btnSave" OnClick="btnSave_Click"></asp:Button>
	
					 </div>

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

	<script src="./plugins/moment/moment.js"></script>
	<script src="./plugins/bootstrap-material-datetimepicker/js/bootstrap-material-datetimepicker.js"></script>
	<!-- Clock Plugin JavaScript -->
	<script src="./plugins/clockpicker/dist/jquery-clockpicker.min.js"></script>
	<!-- Color Picker Plugin JavaScript -->
	<script src="./plugins/jquery-asColorPicker-master/libs/jquery-asColor.js"></script>
	<script src="./plugins/jquery-asColorPicker-master/libs/jquery-asGradient.js"></script>
	<script src="./plugins/jquery-asColorPicker-master/dist/jquery-asColorPicker.min.js"></script>
	<!-- Date Picker Plugin JavaScript -->
	<script src="./plugins/bootstrap-datepicker/bootstrap-datepicker.min.js"></script>
	<!-- Date range Plugin JavaScript -->
	<script src="./plugins/timepicker/bootstrap-timepicker.min.js"></script>
	<script src="./plugins/bootstrap-daterangepicker/daterangepicker.js"></script>
	<script src="./plugins/moment/moment.js"></script>
	<script src="./plugins/bootstrap-material-datetimepicker/js/bootstrap-material-datetimepicker.js"></script>

	<script src="./js/plugins-init/form-pickers-init.js"></script>
	<script src="./plugins/pg-calendar/js/pignose.calendar.min.js"></script>
	<script src="OtherThemes/acorn/scripts/sweetalert.js"></script>
	<script src="OtherThemes/acorn/scripts/sweetalert.min.js"></script>

	<script>
		$(document).ready(function () {
			$(".datepicker1").datepicker({ format: 'mm/dd/yyyy', autoclose: true, todayBtn: 'linked' })
		});
	</script>
</body>
</html>
