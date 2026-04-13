<%@ Page Title="" Language="C#" MasterPageFile="~/Layout.Master" AutoEventWireup="true" CodeBehind="MasterBranch.aspx.cs" Inherits="IT_ADMIN.MasterBranch" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
	<ol class="breadcrumb">
		<li class="breadcrumb-item"><a href="javascript:void(0)">Master Data</a></li>
		<li class="breadcrumb-item active"><a>Master Branch</a></li>
	</ol>

	<div class="container-fluid">
				<div class="row">
					<div class="col-md-12 col-sm-12 ">
						<div class="card">
							<div class="card-body">
								<h4 class="card-title">Data Master Branch</h4>
								<hr />
					<div class="clearfix"></div>
				  </div>
				 <div class="x_content">
					 <div class="container">
			<div class="row">

				<div class='col-sm-3'>
					Code
					<div class="form-group">
						<div class='input-group'>
							<input runat="server" id="txtCode" style="text-transform:uppercase;" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Code" required="required" disabled>
							
						</div>
					</div>
				</div>
				<div class='col-sm-3'>
					Branch Name
					<div class="form-group">
						<div class='input-group'>
							<input runat="server" id="txtBranchName" style="text-transform:uppercase;" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Branch Name" required="required" >
							
						</div>
					</div>
				</div>
				<div class='col-sm-6'>
							<button type="button" onclick="<%=btnSave.ClientID %>.click()" class="btn mb-1 btn-rounded btn-success">
							<span class="btn-icon-left"><i class="fa fa-save color-success"></i> </span>Save</button>
							<asp:Button runat="server" Style="display: none;" ID="btnSave" OnClick="btnSave_Click"></asp:Button>

							<button type="button" onclick="<%=btnUpdate.ClientID %>.click()" class="btn mb-1 btn-rounded btn-secondary">
							<span class="btn-icon-left"><i class="fa fa-refresh color-secondary"></i> </span>Update</button>
							<asp:Button runat="server" Style="display: none;" ID="btnUpdate" OnClick="btnUpdate_Click"></asp:Button>
							
							<button type="button" onclick="<%=btnDelete.ClientID %>.click()" class="btn mb-1 btn-rounded btn-warning">
							<span class="btn-icon-left"><i class="fa fa-remove color-warning"></i> </span>Delete</button>
							<asp:Button runat="server" Style="display: none;" ID="btnDelete" OnClick="btnDelete_Click"></asp:Button>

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
								<h4 class="card-title">Table Data Branch</h4>
								<hr />
								<div class="table-responsive">
									<asp:GridView ID="TableBranch" runat="server" CssClass="table table-striped table-bordered" AutoGenerateColumns="False" style="width:100%"
								ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowCommand="TableBranch_RowCommand" OnSelectedIndexChanged="TableBranch_SelectedIndexChanged">
							<HeaderStyle BackColor="#06183d" ForeColor="White"  />
								<Columns>
							<asp:CommandField ShowSelectButton="True" buttontype="Image" SelectImageUrl="~/images/edit.png" SelectText="Edit" ControlStyle-ForeColor="Blue"/>
							<asp:BoundField DataField="id_kategori" HeaderText="Code" />
							<asp:BoundField DataField="nama_kategori" HeaderText="Category" />
								
							</Columns>
							</asp:GridView>
								</div>
								</div>
							</div>
						</div>
					</div>
				</div>
	 
	
	<!-- PNotify -->
	<link href="vendors/pnotify/dist/pnotify.css" rel="stylesheet">
	<link href="vendors/pnotify/dist/pnotify.buttons.css" rel="stylesheet">
	<link href="vendors/pnotify/dist/pnotify.nonblock.css" rel="stylesheet">
	<script src="vendors/pnotify/dist/pnotify.js"></script>
	<script src="vendors/pnotify/dist/pnotify.buttons.js"></script>
	<script src="vendors/pnotify/dist/pnotify.nonblock.js"></script>
	<script type="text/javascript">
		function Func() {
			new PNotify({
				title: 'Saved',
				text: 'Your data has been successfully submitted!',
				type: 'success',
				styling: 'bootstrap3',
				addclass: 'dark'
			},
				function redirect() {
					window.location.href = 'Categories.aspx';
				}
			);
		}
	</script>

	<script type="text/javascript">
		function Func2() {
			new PNotify({
				title: 'Updated',
				text: 'Your data has been successfully submitted!',
				type: 'info',
				styling: 'bootstrap3',
				addclass: 'dark'
			},
				function redirect() {
					window.location.href = 'Categories.aspx';
				}
			);
		}
	</script>
	
	<script type="text/javascript">
		function Func3() {
			new PNotify({
				title: 'Deleted',
				text: 'Your data has been deleted successfully!',
				type: 'error',
				styling: 'bootstrap3',
				addclass: 'dark'
			},
				function redirect() {
					window.location.href = 'Categories.aspx';
				}
			);
		}
	</script>


	<script type="text/javascript">
		function Func1() {
			swal('Login Failed!', 'You must enter a correct Username and/or Password. Please try again.', 'error');
		}
	</script>
	<!-- Datatables -->
	
	<link href="./plugins/tables/css/datatable/dataTables.bootstrap4.min.css" rel="stylesheet">
	<script src="./plugins/tables/js/jquery.dataTables.min.js"></script>
	<script src="./plugins/tables/js/datatable/dataTables.bootstrap4.min.js"></script>
	<script src="./plugins/tables/js/datatable-init/datatable-basic.min.js"></script>

	<script type="text/javascript" src="vendors/date/JS/jquery-1.10.2.min.js"></script>

	<script type="text/javascript">
		$(document).ready(function () {
			$("[id*=TableCategories]").DataTable(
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
