<%@ Page Title="" Language="C#" MasterPageFile="~/Layout.Master" AutoEventWireup="true" CodeBehind="OpenStcokDefault.aspx.cs" Inherits="IT_ADMIN.OpenStcokDefault" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .page-head {
            background-color: #06183d; /* Change this to your desired background color */
            color: white; /* Text color for the header */
            padding: 1px 2.938rem; /* Optional padding for the header */
            height: 182px;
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
            <h1 class="page-header text-overflow" style="color: white;">Open Stock Default</h1>
        </div>
        <ol class="breadcrumb">
            <li class="breadcrumb-item"><a href="javascript:void(0)">IT Goods Stock</a></li>
            <li class="breadcrumb-item"><a href="javascript:void(0)">Master Data</a></li>
            <li class="breadcrumb-item active"><a>Open Stock Default</a></li>
        </ol>
    </div>


    <div hidden="hidden">
        <asp:Label ID="lblNamaBranch" runat="server" Text=""></asp:Label>
    </div>
    <div class="container-fluid">
        <div class="row">
            <div class="col-md-12 col-sm-12 ">
                <div class="card custom-card-body">
                    <div class="card-body">
                        <h4 class="card-title">INPUT DATA STOCK DEFAULT</h4>
                        <hr />
                        <div class="clearfix"></div>
                    </div>
                    <div class="x_content">
                        <div class="container">
                            <div class="row">
                                <asp:HiddenField ID="hlbID" runat="server" />
                                <asp:HiddenField ID="hblIDKategori" runat="server" />
                                <div class='col-sm-3'>
                                    Item Code
					<div class="input-group">

                        <input runat="server" id="txtKodeBarang" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Item Code" required="required" disabled>
                        <div class="input-group-append">
                            <button type="button" class="btn btn-secondary" onclick="<%=btnAdd.ClientID %>.click()">
                                <i class="fa fa-plus-circle"></i>Add</button>
                            <asp:Button runat="server" Style="display: none;" ID="btnAdd" OnClick="btnAdd_Click"></asp:Button>
                        </div>
                    </div>
                                </div>
                                <div class='col-sm-9'>

                                    <div class="form-group">
                                        <div class='input-group'>
                                        </div>
                                    </div>
                                </div>

                                <div class='col-sm-3'>
                                    Item Name
					<div class="form-group">
                        <div class='input-group'>
                            <input runat="server" id="txtItemName" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Item Name" required="required" disabled>
                        </div>
                    </div>
                                </div>
                                <div class='col-sm-3'>
                                    Merk
					<div class="form-group">
                        <div class='input-group'>
                            <input runat="server" id="txtMerk" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Merk" required="required" disabled>
                        </div>
                    </div>
                                </div>
                                <div class='col-sm-3'>
                                    Type
					<div class="form-group">
                        <div class='input-group'>
                            <input runat="server" id="txtType" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Type" required="required" disabled>
                        </div>
                    </div>
                                </div>
                                <div class='col-sm-3'>
                                    Quantity
					<div class="form-group">
                        <div class='input-group'>
                            <input runat="server" id="txtJumlahItem" data-validate-length-range="5,15" type="number" class="form-control input-rounded" placeholder="Quantity" required="required" value="0" onkeypress="return isNumberKey(event)">
                        </div>
                    </div>
                                </div>

                                <div class='col-sm-6'>
                                    <button type="button" onclick="<%=btnSave.ClientID %>.click()" class="btn mb-1 btn-rounded btn-success">
                                        <span class="btn-icon-left"><i class="fa fa-save color-success"></i></span>Save</button>
                                    <asp:Button runat="server" Style="display: none;" ID="btnSave" OnClick="btnSave_Click"></asp:Button>

                                    <%--<button type="button" onclick="<%=btnUpdate.ClientID %>.click()" class="btn mb-1 btn-rounded btn-secondary">
							<span class="btn-icon-left"><i class="fa fa-refresh color-secondary"></i> </span>Update</button>
							<asp:Button runat="server" Style="display: none;" ID="btnUpdate" OnClick="btnUpdate_Click"></asp:Button>
							
							<button type="button" onclick="<%=btnDelete.ClientID %>.click()" class="btn mb-1 btn-rounded btn-warning">
							<span class="btn-icon-left"><i class="fa fa-remove color-warning"></i> </span>Delete</button>
							<asp:Button runat="server" Style="display: none;" ID="btnDelete" OnClick="btnDelete_Click"></asp:Button>--%>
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
                        <h4 class="card-title">Table Data Stock</h4>
                        <hr />
                        <div class="table-responsive">
                            <asp:GridView ID="TableInfoStock" runat="server" CssClass="table table-striped table-bordered zero-configuration" AutoGenerateColumns="False" Style="width: 100%"
                                ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowDataBound="TableInfoStock_RowDataBound" OnRowCommand="TableInfoStock_RowCommand" OnSelectedIndexChanged="TableInfoStock_SelectedIndexChanged">
                                <HeaderStyle BackColor="#06183d" ForeColor="White" />
                                <Columns>

                                    <asp:BoundField DataField="Code" HeaderText="Code" />
                                    <asp:BoundField DataField="Item" HeaderText="Item" />
                                    <asp:BoundField DataField="Categories" HeaderText="Categories" />
                                    <asp:BoundField DataField="Merk" HeaderText="Merk" />
                                    <asp:BoundField DataField="Type" HeaderText="Type" />
                                    <asp:BoundField DataField="Total Stock" HeaderText="Total Stock" />
                                    <asp:BoundField DataField="Status Item" HeaderText="Status Item" />

                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <!-- Item modal -->
    <div class="modal fade bs-example-modal-lg" id="mdlBarang" tabindex="-1" role="dialog" aria-hidden="true">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">

                <div class="modal-header">
                    <h4 class="modal-title" id="myModalLabel">List Item</h4>
                    <button type="button" class="close" data-dismiss="modal">
                        <span aria-hidden="true">×</span>
                    </button>
                </div>
                <div class="modal-body">
                    <div class="x_content">
                        <div class="row">
                            <div class="col-sm-12">
                                <div class="card-box table-responsive">


                                    <asp:GridView ID="TableBarang" runat="server" CssClass="table table-striped table-bordered zero-configuration" AutoGenerateColumns="False" Style="width: 100%"
                                        ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowDataBound="TableBarang_RowDataBound" OnRowCommand="TableBarang_RowCommand" OnSelectedIndexChanged="TableBarang_SelectedIndexChanged">
                                        <HeaderStyle BackColor="#06183d" ForeColor="White" />
                                        <Columns>
                                            <asp:CommandField ShowSelectButton="True" ButtonType="Image" SelectImageUrl="~/images/adddoc.png" SelectText="Edit" ControlStyle-ForeColor="Blue" />

                                            <asp:BoundField DataField="Code" HeaderText="Code" />
                                            <asp:BoundField DataField="Merk" HeaderText="Merk" />
                                            <asp:BoundField DataField="Tipe" HeaderText="Tipe" />
                                            <asp:BoundField DataField="Category" HeaderText="Category" />
                                            <asp:BoundField DataField="Item Name" HeaderText="Item Name" />
                                            <asp:BoundField DataField="Branch" HeaderText="Branch" />

                                        </Columns>
                                    </asp:GridView>


                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-dismiss="modal">Close</button>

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
    <script type="text/javascript">
        $(document).ready(function () {
            $("[id*=TableInfoStock]").DataTable(
                {
                    bLengthChange: true,
                    lengthMenu: [[5, 10, -1], [5, 10, "All"]],
                    bFilter: true,
                    bSort: true,
                    bPaginate: true
                });
        });
    </script>
    <script type="text/javascript">
        $(document).ready(function () {
            $("[id*=TableBarang]").DataTable(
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
            toastr["success"]("SAVE SUCCESS, Stock Successfully Submited");

        }
    </script>
    <script type="text/javascript">
        function isNumberKey(evt) {
            var charCode = (evt.which) ? evt.which : evt.keyCode
            if (charCode > 31 && (charCode < 48 || charCode > 57))
                return false;
            return true;
        }
    </script>
</asp:Content>
