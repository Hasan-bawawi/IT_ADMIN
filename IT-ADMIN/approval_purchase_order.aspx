<%@ Page Title="" Language="C#" MasterPageFile="~/Layout.Master" AutoEventWireup="true" CodeBehind="approval_purchase_order.aspx.cs" Inherits="IT_ADMIN.approval_purchase_order" %>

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
                    window.location.href = 'approval_purchase_order.aspx';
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
        function CannotChangeApproval() {
            swal({
                title: 'Can not change approval!',
                text: '<span style=color:grey>Approval has reached the <label id=txtStatusApproval runat="server"></label></span>',
                type: 'error',
                showConfirmButton: true,
                html: true
            },
                function redirect() {
                    window.location.href = 'approval_purchase_order.aspx';
                }
            );
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <ol class="breadcrumb">
        <li class="breadcrumb-item"><a href="javascript:void(0)">Approval</a></li>
        <li class="breadcrumb-item active"><a>Purchase Order (PO)</a></li>
    </ol>
    <div hidden="hidden">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <rsweb:ReportViewer ID="ApprovePurchaseOrder" runat="server" Width="100%" Height="100%">
        </rsweb:ReportViewer>
    </div>
    <asp:HiddenField ID="hblNIK" runat="server" />
    <div class="container-fluid" id="divManager" runat="server">
        <div class="row">
            <div class="col-12">
                <div class="card">
                    <div class="card-body">
                        <div class="row">
                            <div class="col-12">
                                <fieldset class="scheduler-border">
                                    <legend class="scheduler-border"><i class="fa fa-file-text-o"></i><span class="nav-text">&nbsp;List of Purchase Order (PO) - Need Approval</span></legend>
                                    <div class="control-group">
                                        <div class="table-responsive">
                                            <asp:GridView ID="TablePONeddApproveManager" runat="server" CssClass="table table-striped table-bordered zero-configuration table-hover text-nowrap grid" AutoGenerateColumns="False" Style="width: 100%"
                                                ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnSelectedIndexChanged="TablePONeddApproveManager_SelectedIndexChanged">
                                                <HeaderStyle BackColor="#06183d" ForeColor="White" />
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Action">
                                                        <ItemTemplate>
                                                            <asp:LinkButton runat="server" ID="btnView" CommandName="Tampil" CommandArgument="<%# Container.DataItemIndex %>" CssClass="btn buttonColorGridview" OnClick="btnView_Click" ToolTip="View"><i class="fa fa-search"></i> View</asp:LinkButton>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField DataField="id" HeaderText="id" />
                                                    <asp:BoundField DataField="po_number" HeaderText="PO Number" />
                                                    <asp:BoundField DataField="id_vendor" HeaderText="id_vendor" />
                                                    <asp:BoundField DataField="Vendor" HeaderText="Vendor" />
                                                    <asp:BoundField DataField="po_date" HeaderText="Issued Date" />
                                                    <asp:BoundField DataField="delivery_date" HeaderText="Delivery Date" />
                                                    <asp:BoundField DataField="aset_status" HeaderText="Asset Status" />
                                                    <asp:BoundField DataField="po_created_by" HeaderText="Created by" />
                                                    <asp:BoundField DataField="po_approved_by" HeaderText="Approved by" />
                                                    <asp:BoundField DataField="po_checked_by" HeaderText="Checked by" />
                                                    <asp:BoundField DataField="authorized_by" HeaderText="Authorized by" />
                                                    <asp:BoundField DataField="approve_status" HeaderText="Approval Status" />
                                                    <asp:BoundField DataField="po_status" HeaderText="PO Status" />
                                                    <asp:BoundField DataField="po_type" HeaderText="PO Type" />
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                    </div>
                                </fieldset>
                            </div>

                            <div class="col-12">
                                <fieldset class="scheduler-border">
                                    <legend class="scheduler-border"><i class="fa fa-file-text-o"></i><span class="nav-text">&nbsp;List of Purchase Order (PO) - Has been Approved</span></legend>
                                    <div class="control-group">
                                        <div class="table-responsive">
                                            <asp:GridView ID="TablePOApprovedByManager" runat="server" CssClass="table table-striped table-bordered zero-configuration table-hover text-nowrap grid" AutoGenerateColumns="False" Style="width: 100%"
                                                ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnSelectedIndexChanged="TablePOApprovedByManager_SelectedIndexChanged">
                                                <HeaderStyle BackColor="#06183d" ForeColor="White" />
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Action">
                                                        <ItemTemplate>
                                                            <asp:LinkButton runat="server" ID="btnChangeApprovalManager" CommandName="Ganti" CommandArgument="<%# Container.DataItemIndex %>" CssClass="btn buttonColorGridview" OnClick="btnChangeApprovalManager_Click" ToolTip="Change Approval"><i class="fa fa-refresh"></i> Change Approval</asp:LinkButton>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField DataField="id" HeaderText="id" />
                                                    <asp:BoundField DataField="po_number" HeaderText="PO Number" />
                                                    <asp:BoundField DataField="id_vendor" HeaderText="id_vendor" />
                                                    <asp:BoundField DataField="Vendor" HeaderText="Vendor" />
                                                    <asp:BoundField DataField="po_date" HeaderText="Issued Date" />
                                                    <asp:BoundField DataField="delivery_date" HeaderText="Delivery Date" />
                                                    <asp:BoundField DataField="aset_status" HeaderText="Asset Status" />
                                                    <asp:BoundField DataField="po_created_by" HeaderText="Created by" />
                                                    <asp:BoundField DataField="po_approved_by" HeaderText="Approved by" />
                                                    <asp:BoundField DataField="po_checked_by" HeaderText="Checked by" />
                                                    <asp:BoundField DataField="authorized_by" HeaderText="Authorized by" />
                                                    <asp:BoundField DataField="approve_status" HeaderText="Approval Status" />
                                                    <asp:BoundField DataField="po_status" HeaderText="PO Status" />
                                                    <asp:BoundField DataField="po_type" HeaderText="PO Type" />
                                                </Columns>
                                            </asp:GridView>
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

    <div class="container-fluid" id="divGM" runat="server">
        <div class="row">
            <div class="col-12">
                <div class="card">
                    <div class="card-body">
                        <h4 class="card-title">List of Purchase Order (PO)</h4>
                        <hr />
                        <div class="table-responsive">
                            <asp:GridView ID="TablePONeddApproveGM" runat="server" CssClass="table table-striped table-bordered zero-configuration" AutoGenerateColumns="False" Style="width: 100%"
                                ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnSelectedIndexChanged="TablePONeddApproveGM_SelectedIndexChanged">
                                <HeaderStyle BackColor="#06183d" ForeColor="White" />
                                <Columns>
                                    <asp:TemplateField HeaderText="Action">
                                        <ItemTemplate>
                                            <asp:LinkButton runat="server" ID="btnViewGM" CommandName="Tampil" CommandArgument="<%# Container.DataItemIndex %>" CssClass="btn buttonColorGridview" OnClick="btnViewGM_Click" ToolTip="View"><i class="fa fa-search"></i> View</asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="id" HeaderText="id" />
                                    <asp:BoundField DataField="po_number" HeaderText="PO Number" />
                                    <asp:BoundField DataField="id_vendor" HeaderText="id_vendor" />
                                    <asp:BoundField DataField="Vendor" HeaderText="Vendor" />
                                    <asp:BoundField DataField="po_date" HeaderText="Issued Date" />
                                    <asp:BoundField DataField="delivery_date" HeaderText="Delivery Date" />
                                    <asp:BoundField DataField="aset_status" HeaderText="Asset Status" />
                                    <asp:BoundField DataField="po_created_by" HeaderText="Created by" />
                                    <asp:BoundField DataField="po_approved_by" HeaderText="Approved by" />
                                    <asp:BoundField DataField="po_checked_by" HeaderText="Checked by" />
                                    <asp:BoundField DataField="authorized_by" HeaderText="Authorized by" />
                                    <asp:BoundField DataField="approve_status" HeaderText="Approval Status" />
                                    <asp:BoundField DataField="po_status" HeaderText="PO Status" />
                                    <asp:BoundField DataField="po_type" HeaderText="PO Type" />
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <div class="container-fluid" id="divBOD" runat="server">
        <div class="row">
            <div class="col-12">
                <div class="card">
                    <div class="card-body">
                        <h4 class="card-title">List of Purchase Order (PO)</h4>
                        <hr />
                        <div class="table-responsive">
                            <asp:GridView ID="TablePONeddApproveBOD" runat="server" CssClass="table table-striped table-bordered zero-configuration" AutoGenerateColumns="False" Style="width: 100%"
                                ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnSelectedIndexChanged="TablePONeddApproveBOD_SelectedIndexChanged">
                                <HeaderStyle BackColor="#06183d" ForeColor="White" />
                                <Columns>
                                    <asp:TemplateField HeaderText="Action">
                                        <ItemTemplate>
                                            <asp:LinkButton runat="server" ID="btnViewBOD" CommandName="Tampil" CommandArgument="<%# Container.DataItemIndex %>" CssClass="btn buttonColorGridview" OnClick="btnViewBOD_Click" ToolTip="View"><i class="fa fa-search"></i> View</asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="id" HeaderText="id" />
                                    <asp:BoundField DataField="po_number" HeaderText="PO Number" />
                                    <asp:BoundField DataField="id_vendor" HeaderText="id_vendor" />
                                    <asp:BoundField DataField="Vendor" HeaderText="Vendor" />
                                    <asp:BoundField DataField="po_date" HeaderText="Issued Date" />
                                    <asp:BoundField DataField="delivery_date" HeaderText="Delivery Date" />
                                    <asp:BoundField DataField="aset_status" HeaderText="Asset Status" />
                                    <asp:BoundField DataField="po_created_by" HeaderText="Created by" />
                                    <asp:BoundField DataField="po_approved_by" HeaderText="Approved by" />
                                    <asp:BoundField DataField="po_checked_by" HeaderText="Checked by" />
                                    <asp:BoundField DataField="authorized_by" HeaderText="Authorized by" />
                                    <asp:BoundField DataField="approve_status" HeaderText="Approval Status" />
                                    <asp:BoundField DataField="po_status" HeaderText="PO Status" />
                                    <asp:BoundField DataField="po_type" HeaderText="PO Type" />
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
