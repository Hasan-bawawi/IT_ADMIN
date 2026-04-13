<%@ Page Title="" Language="C#" MasterPageFile="~/Layout.Master" AutoEventWireup="true" CodeBehind="Purchase.aspx.cs" Inherits="IT_ADMIN.Purchase" Async="true" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=15.0.0.0, Culture=neutral, PublicKeyToken=89845DCD8080CC91" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        fieldset.scheduler-border {
            border: 1px groove #ff6d10 !important;
            padding: 0 1.4em 1.4em 1.4em !important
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
                text: 'Category Successfully Updated',
                timer: '2000',
                type: 'success',
                showConfirmButton: false,
                html: true,
            },
                function redirect() {
                    window.location.href = 'Purchase.aspx';
                }
            );
        }
    </script>
    <script type="text/javascript">
        function FuncSave() {
            swal({
                title: 'Save Success',
                text: 'Purchase Form Successfully Submit',
                timer: '2000',
                type: 'success',
                showConfirmButton: false,
                html: true,
            },
                function redirect() {
                    window.location.href = 'Purchase.aspx';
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
                    window.location.href = 'Purchase.aspx';
                }
            );
        }
    </script>
        <script type="text/javascript">
            function FuncSendReminder() {
                swal({
                    title: 'Send Success',
                    text: 'Email Successfully Sending!',
                    timer: '2000',
                    type: 'success',
                    showConfirmButton: false,
                    html: true,
                },
                    function redirect() {
                        window.location.href = 'Purchase.aspx';
                    }
                );
            }

            function FailedSend() {
                swal({
                    title: 'Send Failed',
                    text: 'Data success saved, Email send erorr!',
                    timer: '2000',
                    type: 'error',
                    showConfirmButton: false,
                    html: true,
                },
                    function redirect() {
                        window.location.href = 'Purchase.aspx';
                    }
                );
            }
        </script>
    <script type="text/javascript">
        function CheckNota() {
            swal('Save Failed!', 'NOTA can not empty, please try again', 'error');
        }
    </script>
    <script type="text/javascript">
        function CheckType() {
            swal('Save Failed!', 'Please select request type, please try again', 'error');
        }
    </script>
    <script type="text/javascript">
        function CheckApprover() {
            swal('Save Failed!', 'Please select Approver first', 'error');
        }
    </script>
    <script type="text/javascript">
        function ShowLoading() {
            swal({
                title: 'Loading...',
                text: 'Please wait!',
                imageUrl: "icons/loader.gif",
                showConfirmButton: false,
                allowOutsideClick: false
            });
        }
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
            <h1 class="page-header text-overflow" style="color: white;">Requisition Form (RF)</h1>
        </div>
        <ol class="breadcrumb">
            <li class="breadcrumb-item"><a href="javascript:void(0)">IT Goods Stock</a></li>
            <li class="breadcrumb-item"><a href="javascript:void(0)">Orders</a></li>
            <li class="breadcrumb-item active"><a>Requisition Form (RF)</a></li>
        </ol>
    </div>


    <div hidden="hidden">
        <asp:HiddenField ID="hlbID" runat="server" />
        <asp:HiddenField ID="hblIDKategori" runat="server" />
        <asp:HiddenField ID="hblNIK" runat="server" />
        <asp:HiddenField ID="hblEmail" runat="server" />
        <asp:HiddenField ID="hlbNikApp" runat="server" />
        <asp:HiddenField ID="hlbEmailApp" runat="server" />
       <asp:HiddenField ID="txtNota" runat="server" />
    </div>
    <div hidden="hidden">
        <asp:Label ID="lblNamaBranch" runat="server" Text=""></asp:Label>
        <asp:Label ID="lblEmail" runat="server" Text=""></asp:Label>
    </div>

    <div hidden="hidden">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <rsweb:ReportViewer ID="ReportViewerPurchase" runat="server" Width="100%" Height="100%">
        </rsweb:ReportViewer>
    </div>

    <div class="container-fluid">
        <div class="row">
            <div class="col-md-12 col-sm-12 ">
                <div class="card custom-card-body">
                    <div class="card-body">
                        <div class="row">
                            <div class='col-sm-6'>
                                <fieldset class="scheduler-border">
                                    <legend class="scheduler-border">Requisition Form (RF) Detail</legend>
                                    <div class="control-group">
                                        <div class="row">
                                            <div class='col-sm-6'>
                                                Request Date
											<div class="form-group">
                                                <div class='input-group'>
                                                    <input runat="server" id="txtReqDate" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Request Date" required="required" disabled>
                                                </div>
                                            </div>
                                       </div>
                                        <%--  <div class='col-sm-6'>
                                                Req. Number
											<div class="input-group">
                                                <input runat="server" id="txtNota" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Req. Number" required="required" disabled>
                                                <div class="input-group-append">
                                                    <button type="button" class="btn buttonColor" onclick="<%=btnNew.ClientID %>.click()">
                                                        <i class="fa fa-file-text"></i>New</button>
                                                    <asp:Button runat="server" Style="display: none;" ID="btnNew" OnClick="btnNew_Click"></asp:Button>
                                                </div>
                                            </div>
                                            </div>--%>
                                            <div class='col-sm-6'>
                                                Approve By
                                                <div class="input-group">

                                                    <input runat="server" id="txtApprover" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Approve By" required="required" disabled>
                                                    <div class="input-group-append">
                                                        <button type="button" class="btn buttonColor" onclick="<%=btnApprover.ClientID %>.click()">
                                                            <i class="fa fa-plus-circle"></i>Add</button>
                                                        <asp:Button runat="server" Style="display: none;" ID="btnApprover" OnClick="btnApprover_Click"></asp:Button>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class='col-sm-6'>
                                                Request By
                                                <div class="form-group">
                                                    <div class='input-group'>
                                                        <input runat="server" id="txtRequester" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Request By" required="required" disabled>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class='col-sm-6'>
                                                Position
                                                <div class="form-group">
                                                    <div class='input-group'>
                                                        <input runat="server" id="txtPosition" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Position" required="required" disabled>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class='col-sm-6'>
                                                Section
                                                <div class="form-group">
                                                    <div class='input-group'>
                                                        <input runat="server" id="txtSection" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Section" required="required" disabled>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class='col-sm-9'>
                                                Item
											<div class="input-group">
                                                <input runat="server" id="txtNamaBarangBeli" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Item" required="required" disabled>

                                                <div class="input-group-append">
                                                    <button type="button" class="btn buttonColor" data-toggle="modal" data-target=".bs-example-modal-lg">
                                                        <i class="fa fa-plus-circle"></i>Select Item</button>

                                                </div>
                                            </div>
                                            </div>

                                            <div class='col-sm-3'>
                                                Item Code
											<div class="form-group">
                                                <div class='input-group'>
                                                    <input runat="server" id="txtKodeBarang" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Item Code" required="required" disabled>
                                                </div>
                                            </div>
                                            </div>

                                            <div class='col-sm-6'>
                                                Merk
											<div class="form-group">
                                                <div class='input-group'>
                                                    <input runat="server" id="txtMerk" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Merk" required="required" disabled>
                                                </div>
                                            </div>
                                            </div>
                                            <div class='col-sm-6'>
                                                Type
											<div class="form-group">
                                                <div class='input-group'>
                                                    <input runat="server" id="txtTipe" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Type" required="required" disabled>
                                                </div>
                                            </div>
                                            </div>
                                            <div class='col-sm-6'>
                                                Quantity
											<div class="form-group">
                                                <div class='input-group'>
                                                    <input runat="server" id="txtJumlahBeli" data-validate-length-range="5,15" type="number" class="form-control input-rounded" placeholder="Quantity" onkeypress="return isNumberKey(event)" disabled>
                                                </div>
                                            </div>
                                            </div>
                                            <div class='col-sm-6'>
                                                Request Type
											<div class="input-group">
                                                <asp:DropDownList ID="ddlReqType" class="form-control custom-select mr-sm-2" AppendDataBoundItems="true"
                                                    runat="server" OnSelectedIndexChanged="ddlReqType_SelectedIndexChanged">
                                                    <asp:ListItem Enabled="true" Text="Select Request Type" Value="-1"></asp:ListItem>
                                                    <asp:ListItem Text="Purchase" Value="1"></asp:ListItem>
                                                    <asp:ListItem Text="Maintenance" Value="2"></asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                            </div>
                                            <div class='col-sm-6'>
                                                UOM
                                                <div class="input-group">
                                                    <%--<asp:DropDownList ID="ddlUOM" class="form-control custom-select mr-sm-2" AppendDataBoundItems="true"
                                                        runat="server" OnSelectedIndexChanged="ddlUOM_SelectedIndexChanged">
                                                        <asp:ListItem Text="" Value=""></asp:ListItem>
                                                    </asp:DropDownList>--%>
                                                    <asp:DropDownList ID="ddlUOM" Class="selectpicker form-control" data-show-subtext="true" data-live-search="true" AppendDataBoundItems="true"
                                                        runat="server" OnSelectedIndexChanged="ddlUOM_SelectedIndexChanged">
                                                        <asp:ListItem Text="" Value=""></asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class='col-sm-3'>
                                                Price Estimation
                                                <div class="form-group">
                                                    <div class='input-group'>
                                                        <input runat="server" id="txtPriceEstimation" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Price Estimation">
                                                    </div>
                                                </div>
                                            </div>
                                            <div class='col-sm-12'>
                                                Description
											<div class="form-group">
                                                <div class='input-group'>
                                                    <textarea class="form-control h-150px" rows="2" id="txtDescription" runat="server" disabled></textarea>
                                                </div>
                                            </div>
                                            </div>
                                            <div class='col-sm-12'>
                                                Remaks
											<div class="form-group">
                                                <div class='input-group'>
                                                    <textarea class="form-control h-150px" rows="2" id="txtRemaks" runat="server" disabled></textarea>
                                                </div>
                                            </div>
                                            </div>
                                            <%--<div class='col-sm-6'>
											Approve By
											<div class="input-group">
												<input runat="server" id="txtApprover" data-validate-length-range="5,15" type="text" class="form-control input-rounded" value="DUDY SETIADI" required="required" disabled >
											</div>
										</div>--%>
                                        </div>
                                    </div>
                                </fieldset>
                            </div>
                            <div class='col-sm-6'>
                                <fieldset class="scheduler-border">
                                    <legend class="scheduler-border">List of Item Orders</legend>
                                    <div class="row">
                                        <div class='col-sm-3' id="divBtnAddCart" runat="server" visible="false">
                                            <button type="button" onclick="<%=btnSubmit.ClientID %>.click()" class="btn mb-1 buttonColor">
                                                Add Order
									<span class="btn-icon-right"><i class="fa fa-cart-plus"></i></span>
                                            </button>
                                            <asp:Button runat="server" Style="display: none;" ID="btnSubmit" OnClick="btnSubmit_Click"></asp:Button>
                                        </div>
                                        <div class='col-sm-3' id="divBtnSave" runat="server" visible="false">
                                            <button type="button" onclick="<%=btnSave.ClientID %>.click()" class="btn mb-1 buttonColor">
                                                Submit & Order
										<span class="btn-icon-right"><i class="fa fa-save"></i></span>
                                            </button>
                                            <asp:Button runat="server" Style="display: none;" ID="btnSave" OnClick="btnSave_Click" OnClientClick="ShowLoading()"></asp:Button>
                                        </div>
                                        <div class='col-sm-3' id="divBtnUpdate" runat="server" visible="false">
                                            <button type="button" onclick="<%=btnUpdate.ClientID %>.click()" class="btn mb-1 buttonColor">
                                                Update Item
										<span class="btn-icon-right"><i class="fa fa-refresh"></i></span>
                                            </button>
                                            <asp:Button runat="server" Style="display: none;" ID="btnUpdate" OnClick="btnUpdate_Click"></asp:Button>
                                        </div>
                                        <div class='col-sm-3' id="divBtnDelete" runat="server" visible="false">
                                            <button type="button" onclick="<%=btnDelete.ClientID %>.click()" class="btn mb-1 buttonColor">
                                                Delete Item
										<span class="btn-icon-right"><i class="fa fa-remove"></i></span>
                                            </button>
                                            <asp:Button runat="server" Style="display: none;" ID="btnDelete" OnClick="btnDelete_Click"></asp:Button>
                                        </div>
                                    </div>

                                    <div class="table-responsive">
                                        <asp:GridView ID="TableItemPurchase" runat="server" CssClass="table table-striped table-bordered zero-configuration table-hover" AutoGenerateColumns="False" Style="width: 100%"
                                            ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowCommand="TableItemPurchase_RowCommand" OnSelectedIndexChanged="TableItemPurchase_SelectedIndexChanged">
                                            <HeaderStyle BackColor="#06183d" ForeColor="White" />
                                            <Columns>
                                                <asp:CommandField ShowSelectButton="True" ButtonType="Image" SelectImageUrl="~/images/view.png" SelectText="Edit" ControlStyle-ForeColor="Blue" />
                                                <asp:BoundField DataField="nota" HeaderText="Req. Number" />
                                                <asp:BoundField DataField="nik_requester" HeaderText="NIK Requester" />
                                                <asp:BoundField DataField="Request By" HeaderText="Request By" />
                                                <asp:BoundField DataField="kode_barang" HeaderText="Code Item" />
                                                <asp:BoundField DataField="nama_barang" HeaderText="Item" />
                                                <asp:BoundField DataField="merk" HeaderText="Merk" />
                                                <asp:BoundField DataField="description" HeaderText="Description" />
                                                <asp:BoundField DataField="jumlah_beli" HeaderText="Quantity" />
                                                <asp:BoundField DataField="tanggal_beli" HeaderText="Buying Date" />
                                                <asp:BoundField DataField="remaks" HeaderText="Remaks" />
                                                <asp:BoundField DataField="status" HeaderText="Status Item" />
                                                <asp:BoundField DataField="type_request" HeaderText="Tipe Request" />
                                                <asp:BoundField DataField="status_approve" HeaderText="Status Approve" />
                                                <asp:BoundField DataField="nik_approver" HeaderText="NIK Approver" />
                                                <asp:BoundField DataField="Approve By" HeaderText="Approve By" />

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
                                            <asp:CommandField ShowSelectButton="True" ButtonType="Image" SelectImageUrl="~/images/adddoc.png" SelectText="Select" ControlStyle-ForeColor="Blue" />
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
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-dismiss="modal">Close</button>
                </div>
            </div>
        </div>
    </div>

    <!-- YunasApp modal -->
    <div class="modal fade bs-example-modal-lg" id="mdlApprover" tabindex="-1" role="dialog" aria-hidden="true">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">

                <div class="modal-header">
                    <h4 class="modal-title" id="myModalLabel5">List of Approver</h4>
                    <button type="button" class="close" data-dismiss="modal">
                        <span aria-hidden="true">×</span>
                    </button>
                </div>
                <div class="modal-body">
                    <div class="x_content">
                        <div class="row">
                            <div class="col-sm-12">
                                <div class="card-box table-responsive">


                                    <asp:GridView ID="TableOfApprover" runat="server" CssClass="table table-striped table-bordered zero-configuration" AutoGenerateColumns="False" Style="width: 100%"
                                        ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowDataBound="TableOfApprover_RowDataBound" OnRowCommand="TableOfApprover_RowCommand"
                                        OnSelectedIndexChanged="TableOfApprover_SelectedIndexChanged">
                                        <HeaderStyle BackColor="#06183d" ForeColor="White" />
                                        <Columns>
                                            <asp:CommandField ShowSelectButton="True" ButtonType="Image" SelectImageUrl="~/images/adddoc.png" SelectText="Select" ControlStyle-ForeColor="Blue" />

                                            <asp:BoundField DataField="fullname" HeaderText="Fullname" />
                                            <asp:BoundField DataField="nik" HeaderText="NIK" />
                                            <asp:BoundField DataField="section" HeaderText="Section" />
                                            <asp:BoundField DataField="nama_branch" HeaderText="Branch" />
                                            <asp:BoundField DataField="email_karyawan" HeaderText="Email" />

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
