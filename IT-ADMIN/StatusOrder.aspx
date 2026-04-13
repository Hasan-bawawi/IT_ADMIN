<%@ Page Title="" Language="C#" MasterPageFile="~/Layout.Master" AutoEventWireup="true" CodeBehind="StatusOrder.aspx.cs" Inherits="IT_ADMIN.StatusOrder" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=15.0.0.0, Culture=neutral, PublicKeyToken=89845DCD8080CC91" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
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
    <script type="text/javascript">
        function isNumberKey(evt) {
            var charCode = (evt.which) ? evt.which : evt.keyCode
            if (charCode > 31 && (charCode < 48 || charCode > 57))
                return false;
            return true;
        }
    </script>
    <link href="vendors/sweetalert.css" rel="stylesheet" />
    <script type="text/javascript">
        function FuncDelete() {
            swal({
                title: 'Remove Success',
                text: 'Item Successfully Removed',
                timer: '2000',
                type: 'success',
                showConfirmButton: false,
                html: true,
            },
                function redirect() {
                    window.location.href = 'StatusOrder.aspx';
                }
            );
        }
    </script>
    <script type="text/javascript">
        function FuncSave() {
            swal({
                title: 'Save Success',
                text: 'Form Successfully Update',
                timer: '2000',
                type: 'success',
                showConfirmButton: false,
                html: true,
            },
                function redirect() {
                    window.location.href = 'StatusOrder.aspx';
                }
            );
        }
    </script>
    <script type="text/javascript">  

        function DeleteConfirm() {
            var Ans = confirm("Do you want to remove selected record?");
            if (Ans) {
                return true;
            }
            else {
                return false;
            }
        }
    </script>
    <script type="text/javascript">
        function CannotEdit() {
            swal('Can not edit!', 'PO has been issued', 'error');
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
            <h1 class="page-header text-overflow" style="color: white;">Status Order</h1>
        </div>
        <ol class="breadcrumb">
            <li class="breadcrumb-item"><a href="javascript:void(0)">IT Goods Stock</a></li>
            <li class="breadcrumb-item"><a href="javascript:void(0)">Orders</a></li>
            <li class="breadcrumb-item active"><a>Status Order</a></li>
        </ol>
    </div>


    <div hidden="hidden">
        <asp:HiddenField ID="hlbID" runat="server" />
        <asp:HiddenField ID="hblIDKategori" runat="server" />
        <asp:HiddenField ID="hblNIK" runat="server" />
        <asp:HiddenField ID="hblEmail" runat="server" />
        <asp:HiddenField ID="hlbNikApp" runat="server" />
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <rsweb:ReportViewer ID="ReportViewerRequestPurchase" runat="server" Width="100%" Height="100%">
        </rsweb:ReportViewer>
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
                                    <legend class="scheduler-border">List of Item Order Status</legend>
                                    <%--<button type="button" onclick="<%=btnRemove.ClientID %>.click()" class="btn mb-1 buttonColor">Remove
								<span class="btn-icon-right"><i class="fa fa-remove"></i></span></button>
								<asp:Button runat="server" Style="display: none;" ID="btnRemove" OnClick="btnRemove_Click"></asp:Button>--%>

                                    <div class="control-group">
                                        <div class="row">
                                            <%--<div class='col-sm-12'>
											<label Style="color:red;">Note : to add or edit item in Purchase Request form, click the form number in the list bellow.</label>
										</div>--%>
                                            <div class='col-sm-12'>
                                                <div class="table-responsive">
                                                    <asp:GridView ID="TableStatusPR" runat="server" CssClass="table table-striped table-bordered zero-configuration table-hover text-nowrap grid" AutoGenerateColumns="False" Style="width: 100%"
                                                        ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowCommand="TableStatusPR_RowCommand" OnSelectedIndexChanged="TableStatusPR_SelectedIndexChanged">
                                                        <HeaderStyle BackColor="#06183d" ForeColor="White" />
                                                        <Columns>
                                                            <asp:TemplateField HeaderText="Cancel Form">
                                                                <ItemTemplate>
                                                                    <asp:LinkButton runat="server" ID="btnCancel" CommandName="batal" CommandArgument="<%# Container.DataItemIndex %>" CssClass="btn buttonColorGridview" OnClick="btnCancel_Click" ToolTip="Cancel Form"><i class="fa fa-remove"></i></asp:LinkButton>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <%--<asp:CommandField ShowSelectButton="True" buttontype="Image" SelectImageUrl="~/production/images/edit.png" SelectText="Edit" ControlStyle-ForeColor="Blue"/>--%>
                                                            <asp:TemplateField HeaderText="Edit">
                                                                <ItemTemplate>
                                                                    <asp:LinkButton runat="server" ID="btnEdit2" CommandName="Ubah" CommandArgument="<%# Container.DataItemIndex %>" CssClass="btn buttonColorGridview" OnClick="btnEdit_Click" ToolTip="Edit"><i class="fa fa-edit"></i> Edit</asp:LinkButton>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Action">
                                                                <ItemTemplate>
                                                                    <asp:LinkButton runat="server" ID="btnDownload" CommandName="Download" CommandArgument="<%# Container.DataItemIndex %>" CssClass="btn buttonColorGridview" OnClick="btnDownload_Click" ToolTip="Download Form"><i class="fa fa-download"></i></asp:LinkButton>
                                                                    <asp:LinkButton runat="server" ID="btnEdit" CommandName="Ubah" CommandArgument="<%# Container.DataItemIndex %>" CssClass="btn buttonColorGridview" OnClick="btnEdit_Click" ToolTip="Edit"><i class="fa fa-edit"></i></asp:LinkButton>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:BoundField DataField="nota" HeaderText="Req Number" />
                                                            <asp:HyperLinkField DataTextField="nota" DataNavigateUrlFields="nota" DataNavigateUrlFormatString="~/add_item_request_purchase.aspx?nota={0}"
                                                                HeaderText="Nota" ItemStyle-Width="150" />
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
                                                            <asp:BoundField DataField="Branch" HeaderText="Branch" />
                                                            <asp:BoundField DataField="no_po" HeaderText="PO Number" />
                                                        </Columns>
                                                    </asp:GridView>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </fieldset>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <!-- Req purchase edit modal -->
    <div class="modal fade bs-example-modal-lg" id="mdlProcessRequestPurchase" tabindex="-1" role="dialog" aria-hidden="true" data-backdrop="false">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">

                <div class="modal-header">
                    <h4 class="modal-title" id="myModalLabel1">Edit Request Purchase</h4>
                    <%--<button type="button" class="close" data-dismiss="modal"><span aria-hidden="true">×</span>
						  </button>--%>
                </div>
                <div class="modal-body">
                    <div class="row">
                        <asp:HiddenField ID="hlbIDBarang" runat="server" />

                        <div class='col-sm-3'>
                            Nota
					<div class="form-group">
                        <div class='input-group'>
                            <input runat="server" id="txtNoTicket" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Nota" required="required" disabled>
                        </div>
                    </div>
                        </div>

                        <div class='col-sm-3'>
                            Request By
					<div class="form-group">
                        <div class='input-group'>
                            <input runat="server" id="txtRequester" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Request By" required="required" disabled>
                        </div>
                    </div>
                        </div>

                        <div class='col-sm-3'>
                            Request Date
					<div class="form-group">
                        <div class='input-group'>
                            <input runat="server" id="txtReqDate" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Request Date" required="required" disabled>
                        </div>
                    </div>
                        </div>
                        <div class='col-sm-3'>
                            Item
					<div class="input-group">

                        <input runat="server" id="txtItem" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Item" required="required" disabled>
                        <div class="input-group-append">
                            <button type="button" class="btn buttonColor" onclick="<%=btnEditItem.ClientID %>.click()">
                                <i class="fa fa-edit"></i>Edit</button>
                            <asp:Button runat="server" Style="display: none;" ID="btnEditItem" OnClick="btnEditItem_Click"></asp:Button>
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
                        <div class='col-sm-3'>
                            Quantity
					<div class="form-group">
                        <div class='input-group'>
                            <input runat="server" id="txtJumlahItem" data-validate-length-range="5,15" type="number" class="form-control input-rounded" placeholder="Quantity" onkeypress="return isNumberKey(event)">
                        </div>
                    </div>
                        </div>

                        <div class='col-sm-12'>
                            Description
					<div class="form-group">
                        <div class='input-group'>
                            <textarea class="form-control" id="txtDescription" runat="server" name="val-inquiry" rows="5" placeholder="Description" required="required"></textarea>

                        </div>
                    </div>
                        </div>
                        <div class='col-sm-12'>
                            Remaks
					<div class="form-group">
                        <div class='input-group'>
                            <textarea class="form-control" id="txtRemaks" runat="server" name="val-inquiry" rows="5" placeholder="Remaks" required="required"></textarea>

                        </div>
                    </div>
                        </div>

                        <div class='col-sm-3'>
                            <br />
                            <button type="button" onclick="<%=btnSave.ClientID %>.click()" class="btn mb-1 buttonColor">
                                Update
							<span class="btn-icon-right"><i class="fa fa-save"></i></span>
                            </button>
                            <asp:Button runat="server" Style="display: none;" ID="btnSave" OnClick="btnSave_Click"></asp:Button>

                        </div>

                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" onclick="<%=btnCloseEdit.ClientID %>.click()" class="btn mb-1 buttonColor">
                        Close
							<span class="btn-icon-right"><i class="fa fa-close"></i></span>
                    </button>
                    <asp:Button runat="server" Style="display: none;" ID="btnCloseEdit" OnClick="btnCloseEdit_Click"></asp:Button>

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


                                    <asp:GridView ID="TableBarang" runat="server" CssClass="table table-striped table-bordered zero-configuration table-hover text-nowrap" AutoGenerateColumns="False" Style="width: 100%"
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
</asp:Content>
