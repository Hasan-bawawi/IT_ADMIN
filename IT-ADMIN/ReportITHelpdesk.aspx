<%@ Page Title="" Language="C#" MasterPageFile="~/Layout.Master" AutoEventWireup="true" CodeBehind="ReportITHelpdesk.aspx.cs" Inherits="IT_ADMIN.ReportITHelpdesk" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
	<ol class="breadcrumb">
		<li class="breadcrumb-item"><a href="javascript:void(0)">Main Menu</a></li>
		<li class="breadcrumb-item"><a href="javascript:void(0)">Report</a></li>
		<li class="breadcrumb-item active"><a>IT Helpdesk</a></li>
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
					
					<%--<div class='col-sm-2'>
					Type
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
				</div>--%>
				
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
								<h4 class="card-title">Report User Request Item</h4>
								
								</div>
								<hr />
								<div class="table-responsive">
									<asp:GridView ID="TableReportITHelpdesk" runat="server" CssClass="table table-striped table-bordered zero-configuration text-nowrap" AutoGenerateColumns="False" style="width:100%"
								ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowCommand="TableReportITHelpdesk_RowCommand" OnSelectedIndexChanged="TableReportITHelpdesk_SelectedIndexChanged">
							<HeaderStyle BackColor="#06183d" ForeColor="White"  />
								<Columns>
								<%--<asp:CommandField ShowSelectButton="True" buttontype="Image" SelectImageUrl="~/images/download_pdf.png" SelectText="Select" ControlStyle-ForeColor="Blue"/>--%>
								<asp:BoundField DataField="TicketNo" HeaderText="Ticket No." />
								<asp:BoundField DataField="Type" HeaderText="Type" />
								<asp:BoundField DataField="Priority" HeaderText="Priority" />
								<asp:BoundField DataField="DateReport" HeaderText="Date & time Report" />
								<asp:BoundField DataField="Reporter" HeaderText="Reporter" />
								<asp:BoundField DataField="Branch" HeaderText="Branch" />
								<asp:BoundField DataField="Section" HeaderText="Section" />
								<asp:BoundField DataField="Category" HeaderText="Category" />
								<asp:BoundField DataField="Subject" HeaderText="Subject" />
								<asp:BoundField DataField="Inquiry" HeaderText="Inquiry" />
								<asp:BoundField DataField="Reply" HeaderText="Reply" />
								<asp:BoundField DataField="AdministratorNote" HeaderText="Administrator Note" />
								<asp:BoundField DataField="Status" HeaderText="Status" />
								<asp:BoundField DataField="DateClosed" HeaderText="Date & time Closed" />
								<asp:BoundField DataField="PICHelpdesk" HeaderText="PIC Helpdesk" />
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
			$("[id*=TableReportITHelpdesk]").DataTable(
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
