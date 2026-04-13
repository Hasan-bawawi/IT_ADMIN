<%@ Page Title="" Language="C#" MasterPageFile="~/Layout.Master" AutoEventWireup="true" CodeBehind="detail_purchase_order.aspx.cs" Inherits="IT_ADMIN.detail_purchase_order" %>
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
    <style>

    <!-- Progress with steps -->

    ol.progtrckr {
        margin: 0;
        padding: 0;
        list-style-type: none;
    }

    ol.progtrckr li {
        display: inline-block;
        text-align: center;
        line-height: 3em;
    }

    ol.progtrckr[data-progtrckr-steps="2"] li { width: 49%; }
    ol.progtrckr[data-progtrckr-steps="3"] li { width: 33%; }
    ol.progtrckr[data-progtrckr-steps="4"] li { width: 24%; }
    ol.progtrckr[data-progtrckr-steps="5"] li { width: 19%; }
    ol.progtrckr[data-progtrckr-steps="6"] li { width: 16%; }
    ol.progtrckr[data-progtrckr-steps="7"] li { width: 14%; }
    ol.progtrckr[data-progtrckr-steps="8"] li { width: 12%; }
    ol.progtrckr[data-progtrckr-steps="9"] li { width: 11%; }

    ol.progtrckr li.progtrckr-done {
        color: black;
        border-bottom: 4px solid yellowgreen;
    }
    ol.progtrckr li.progtrckr-todo {
        color: silver; 
        border-bottom: 4px solid silver;
    }

    ol.progtrckr li:after {
        content: "\00a0\00a0";
    }
    ol.progtrckr li:before {
        position: relative;
        bottom: -2.5em;
        float: left;
        left: 50%;
        line-height: 1em;
    }
    ol.progtrckr li.progtrckr-done:before {
        font-family: FontAwesome;
        content: "\f058";
        color: white;
        background-color: yellowgreen;
        height: 1.2em;
        width: 1.2em;
        line-height: 1.2em;
        border: none;
        border-radius: 1.2em;
    }
    ol.progtrckr li.progtrckr-todo:before {
        font-family: FontAwesome;
        content: "\f252";
        color: silver;
        background-color: white;
        font-size: 1.5em;
        bottom: -1.6em;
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
        function FuncSave() {
            swal({
                title: 'Approval Success',
                text: 'Form Successfully Submited',
                timer: '2000',
                type: 'success',
                showConfirmButton: false,
                html: true,
            },
                function redirect() {
                    window.location.href = 'approval_purchase_order.aspx';
                }
            );
        }
    </script>
	<script type="text/javascript">
        function FuncReject() {
            swal({
                title: 'Save Success',
                text: 'Request form has been Reject/Cancel',
                timer: '2000',
                type: 'success',
                showConfirmButton: false,
                html: true,
            },
                function redirect() {
                    window.location.href = 'approval_purchase_order.aspx';
                }
            );
        }
    </script>
	<script type="text/javascript">
        function CheckApproval() {
            swal('Save Failed!', 'Please select approval or approval date first!', 'error');
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <ol class="breadcrumb">
        <li class="breadcrumb-item"><a href="javascript:void(0)">Approval</a></li>
        <li class="breadcrumb-item"><a href="approval_purchase_order.aspx">Approval Purchase Order (PO)</a></li>
        <li class="breadcrumb-item active"><a>
            <asp:Label runat="server" ID="lbPONumberBreadcrumb"></asp:Label></a></li>
    </ol>
    <div hidden="hidden">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
		</asp:ScriptManager>
		<rsweb:ReportViewer ID="ApprovalPurchaseOreder" runat="server" Width="100%" Height="100%">
		</rsweb:ReportViewer>
    </div>
    <asp:HiddenField ID="hlbID" runat="server" />
    <asp:HiddenField ID="hlbNIKManager" runat="server" />
    <asp:HiddenField ID="hlbNIKGM" runat="server" />
    <asp:HiddenField ID="hlbNIKBOD" runat="server" />
    <asp:HiddenField ID="hlbKodeApproval" runat="server" />
    <asp:HiddenField ID="hlbGrandTotal" runat="server" />

    <div class="container-fluid">
        <div class="row">
            <div class="col-md-12 col-sm-12 ">
                <div class="card">
                    <div class="card-body">
                        <div class="row">
                            <div class='col-sm-12' id="divManagerUnder_1jt" runat="server">
                                <ol class="progtrckr" data-progtrckr-steps="5">
                                    <li class="progtrckr-done">Create PO</li>
                                    <li class="progtrckr-todo">Manager</li>
                                    <li class="progtrckr-todo">On Proses</li>
                                    <li class="progtrckr-todo">Goods Receipt</li>
                                    <li class="progtrckr-todo">Completed</li>
                                </ol>
                            </div>
                            <div class='col-sm-12' id="divManagerBeetwen_1jt_15jt" runat="server">
                                <ol class="progtrckr" data-progtrckr-steps="6">
                                    <li class="progtrckr-done">Create PO</li>
                                    <li class="progtrckr-todo">Manager</li>
                                    <li class="progtrckr-todo">GM</li>
                                    <li class="progtrckr-todo">On Proses</li>
                                    <li class="progtrckr-todo">Goods Receipt</li>
                                    <li class="progtrckr-todo">Completed</li>
                                </ol>
                            </div>
                            <div class='col-sm-12' id="divManagerUpper_15jt" runat="server">
                                <ol class="progtrckr" data-progtrckr-steps="7">
                                    <li class="progtrckr-done">Create PO</li>
                                    <li class="progtrckr-todo">Manager</li>
                                    <li class="progtrckr-todo">GM</li>
                                    <li class="progtrckr-todo">Presdir/Director</li>
                                    <li class="progtrckr-todo">On Proses</li>
                                    <li class="progtrckr-todo">Goods Receipt</li>
                                    <li class="progtrckr-todo">Completed</li>
                                </ol>
                            </div>
                            <div class='col-sm-12' id="divGMBeetwen_1jt_15jt" runat="server">
                                <ol class="progtrckr" data-progtrckr-steps="6">
                                    <li class="progtrckr-done">Create PO</li>
                                    <li class="progtrckr-done">Manager</li>
                                    <li class="progtrckr-todo">GM</li>
                                    <li class="progtrckr-todo">On Proses</li>
                                    <li class="progtrckr-todo">Goods Receipt</li>
                                    <li class="progtrckr-todo">Completed</li>
                                </ol>
                            </div>
                            <div class='col-sm-12' id="divGMUpper_15jt" runat="server">
                                <ol class="progtrckr" data-progtrckr-steps="7">
                                    <li class="progtrckr-done">Create PO</li>
                                    <li class="progtrckr-done">Manager</li>
                                    <li class="progtrckr-todo">GM</li>
                                    <li class="progtrckr-todo">Presdir/Director</li>
                                    <li class="progtrckr-todo">On Proses</li>
                                    <li class="progtrckr-todo">Goods Receipt</li>
                                    <li class="progtrckr-todo">Completed</li>
                                </ol>
                            </div>
                            <div class='col-sm-12' id="divBOD" runat="server">
                                <ol class="progtrckr" data-progtrckr-steps="7">
                                    <li class="progtrckr-done">Create PO</li>
                                    <li class="progtrckr-done">Manager</li>
                                    <li class="progtrckr-done">GM</li>
                                    <li class="progtrckr-todo">Presdir/Director</li>
                                    <li class="progtrckr-todo">On Proses</li>
                                    <li class="progtrckr-todo">Goods Receipt</li>
                                    <li class="progtrckr-todo">Completed</li>
                                </ol>
                            </div>
                            <div class='col-sm-12'>
                                <br />
                            </div>
                            <div class='col-sm-12'>
                                <fieldset class="scheduler-border">
                                    <legend class="scheduler-border"><i class="fa fa-file-text-o"></i><span class="nav-text">&nbsp;Purchase Order (PO) -
                                        <asp:Label runat="server" ID="lbPONumberHeader"></asp:Label></span></legend>
                                    <div class="control-group">
                                        <div class="row">
                                            <div class='col-sm-2'>
                                                <div class="form-group">
                                                     <b><label>Issued Date</label></b>
                                                </div>
                                            </div>
                                            <div class='col-sm-4'>
                                                <div class="form-group">
                                                    :&nbsp;<asp:Label runat="server" ID="lbIssuedDate"></asp:Label>
                                                </div>
                                            </div>
                                            <div class='col-sm-2'>
                                                <div class="form-group">
                                                     <b><label>Request by</label></b>
                                                </div>
                                            </div>
                                            <div class='col-sm-4'>
                                                <div class="form-group">
                                                    :&nbsp;<asp:Label runat="server" ID="lbRequester"></asp:Label>
                                                </div>
                                            </div>
                                            <div class='col-sm-2'>
                                                <div class="form-group">
                                                     <b><label>Delivery Date</label></b>
                                                </div>
                                            </div>
                                            <div class='col-sm-4'>
                                                <div class="form-group">
                                                    :&nbsp;<asp:Label runat="server" ID="lbDeliveryDate"></asp:Label>
                                                </div>
                                            </div>
                                            <div class='col-sm-2'>
                                                <div class="form-group">
                                                     <b><label>Asset Type</label></b>
                                                </div>
                                            </div>
                                            <div class='col-sm-4'>
                                                <div class="form-group">
                                                    :&nbsp;<asp:Label runat="server" ID="lbAssetType"></asp:Label>
                                                </div>
                                            </div>
                                            <div class='col-sm-2'>
                                                <div class="form-group">
                                                     <b><label>Vendor Name</label></b>
                                                </div>
                                            </div>
                                            <div class='col-sm-4'>
                                                <div class="form-group">
                                                    :&nbsp;<asp:Label runat="server" ID="lbVendorName"></asp:Label>
                                                </div>
                                            </div>
                                            <div class='col-sm-2'>
                                                <div class="form-group">
                                                    <b><label>Payment Terms</label></b>
                                                </div>
                                            </div>
                                            <div class='col-sm-4'>
                                                <div class="form-group">
                                                    :&nbsp;<asp:Label runat="server" ID="lbPaymentTerms"></asp:Label>
                                                </div>
                                            </div>
                                            <div class='col-sm-6'>
                                            <div class="form-group">
                                                <div class="input-group">
                                                    <div class="input-group-append">
                                                        <span class="input-group-text">Approval</span>
                                                    </div>
                                                    <asp:DropDownList ID="ddlApproval" class="custom-select mr-sm-2 form-control" AppendDataBoundItems="true"
                                                        runat="server" OnSelectedIndexChanged="ddlApproval_SelectedIndexChanged" ValidateRequestMode="Enabled">
                                                        <asp:ListItem Enabled="true" Text="Select Approval" Value="0"></asp:ListItem>
                                                        <asp:ListItem Text="Approved" Value="1"></asp:ListItem>
                                                        <asp:ListItem Text="Reject" Value="2"></asp:ListItem>
                                                        <asp:ListItem Text="Cancel" Value="3"></asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                            </div>
                                            <div class='col-sm-6'>
                                            <div class="form-group">
                                                <div class="input-group">
                                                    <div class="input-group-append">
                                                        <span class="input-group-text">Approval Date</span>
                                                    </div>
                                                    <input runat="server" id="txtApprovalDate" data-validate-length-range="5,15" type="text" class="form-control datepicker1" placeholder="Select date...">
                                                    <div class="input-group-append">
                                                        <span class="input-group-text"><i class="fa fa-calendar"></i></span>
                                                    </div>
                                                </div>
                                            </div>
                                            </div>
                                            <div class='col-sm-12'>
                                                <button type="button" onclick="<%=btnViewForm.ClientID %>.click()" class="btn mb-1 buttonColor">
                                                    View Form
                                                <span class="btn-icon-right"><i class="fa fa-search"></i></span>
                                                </button>
                                                <asp:Button runat="server" Style="display: none;" ID="btnViewForm" OnClick="btnViewForm_Click"></asp:Button>
                                               
                                                <button type="button" onclick="<%=btnSubmit.ClientID %>.click()" class="btn mb-1 buttonColor">
                                                    Submit
                                                <span class="btn-icon-right"><i class="fa fa-save"></i></span>
                                                </button>
                                                <asp:Button runat="server" Style="display: none;" ID="btnSubmit" OnClick="btnSubmit_Click" OnClientClick="ShowLoading()"></asp:Button>
                                            </div>
                                        </div>
                                    </div>
                                </fieldset>
                            </div>
                            <div class='col-sm-12'>
                                <fieldset class="scheduler-border">
                                    <legend class="scheduler-border"><i class="fa fa-pencil-square-o"></i><span class="nav-text">&nbsp;Request Details</span></legend>
                                    <div class="control-group">
                                        <div class="row">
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
                                                        <asp:BoundField DataField="rf_number" HeaderText="Requesition No." />
                                                        <asp:BoundField DataField="Item" HeaderText="Item" />
                                                        <asp:BoundField DataField="RemarksItem" HeaderText="Remark" />
                                                        <asp:BoundField DataField="Qty" HeaderText="Qty" />
                                                        <asp:BoundField DataField="UOM" HeaderText="UOM" />
                                                        <asp:TemplateField HeaderText="Price">
                                                            <ItemTemplate>
                                                                <input type="text" runat="server" value='<%# string.Format("{0:#,#.00}", Convert.ToDecimal(Eval("price"))) %>' name="txtPrice" id="txtPrice" data-type="currency" disabled />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Amount">
                                                            <ItemTemplate>
                                                                <input type="text" runat="server" value='<%# string.Format("{0:#,#.00}", Convert.ToDecimal(Eval("amount"))) %>' name="txtAmount" id="txtAmount" data-type="currency" disabled />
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
                                                    <input runat="server" id="txtVAT" data-validate-length-range="5,15" type="text" class="form-control" placeholder="vat..." disabled>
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

    <script type="text/javascript" src="vendors/date/JS/jquery-1.10.2.min.js"></script>

    <script>
        $(document).ready(function () {
            $(".datepicker1").datepicker({ format: 'mm/dd/yyyy', autoclose: true, todayBtn: 'linked' })
        });
    </script>
</asp:Content>
