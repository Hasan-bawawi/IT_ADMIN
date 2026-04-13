<%@ Page Title="" Language="C#" MasterPageFile="~/Layout.Master" AutoEventWireup="true" CodeBehind="ReportRequestOnSystem.aspx.cs" Inherits="IT_ADMIN.ReportRequestOnSystem" EnableEventValidation="false"%>
<%@ Register assembly="Microsoft.ReportViewer.WebForms, Version=15.0.0.0, Culture=neutral, PublicKeyToken=89845DCD8080CC91" namespace="Microsoft.Reporting.WebForms" tagprefix="rsweb" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
	
			<ol class="breadcrumb">
				<li class="breadcrumb-item"><a href="javascript:void(0)">Main Menu</a></li>
				<li class="breadcrumb-item"><a href="javascript:void(0)">Report</a></li>
				<li class="breadcrumb-item active"><a>Request On System</a></li>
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
		<rsweb:ReportViewer ID="ReportViewerRequestOnSystem" runat="server" Width="100%" Height="100%">
		</rsweb:ReportViewer>
		<rsweb:ReportViewer ID="ReportViewerDetailProjectTimeTable" runat="server" Width="100%" Height="100%">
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
								<h4 class="card-title">Report User Request On System</h4>
								
							</div>
								<hr />
								<div class="table-responsive">
									<asp:GridView ID="TableReportRequestOnSystem" runat="server" CssClass="table table-striped table-bordered zero-configuration text-nowrap" AutoGenerateColumns="False" style="width:100%"
								ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowCommand="TableReportRequestOnSystem_RowCommand" OnRowDataBound="TableReportRequestOnSystem_RowDataBound" OnSelectedIndexChanged="TableReportRequestOnSystem_SelectedIndexChanged">
							<HeaderStyle BackColor="#06183d" ForeColor="White"  />
								<Columns>
								
								<asp:TemplateField headertext="Download Form">
									<ItemTemplate>
									<asp:Button Text="Download Form" class="btn btn-sm btn-primary shadow-sm" runat="server" CommandName="Form" CommandArgument="<%# Container.DataItemIndex %>" OnClick="DownloadForm_Click" />
									</ItemTemplate>
								</asp:TemplateField>
								<asp:TemplateField HeaderText="Download Time Table">
									<ItemTemplate>
									<asp:Button Text="Download Time Table" class="btn btn-sm btn-primary shadow-sm" runat="server" CommandName="TimeTable" CommandArgument="<%# Container.DataItemIndex %>" OnClick="DownloadTimeTable_Click" />
									</ItemTemplate>
								</asp:TemplateField>
								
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
				 <%-- <div class="modal fade bs-example-modal-lg" id="mdlRequestOnSystem" tabindex="-1" role="dialog" aria-hidden="true">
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
	
</asp:Content>
