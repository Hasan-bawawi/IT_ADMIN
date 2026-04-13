<%@ Page Title="" Language="C#" MasterPageFile="~/Layout.Master" AutoEventWireup="true" CodeBehind="ApprovalRequestAcces.aspx.cs" Inherits="IT_ADMIN.ApprovalRequestAcces" Async="true" %>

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
        function FuncSubmit() {
            swal({
                title: 'Submit Success',
                text: 'Request New Item Successfully Submited',
                timer: '2000',
                type: 'success',
                showConfirmButton: false,
                html: true,
            },
                function redirect() {
                    window.location.href = 'ApprovalRequestAcces.aspx';
                }
            );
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
                    window.location.href = 'ApprovalRequestAcces.aspx';
                }
            );
        }
    </script>
    <script type="text/javascript">
        function FuncCancel() {
            swal({
                title: 'Cancel Success',
                text: 'Request form has been canceled',
                timer: '2000',
                type: 'success',
                showConfirmButton: false,
                html: true,
            },
                function redirect() {
                    window.location.href = 'ApprovalRequestAcces.aspx';
                }
            );
        }
    </script>
    <script type="text/javascript">
        function CheckApproval() {
            swal('Save Failed!', 'Please select Approval first', 'error');
        }
    </script>
    <script type="text/javascript">
        function FailedCancel() {
            swal('Cancel Failed!', 'This form already completed / canceled / approved / rejected. Please try another form!', 'error');
        }
    </script>
    <script type="text/javascript">
        function showMsgCheckApprove() {
            swal('Save Failed!', 'PLEASE SELECT STATUS APPROVE', 'error');
        }
    </script>
    <script type="text/javascript">
        function CheckItemSelect() {
            swal('Save Failed!', 'Please select item first', 'error');
        }
    </script>
    <script type="text/javascript">
        function CheckProblem() {
            swal('Save Failed!', 'Please select problem description first', 'error');
        }
    </script>
    <script type="text/javascript">
        function CheckEmpty() {
            swal('Save Failed!', 'Field computer name / quantity / note can not empty', 'error');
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
            <h1 class="page-header text-overflow" style="color: white;">Approval Request Access</h1>
        </div>
        <ol class="breadcrumb">
            <li class="breadcrumb-item"><a href="javascript:void(0)">Approval Request</a></li>
            <li class="breadcrumb-item active"><a>Approval Request Access</a></li>
        </ol>
    </div>



    <div hidden="hidden">
        <asp:HiddenField ID="lblNamaBranch" runat="server" />
        <asp:HiddenField ID="hlbID" runat="server" />
        <asp:HiddenField ID="hlbnikrequester" runat="server" />
        <asp:HiddenField ID="hlbnikapprover" runat="server" />
        <asp:HiddenField ID="hlbnikitsupport" runat="server" />
        <asp:HiddenField ID="hlbnikappyunas" runat="server" />
        <asp:HiddenField ID="hlbemailappyunas" runat="server" />
        <asp:HiddenField ID="hlbemailapprover" runat="server" />
        <asp:HiddenField ID="hlbemailrequester" runat="server" />
        <asp:HiddenField ID="hlbemailsupport" runat="server" />
        <asp:HiddenField ID="hlbapproveryunas" runat="server" />

    </div>
    <div hidden="hidden">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <rsweb:ReportViewer ID="ViewApprovalRequestAccess" runat="server" Width="100%" Height="100%">
        </rsweb:ReportViewer>
        <rsweb:ReportViewer ID="ReportViewerRequestAccess" runat="server" Width="100%" Height="100%">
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
                                    <legend class="scheduler-border">List Request Acces for Approval</legend>
                                    <div class="table-responsive">
                                        <asp:GridView ID="TableRequestAcces" runat="server" CssClass="table table-striped table-bordered zero-configuration table-hover text-nowrap" AutoGenerateColumns="False" Style="width: 100%"
                                            ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowCommand="TableRequestAcces_RowCommand" OnSelectedIndexChanged="TableRequestAcces_SelectedIndexChanged">
                                            <HeaderStyle BackColor="#06183d" ForeColor="White" />
                                            <Columns>
                                                <asp:TemplateField HeaderText="Action">
                                                    <ItemTemplate>
                                                        <asp:LinkButton runat="server" ID="btnView" CommandName="lihat" CommandArgument="<%# Container.DataItemIndex %>" CssClass="btn buttonColorGridview" OnClick="btnView_Click" ToolTip="View"><i class="fa fa-edit"></i> View</asp:LinkButton>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="ticket_no" HeaderText="Ticket No." />
                                                <asp:BoundField DataField="RequestBy" HeaderText="Request by" />
                                                <asp:BoundField DataField="Superior" HeaderText="Superior" />
                                                <asp:BoundField DataField="SystemOwner" HeaderText="System Owner" />
                                                <asp:BoundField DataField="ApproverYunas" HeaderText="Yunas Approval" />
                                                <asp:BoundField DataField="filing_date" HeaderText="Date of Filing" />
                                                <asp:BoundField DataField="request_type" HeaderText="Type of Request" />
                                                <asp:BoundField DataField="level_user" HeaderText="Level User" />
                                                <asp:BoundField DataField="phase_usage" HeaderText="Phase Usage" />
                                                <asp:BoundField DataField="note" HeaderText="Request Note" />
                                                <asp:BoundField DataField="YUNAS" HeaderText="YUNAS" />
                                                <asp:BoundField DataField="EMAIL" HeaderText="EMAIL" />
                                                <asp:BoundField DataField="FFIS" HeaderText="FFIS" />
                                                <asp:BoundField DataField="NETWORK ACCESS" HeaderText="NETWORK ACCESS" />
                                                <asp:BoundField DataField="status_request" HeaderText="Request Status" />
                                                <asp:BoundField DataField="status_approve" HeaderText="Approval Status" />
                                                <asp:BoundField DataField="EmailSystemOwner" HeaderText="Email System Owner" />
                                                <asp:BoundField DataField="EmailApproverYunas" HeaderText="Email Approver Yunas" />
                                                <asp:BoundField DataField="EmailRequester" HeaderText="Email Requester" />

                                            </Columns>
                                        </asp:GridView>

                                    </div>
                                </fieldset>
                            </div>
                            <div class='col-sm-12'>
                                <fieldset class="scheduler-border">
                                    <legend class="scheduler-border">List Request Access Form Approved</legend>
                                    <div class="table-responsive">
                                        <asp:GridView ID="TableApproved" runat="server" CssClass="table table-striped table-bordered zero-configuration table-hover text-nowrap" AutoGenerateColumns="False" Style="width: 100%"
                                            ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowCommand="TableApproved_RowCommand" OnSelectedIndexChanged="TableApproved_SelectedIndexChanged">
                                            <HeaderStyle BackColor="#06183d" ForeColor="White" />
                                            <Columns>
                                                <asp:TemplateField HeaderText="Action">
                                                    <ItemTemplate>
                                                        <asp:LinkButton runat="server" ID="btnDownload" CommandName="lihat" CommandArgument="<%# Container.DataItemIndex %>" CssClass="btn buttonColorGridview" OnClick="btnDownload_Click" ToolTip="Download Form"><i class="fa fa-download"></i> Download Form</asp:LinkButton>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="ticket_no" HeaderText="Ticket No." />
                                                <asp:BoundField DataField="RequestBy" HeaderText="Request by" />
                                                <asp:BoundField DataField="Superior" HeaderText="Superior" />
                                                <asp:BoundField DataField="SystemOwner" HeaderText="System Owner" />
                                                <asp:BoundField DataField="ApproverYunas" HeaderText="Yunas Approval" />
                                                <asp:BoundField DataField="filing_date" HeaderText="Date of Filing" />
                                                <asp:BoundField DataField="request_type" HeaderText="Type of Request" />
                                                <asp:BoundField DataField="level_user" HeaderText="Level User" />
                                                <asp:BoundField DataField="phase_usage" HeaderText="Phase Usage" />
                                                <asp:BoundField DataField="note" HeaderText="Request Note" />
                                                <asp:BoundField DataField="YUNAS" HeaderText="YUNAS" />
                                                <asp:BoundField DataField="EMAIL" HeaderText="EMAIL" />
                                                <asp:BoundField DataField="FFIS" HeaderText="FFIS" />
                                                <asp:BoundField DataField="NETWORK ACCESS" HeaderText="NETWORK ACCESS" />
                                                <asp:BoundField DataField="status_request" HeaderText="Request Status" />
                                                <asp:BoundField DataField="status_approve" HeaderText="Approval Status" />
                                                <asp:BoundField DataField="EmailSystemOwner" HeaderText="Email System Owner" />
                                                <asp:BoundField DataField="EmailApproverYunas" HeaderText="Email Approver Yunas" />
                                                <asp:BoundField DataField="EmailRequester" HeaderText="Email Requester" />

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
    <div class="modal fade bs-example-modal-lg" id="mdlApproveRequestAccess" tabindex="-1" role="dialog" aria-hidden="true">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">

                <div class="modal-header">
                    <h4 class="modal-title" id="myModalLabel1">Approval Request Access</h4>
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
                            <input runat="server" id="txtNoApp" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="No.Approval" required="required" disabled>
                        </div>
                    </div>
                        </div>
                        <div class='col-sm-3'>
                            Ticket No.
					<div class="form-group">
                        <div class='input-group'>
                            <input runat="server" id="txtTicketNo" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Ticket No." required="required" disabled>
                        </div>
                    </div>
                        </div>
                        <div class='col-sm-3'>
                            Request by
					<div class="form-group">
                        <div class='input-group'>
                            <input runat="server" id="txtRequester" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Request by" required="required" disabled>
                        </div>
                    </div>
                        </div>


                        <div class='col-sm-3'>
                            Filing Date
					<div class='input-group'>
                        <input runat="server" id="txtFilingdate" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Filing Date" required="required" disabled>
                    </div>
                        </div>

                        <div class='col-sm-3'>
                            Type of Request
					<div class="form-group">
                        <div class='input-group'>
                            <input runat="server" id="txtRequestType" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Type of Request" required="required" disabled>
                        </div>
                    </div>
                        </div>
                        <div class='col-sm-3'>
                            Approved by
					<div class="form-group">
                        <div class='input-group'>
                            <input runat="server" id="txtApprover" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Approved by" required="required" disabled>
                        </div>
                    </div>
                        </div>

                        <div class='col-sm-3'>
                            System Owner
					<div class="form-group">
                        <div class='input-group'>
                            <input runat="server" id="txtSystemOwner" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="System Owner" required="required" disabled>
                        </div>
                    </div>
                        </div>
                        <div class='col-sm-3'>
                            Request Status
					<div class="form-group">
                        <div class='input-group'>
                            <input runat="server" id="txtStatusRequest" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Status Request" required="required" disabled>
                        </div>
                    </div>
                        </div>
                        <div class='col-sm-12'>
                            Note
					<div class="form-group">
                        <div class='input-group'>
                            <input runat="server" id="txtNote" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Note" required="required" disabled>
                        </div>
                    </div>
                        </div>






                        <%--<div class='col-sm-3'>
					Approver Yunas
					<div class="form-group">
						<div class='input-group'>
							<input runat="server" id="txtApproverYunas" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Approver Yunas" required="required" disabled >
							
						</div>
					</div>
				</div>--%>

                        <div class='col-sm-3'>
                            Approval Status
					<div class="form-group">
                        <div class='input-group'>
                            <asp:DropDownList ID="ddlApproval" class="form-control custom-select mr-sm-2" AppendDataBoundItems="true"
                                runat="server" OnSelectedIndexChanged="ddlApproval_SelectedIndexChanged">
                                <asp:ListItem Enabled="true" Text="Select Approval" Value="-1"></asp:ListItem>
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
                            <button type="button" onclick="<%=btnSave.ClientID %>.click()" class="btn mb-1 buttonColor">
                                Save
				<span class="btn-icon-right"><i class="fa fa-save"></i></span>
                            </button>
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

    <script type="text/javascript" src="vendors/date/JS/jquery-1.10.2.min.js"></script>

    <script>
        $(document).ready(function () {
            $(".datepicker1").datepicker({ format: 'mm/dd/yyyy', autoclose: true, todayBtn: 'linked' })
        });
    </script>

    <script src="vendors/sweetalert.js"></script>
    <script src="vendors/sweetalert.min.js"></script>
</asp:Content>
