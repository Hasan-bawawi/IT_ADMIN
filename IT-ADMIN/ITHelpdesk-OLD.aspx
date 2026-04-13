<%@ Page Title="" Language="C#" MasterPageFile="~/Layout.Master" AutoEventWireup="true" CodeBehind="ITHelpdesk-OLD.aspx.cs" Inherits="IT_ADMIN.ITHelpdesk" %>
<%@ Register assembly="Microsoft.ReportViewer.WebForms, Version=11.0.0.0, Culture=neutral, PublicKeyToken=89845DCD8080CC91" namespace="Microsoft.Reporting.WebForms" tagprefix="rsweb" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
	<ol class="breadcrumb">
		<li class="breadcrumb-item"><a href="javascript:void(0)">Home</a></li>
		<li class="breadcrumb-item active"><a>IT Helpdesk</a></li>
	</ol>
	<div hidden="hidden">
		<asp:HiddenField ID="hlbID" runat="server" />
	<asp:Label ID="lblNamaBranch" runat="server" Text=""></asp:Label>
		<asp:HiddenField ID="hlbnikreporter" runat="server" />
		<asp:HiddenField ID="hlbnikitsupport" runat="server" />
		<asp:HiddenField ID="hlbemailreporter" runat="server" />
		<asp:HiddenField ID="hlbemailitsupport" runat="server" />
		<asp:ScriptManager ID="ScriptManager1" runat="server">
		</asp:ScriptManager>
		<rsweb:ReportViewer ID="ReportViewerITHelpdesk" runat="server" Width="100%" Height="100%">
		</rsweb:ReportViewer>
	</div>
	
	<div class="container-fluid">
				<div class="row">
					<div class="col-md-12 col-sm-12 ">
						<div class="card">
							<div class="card-body">
								<h4 class="card-title">Input Ticket Helpdesk</h4>
								<hr />
					<div class="clearfix"></div>
				  </div>
	<div class="x_content">
		<div class="container">
			<div class="row">
				<asp:HiddenField ID="HiddenField1" runat="server" />
				<div class='col-sm-3'>
					Report Date
					<div class="form-group">
						<div class='input-group'>
							<input runat="server" id="txtReportDate" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Report Date" required="required" disabled >
							
						</div>
					</div>
				</div>
				<div class='col-sm-3'>
					Ticket No
					<div class="form-group">
						<div class='input-group'>
							<input runat="server" id="txtTicketNo" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Ticket No" required="required" disabled >
							
						</div>
					</div>
				</div>
				<div class='col-sm-6'>
					
					<div class="form-group">
						<div class='input-group'>
								
							</div>
					</div>
				</div>
				

				<div class='col-sm-3'>
					Fullname
					<div class="form-group">
						<div class='input-group'>
							<input runat="server" id="txtFullname" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Fullname" required="required" disabled >
							
						</div>
					</div>
				</div>

				<div class='col-sm-3'>
					Email
					<div class="form-group">
						<div class='input-group'>
							<input runat="server" id="txtEmail" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Email" required="required" disabled >
							
						</div>
					</div>
				</div>

				<div class='col-sm-3'>
					Branch
					<div class="form-group">
						<div class='input-group'>
							<input runat="server" id="txtBranch" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Branch" required="required" disabled >
							
						</div>
					</div>
				</div>

				<div class='col-sm-3'>
					Section
					<div class="form-group">
						<div class='input-group'>
							<input runat="server" id="txtSection" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Section" required="required" disabled >
							
						</div>
					</div>
				</div>

				<div class='col-sm-3'>
					Type
					<div class="form-group">
						<div class='input-group'>
							<asp:DropDownList ID="ddlType" class="form-control custom-select mr-sm-2" AppendDataBoundItems="true"
								runat="server" OnSelectedIndexChanged="ddlType_SelectedIndexChanged" ValidateRequestMode="Enabled">
								<asp:ListItem Enabled="true" Text="Select Type" Value="0"></asp:ListItem>
								<asp:ListItem Text="Inquery" Value="1"></asp:ListItem>
								<asp:ListItem Text="Trouble" Value="2"></asp:ListItem>
							</asp:DropDownList>
						</div>
					</div>
				</div>
				<asp:RequiredFieldValidator ErrorMessage="Required" ControlToValidate="ddlType" InitialValue="0" runat="server" ForeColor="Red" />

				<div class='col-sm-3'>
					Priority
					<div class="form-group">
						<div class='input-group'>
							<asp:DropDownList ID="ddlPriority" class="form-control custom-select mr-sm-2" AppendDataBoundItems="true"
								runat="server" OnSelectedIndexChanged="ddlPriority_SelectedIndexChanged" ValidateRequestMode="Enabled">
								<asp:ListItem Enabled="true" Text="Select Priority" Value="0"></asp:ListItem>
								<asp:ListItem Text="High" Value="1"></asp:ListItem>
								<asp:ListItem Text="Normal" Value="2"></asp:ListItem>
								<asp:ListItem Text="Low" Value="3"></asp:ListItem>
							</asp:DropDownList>
						</div>
					</div>
				</div>
				<asp:RequiredFieldValidator ErrorMessage="Required" ControlToValidate="ddlPriority" InitialValue="0" runat="server" ForeColor="Red" />

				<div class='col-sm-3'>
					Helpdesk PIC
					<div class="form-group">
						<div class='input-group'>
							<asp:DropDownList ID="ddlPICHelpdesk" CssClass="form-control my_select_box" AppendDataBoundItems="true" AutoPostBack = "true"
							runat="server" OnSelectedIndexChanged="ddlPICHelpdesk_SelectedIndexChanged" ValidateRequestMode="Enabled">
							<asp:ListItem Text="" Value=""></asp:ListItem>
							</asp:DropDownList>
						</div>
					</div>
				</div>
				<asp:RequiredFieldValidator ErrorMessage="Required" ControlToValidate="ddlPICHelpdesk" InitialValue="0" runat="server" ForeColor="Red" />

				<div class='col-sm-3'>
					
					<div class="form-group">
						<div class='input-group'>
								
							</div>
					</div>
				</div>
				<div class='col-sm-12'>
					Subject
					<div class="form-group">
						<div class='input-group'>
							<input runat="server" id="txtSubject" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Subject" required="required" >
							
						</div>
					</div>
				</div>

				<div class='col-sm-12'>
					Inquiry
					<div class="form-group">
						<div class='input-group'>
							<textarea class="form-control" id="txtInquiry" runat="server" name="val-inquiry" rows="5" placeholder="What problem you would like to report?" required="required"></textarea>
							
						</div>
					</div>
				</div>

				<div class='col-sm-9'>
					Attachment
					<div class="form-group">
						<div class='input-group'>
							
							<asp:FileUpload ID="FileUpload1" runat="server" ToolTip="Select Only PDF File" />
						</div>
					</div>
				</div>
				
				

				<div class='col-sm-12'>
				<br />
				<button type="button" onclick="<%=btnSubmit.ClientID %>.click()" class="btn mb-1 btn-rounded btn-success">
				<span class="btn-icon-left"><i class="fa fa-save color-success"></i> </span>Submit</button>
				<asp:Button runat="server" Style="display: none;" ID="btnSubmit" OnClick="btnSubmit_Click"></asp:Button>

				</div>

				<div class='col-sm-12'>
					
					<div class="form-group">
						<div class='input-group'>
								
							</div>
					</div>
				</div>

			</div>
		</div>
	</div>
					</div>
				  </div>
				</div>
	</div>

	
	<div class="container-fluid">
				<div class="row">
					<div class="col-12">
						<div class="card">
							<div class="card-body">
								<h4 class="card-title">List History Request IT Helpdesk</h4>
								<hr />
								<div class="table-responsive">
									<asp:GridView ID="TableITHelpdesk" runat="server" CssClass="table table-striped table-bordered zero-configuration" AutoGenerateColumns="False" style="width:100%"
								ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowCommand="TableITHelpdesk_RowCommand" OnSelectedIndexChanged="TableITHelpdesk_SelectedIndexChanged">
							<HeaderStyle BackColor="#06183d" ForeColor="White"  />
								<Columns>
								<%--<asp:CommandField ShowSelectButton="True" buttontype="Image" SelectImageUrl="~/images/cancel.png" SelectText="Edit" ControlStyle-ForeColor="Blue"/>--%>
								<asp:BoundField DataField="ticket_no" HeaderText="Ticket No." />
								<asp:BoundField DataField="Reporter" HeaderText="Reporter" />
								<asp:BoundField DataField="PICHelpdesk" HeaderText="PICHelpdesk" />
								<asp:BoundField DataField="type" HeaderText="Type" />
								<asp:BoundField DataField="priority" HeaderText="Priority" />
								<asp:BoundField DataField="category" HeaderText="Category" />
								<asp:BoundField DataField="subject" HeaderText="Subject" />
								<asp:BoundField DataField="atachment" HeaderText="Atachment" />
								<asp:BoundField DataField="date_report" HeaderText="Date of Report" />
								<asp:BoundField DataField="date_close" HeaderText="Date of Close" />
								<asp:BoundField DataField="status" HeaderText="Status" />
								<asp:BoundField DataField="inquiry" HeaderText="Inquiry" />
								<asp:BoundField DataField="reply" HeaderText="Reply" />
								<asp:BoundField DataField="adm_note" HeaderText="Administrator Note" />
								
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
	
	<%--<script type="text/javascript" src="vendors/date/JS/jquery-1.10.2.min.js"></script>--%>

	<script type="text/javascript">
		$(document).ready(function () {
			$("[id*=TableITHelpdesk]").DataTable(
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
		function showSucces() {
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
			toastr["success"]("SAVE SUCCESS, Ticket Helpdesk Successfully Submited");

		}
	</script>
	
</asp:Content>
