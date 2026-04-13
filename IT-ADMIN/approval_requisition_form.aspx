<%@ Page Title="" Language="C#" MasterPageFile="~/Layout.Master" AutoEventWireup="true" CodeBehind="approval_requisition_form.aspx.cs" Inherits="IT_ADMIN.approval_requisition_form" Async="true" %>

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
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/sweetalert/1.1.3/sweetalert.css" />
    <script src="https://cdnjs.cloudflare.com/ajax/libs/sweetalert/1.1.3/sweetalert.min.js"></script>
    <link href="vendors/sweetalert.css" rel="stylesheet" />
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
                    window.location.href = 'approval_requisition_form.aspx';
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
                    window.location.href = 'approval_requisition_form.aspx';
                }
            );
        }
    </script>
    <script type="text/javascript">
        function CheckApproval() {
            swal('Save Failed!', 'Please select Approval first', 'error');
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
            <h1 class="page-header text-overflow" style="color: white;">Approval Requisition Form</h1>
        </div>
        <ol class="breadcrumb">
            <li class="breadcrumb-item"><a href="javascript:void(0)">Approval</a></li>
            <li class="breadcrumb-item active"><a>Approval Requisition Form</a></li>
        </ol>
    </div>


    <asp:HiddenField ID="hlbID" runat="server" />
    <asp:HiddenField ID="hlbiduser" runat="server" />
    <asp:HiddenField ID="hblNIK" runat="server" />
    <asp:HiddenField ID="hlbRequester" runat="server" />
    <asp:HiddenField ID="hblEmail" runat="server" />
    <asp:HiddenField ID="txtstatusApprv" runat="server" />

    <div hidden="hidden">
        <asp:Label ID="lblNamaBranch" runat="server" Text=""></asp:Label>
        <asp:Label ID="lblEmail" runat="server" Text=""></asp:Label>
        <asp:Label ID="lbttd" runat="server" Text=""></asp:Label>
        <asp:Label ID="lblnik" runat="server" Text=""></asp:Label>
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <rsweb:ReportViewer ID="ApprovePurchase" runat="server" Width="100%" Height="100%">
        </rsweb:ReportViewer>
    </div>

    <div class="container-fluid">
        <div class="row">
            <div class="col-md-12 col-sm-12 ">
                <div class="card custom-card-body">
                    <div class="card-body">
                        <div class="row">
                            <div class='col-sm-12' id="divAll" runat="server">
                                <fieldset class="scheduler-border">
                                    <legend class="scheduler-border">List Requisition Form need Approved</legend>
                                    <div class="table-responsive">
                                        <asp:GridView ID="TableApprovalPurchase" runat="server" CssClass="table table-striped table-bordered zero-configuration text-nowrap" AutoGenerateColumns="False" Style="width: 100%"
                                            ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowCommand="TableApprovalPurchase_RowCommand" OnSelectedIndexChanged="TableApprovalPurchase_SelectedIndexChanged">
                                            <HeaderStyle BackColor="#06183d" ForeColor="White" />
                                            <Columns>
                                                <asp:CommandField ShowSelectButton="True" ButtonType="Image" SelectImageUrl="~/images/select.png" SelectText="Select" ControlStyle-ForeColor="Blue" />
                                                <asp:BoundField DataField="nota" HeaderText="Nota" />
                                                <asp:BoundField DataField="nik_requester" HeaderText="NIK Requester" />
                                                <asp:BoundField DataField="Request By" HeaderText="Request by" />
                                                <asp:BoundField DataField="kode_barang" HeaderText="Item Code" />
                                                <asp:BoundField DataField="nama_barang" HeaderText="Item" />
                                                <asp:BoundField DataField="merk" HeaderText="Merk" />
                                                <asp:BoundField DataField="description" HeaderText="Description" />
                                                <asp:BoundField DataField="jumlah_beli" HeaderText="Quantity" />
                                                <asp:BoundField DataField="tanggal_beli" HeaderText="Buying Date" />
                                                <asp:BoundField DataField="remaks" HeaderText="Remaks" />
                                                <asp:BoundField DataField="status" HeaderText="Item Status" />
                                                <asp:BoundField DataField="type_request" HeaderText="Type of Request" />
                                                <asp:BoundField DataField="status_approve" HeaderText="Approval Status" />
                                                <asp:BoundField DataField="nik_approver" HeaderText="NIK Approver" />
                                                <asp:BoundField DataField="Approve By" HeaderText="Approved by" />
                                                <asp:BoundField DataField="Email" HeaderText="Email" />
                                                <asp:BoundField DataField="nama_branch" HeaderText="Branch" />
                                            </Columns>
                                        </asp:GridView>

                                    </div>
                                </fieldset>
                            </div>

                            <div class='col-sm-12' id="divITManager" runat="server">
                                <fieldset class="scheduler-border">
                                    <legend class="scheduler-border">List Requisition Form SUB/SRG</legend>
                                    <div class="table-responsive">
                                        <asp:GridView ID="TableApprovalManagerPurchase" runat="server" CssClass="table table-striped table-bordered zero-configuration" AutoGenerateColumns="False" Style="width: 100%"
                                            ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowCommand="TableApprovalManagerPurchase_RowCommand" OnSelectedIndexChanged="TableApprovalManagerPurchase_SelectedIndexChanged">
                                            <HeaderStyle BackColor="#06183d" ForeColor="White" />
                                            <Columns>
                                                <asp:CommandField ShowSelectButton="True" ButtonType="Image" SelectImageUrl="~/images/select.png" SelectText="Select" ControlStyle-ForeColor="Blue" />
                                                <asp:BoundField DataField="nota" HeaderText="Nota" />
                                                <asp:BoundField DataField="nik_requester" HeaderText="NIK Requester" />
                                                <asp:BoundField DataField="Request By" HeaderText="Request by" />
                                                <asp:BoundField DataField="kode_barang" HeaderText="Item Code" />
                                                <asp:BoundField DataField="nama_barang" HeaderText="Item" />
                                                <asp:BoundField DataField="merk" HeaderText="Merk" />
                                                <asp:BoundField DataField="description" HeaderText="Description" />
                                                <asp:BoundField DataField="jumlah_beli" HeaderText="Quantity" />
                                                <asp:BoundField DataField="tanggal_beli" HeaderText="Buying Date" />
                                                <asp:BoundField DataField="remaks" HeaderText="Remaks" />
                                                <asp:BoundField DataField="status" HeaderText="Item Status" />
                                                <asp:BoundField DataField="type_request" HeaderText="Type of Request" />
                                                <asp:BoundField DataField="status_approve" HeaderText="Approval Status" />
                                                <asp:BoundField DataField="nik_approver" HeaderText="NIK Approver" />
                                                <asp:BoundField DataField="Approve By" HeaderText="Approved by" />
                                                <asp:BoundField DataField="Email" HeaderText="Email" />
                                                <asp:BoundField DataField="nama_branch" HeaderText="Branch" />
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </fieldset>
                            </div>

                            <div class='col-sm-12' id="divGM" runat="server">
                                <fieldset class="scheduler-border">
                                    <legend class="scheduler-border">List Requisition Form need Approve</legend>
                                    <div class="table-responsive">
                                        <asp:GridView ID="TableApprovalGMPurchase" runat="server" CssClass="table table-striped table-bordered zero-configuration" AutoGenerateColumns="False" Style="width: 100%"
                                            ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowCommand="TableApprovalGMPurchase_RowCommand" OnSelectedIndexChanged="TableApprovalGMPurchase_SelectedIndexChanged">
                                            <HeaderStyle BackColor="#06183d" ForeColor="White" />
                                            <Columns>
                                                <asp:CommandField ShowSelectButton="True" ButtonType="Image" SelectImageUrl="~/images/select.png" SelectText="Select" ControlStyle-ForeColor="Blue" />
                                                <asp:BoundField DataField="nota" HeaderText="Nota" />
                                                <asp:BoundField DataField="nik_requester" HeaderText="NIK Requester" />
                                                <asp:BoundField DataField="Request By" HeaderText="Request by" />
                                                <asp:BoundField DataField="kode_barang" HeaderText="Item Code" />
                                                <asp:BoundField DataField="nama_barang" HeaderText="Item" />
                                                <asp:BoundField DataField="merk" HeaderText="Merk" />
                                                <asp:BoundField DataField="description" HeaderText="Description" />
                                                <asp:BoundField DataField="jumlah_beli" HeaderText="Quantity" />
                                                <asp:BoundField DataField="tanggal_beli" HeaderText="Buying Date" />
                                                <asp:BoundField DataField="remaks" HeaderText="Remaks" />
                                                <asp:BoundField DataField="status" HeaderText="Item Status" />
                                                <asp:BoundField DataField="type_request" HeaderText="Type of Request" />
                                                <asp:BoundField DataField="status_approve" HeaderText="Approval Status" />
                                                <asp:BoundField DataField="nik_approver" HeaderText="NIK Approver" />
                                                <asp:BoundField DataField="Approve By" HeaderText="Approved by" />
                                                <asp:BoundField DataField="Email" HeaderText="Email" />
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

    <!-- Approve modal -->
    <div class="modal fade bs-example-modal-lg" id="mdlApprovePurchase" tabindex="-1" role="dialog" aria-hidden="true">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">

                <div class="modal-header">
                    <h4 class="modal-title" id="myModalLabel1">Approval Purchase</h4>
                    <button type="button" class="close" data-dismiss="modal">
                        <span aria-hidden="true">×</span>
                    </button>
                </div>
                <div class="modal-body">
                    <div class="row">
                        <asp:HiddenField ID="HiddenField1" runat="server" />

                        <div class='col-sm-3'>
                            Approval No.
					<div class="form-group">
                        <div class='input-group'>
                            <input runat="server" id="txtNoApp" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Approval No." required="required" disabled>
                        </div>
                    </div>
                        </div>
                        <div class='col-sm-3'>
                            NOTA
					<div class="form-group">
                        <div class='input-group'>
                            <input runat="server" id="txtNota" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="NOTA" required="required" disabled>
                        </div>
                    </div>
                        </div>
                        <%--<div class='col-sm-3'>
					Code Item
					<div class="form-group">
						<div class='input-group'>
							<input runat="server" id="txtKodeItem" class="form-control" data-validate-length-range="5,15" type="text" required="required" disabled/>
						</div>
					</div>
				</div>--%>
                        <div class='col-sm-3'>
                            Approved by
					<div class="form-group">
                        <div class='input-group'>
                            <input runat="server" id="txtApprover" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Approved by" required="required" disabled>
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
                            Approval Status
					<div class="form-group">
                        <div class='input-group'>
                            <asp:DropDownList ID="ddlApproval" class="form-control custom-select mr-sm-2" AppendDataBoundItems="true"
                                runat="server" OnSelectedIndexChanged="ddlApproval_SelectedIndexChanged">
                                <asp:ListItem Enabled="true" Text="Select Status" Value="-1"></asp:ListItem>
                                <asp:ListItem Text="APPROVE" Value="1"></asp:ListItem>
                                <asp:ListItem Text="REJECT" Value="2"></asp:ListItem>
                                <asp:ListItem Text="CANCEL" Value="3"></asp:ListItem>

                            </asp:DropDownList>
                        </div>
                    </div>
                        </div>

                        <div class='col-sm-3'>
                            Approval Date
					<div class="form-group">
                        <div class='input-group'>
                            <input type="text" id="txtAppDate" data-validate-length-range="5,15" runat="server" class="form-control input-rounded datepicker1" placeholder="Approval Date">
                        </div>
                    </div>
                        </div>

                        <div class='col-sm-3'>
                            <br />
                            <%--<button type="button" onclick="<%=btnSave.ClientID %>.click()" class="btn mb-1 btn-rounded btn-success">
							<span class="btn-icon-left"><i class="fa fa-save color-success"></i> </span>Save</button>
							<asp:Button runat="server" Style="display: none;" ID="btnSave" OnClick="btnSave_Click"></asp:Button>--%>
                            <asp:Button runat="server" Visible="false" ID="btnSave" CssClass="btn buttonColor" Text="Submit" OnClick="btnSave_Click" OnClientClick="ShowLoading()"></asp:Button>
                            <asp:Button runat="server" Visible="false" ID="btnSubmit" CssClass="btn buttonColor" Text="Submit" OnClick="btnSubmit_Click" OnClientClick="ShowLoading()"></asp:Button>
                            <asp:Button runat="server" Visible="false" ID="btnSaveGM" CssClass="btn buttonColor" Text="Submit" OnClick="btnSaveGM_Click" OnClientClick="ShowLoading()"></asp:Button>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">

                    <button type="button" onclick="<%=btnClose.ClientID %>.click()" class="btn mb-1 buttonColor">
                        Close
								<span class="btn-icon-right"><i class="fa fa-close"></i></span>
                    </button>
                    <asp:Button runat="server" Style="display: none;" ID="btnClose" OnClick="btnClose_Click"></asp:Button>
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

    <script src="vendors/sweetalert.js"></script>
    <script src="vendors/sweetalert.min.js"></script>

    <script>
        $(document).ready(function () {
            $(".datepicker1").datepicker({ format: 'mm/dd/yyyy', autoclose: true, todayBtn: 'linked' })
        });
    </script>

</asp:Content>
