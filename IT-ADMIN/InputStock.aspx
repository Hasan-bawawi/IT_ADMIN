<%@ Page Title="" Language="C#" MasterPageFile="~/Layout.Master" AutoEventWireup="true" CodeBehind="InputStock.aspx.cs" Inherits="IT_ADMIN.InputStock" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        fieldset.scheduler-border {
            border: 1px groove #ff6d10 !important;
            padding: 0 1.4em 1.4em 1.4em !important;
            margin: 0 0 1.5em 0 !important;
            -webkit-box-shadow: 0px 0px 0px 0px #000;
            box-shadow: 0px 0px 0px 0px #000;
        }

        legend.scheduler-border {
            width: inherit; /* Or auto */
            padding: 0 10px; /* To give a bit of padding on the left and right */
            border-bottom: none;
            color: #06183d;
        }

        .buttonColor {
            background-color: #06183d;
            color: white;
        }

            .buttonColor:hover {
                background-color: #ff6d10;
                color: white;
            }

        .buttonColorGridview {
            background-color: #ff6d10;
            color: white;
        }

            .buttonColorGridview:hover {
                background-color: #06183d;
                color: white;
            }
    </style>
    <link href="vendors/sweetalert.css" rel="stylesheet" />
    <script type="text/javascript">
        function FuncUpdate() {
            swal({
                title: 'Update Success',
                text: 'Stock Successfully Updated',
                timer: '2000',
                type: 'success',
                showConfirmButton: false,
                html: true,
            },
                function redirect() {
                    window.location.href = 'InputStock.aspx';
                }
            );
        }
    </script>
    <script type="text/javascript">
        function FuncSave() {
            swal({
                title: 'Save Success',
                text: 'Stock Successfully Submit',
                timer: '2000',
                type: 'success',
                showConfirmButton: false,
                html: true,
            },
                function redirect() {
                    window.location.href = 'InputStock.aspx';
                }
            );
        }
    </script>
    <script type="text/javascript">
        function FuncDelete() {
            swal({
                title: 'Delete Success',
                text: 'Category Has been Delete',
                timer: '2000',
                type: 'success',
                showConfirmButton: false,
                html: true,
            },
                function redirect() {
                    window.location.href = 'InputStock.aspx';
                }
            );
        }
    </script>
    <script type="text/javascript">
        function DuplicateDataLegalName() {
            swal({
                type: 'error',
                title: 'Save Failed',
                text: 'Legal name already exist!',
                showConfirmButton: true
            },
                function redirect() {
                    window.location.href = 'InputStock.aspx';
                }
            );
        }
    </script>

    <script type="text/javascript">
        function FailedUpload() {
            swal('Save Failed!', 'Please select the file for upload, please try again', 'error');
        }
    </script>
    <script type="text/javascript">
        function FailedMaximumUpload() {
            swal('Save Failed!', 'Please select Maximum (6) files', 'error');
        }
    </script>
    <script type="text/javascript">
        function FailedMustBePDF() {
            swal('Save Failed!', 'File type must be pdf', 'error');
        }
    </script>
    <script type="text/javascript">
        function FailedMaxSize() {
            swal('Save Failed!', 'files not uploded size is greater then(2)MB', 'error');
        }
    </script>
    <script type="text/javascript">  

        function DeleteConfirm() {
            var Ans = confirm("Do you want to delete selected record?");
            if (Ans) {
                return true;
            }
            else {
                return false;
            }
        }
    </script>
    <script type="text/javascript" src="vendors/date/JS/jquery-1.10.2.min.js"></script>

    <script src="plugins/tables/js/datatable/dataTables.fixedColumns.min.js"></script>
    <script src="plugins/tables/js/datatable/dataTables.fixedColumns.js"></script>

    <script type="text/javascript">
        $(document).ready(function () {
            $(".grid").DataTable(
                {
                    scrollY: "400px",
                    scrollX: true,
                    scrollCollapse: true,
                    paging: true
                    //fixedColumns: {
                    //	left: 2
                    //}

                });
        });
    </script>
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
            <h1 class="page-header text-overflow" style="color: white;">Input Stock</h1>
        </div>
        <ol class="breadcrumb">
            <li class="breadcrumb-item"><a href="javascript:void(0)">IT Goods Stock</a></li>
            <li class="breadcrumb-item"><a href="javascript:void(0)">Stock</a></li>
            <li class="breadcrumb-item active"><a>Input Stock</a></li>
        </ol>
    </div>


    <div hidden="hidden">
        <asp:HiddenField ID="hlbID" runat="server" />
        <asp:HiddenField ID="hblIDKategori" runat="server" />
        <asp:HiddenField ID="hblNIK" runat="server" />
        <asp:HiddenField ID="hblEmail" runat="server" />
        <asp:HiddenField ID="hlbNikApp" runat="server" />
    </div>
    <div hidden="hidden">
        <asp:Label ID="lblNamaBranch" runat="server" Text=""></asp:Label>
        <asp:Label ID="lblEmail" runat="server" Text=""></asp:Label>
    </div>

    <div class="container-fluid">
        <div class="row">
            <div class="col-md-12 col-sm-12 ">
                <div class="card custom-card-body">
                    <div class="card-body">
                        <div class="row">
                            <div class='col-sm-12'>
                                <fieldset class="scheduler-border">
                                    <legend class="scheduler-border">Input Data Stock</legend>
                                    <div class="control-group">
                                        <div class="row">
                                            <div class='col-sm-3'>
                                                Input Date
												<div class="form-group">
                                                    <div class='input-group'>
                                                        <%--<input type="text" id="" data-validate-length-range="5,15" runat="server" class="form-control input-rounded datepicker1" placeholder="Input Date" >--%>
                                                        <input runat="server" id="txtDateInputStock" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Request Date" required="required" disabled>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class='col-sm-9'></div>
                                            <div class='col-sm-3'>
                                                Item Code
												<div class="input-group">
                                                    <input runat="server" id="txtKodeBarang" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Item Code" required="required" disabled>

                                                    <div class="input-group-append">
                                                        <button type="button" class="btn buttonColor" data-toggle="modal" data-target=".bs-example-modal-lg">
                                                            <i class="fa fa-plus-circle"></i>Add</button>

                                                    </div>
                                                </div>
                                            </div>
                                            <div class='col-sm-9'></div>
                                            <div class='col-sm-3'>
                                                Req. Number
												<div class="form-group">
                                                    <div class='input-group'>
                                                        <input runat="server" id="txtNota" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Req. Number" required="required" disabled>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class='col-sm-3'>
                                                Item
												<div class="form-group">
                                                    <div class='input-group'>
                                                        <input runat="server" id="txtNamaBarangBeli" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Item" required="required" disabled>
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
                                                Quantity Order
												<div class="form-group">
                                                    <div class='input-group'>
                                                        <input runat="server" id="txtJumlahBeli" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Quantity Order" required="required" disabled>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class='col-sm-3'>
                                                Quantity Input
												<div class="form-group">
                                                    <div class='input-group'>
                                                        <%--<input runat="server" id="" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Quantity Input" required="required" >--%>
                                                        <input runat="server" id="txtJmlInput" data-validate-length-range="5,15" type="number" class="form-control input-rounded" placeholder="Quantity" required="required" onkeypress="return isNumberKey(event)">
                                                    </div>
                                                </div>
                                            </div>
                                            <div class='col-sm-3'>
                                                Status Item
												<div class="form-group">
                                                    <div class='input-group'>
                                                        <asp:DropDownList ID="ddlStatus" class="form-control custom-select mr-sm-2" AppendDataBoundItems="true"
                                                            runat="server" OnSelectedIndexChanged="ddlStatus_SelectedIndexChanged">
                                                            <asp:ListItem Enabled="true" Text="Status Order" Value="-1"></asp:ListItem>
                                                            <asp:ListItem Text="Complete" Value="1"></asp:ListItem>
                                                            <asp:ListItem Text="Not Complete" Value="2"></asp:ListItem>
                                                        </asp:DropDownList>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class='col-sm-6' id="divBtnSave" runat="server" visible="true">
                                                &nbsp;
												<div class="form-group">
                                                    <div class='input-group'>
                                                        <button type="button" onclick="<%=btnSave.ClientID %>.click()" class="btn mb-1 buttonColor">
                                                            Save
														<span class="btn-icon-right"><i class="fa fa-save"></i></span>
                                                        </button>
                                                        <asp:Button runat="server" Style="display: none;" ID="btnSave" OnClick="btnSave_Click"></asp:Button>
                                                        &nbsp;&nbsp;&nbsp;
														<label class="form-label">*Please check status order Complete/Not Complete before "Save"</label>
                                                        <%--<button type="button" onclick="<%=btnUpdate.ClientID %>.click()" class="btn mb-1 btn-rounded btn-secondary">
														<span class="btn-icon-left"><i class="fa fa-refresh color-secondary"></i> </span>Update</button>
														<asp:Button runat="server" Style="display: none;" ID="btnUpdate" OnClick="btnUpdate_Click"></asp:Button>
							
														<button type="button" onclick="<%=btnDelete.ClientID %>.click()" class="btn mb-1 btn-rounded btn-warning">
														<span class="btn-icon-left"><i class="fa fa-remove color-warning"></i> </span>Delete</button>
														<asp:Button runat="server" Style="display: none;" ID="btnDelete" OnClick="btnDelete_Click"></asp:Button>
                                                        --%>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </fieldset>
                            </div>
                            <div class="col-12">
                                <fieldset class="scheduler-border">
                                    <legend class="scheduler-border">List of Item Order</legend>
                                    <div class="table-responsive">
                                        <asp:GridView ID="TableBarangMasuk" runat="server" CssClass="table table-striped table-bordered zero-configuration table-hover text-nowrap grid" AutoGenerateColumns="False" Style="width: 100%"
                                            ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowCommand="TableBarangMasuk_RowCommand" OnSelectedIndexChanged="TableBarangMasuk_SelectedIndexChanged">
                                            <HeaderStyle BackColor="#06183d" ForeColor="White" />
                                            <Columns>
                                                <%--<asp:CommandField ShowSelectButton="True" buttontype="Image" SelectImageUrl="~/production/images/edit.png" SelectText="Edit" ControlStyle-ForeColor="Blue"/>--%>
                                                <asp:BoundField DataField="Nota" HeaderText="Req. Number" />
                                                <asp:BoundField DataField="Code" HeaderText="Code" />
                                                <asp:BoundField DataField="Item" HeaderText="Item" />
                                                <asp:BoundField DataField="Categories" HeaderText="Categories" />
                                                <asp:BoundField DataField="Merk" HeaderText="Merk" />
                                                <asp:BoundField DataField="Type" HeaderText="Type" />
                                                <asp:BoundField DataField="Quantity Order" HeaderText="Quantity Order" />
                                                <asp:BoundField DataField="Quantity Input" HeaderText="Quantity Input" />
                                                <asp:BoundField DataField="Buying Date" HeaderText="Buying Date" />
                                                <asp:BoundField DataField="Input Date" HeaderText="Input Date" />
                                                <asp:BoundField DataField="status" HeaderText="Status" />
                                                <asp:BoundField DataField="nama_branch" HeaderText="Branch" />
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </fieldset>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <!-- PR modal -->
    <div class="modal fade bs-example-modal-lg" id="mdlBarang" tabindex="-1" role="dialog" aria-hidden="true">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">

                <div class="modal-header">
                    <h4 class="modal-title" id="myModalLabel">List Status Order</h4>
                    <button type="button" class="close" data-dismiss="modal">
                        <span aria-hidden="true">×</span>
                    </button>
                </div>
                <div class="modal-body">
                    <div class="x_content">
                        <div class="row">
                            <div class="col-sm-12">
                                <div class="card-box table-responsive">


                                    <asp:GridView ID="TableStatusOrder" runat="server" CssClass="table table-striped table-bordered zero-configuration table-hover text-nowrap" AutoGenerateColumns="False" Style="width: 100%"
                                        ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowDataBound="TableStatusOrder_RowDataBound" OnRowCommand="TableStatusOrder_RowCommand" OnSelectedIndexChanged="TableStatusOrder_SelectedIndexChanged">
                                        <HeaderStyle BackColor="#06183d" ForeColor="White" />
                                        <Columns>
                                            <asp:CommandField ShowSelectButton="True" ButtonType="Image" SelectImageUrl="~/images/adddoc.png" SelectText="Edit" ControlStyle-ForeColor="Blue" />
                                            <asp:BoundField DataField="nota" HeaderText="Req. Number" />
                                            <asp:BoundField DataField="nik_requester" HeaderText="NIK Requester" />
                                            <asp:BoundField DataField="Request By" HeaderText="Request By" />
                                            <asp:BoundField DataField="kode_barang" HeaderText="Code" />
                                            <asp:BoundField DataField="nama_barang" HeaderText="Item" />
                                            <asp:BoundField DataField="merk" HeaderText="Merk" />
                                            <asp:BoundField DataField="description" HeaderText="Description" />
                                            <asp:BoundField DataField="jumlah_beli" HeaderText="Quantity Order" />
                                            <asp:BoundField DataField="tanggal_beli" HeaderText="Request Date" />
                                            <asp:BoundField DataField="Quantity Input" HeaderText="Quantity Input" />
                                            <asp:BoundField DataField="Input Date" HeaderText="Input Date" />
                                            <asp:BoundField DataField="remaks" HeaderText="Remaks" />
                                            <asp:BoundField DataField="status" HeaderText="Status" />
                                            <asp:BoundField DataField="type_request" HeaderText="Request Tipe" />
                                            <asp:BoundField DataField="status_approve" HeaderText="Status Approval" />
                                            <asp:BoundField DataField="nik_approver" HeaderText="NIK Approver" />
                                            <asp:BoundField DataField="Approve By" HeaderText="Approve By" />
                                            <%--<asp:BoundField DataField="Code Approval" HeaderText="Code Approval" />
								<asp:BoundField DataField="Approval Date" HeaderText="Approval Date" />--%>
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





    <script type="text/javascript" src="vendors/date/JS/jquery-1.10.2.min.js"></script>

    <script type="text/javascript">
        function isNumberKey(evt) {
            var charCode = (evt.which) ? evt.which : evt.keyCode
            if (charCode > 31 && (charCode < 48 || charCode > 57))
                return false;
            return true;
        }
    </script>

    <script>
        $(document).ready(function () {
            $(".datepicker1").datepicker({ format: 'mm/dd/yyyy', autoclose: true, todayBtn: 'linked' })
        });
    </script>

    <script type="text/javascript">
        $(document).ready(function () {
            $('#date').bootstrapMaterialDatePicker
                ({
                    time: false,
                    clearButton: true
                });
            $('#time').bootstrapMaterialDatePicker
                ({
                    date: false,
                    shortTime: false,
                    format: 'HH:mm'
                });
            $('#date-format').bootstrapMaterialDatePicker
                ({
                    format: 'dddd DD MMMM YYYY - HH:mm'
                });
            $('#date-fr').bootstrapMaterialDatePicker
                ({
                    format: 'DD/MM/YYYY HH:mm',
                    lang: 'fr',
                    weekStart: 1,
                    cancelText: 'ANNULER',
                    nowButton: true,
                    switchOnClick: true
                });

            $('#date-end').bootstrapMaterialDatePicker
                ({
                    weekStart: 0, format: 'DD/MM/YYYY HH:mm'
                });
            $('#date-start').bootstrapMaterialDatePicker
                ({
                    weekStart: 0, format: 'DD/MM/YYYY HH:mm', shortTime: true
                }).on('change', function (e, date) {
                    $('#date-end').bootstrapMaterialDatePicker('setMinDate', date);
                });
            $.material.init()
        });
    </script>
    <script type="text/javascript">
        $('#date').bootstrapMaterialDatePicker({ weekStart: 0, time: false });

    </script>
</asp:Content>
