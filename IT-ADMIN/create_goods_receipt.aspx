<%@ Page Title="" Language="C#" MasterPageFile="~/Layout.Master" AutoEventWireup="true" CodeBehind="create_goods_receipt.aspx.cs" Inherits="IT_ADMIN.create_goods_receipt" %>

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

        .container {
            display: block;
            position: relative;
            padding-left: 35px;
            margin-bottom: 20px;
            cursor: pointer;
            font-size: 25px;
        }

            /* Hide the default checkbox */
            .container input {
                visibility: hidden;
                cursor: pointer;
            }

        /* Create a custom checkbox */
        .mark {
            position: absolute;
            top: 0;
            left: 0;
            height: 25px;
            width: 25px;
            background-color: lightgray;
        }

        .container:hover input ~ .mark {
            background-color: gray;
        }

        .container input:checked ~ .mark {
            background-color: blue;
        }

        /* Create the mark/indicator (hidden when not checked) */
        .mark:after {
            content: "";
            position: absolute;
            display: none;
        }

        /* Show the mark when checked */
        .container input:checked ~ .mark:after {
            display: block;
        }

        /* Style the mark/indicator */
        .container .mark:after {
            left: 9px;
            top: 5px;
            width: 5px;
            height: 10px;
            border: solid white;
            border-width: 0 3px 3px 0;
            transform: rotate(45deg);
        }
    </style>
    <link href="vendors/sweetalert.css" rel="stylesheet" />
    <script type="text/javascript" src="vendors/date/JS/jquery-1.10.2.min.js"></script>
    <script src="plugins/tables/js/datatable/dataTables.fixedColumns.min.js"></script>
    <script src="plugins/tables/js/datatable/dataTables.fixedColumns.js"></script>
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
    <script type="text/javascript">
        function FuncUpdate() {
            swal({
                title: 'Update Success',
                text: 'Category Successfully Updated',
                timer: '2000',
                type: 'success',
                showConfirmButton: false,
                html: true
            },
                function redirect() {
                    window.location.href = 'goods_receipt.aspx';
                }
            );
        }
    </script>
    <script type="text/javascript">
        function FuncSave() {
            swal({
                title: 'Save Success',
                text: 'PO Successfully Submit',
                timer: '2000',
                type: 'success',
                showConfirmButton: false,
                html: true
            },
                function redirect() {
                    window.location.href = 'goods_receipt.aspx';
                }
            );
        }
    </script>
    <script type="text/javascript">
        function SelectVendor() {
            swal('Can not add Item!', 'Please select Vendor first', 'error');
        }
    </script>
    <script type="text/javascript">
        function SelectVendorFirst() {
            swal('Submit Failed!', 'Please select Vendor first', 'error');
        }
    </script>
    <script type="text/javascript">
        function SelectIssuedDate() {
            swal('Submit Failed!', 'Please select Issued Date first', 'error');
        }
    </script>
    <script type="text/javascript">
        function SelectDeliveryDate() {
            swal('Submit Failed!', 'Please select Delivery Date first', 'error');
        }
    </script>
    <script type="text/javascript">
        function SelectDeliveryTo() {
            swal('Submit Failed!', 'Please enter delivery to first', 'error');
        }
    </script>
    <script type="text/javascript">
        function SelectRequester() {
            swal('Submit Failed!', 'Please select requester first', 'error');
        }
    </script>
    <script type="text/javascript">
        function SelectAssetType() {
            swal('Submit Failed!', 'Please select asset type first', 'error');
        }
    </script>
    <script type="text/javascript">
        function SelectPaymentTerm() {
            swal('Submit Failed!', 'Please enter payment term first', 'error');
        }
    </script>
    <script type="text/javascript">
        function SelectItem() {
            swal('Submit Failed!', 'Please select item first', 'error');
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <ol class="breadcrumb">
        <li class="breadcrumb-item"><a href="javascript:void(0)">Home</a></li>
        <li class="breadcrumb-item"><a href="javascript:void(0)">IT Goods Stock</a></li>
        <li class="breadcrumb-item"><a href="javascript:void(0)">Stock</a></li>
        <li class="breadcrumb-item"><a href="goods_receipt.aspx">Goods Receipt</a></li>
        <li class="breadcrumb-item active"><a>Create Goods Receipt (GR)</a></li>
    </ol>
    <div hidden="hidden">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <rsweb:ReportViewer ID="GoodsReceiptCreated" runat="server" Width="100%" Height="100%">
        </rsweb:ReportViewer>
    </div>
    <div class="container-fluid">
        <div class="row">
            <div class="col-md-12 col-sm-12 ">
                <div class="card">
                    <div class="card-body">
                        <div class="row">
                            <div class='col-sm-12'>
                                <fieldset class="scheduler-border">
                                    <legend class="scheduler-border"><i class="fa fa-pencil-square-o"></i><span class="nav-text">&nbsp;Create Goods Receipt (GR)</span></legend>
                                    <div class="control-group">
                                        <div class="row">
                                            <div class='col-sm-6'>
                                                <div class="form-group">
                                                    <div class="input-group">
                                                        <div class="input-group-append">
                                                            <span class="input-group-text">RF Number&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</span>
                                                        </div>
                                                        <input runat="server" id="txtRfNumber" data-validate-length-range="5,15" type="text" class="input-group-text" placeholder="Rf Number..." disabled>
                                                        <div class="input-group-append">
                                                            <button type="button" class="btn buttonColor" onclick="<%=btnAddRF.ClientID %>.click()">
                                                                <i class="fa fa-plus-circle"></i>&nbsp;&nbsp;Select</button>
                                                            <asp:Button runat="server" Style="display: none;" ID="btnAddRF" OnClick="btnAddRF_Click"></asp:Button>
                                                        </div>
                                                    </div>
                                                    <%--<div class="input-group">
                                                        <div class="input-group-append">
                                                            <span class="input-group-text">RF Number&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</span>
                                                        </div>
                                                        <input runat="server" id="txtRfNumber" data-validate-length-range="5,15" type="text" class="input-group-text" placeholder="Rf Number...">
                                                        <div class="input-group-append">
                                                            <span class="input-group-text">Add<i class="fa fa-plus-circle"></i></span>
                                                        </div>
                                                    </div>--%>
                                                </div>
                                            </div>
                                            <div class='col-sm-6'></div>
                                            <div class='col-sm-2'>
                                                <div class="form-group">
                                                    <b>
                                                        <label>PO Number</label></b>
                                                </div>
                                            </div>
                                            <div class='col-sm-4'>
                                                <div class="form-group">
                                                    :&nbsp;<asp:Label runat="server" ID="lbPONumber"></asp:Label>
                                                </div>
                                            </div>
                                            <div class='col-sm-2'>
                                                <div class="form-group">
                                                    <b>
                                                        <label>GR Number</label></b>
                                                </div>
                                            </div>
                                            <div class='col-sm-4'>
                                                <div class="form-group">
                                                    :&nbsp;<asp:Label runat="server" ID="lbGRNumber"></asp:Label>
                                                </div>
                                            </div>
                                            <div class='col-sm-2'>
                                                <div class="form-group">
                                                    <b>
                                                        <label>Issued Date</label></b>
                                                </div>
                                            </div>
                                            <div class='col-sm-4'>
                                                <div class="form-group">
                                                    :&nbsp;<asp:Label runat="server" ID="lbIssuedDate"></asp:Label>
                                                </div>
                                            </div>
                                            <div class='col-sm-2'>
                                                <div class="form-group">
                                                    <b>
                                                        <label>Request by</label></b>
                                                </div>
                                            </div>
                                            <div class='col-sm-4'>
                                                <div class="form-group">
                                                    :&nbsp;<asp:Label runat="server" ID="lbRequester"></asp:Label>
                                                </div>
                                            </div>
                                            <div class='col-sm-2'>
                                                <div class="form-group">
                                                    <b>
                                                        <label>Delivery Date</label></b>
                                                </div>
                                            </div>
                                            <div class='col-sm-4'>
                                                <div class="form-group">
                                                    :&nbsp;<asp:Label runat="server" ID="lbDeliveryDate"></asp:Label>
                                                </div>
                                            </div>
                                            <div class='col-sm-2'>
                                                <div class="form-group">
                                                    <b>
                                                        <label>Asset Type</label></b>
                                                </div>
                                            </div>
                                            <div class='col-sm-4'>
                                                <div class="form-group">
                                                    :&nbsp;<asp:Label runat="server" ID="lbAssetType"></asp:Label>
                                                </div>
                                            </div>
                                            <div class='col-sm-2'>
                                                <div class="form-group">
                                                    <b>
                                                        <label>Vendor Name</label></b>
                                                </div>
                                            </div>
                                            <div class='col-sm-4'>
                                                <div class="form-group">
                                                    :&nbsp;<asp:Label runat="server" ID="lbVendorName"></asp:Label>
                                                </div>
                                            </div>
                                            <div class='col-sm-2'>
                                                <div class="form-group">
                                                    <b>
                                                        <label>Payment Terms</label></b>
                                                </div>
                                            </div>
                                            <div class='col-sm-4'>
                                                <div class="form-group">
                                                    :&nbsp;<asp:Label runat="server" ID="lbPaymentTerms"></asp:Label>
                                                </div>
                                            </div>

                                        </div>
                                    </div>
                                </fieldset>
                            </div>
                            <div class='col-sm-12'>
                                <fieldset class="scheduler-border">
                                    <legend class="scheduler-border"><i class="fa fa-file-text-o"></i><span class="nav-text">&nbsp;List of Items</span></legend>
                                    <div class="control-group">
                                        <div class="row">
                                            <div class='col-sm-12'>
                                                <div class="table-responsive">
                                                    <asp:GridView ID="TableItemPO" runat="server" CssClass="table table-bordered text-nowrap table-striped display" AutoGenerateColumns="False" Style="width: 100%"
                                                        ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowCommand="TableItemPO_RowCommand" OnRowDataBound="TableItemPO_RowDataBound" OnSelectedIndexChanged="TableItemPO_SelectedIndexChanged">
                                                        <HeaderStyle BackColor="#06183d" ForeColor="White" HorizontalAlign="Center" />
                                                        <Columns>
                                                            <asp:TemplateField HeaderText="No.">
                                                                <ItemTemplate>
                                                                    <%# Container.DataItemIndex + 1 %>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:BoundField DataField="rf_number" HeaderText="Requesition No." />
                                                            <asp:BoundField DataField="Item" HeaderText="Item" />
                                                            <%--<asp:BoundField DataField="RemarksItem" HeaderText="Remark" />--%>
                                                            <asp:BoundField DataField="Qty" HeaderText="Qty" />
                                                            <asp:BoundField DataField="UOM" HeaderText="UOM" />
                                                            <asp:TemplateField HeaderText="Qty Received">
                                                                <ItemTemplate>
                                                                    <input runat="server" class="input-group-text" name="txtQtyReceived" id="txtQtyReceived" data-validate-length-range="5,15" type="number" placeholder="Qty" onkeypress="return isNumberKey(event)">
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Status">
                                                                <ItemTemplate>
                                                                    <asp:DropDownList class="input-group-text" ID="ddlStatus" data-show-subtext="true" data-live-search="true" AppendDataBoundItems="true"
                                                                        runat="server" OnSelectedIndexChanged="ddlStatus_SelectedIndexChanged" ValidateRequestMode="Enabled">
                                                                        <asp:ListItem Enabled="true" Text="Select Status" Value="0"></asp:ListItem>
                                                                        <asp:ListItem Text="Not Complete" Value="1"></asp:ListItem>
                                                                        <asp:ListItem Text="Complete" Value="2"></asp:ListItem>
                                                                    </asp:DropDownList>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:BoundField DataField="po_status" HeaderText="po_status" />
                                                            <asp:TemplateField HeaderText="Date of Receipt">
                                                                <ItemTemplate>
                                                                    <input runat="server" id="txtDateReceipt" data-validate-length-range="5,15" type="text" class="input-group-text datepicker1" placeholder="Select date...">
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Received by">
                                                                <ItemTemplate>
                                                                    <input runat="server" id="txtReceivedby" data-validate-length-range="5,15" type="text" class="input-group-text" placeholder="Type Received by...">
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Given by">
                                                                <ItemTemplate>
                                                                    <input runat="server" id="txtGivenBy" data-validate-length-range="5,15" type="text" class="input-group-text" placeholder="Type Given by...">
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Location">
                                                                <ItemTemplate>
                                                                    <asp:DropDownList class="input-group-text" ID="ddlLocation" data-show-subtext="true" data-live-search="true" AppendDataBoundItems="true"
                                                                        runat="server" OnSelectedIndexChanged="ddlLocation_SelectedIndexChanged" ValidateRequestMode="Enabled">
                                                                        <asp:ListItem Enabled="true" Text="Select Location" Value="0"></asp:ListItem>
                                                                        <asp:ListItem Text="YLID-CGK" Value="1"></asp:ListItem>
                                                                        <asp:ListItem Text="YLID-JKT" Value="2"></asp:ListItem>
                                                                        <asp:ListItem Text="YLID-SUB" Value="3"></asp:ListItem>
                                                                    </asp:DropDownList>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Remarks">
                                                                <ItemTemplate>
                                                                    <input runat="server" id="txtRemarks" data-validate-length-range="5,15" type="text" class="input-group-text" placeholder="Type Remarks...">
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                        </Columns>
                                                    </asp:GridView>
                                                </div>
                                            </div>
                                            <asp:HiddenField ID="hlbCountStatus" runat="server" />
                                            <%--<div class='col-sm-6'>
                                                <div class="form-group">
                                                    <div class="input-group">
                                                        <div class="input-group-append">
                                                            <span class="input-group-text">Date of Receipt</span>
                                                        </div>
                                                        
                                                        <div class="input-group-append">
                                                            <span class="input-group-text"><i class="fa fa-calendar"></i></span>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>--%>
                                            <%--<div class='col-sm-6'>
                                                <div class="form-group">
                                                    <div class="input-group">
                                                        <div class="input-group-append">
                                                            <span class="input-group-text">Location&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</span>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>--%>
                                            <%--<div class='col-sm-6'>
                                                <div class="form-group">
                                                    <div class="input-group">
                                                        <div class="input-group-append">
                                                            <span class="input-group-text">Received by&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</span>
                                                        </div>
                                                        
                                                    </div>
                                                </div>
                                            </div>--%>
                                            <%--<div class='col-sm-6'>
                                                <div class="form-group">
                                                    <div class="input-group">
                                                        <div class="input-group-append">
                                                            <span class="input-group-text">Remarks&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</span>
                                                        </div>
                                                        
                                                    </div>
                                                </div>
                                            </div>--%>
                                            <%--<div class='col-sm-6'>
                                                <div class="form-group">
                                                    <div class="input-group">
                                                        <div class="input-group-append">
                                                            <span class="input-group-text">Given by&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</span>
                                                        </div>
                                                        
                                                    </div>
                                                </div>
                                            </div>--%>
                                            <div class='col-sm-12'>
                                                <br />
                                            </div>
                                            <div class='col-sm-12'>
                                                <button type="button" style="float: right;" onclick="<%=btnSubmit.ClientID %>.click()" class="btn mb-1 buttonColor">
                                                    Submit
							                    <span class="btn-icon-right"><i class="fa fa-check-circle"></i></span>
                                                </button>
                                                <asp:Button runat="server" Style="display: none;" ID="btnSubmit" OnClick="btnSubmit_Click" OnClientClick="ShowLoading()"></asp:Button>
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

    <!--**********************************
			Modal Add RF
		***********************************-->
    <div class="modal fade bs-example-modal-lg" id="mdlAddRF" tabindex="-1" role="dialog" aria-hidden="true" data-backdrop="false">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">
                <div class="modal-header">
                    <button type="button" onclick="<%=btnCloseModalAddItem.ClientID %>.click()" class="close"><span>×</span></button>
                    <asp:Button runat="server" Style="display: none;" ID="btnCloseModalAddItem" OnClick="btnCloseModalAddItem_Click"></asp:Button>
                    <%--<button type="button" class="close" data-dismiss="modal"><span aria-hidden="true">×</span>
					</button>--%>
                </div>
                <div class="modal-body">
                    <div class="row">
                        <div class='col-sm-12'>
                            <fieldset class="scheduler-border">
                                <legend class="scheduler-border"><i class="fa fa-file-text-o"></i><span class="nav-text">&nbsp;List of RF have issued PO</span></legend>
                                <div class="control-group">
                                    <div class="row">
                                        <div class='col-sm-12'>
                                            <br />
                                            <div class="table-responsive">
                                                <asp:GridView ID="TableRequesitionItem" runat="server" CssClass="table table-striped row-border order-column table-bordered text-nowrap zero-configuration grid" AutoGenerateColumns="False" Style="width: 100%"
                                                    ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowCommand="TableRequesitionItem_RowCommand" OnRowDataBound="TableRequesitionItem_RowDataBound" OnSelectedIndexChanged="TableRequesitionItem_SelectedIndexChanged">
                                                    <HeaderStyle BackColor="#06183d" ForeColor="White" />
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="Action">
                                                            <ItemTemplate>
                                                                <asp:LinkButton runat="server" ID="btnSelect" CommandName="Pilih" CommandArgument="<%# Container.DataItemIndex %>" CssClass="btn buttonColorGridview" OnClick="btnSelect_Click" ToolTip="Select"><i class="fa fa-plus-circle"></i></asp:LinkButton>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:BoundField DataField="nota" HeaderText="Requesition No." />
                                                        <asp:BoundField DataField="no_po" HeaderText="PO Number" />
                                                        <asp:BoundField DataField="nik_requester" HeaderText="nik_requester" />
                                                        <asp:BoundField DataField="RequestBy" HeaderText="RequestBy" />
                                                        <asp:BoundField DataField="Division" HeaderText="Division" />
                                                        <asp:BoundField DataField="Section" HeaderText="Section" />
                                                        <asp:BoundField DataField="kode_barang" HeaderText="kode_barang" />
                                                        <asp:BoundField DataField="nama_barang" HeaderText="Item" />
                                                        <asp:BoundField DataField="merk" HeaderText="Merk" />
                                                        <asp:BoundField DataField="description" HeaderText="Description" />
                                                        <asp:BoundField DataField="jumlah_beli" HeaderText="Qty" />
                                                        <asp:BoundField DataField="UOM" HeaderText="UOM" />
                                                        <asp:BoundField DataField="tanggal_beli" HeaderText="Request Date" />
                                                        <asp:BoundField DataField="remaks" HeaderText="Remark" />
                                                        <asp:BoundField DataField="status" HeaderText="RF Status" />
                                                        <asp:BoundField DataField="type_request" HeaderText="Request Type" />
                                                        <asp:BoundField DataField="status_approve" HeaderText="Approval Status" />
                                                        <asp:BoundField DataField="nik_approver" HeaderText="nik_approver" />
                                                        <asp:BoundField DataField="ApproveBy" HeaderText="Approve by" />
                                                        <asp:BoundField DataField="nik_gm_approver" HeaderText="nik_gm_approver" />
                                                        <asp:BoundField DataField="GMApprover" HeaderText="GMApprover" />
                                                        <asp:BoundField DataField="nama_branch" HeaderText="Location" />
                                                        <asp:BoundField DataField="price" HeaderText="Price" />
                                                        <asp:BoundField DataField="Vendor" HeaderText="Vendor" />
                                                        <asp:BoundField DataField="id_vendor" HeaderText="id_vendor" />
                                                        <asp:BoundField DataField="id_unit" HeaderText="id_unit" />
                                                        <asp:BoundField DataField="amount" HeaderText="amount" />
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

    <script type="text/javascript" src="vendors/date/JS/jquery-1.10.2.min.js"></script>

    <script>
        $(document).ready(function () {
            $(".datepicker1").datepicker({ format: 'mm/dd/yyyy', autoclose: true, todayBtn: 'linked' })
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
</asp:Content>
