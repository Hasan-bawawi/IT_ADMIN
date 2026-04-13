<%@ Page Title="" Language="C#" MasterPageFile="~/Layout.Master" AutoEventWireup="true" CodeBehind="OnProcessRequestAccess.aspx.cs" Inherits="IT_ADMIN.OnProcessRequestAccess" Async="true" %>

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
                    window.location.href = 'OnProcessRequestAccess.aspx';
                }
            );
        }
    </script>
    <script type="text/javascript">
        function FuncSave() {
            swal({
                title: 'Save Success',
                text: 'Form Successfully Submit',
                timer: '2000',
                type: 'success',
                showConfirmButton: false,
                html: true,
            },
                function redirect() {
                    window.location.href = 'OnProcessRequestAccess.aspx';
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
                    window.location.href = 'OnProcessRequestAccess.aspx';
                }
            );
        }
    </script>
    <script type="text/javascript">
        function FuncDelete() {
            swal({
                title: 'Cancel Success',
                text: 'Request Form has been canceled',
                timer: '2000',
                type: 'success',
                showConfirmButton: false,
                html: true,
            },
                function redirect() {
                    window.location.href = 'OnProcessRequestAccess.aspx';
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
                    window.location.href = 'OnProcessRequestAccess.aspx';
                }
            );
        }
    </script>
    <script type="text/javascript">
        function FailedCancel() {
            swal('Cancel Failed!', 'This form already completed / canceled / approved / rejected. Please try another form!', 'error');
        }
    </script>
    <script type="text/javascript">
        function CheckApproveSupport() {
            swal('Save Failed!', 'Please select Approver & IT Support first', 'error');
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
    <script type="text/javascript">
        function CheckApprovalYunas() {
            swal('Your Operation Failed!', 'Yunas has not yet been approved', 'error');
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
            <h1 class="page-header text-overflow" style="color: white;">Request Access Form</h1>
        </div>
        <ol class="breadcrumb">
            <li class="breadcrumb-item"><a href="javascript:void(0)">Request Status</a></li>
            <li class="breadcrumb-item active"><a>Request Access Form</a></li>
        </ol>
    </div>

    <asp:HiddenField ID="hlbID" runat="server" />
    <asp:HiddenField ID="hblNIK" runat="server" />
    <asp:HiddenField ID="hblNIKApprover" runat="server" />
    <asp:HiddenField ID="hlbKodeAppSup" runat="server" />
    <div hidden="hidden">
        <asp:Label ID="lblNamaBranch" runat="server" Text=""></asp:Label>
        <asp:HiddenField ID="hlbticketno" runat="server" />
        <asp:HiddenField ID="hlbnikrequester" runat="server" />
        <asp:HiddenField ID="hlbnikapprover" runat="server" />
        <asp:HiddenField ID="hlbniksystemowner" runat="server" />
        <asp:HiddenField ID="hlbnikappyunas" runat="server" />
        <asp:HiddenField ID="hlbemailappyunas" runat="server" />
        <asp:HiddenField ID="hlbemailapprover" runat="server" />
        <asp:HiddenField ID="hlbemailrequester" runat="server" />
        <asp:HiddenField ID="hlbemailsupport" runat="server" />
        <asp:HiddenField ID="hlbnamerequester" runat="server" />
        <asp:HiddenField ID="hlbnamesuperior" runat="server" />
        <asp:HiddenField ID="hlbnamesystemowner" runat="server" />
        <asp:HiddenField ID="hlbnameyunasapp" runat="server" />
        <asp:HiddenField ID="hlbrequestdate" runat="server" />
        <asp:HiddenField ID="hlbDescription" runat="server" />
        <asp:HiddenField ID="hlbreqType" runat="server" />
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <rsweb:ReportViewer ID="FinishRequestAccess" runat="server" Width="100%" Height="100%" Visible="false">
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
                                    <legend class="scheduler-border">List of User Request Acces Status</legend>
                                    <%--<button type="button" onclick="<%=btnCancel.ClientID %>.click()" class="btn mb-1 buttonColor">Cancel Form
								<span class="btn-icon-right"><i class="fa fa-remove"></i></span></button>
								<asp:Button runat="server" Style="display: none;" ID="btnCancel" OnClick="btnCancel_Click"></asp:Button>--%>
                                    <div class="table-responsive">
                                        <asp:GridView ID="TableStatusUserRequestAcces" runat="server" CssClass="table table-striped table-bordered zero-configuration table-hover text-nowrap grid" AutoGenerateColumns="False" Style="width: 100%"
                                            ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowDataBound="TableStatusUserRequestAcces_RowDataBound" OnRowCommand="TableStatusUserRequestAcces_RowCommand" OnSelectedIndexChanged="TableStatusUserRequestAcces_SelectedIndexChanged">
                                            <HeaderStyle BackColor="#06183d" ForeColor="White" />
                                            <Columns>
                                                <asp:TemplateField HeaderText="Cancel Form">
                                                    <ItemTemplate>
                                                        <asp:LinkButton runat="server" ID="btnCancel" CommandName="batal" CommandArgument="<%# Container.DataItemIndex %>" CssClass="btn buttonColorGridview" OnClick="btnCancel_Click" OnClientClick="ShowLoading()" ToolTip="Cancel Form"><i class="fa fa-remove"></i></asp:LinkButton>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Action">
                                                    <ItemTemplate>
                                                        <asp:LinkButton runat="server" ID="btnView" CommandName="lihat" CommandArgument="<%# Container.DataItemIndex %>" CssClass="btn buttonColorGridview" OnClick="btnView_Click" ToolTip="View"><i class="fa fa-edit"></i> View</asp:LinkButton>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <%--<asp:CommandField ShowSelectButton="True" buttontype="Image" SelectImageUrl="~/images/view.png" SelectText="Select" ControlStyle-ForeColor="Blue"/>--%>
                                                <asp:BoundField DataField="ticket_no" HeaderText="Ticket No." />
                                                <asp:BoundField DataField="RequestBy" HeaderText="RequestBy" />
                                                <asp:BoundField DataField="Superior" HeaderText="Superior" />
                                                <asp:BoundField DataField="SystemOwner" HeaderText="SystemOwner" />
                                                <asp:BoundField DataField="ApproverYunas" HeaderText="ApproverYunas" />
                                                <asp:BoundField DataField="filing_date" HeaderText="Date of Filing" />
                                                <asp:BoundField DataField="request_type" HeaderText="Request Type" />
                                                <asp:BoundField DataField="level_user" HeaderText="Level User" />
                                                <asp:BoundField DataField="phase_usage" HeaderText="Phase Usage" />
                                                <asp:BoundField DataField="note" HeaderText="Request Note" />
                                                <asp:BoundField DataField="YUNAS" HeaderText="YUNAS" />
                                                <asp:BoundField DataField="EMAIL" HeaderText="EMAIL" />
                                                <asp:BoundField DataField="FFIS" HeaderText="FFIS" />
                                                <asp:BoundField DataField="NETWORK ACCESS" HeaderText="NETWORK ACCESS" />
                                                <asp:BoundField DataField="status_request" HeaderText="Status Request" />
                                                <asp:BoundField DataField="status_approve" HeaderText="Status Approval" />
                                                <asp:BoundField DataField="EmailSystemOwner" HeaderText="EmailSystemOwner" />
                                                <asp:BoundField DataField="EmailApproverYunas" HeaderText="EmailApproverYunas" />
                                                <asp:BoundField DataField="EmailRequester" HeaderText="EmailRequester" />
                                                <asp:BoundField DataField="EmailApprover" HeaderText="EmailApprover" />
                                                <asp:BoundField DataField="nama_branch" HeaderText="Branch" />
                                                <asp:BoundField DataField="nik_system_owner" HeaderText="nik_system_owner" />
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </fieldset>
                            </div>
                        </div>
                    </div>
                </div>
                <a href="Layout.Master.cs">Layout.Master.cs</a>
            </div>
        </div>
    </div>

    <!-- Req access process modal -->
    <div class="modal fade bs-example-modal-lg" id="mdlProcessRequestAccess" tabindex="-1" role="dialog" aria-hidden="true">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">

                <div class="modal-header">
                    <h4 class="modal-title" id="myModalLabel1">Process Request Access</h4>
                    <button type="button" class="close" data-dismiss="modal">
                        <span aria-hidden="true">×</span>
                    </button>
                </div>
                <div class="modal-body">
                    <div class="row">
                        <asp:HiddenField ID="HiddenField1" runat="server" />

                        <div class='col-sm-3'>
                            Ticket No.
					<div class="form-group">
                        <div class='input-group'>
                            <input runat="server" id="txtNoTicket" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Ticket No." required="required" disabled>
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
                            Date of Filing
					<div class="form-group">
                        <div class='input-group'>
                            <input runat="server" id="txtDateOfFilling" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Date of Filing" required="required" disabled>
                        </div>
                    </div>
                        </div>
                        <div class='col-sm-3'>
                            System Owner
					<div class="input-group">

                        <input runat="server" id="txtSystemOwner" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="System Owner" required="required" disabled>
                        <div class="input-group-append">
                            <button type="button" class="btn buttonColor" onclick="<%=btnEditSystemOwner.ClientID %>.click()">
                                <i class="fa fa-edit"></i>Edit</button>
                            <asp:Button runat="server" Style="display: none;" ID="btnEditSystemOwner" OnClick="btnEditSystemOwner_Click"></asp:Button>
                        </div>
                    </div>
                        </div>

                        <div class='col-sm-12'>
                            Note
					<div class="form-group">
                        <div class='input-group'>
                            <textarea class="form-control" id="txtNote" runat="server" name="val-inquiry" rows="5" placeholder="Note" required="required"></textarea>

                        </div>
                    </div>
                        </div>

                        <div class='col-sm-3'>
                            <br />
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

    <!-- ITSupport modal -->
    <div class="modal fade bs-example-modal-lg" id="mdlITSupport" tabindex="-1" role="dialog" aria-hidden="true">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">

                <div class="modal-header">
                    <h4 class="modal-title" id="myModalLabel3">List System Owner (IT)</h4>
                    <button type="button" class="close" data-dismiss="modal">
                        <span aria-hidden="true">×</span>
                    </button>
                </div>
                <div class="modal-body">
                    <div class="x_content">
                        <div class="row">
                            <div class="col-sm-12">
                                <div class="card-box table-responsive">


                                    <asp:GridView ID="TableITSupport" runat="server" CssClass="table table-striped table-bordered zero-configuration text-nowrap" AutoGenerateColumns="False" Style="width: 100%"
                                        ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowDataBound="TableITSupport_RowDataBound" OnRowCommand="TableITSupport_RowCommand"
                                        OnSelectedIndexChanged="TableITSupport_SelectedIndexChanged">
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

    <script>
        $(document).ready(function () {
            $(".datepicker1").datepicker({ format: 'mm/dd/yyyy', autoclose: true, todayBtn: 'linked' })
        });
    </script>

    <script src="plugins/tables/js/datatable/dataTables.fixedColumns.min.js"></script>
    <script src="plugins/tables/js/datatable/dataTables.fixedColumns.js"></script>

    <script type="text/javascript">
        $(document).ready(function () {
            $(".grid").DataTable(
                {
                    scrollY: "500px",
                    scrollX: true,
                    scrollCollapse: true,
                    paging: true
                    //fixedColumns: {
                    //	left: 2
                    //}

                });
        });
    </script>

    <!--**********************************
    Modal Confirm Yunas
    ***********************************-->
    <div class="modal fade bs-example-modal-lg" id="mdlConfirmYunas" tabindex="-1" role="dialog" aria-hidden="true" data-backdrop="false">
        <div class="modal-dialog modal-dialog-centered">
            <div class="modal-content">
                <div class="modal-header justify-content-center">
                    <asp:Image ID="Image1" runat="server" Width="20%" Height="90%" ImageUrl="~/images/info.png" />
                </div>
                <div class="modal-body text-center">
                    <h3>Yunas has not yet been approved, click Send to reminder.</h3>
                </div>
                <div class="modal-footer justify-content-center">
                    <button type="button" onclick="<%=btnSend.ClientID %>.click()" class="btn btn-danger">Send</button>
                    <asp:Button runat="server" Style="display: none;" ID="btnSend" OnClick="btnSend_Click"></asp:Button>
                    <button type="button" class="btn btn-secondary" data-dismiss="modal">Close</button>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
