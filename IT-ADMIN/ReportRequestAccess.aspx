<%@ Page Title="" Language="C#" MasterPageFile="~/Layout.Master" AutoEventWireup="true" CodeBehind="ReportRequestAccess.aspx.cs" Inherits="IT_ADMIN.ReportRequestAccess" %>
<%@ Register assembly="Microsoft.ReportViewer.WebForms, Version=15.0.0.0, Culture=neutral, PublicKeyToken=89845DCD8080CC91" namespace="Microsoft.Reporting.WebForms" tagprefix="rsweb" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
	
			<ol class="breadcrumb">
				<li class="breadcrumb-item"><a href="javascript:void(0)">Main Menu</a></li>
				<li class="breadcrumb-item"><a href="javascript:void(0)">Report</a></li>
				<li class="breadcrumb-item active"><a>Request Access</a></li>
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
		<rsweb:ReportViewer ID="ReportViewerRequestAccess" runat="server" Width="100%" Height="100%">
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
								<h4 class="card-title">Report User Request Access</h4>
								
								</div>
								<hr />
								<div class="table-responsive">
									<asp:GridView ID="TableReportRequestAccess" runat="server" CssClass="table table-striped table-bordered zero-configuration text-nowrap" AutoGenerateColumns="False" style="width:100%"
								ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowCommand="TableReportRequestAccess_RowCommand" OnSelectedIndexChanged="TableReportRequestAccess_SelectedIndexChanged">
							<HeaderStyle BackColor="#06183d" ForeColor="White"  />
								<Columns>
								<asp:CommandField ShowSelectButton="True" buttontype="Image" SelectImageUrl="~/images/download_pdf.png" SelectText="Select" ControlStyle-ForeColor="Blue"/>
								<asp:BoundField DataField="ticket_no" HeaderText="Ticket No." />
								<asp:BoundField DataField="RequestBy" HeaderText="RequestBy" />
								<asp:BoundField DataField="Superior" HeaderText="Superior" />
								<asp:BoundField DataField="SystemOwner" HeaderText="SystemOwner" />
								<asp:BoundField DataField="ApproverYunas" HeaderText="ApproverYunas" />
								<asp:BoundField DataField="filing_date" HeaderText="Date of Filing" />
								<asp:BoundField DataField="request_type" HeaderText="Request Type" />
								<asp:BoundField DataField="level_user" HeaderText="Level User" />
								<asp:BoundField DataField="phase_usage" HeaderText="Phase Usage" />
								<asp:BoundField DataField="note" HeaderText="Request Note" />
								<asp:BoundField DataField="YUNAS" HeaderText="YUNAS" />
								<asp:BoundField DataField="EMAIL" HeaderText="EMAIL" />
								<asp:BoundField DataField="FFIS" HeaderText="FFIS" />
								<asp:BoundField DataField="NETWORK ACCESS" HeaderText="NETWORK ACCESS" />
								<asp:BoundField DataField="status_request" HeaderText="Status Request" />
								<asp:BoundField DataField="status_approve" HeaderText="Status Approval" />
								<asp:BoundField DataField="EmailRequester" HeaderText="EmailRequester" />
								<asp:BoundField DataField="DateExecutionEmail" HeaderText="DateExecutionEmail" />
								<asp:BoundField DataField="DateExecutionYunas" HeaderText="DateExecutionYunas" />
								<asp:BoundField DataField="DateExecutionFFIS" HeaderText="DateExecutionFFIS" />
								<asp:BoundField DataField="DateExecutionNetwork" HeaderText="DateExecutionNetwork" />
								<asp:BoundField DataField="login_email" HeaderText="Login email" />
								<asp:BoundField DataField="login_yunas" HeaderText="Login yunas" />
								<asp:BoundField DataField="login_ffis" HeaderText="Login ffis" />
								<asp:BoundField DataField="login_network" HeaderText="Login network" />
								<asp:BoundField DataField="nama_branch" HeaderText="Branch" />
							</Columns>
							</asp:GridView>
								</div>
								</div>
							</div>
						</div>
					</div>
				</div>

	<!-- Generate modal -->
				<%--  <div class="modal fade bs-example-modal-lg" id="mdlRequestAccess" tabindex="-1" role="dialog" aria-hidden="true">
					<div class="modal-dialog modal-lg">
					  <div class="modal-content">

						<div class="modal-header">
						  <h4 class="modal-title" id="myModalLabel1">Please Select Date to Get Report !</h4>
						  <button type="button" class="close" data-dismiss="modal"><span aria-hidden="true">×</span>
						  </button>
						</div>
						<div class="modal-body">
						 <div class="row">
							<div class='col-sm-4'>
							Date From
							<div class="form-group">
							<div class='input-group'>
							<input type="text" id="txtDateFrom" data-validate-length-range="5,15" runat="server" class="form-control input-rounded datepicker1" placeholder="Date From" >
							</div>
							</div>
							</div>

							 <div class='col-sm-4'>
							Date To
							<div class="form-group">
							<div class='input-group'>
							<input type="text" id="txtDateTo" data-validate-length-range="5,15" runat="server" class="form-control input-rounded datepicker1" placeholder="Date To" >
							</div>
							</div>
							</div>


							<div class='col-sm-4'>
							<br />
							<button type="button" onclick="<%=btnSubmit.ClientID %>.click()" class="btn mb-1 btn-rounded btn-success">
							<span class="btn-icon-left"><i class="fa fa-save color-success"></i> </span>Submit</button>
							<asp:Button runat="server" Style="display: none;" ID="btnSubmit" OnClick="btnSubmit_Click"></asp:Button>

							</div>

						</div>
						</div>
						<div class="modal-footer">
						  <button type="button" class="btn btn-secondary" data-dismiss="modal">Close</button>
						  
						</div>
						  
					  </div>
					</div>
</div>--%>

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
			$("[id*=TableReportRequestAccess]").DataTable(
				{
					bLengthChange: true,
					lengthMenu: [[5, 10, -1], [5, 10, "All"]],
					bFilter: true,
					bSort: true,
					bPaginate: true
				});
		});
	</script>
</asp:Content>
