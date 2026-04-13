<%@ Page Title="" Language="C#" MasterPageFile="~/Layout.Master" AutoEventWireup="true" CodeBehind="create_purchase_order_standart.aspx.cs" Inherits="IT_ADMIN.create_purchase_order_standart" %>
<%@ Register assembly="Microsoft.ReportViewer.WebForms, Version=15.0.0.0, Culture=neutral, PublicKeyToken=89845DCD8080CC91" namespace="Microsoft.Reporting.WebForms" tagprefix="rsweb" %>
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
                    window.location.href = 'purchase_order.aspx';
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
                    window.location.href = 'purchase_order.aspx';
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
        <li class="breadcrumb-item"><a href="javascript:void(0)">Purchasing</a></li>
        <li class="breadcrumb-item"><a href="purchase_order.aspx">Purchase Order (PO)</a></li>
        <li class="breadcrumb-item active"><a>Create Purchase Order (PO) - Standart</a></li>
    </ol>
    <div hidden="hidden">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
		</asp:ScriptManager>
		<rsweb:ReportViewer ID="PurchaseOrederCreated" runat="server" Width="100%" Height="100%">
		</rsweb:ReportViewer>
    </div>
     <asp:HiddenField ID="hlbGrandTotal" runat="server" />
    <div class="container-fluid">
        <div class="row">
            <div class="col-md-12 col-sm-12 ">
                <div class="card">
                    <div class="card-body">
                        <div class="row">
                            <div class='col-sm-12'>
                            <fieldset class="scheduler-border">
                                <legend class="scheduler-border"><i class="fa fa-pencil-square-o"></i><span class="nav-text">&nbsp;Create Purchase Order (Standart)</span></legend>
                                <div class="control-group">
                                    <div class="row">
                                        <div class='col-sm-6'>
                                            <div class="form-group">
                                                <div class="input-group">
                                                    <div class="input-group-append">
                                                        <span class="input-group-text">PO Number&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</span>
                                                    </div>
                                                    <input runat="server" id="txtPONumber" data-validate-length-range="5,15" type="text" class="form-control" placeholder="PO Number" disabled>
                                                </div>
                                            </div>
                                        </div>
                                        <div class='col-sm-6'></div>
                                        <div class='col-sm-6'>
                                            <div class="form-group">
                                                <div class="input-group">
                                                    <div class="input-group-append">
                                                        <span class="input-group-text">Issued Date&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</span>
                                                    </div>
                                                    <input type="text" id="txtIssuedDate" data-validate-length-range="5,15" runat="server" class="form-control datepicker1" placeholder="Issued Date">
                                                    <div class="input-group-append">
                                                        <span class="input-group-text"><i class="fa fa-calendar"></i></span>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                        <div class='col-sm-6'>
                                            <div class="form-group">
                                                <div class="input-group">
                                                    <div class="input-group-append">
                                                        <span class="input-group-text">Request by&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</span>
                                                    </div>
                                                    <asp:DropDownList ID="ddlRequester" class="selectpicker form-control" data-show-subtext="true" data-live-search="true" AppendDataBoundItems="true"
                                                        runat="server" OnSelectedIndexChanged="ddlRequester_SelectedIndexChanged">
                                                        <asp:ListItem Text="" Value=""></asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                        </div>
                                        <div class='col-sm-6'>
                                            <div class="form-group">
                                                <div class="input-group">
                                                    <div class="input-group-append">
                                                        <span class="input-group-text">Delivery Date&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</span>
                                                    </div>
                                                    <input type="text" id="txtDeliveryDate" data-validate-length-range="5,15" runat="server" class="form-control datepicker1" placeholder="Delivery Date">
                                                    <div class="input-group-append">
                                                        <span class="input-group-text"><i class="fa fa-calendar"></i></span>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                        <div class='col-sm-6'>
                                            <div class="form-group">
                                                <div class="input-group">
                                                    <div class="input-group-append">
                                                        <span class="input-group-text">Asset Type&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</span>
                                                    </div>
                                                    <asp:DropDownList ID="ddlAssetStatus" class="custom-select mr-sm-2" AppendDataBoundItems="true"
                                                        runat="server" OnSelectedIndexChanged="ddlAssetStatus_SelectedIndexChanged" ValidateRequestMode="Enabled">
                                                        <asp:ListItem Enabled="true" Text="Select Asset" Value="0"></asp:ListItem>
                                                        <asp:ListItem Text="Fixed Asset" Value="1"></asp:ListItem>
                                                        <asp:ListItem Text="Non Fixed Asset" Value="2"></asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                        </div>
                                        <div class='col-sm-6'>
                                            <div class="form-group">
                                                <div class="input-group">
                                                    <div class="input-group-append">
                                                        <span class="input-group-text">Vendor Name&nbsp;&nbsp;&nbsp;&nbsp;</span>
                                                    </div>
                                                    <asp:DropDownList ID="ddlVendor" class="selectpicker form-control" data-show-subtext="true" data-live-search="true" AppendDataBoundItems="true"
                                                        runat="server" OnSelectedIndexChanged="ddlVendor_SelectedIndexChanged" AutoPostBack="true">
                                                        <asp:ListItem Text="" Value=""></asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                        </div>
                                        <div class='col-sm-6'>
                                            <div class="form-group">
                                                <div class="input-group">
                                                    <div class="input-group-append">
                                                        <span class="input-group-text">Payment Terms</span>
                                                    </div>
                                                    <input runat="server" id="txtPaymentTerms" data-validate-length-range="5,15" type="text" class="form-control" placeholder="Payment of terms...">
                                                </div>
                                            </div>
                                        </div>
                                        <div class='col-sm-6'>
                                            <div class="form-group">
                                                <div class="input-group">
                                                    <div class="input-group-append">
                                                        <span class="input-group-text">Vendor Address</span>
                                                    </div>
                                                    <textarea class="form-control h-150px" rows="3" id="txtAddress" runat="server" disabled></textarea>
                                                </div>
                                            </div>
                                        </div>
                                        <div class='col-sm-6'>
                                            <div class="form-group">
                                                <div class="input-group">
                                                    <div class="input-group-append">
                                                        <span class="input-group-text">Delivery to&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</span>
                                                    </div>
                                                    <textarea class="form-control h-150px" rows="3" id="txtDeliveryTo" runat="server"></textarea>
                                                </div>
                                            </div>
                                        </div>
                                        <asp:HiddenField ID="hlbKodeBarang" runat="server" />
                                        <asp:HiddenField ID="hlbID" runat="server" />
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
                                            <button type="button" style="float: right;" onclick="<%=btnAddItem.ClientID %>.click()" class="btn mb-1 buttonColor">
                                                Add Item
							                    <span class="btn-icon-right"><i class="fa fa-plus-circle"></i></span>
                                            </button>
                                            <asp:Button runat="server" Style="display: none;" ID="btnAddItem" OnClick="btnAddItem_Click"></asp:Button>
                                        </div>
                                        <div class='col-sm-12'>
                                            <div class="table-responsive">
                                                <asp:GridView ID="TableItemPO" runat="server" CssClass="table table-bordered table-striped verticle-middle" AutoGenerateColumns="False" Style="width: 100%"
                                                    ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowCommand="TableItemPO_RowCommand" OnRowDataBound="TableItemPO_RowDataBound" OnSelectedIndexChanged="TableItemPO_SelectedIndexChanged">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="No.">
                                                            <ItemTemplate>
                                                                <%# Container.DataItemIndex + 1 %>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:BoundField DataField="Requesition No." HeaderText="Requesition No." />
                                                        <asp:BoundField DataField="kode_barang" HeaderText="Code" />
                                                        <asp:BoundField DataField="Item" HeaderText="Item" />
                                                        <asp:BoundField DataField="Remark" HeaderText="Remark" />
                                                        <asp:BoundField DataField="Qty" HeaderText="Qty" />
                                                        <asp:BoundField DataField="UOM" HeaderText="UOM" />
                                                        <asp:TemplateField HeaderText="Price">
                                                            <ItemTemplate>
                                                                <input type="text" runat="server" value='<%# string.Format("{0:#,#.00}", Convert.ToDecimal(Eval("Price"))) %>' name="txtPrice" id="txtPrice" data-type="currency" disabled />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Amount">
                                                            <ItemTemplate>
                                                                <input type="text" runat="server" value='<%# string.Format("{0:#,#.00}", Convert.ToDecimal(Eval("Amount"))) %>' name="txtAmount" id="txtAmount" data-type="currency" disabled />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Action">
                                                            <ItemTemplate>
                                                                <asp:LinkButton runat="server" ID="btnRemove" CommandName="Hapus" CommandArgument="<%# Container.DataItemIndex %>" CssClass="btn buttonColorGridview" OnClick="btnRemove_Click" ToolTip="Remove"><i class="fa fa-trash"></i></asp:LinkButton>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                    </Columns>
                                                </asp:GridView>
                                            </div>
                                        </div>
                                        <div class='col-sm-8'></div>
                                        <div class='col-sm-4'>
                                            <div class="form-group">
                                                <div class="input-group">
                                                    <div class="input-group-append">
                                                        <span class="input-group-text">Total Amount (IDR)</span>
                                                    </div>
                                                    <input runat="server" id="txtTotalAmount" data-validate-length-range="5,15" type="text" class="form-control" placeholder="total amount..." disabled>
                                                </div>
                                            </div>
                                        </div>
                                        <div class='col-sm-8'></div>
                                        <div class='col-sm-2'>
                                            <div class="form-group">
                                                <div class="input-group">
                                                    <div class="input-group-append">
                                                        <span class="input-group-text">VAT</span>
                                                    </div>
                                                    <asp:TextBox runat="server" ID="txtVAT" data-validate-length-range="5,15" type="text" class="form-control" placeholder="vat..." onkeydown="if (event.keyCode == 13) { __doPostBack('<%=txtVAT.UniqueID %>', ''); return false; }" OnTextChanged="txtVAT_TextChanged" AutoPostBack="true"></asp:TextBox>
                                                    <div class="input-group-append">
                                                        <span class="input-group-text">%</span>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                        <div class='col-sm-2'>
                                            <div class="form-group">
                                                <div class="input-group">
                                                    <input runat="server" id="txtVatAmount" data-validate-length-range="5,15" type="text" class="form-control" placeholder="vat amount..." disabled>
                                                </div>
                                            </div>
                                        </div>
                                        <div class='col-sm-8'></div>
                                        <div class='col-sm-4'>
                                            <div class="form-group">
                                                <div class="input-group">
                                                    <div class="input-group-append">
                                                        <span class="input-group-text">Grand Total (IDR)&nbsp;&nbsp;&nbsp;</span>
                                                    </div>
                                                    <input runat="server" id="txtGrandTotal" data-validate-length-range="5,15" type="text" class="form-control" placeholder="grand total..." disabled>
                                                </div>
                                            </div>
                                        </div>
                                        <div class='col-sm-8'></div>
                                        <div class='col-sm-4'>
                                            <button type="button" style="float: right;" onclick="<%=btnSubmitPO.ClientID %>.click()" class="btn mb-1 buttonColor">
                                                Submit
							                    <span class="btn-icon-right"><i class="fa fa-check-circle"></i></span>
                                            </button>
                                            <asp:Button runat="server" Style="display: none;" ID="btnSubmitPO" OnClick="btnSubmitPO_Click" OnClientClick="ShowLoading()"></asp:Button>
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
			Modal Add Item
		***********************************-->
    <div class="modal fade bs-example-modal-lg" id="mdlAddItem" tabindex="-1" role="dialog" aria-hidden="true" data-backdrop="false">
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
                                <legend class="scheduler-border"><i class="fa fa-search"></i><span class="nav-text">Find Requesition Item</span></legend>
                                <div class="control-group">
                                    <div class="row">
                                        <div class='col-sm-12'>
                                            <br />
                                            <div class="table-responsive">
                                                <asp:GridView ID="TableRequesitionItem" runat="server" CssClass="table table-striped row-border order-column table-bordered text-nowrap zero-configuration grid" AutoGenerateColumns="False" Style="width: 100%"
                                                    ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowCommand="TableRequesitionItem_RowCommand" OnRowDataBound="TableRequesitionItem_RowDataBound" OnSelectedIndexChanged="TableRequesitionItem_SelectedIndexChanged">
                                                    <HeaderStyle BackColor="#06183d" ForeColor="White" />
                                                    <Columns>
                                                        <asp:TemplateField>
                                                            <ItemTemplate>
                                                                <asp:CheckBox ID="chkSelect" runat="server" OnCheckedChanged="chkSelect_CheckedChanged" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:BoundField DataField="nota" HeaderText="Requesition No." />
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
                                                        <asp:BoundField DataField="no_po" HeaderText="no_po" />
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
                        <div class='col-sm-12'>
                            <button type="button" style="float: right;" onclick="<%=btnSubmit.ClientID %>.click()" class="btn mb-1 buttonColor">
                                Submit
                                <span class="btn-icon-right"><i class="fa fa-check-circle"></i></span>
                            </button>
                            <asp:Button runat="server" Style="display: none;" ID="btnSubmit" OnClick="btnSubmit_Click"></asp:Button>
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
</asp:Content>
