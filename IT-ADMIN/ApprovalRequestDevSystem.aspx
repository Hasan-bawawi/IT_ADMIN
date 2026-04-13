<%@ Page Title="" Language="C#" MasterPageFile="~/Layout.Master" AutoEventWireup="true" CodeBehind="ApprovalRequestDevSystem.aspx.cs" Inherits="IT_ADMIN.ApprovalRequestDevSystem" Async="true" %>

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
                    window.location.href = 'ApprovalRequestDevSystem.aspx';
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
            <h1 class="page-header text-overflow" style="color: white;">Approval Request On System - IT</h1>
        </div>
        <ol class="breadcrumb">
            <li class="breadcrumb-item"><a href="javascript:void(0)">Approval Request</a></li>
            <li class="breadcrumb-item active"><a>Approval Request On System</a></li>
        </ol>
    </div>


    <asp:HiddenField ID="hlbID" runat="server" />
    <asp:HiddenField ID="hblNIK" runat="server" />
    <asp:HiddenField ID="hblNIKApprover" runat="server" />
    <asp:HiddenField ID="hlbKodeAppSup" runat="server" />
    <asp:HiddenField ID="hlbEmailRequester" runat="server" />
    <asp:HiddenField ID="hlbEmailSuperior" runat="server" />
    <div hidden="hidden">
        <asp:Label ID="lblNamaBranch" runat="server" Text=""></asp:Label>
        <asp:Label ID="lblEmail" runat="server" Text=""></asp:Label>
        <asp:Label ID="lblLvlUser" runat="server" Text=""></asp:Label>
        <asp:Label ID="lblname" runat="server" Text=""></asp:Label>


        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <rsweb:ReportViewer ID="ApproveDevSystem" runat="server" Width="100%" Height="100%" Visible="false">
        </rsweb:ReportViewer>
        <rsweb:ReportViewer ID="ReportViewerRequestOnSystem" runat="server" Width="100%" Height="100%">
        </rsweb:ReportViewer>
    </div>

    <div class="container-fluid">
        <div class="row">
            <div class="col-md-12 col-sm-12 ">
                <div class="card custom-card-body">
                    <div class="card-body">
                        <div class="row">
                            <div class='col-sm-12'>
                                <fieldset class="scheduler-border">
                                    <legend class="scheduler-border">List Request On System for Approval</legend>
                                    <div class="table-responsive">
                                        <asp:GridView ID="TableApprovalRequestDevSystem" runat="server" CssClass="table table-striped table-bordered zero-configuration text-nowrap" AutoGenerateColumns="False" Style="width: 100%"
                                            ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowCommand="TableApprovalRequestDevSystem_RowCommand" OnSelectedIndexChanged="TableApprovalRequestDevSystem_SelectedIndexChanged">
                                            <HeaderStyle BackColor="#06183d" ForeColor="White" />
                                            <Columns>
                                                <asp:CommandField ShowSelectButton="True" ButtonType="Image" SelectImageUrl="~/images/view.png" SelectText="Edit" ControlStyle-ForeColor="Blue" />
                                                <asp:BoundField DataField="request_no" HeaderText="Request No." />
                                                <asp:BoundField DataField="Request By" HeaderText="Request by" />
                                                <asp:BoundField DataField="Superior" HeaderText="Acknowledge by" />
                                                <asp:BoundField DataField="Approver By" HeaderText="Received by" />
                                                <asp:BoundField DataField="Develop By" HeaderText="Develop By" />
                                                <asp:BoundField DataField="subject" HeaderText="Subject" />
                                                <asp:BoundField DataField="detail_req" HeaderText="Detail Request" />
                                                <asp:BoundField DataField="request_date" HeaderText="Request Date" />
                                                <asp:BoundField DataField="start_date" HeaderText="Start Date" />
                                                <asp:BoundField DataField="target_date" HeaderText="Target Date" />
                                                <asp:BoundField DataField="finish_date" HeaderText="Finish Date" />
                                                <asp:BoundField DataField="go_live" HeaderText="Go live" />
                                                <asp:BoundField DataField="attachment" HeaderText="Attachment" />
                                                <asp:BoundField DataField="format" HeaderText="Format" />
                                                <asp:BoundField DataField="upload" HeaderText="Upload" />
                                                <asp:BoundField DataField="status" HeaderText="Status" />
                                                <asp:BoundField DataField="status_approve" HeaderText="Superior Approval Status" />
                                                <asp:BoundField DataField="status_approve_it" HeaderText="IT Approval Status" />
                                                <asp:BoundField DataField="remaks" HeaderText="Remaks" />
                                                <asp:BoundField DataField="EmailRequester" HeaderText="Requester Email" />
                                                <asp:BoundField DataField="EmailITApprover" HeaderText="IT Approver Email" />
                                                <asp:BoundField DataField="EmailSuperior" HeaderText="Superior Email" />
                                                <asp:BoundField DataField="EmailDevelop" HeaderText="Delveloper Email" />
                                            </Columns>
                                        </asp:GridView>

                                    </div>
                                </fieldset>
                            </div>
                            <div class='col-sm-12'>
                                <fieldset class="scheduler-border">
                                    <legend class="scheduler-border">List Request On System Approved</legend>
                                    <div class="table-responsive">
                                        <asp:GridView ID="TableApproved" runat="server" CssClass="table table-striped table-bordered zero-configuration text-nowrap" AutoGenerateColumns="False" Style="width: 100%"
                                            ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowCommand="TableApproved_RowCommand" OnSelectedIndexChanged="TableApproved_SelectedIndexChanged">
                                            <HeaderStyle BackColor="#06183d" ForeColor="White" />
                                            <Columns>
                                                <asp:CommandField ShowSelectButton="True" ButtonType="Image" SelectImageUrl="~/images/download_pdf.png" SelectText="Edit" ControlStyle-ForeColor="Blue" />
                                                <asp:BoundField DataField="request_no" HeaderText="Request No." />
                                                <asp:BoundField DataField="Request By" HeaderText="Request by" />
                                                <asp:BoundField DataField="Approver By" HeaderText="Approved by" />
                                                <asp:BoundField DataField="subject" HeaderText="Subject" />
                                                <asp:BoundField DataField="detail_req" HeaderText="Detail Request" />
                                                <asp:BoundField DataField="request_date" HeaderText="Request Date" />
                                                <asp:BoundField DataField="start_date" HeaderText="Start Date" />
                                                <asp:BoundField DataField="target_date" HeaderText="Target Date" />
                                                <asp:BoundField DataField="finish_date" HeaderText="Finish Date" />
                                                <asp:BoundField DataField="go_live" HeaderText="Go live" />
                                                <asp:BoundField DataField="attachment" HeaderText="Attachment" />
                                                <asp:BoundField DataField="format" HeaderText="Format" />
                                                <asp:BoundField DataField="upload" HeaderText="Upload" />
                                                <asp:BoundField DataField="status" HeaderText="Status" />
                                                <asp:BoundField DataField="status_approve" HeaderText="Approval Status" />
                                                <asp:BoundField DataField="remaks" HeaderText="Remaks" />
                                                <asp:BoundField DataField="Email" HeaderText="Email" />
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
    <div class="modal fade bs-example-modal-lg" id="mdlApproveReqDevSys" tabindex="-1" role="dialog" aria-hidden="true">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">

                <div class="modal-header">
                    <h4 class="modal-title" id="myModalLabel1">Approval Request On System</h4>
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
                            Request No.
					<div class="form-group">
                        <div class='input-group'>
                            <input runat="server" id="txtReqNo" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Request No." required="required" disabled>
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
                            Request by
					<div class="form-group">
                        <div class='input-group'>
                            <input runat="server" id="txtRequester" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Request by" required="required" disabled>
                        </div>
                    </div>
                        </div>

                        <div class='col-sm-3'>
                            Acknowledge by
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
                            Start Date
					<div class="form-group">
                        <div class='input-group'>
                            <input runat="server" id="txtStartDate" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Start Date" required="required" disabled>
                        </div>
                    </div>
                        </div>

                        <div class='col-sm-3'>
                            Target Date
					<div class="form-group">
                        <div class='input-group'>
                            <input runat="server" id="txtTarget" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Target Date" required="required" disabled>
                        </div>
                    </div>
                        </div>

                        <div class='col-sm-3'>

                            <div class="form-group">
                                <div class='input-group'>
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
                            <input type="text" id="txtApproveDate" data-validate-length-range="5,15" runat="server" class="form-control input-rounded datepicker1" placeholder="Approval Date">
                        </div>
                    </div>
                        </div>

                        <div class='col-sm-3'>
                            <br />
                            <button type="button" onclick="<%=btnSave.ClientID %>.click()" class="btn buttonColor">
                                <span class="btn-icon-left"><i class="fa fa-save color-success"></i></span>Save</button>
                            <asp:Button runat="server" Style="display: none;" ID="btnSave" OnClick="btnSave_Click" OnClientClick="ShowLoading()"></asp:Button>

                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn buttonColor" data-dismiss="modal">Close</button>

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

    <!-- Datatables -->

    <link href="./plugins/tables/css/datatable/dataTables.bootstrap4.min.css" rel="stylesheet">
    <script src="./plugins/tables/js/jquery.dataTables.min.js"></script>
    <script src="./plugins/tables/js/datatable/dataTables.bootstrap4.min.js"></script>
    <script src="./plugins/tables/js/datatable-init/datatable-basic.min.js"></script>

    <script type="text/javascript" src="vendors/date/JS/jquery-1.10.2.min.js"></script>

    <script>
        $(document).ready(function () {
            $(".datepicker1").datepicker({ format: 'mm/dd/yyyy', autoclose: true, todayBtn: 'linked' })
        });
    </script>

    <script src="vendors/sweetalert.js"></script>
    <script src="vendors/sweetalert.min.js"></script>
</asp:Content>
