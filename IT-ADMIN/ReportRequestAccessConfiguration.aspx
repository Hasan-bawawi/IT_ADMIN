<%@ Page Title="" Language="C#" MasterPageFile="~/Layout.Master" AutoEventWireup="true" CodeBehind="ReportRequestAccessConfiguration.aspx.cs" Inherits="IT_ADMIN.ReportRequestAccessConfiguration" EnableEventValidation="false" %>
<%@ Register assembly="Microsoft.ReportViewer.WebForms, Version=15.0.0.0, Culture=neutral, PublicKeyToken=89845DCD8080CC91" namespace="Microsoft.Reporting.WebForms" tagprefix="rsweb" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
	<ol class="breadcrumb">
		<li class="breadcrumb-item"><a href="javascript:void(0)">Main Menu</a></li>
		<li class="breadcrumb-item"><a href="javascript:void(0)">Report</a></li>
		<li class="breadcrumb-item active"><a>Request Access Configuration</a></li>
	</ol>

	<div hidden="hidden">
		<asp:HiddenField ID="lblNamaBranch" runat="server" />
		<asp:HiddenField ID="hlbID" runat="server" />
		<asp:HiddenField ID="hlbnikrequester" runat="server" />
		<asp:HiddenField ID="hlbnikapprover" runat="server" />
		<asp:HiddenField ID="hlbnikitsupport" runat="server" />
		<asp:HiddenField ID="hlbemailapprover" runat="server" />
		<asp:HiddenField ID="txtTicketNo" runat="server" />
	</div>
	<div hidden="hidden">
		<asp:ScriptManager ID="ScriptManager1" runat="server">
		</asp:ScriptManager>
		<rsweb:ReportViewer ID="ReportViewerRequestAccessConfig" runat="server" Width="100%" Height="100%">
		</rsweb:ReportViewer>
	</div>

	<div class="container-fluid">
				<div class="row">
					<div class='col-sm-2'>
							Date From
							<div class="form-group">
							<div class='input-group'>
							<input type="text" id="txtDateFrom" data-validate-length-range="5,15" runat="server" class="form-control input-rounded datepicker1" placeholder="Date From" >
							</div>
							</div>
					</div>

					<div class='col-sm-2'>
							Date To
							<div class="form-group">
							<div class='input-group'>
							<input type="text" id="txtDateTo" data-validate-length-range="5,15" runat="server" class="form-control input-rounded datepicker1" placeholder="Date To" >
							</div>
							</div>
					</div>
					
					<div class='col-sm-2'>
					Branch
					<div class="form-group">
						<div class='input-group'>
							<asp:DropDownList ID="ddlBranch" class="form-control custom-select mr-sm-2" AppendDataBoundItems="true"
							runat="server" OnSelectedIndexChanged="ddlBranch_SelectedIndexChanged">
								<asp:ListItem Enabled="true" Text="Select Branch" Value="-1"></asp:ListItem>
								<asp:ListItem Text="YLID-JKT" Value="1"></asp:ListItem>
								<asp:ListItem Text="YLID-CGK" Value="2"></asp:ListItem>
								<asp:ListItem Text="YLID-SUB" Value="3"></asp:ListItem>
								<asp:ListItem Text="YLID-CBT" Value="4"></asp:ListItem>
								<asp:ListItem Text="YLID-SRG" Value="5"></asp:ListItem>
							</asp:DropDownList>
						</div>
					</div>
				</div>
				
					<div class='col-sm-1'>
							.
							<div class="form-group">
							<div class='input-group'>
							<button type="button" class="btn btn-secondary" onclick="<%=btnCheck.ClientID %>.click()">
							<i class="fa fa-check-circle"></i>  Check</button>
							<asp:Button runat="server" Style="display: none;" ID="btnCheck" OnClick="btnCheck_Click"></asp:Button>
							</div>
							</div>
					</div>
					<div class='col-sm-2'>
							.
							<div class="form-group">
							<div class='input-group'>
							<button type="button" onclick="<%=btnGenerateReport.ClientID %>.click()" class="btn btn-secondary">
							<span class="btn-icon-left"><i class="fa fa-download color-success"></i> </span>Generate Report</button>
							<asp:Button runat="server" Style="display: none;" ID="btnGenerateReport" OnClick="btnGenerateReport_Click"></asp:Button>
							</div>
							</div>
					</div>

					

					<div class="col-12">
						<div class="card">
							<div class="card-body">
								<div class="card-header d-sm-flex align-items-center justify-content-between mb-4">
								<h4 class="card-title">Report Access Configuration</h4>
								
								</div>
								<hr />
								<div class="table-responsive">
									<asp:GridView ID="TableReportRequestAccessConfig" runat="server" CssClass="table table-striped table-bordered zero-configuration text-nowrap" AutoGenerateColumns="False" style="width:100%"
								ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowCommand="TableReportRequestAccessConfig_RowCommand" OnRowDataBound="TableReportRequestAccessConfig_RowDataBound" OnSelectedIndexChanged="TableReportRequestAccessConfig_SelectedIndexChanged">
							<HeaderStyle BackColor="#06183d" ForeColor="White"  />
								<Columns>
								<asp:TemplateField headertext="Action">
									<ItemTemplate>
									<asp:Button Text="Download Form" class="btn btn-sm btn-primary shadow-sm" runat="server" CommandName="Form" CommandArgument="<%# Container.DataItemIndex %>" OnClick="DownloadForm_Click" />
									</ItemTemplate>
								</asp:TemplateField>
								<asp:TemplateField HeaderText="Action">
									<ItemTemplate>
									<asp:Button Text="Download Attachment" class="btn btn-sm btn-primary shadow-sm" runat="server" CommandName="Attachment" CommandArgument="<%# Container.DataItemIndex %>" OnClick="DownloadAttachment_Click" />
									</ItemTemplate>
								</asp:TemplateField>
								<asp:BoundField DataField="ticket_no" HeaderText="Ticket No." />
								<asp:BoundField DataField="request_date" HeaderText="Request Date" />
								<asp:BoundField DataField="finish_plan_date" HeaderText="Finish plan date" />
								<asp:BoundField DataField="RequestBy" HeaderText="RequestBy" />
								<asp:BoundField DataField="ApproveBy" HeaderText="ApproveBy" />
								<asp:BoundField DataField="type_device" HeaderText="Tipe Device" />
								<asp:BoundField DataField="detail_device" HeaderText="Detail Device" />
								<asp:BoundField DataField="description" HeaderText="Description" />
								<asp:BoundField DataField="remaks" HeaderText="Remaks" />
								<asp:BoundField DataField="location" HeaderText="Location" />
								<asp:BoundField DataField="status_approve" HeaderText="Status Approve" />
								<asp:BoundField DataField="FileUpload" HeaderText="FileUpload" />
								<asp:BoundField DataField="FileFormat" HeaderText="FileFormat" />
								<asp:BoundField DataField="AttachmentName" HeaderText="AttachmentName" />
								<asp:BoundField DataField="status_config" HeaderText="Status Config" />
								<asp:BoundField DataField="finish_actual_date" HeaderText="Finish actual date" />
								<asp:BoundField DataField="result_config" HeaderText="Result Config" />
							</Columns>
							</asp:GridView>
								</div>
								</div>
							</div>
						</div>
					</div>
				</div>
	

	<!-- Datatables -->
	
	<link href="./plugins/tables/css/datatable/dataTables.bootstrap4.min.css" rel="stylesheet">
	<script src="./plugins/tables/js/jquery.dataTables.min.js"></script>
	<script src="./plugins/tables/js/datatable/dataTables.bootstrap4.min.js"></script>
	<script src="./plugins/tables/js/datatable-init/datatable-basic.min.js"></script>
	
	<script type="text/javascript" src="vendors/date/JS/jquery-1.10.2.min.js"></script>
	
	<script>
		$(document).ready(function () {
			$(".datepicker1").datepicker({ format: 'mm/dd/yyyy', autoclose: true, todayBtn: 'linked' })
		});
	</script>
	<script type="text/javascript">
		$(document).ready(function () {
			$("[id*=TableReportRequestAccessConfig]").DataTable(
				{
					bLengthChange: true,
					lengthMenu: [[5, 10, -1], [5, 10, "All"]],
					bFilter: true,
					bSort: true,
					bPaginate: true
				});
		});
	</script>
	<script>
		function showError() {
			toastr.options = {
				"closeButton": true,
				"debug": false,
				"progressBar": true,
				"preventDuplicates": false,
				"positionClass": "toast-bottom-right",
				"showDuration": "400",
				"hideDuration": "1000",
				"timeOut": "7000",
				"extendedTimeOut": "1000",
				"showEasing": "swing",
				"hideEasing": "linear",
				"showMethod": "fadeIn",
				"hideMethod": "fadeOut"
			}
			toastr["error"]("Download Failed, Attachment Not Found!");

		}
	</script>
</asp:Content>
