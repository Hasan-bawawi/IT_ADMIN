<%@ Page Title="" Language="C#" MasterPageFile="~/Layout.Master" AutoEventWireup="true" CodeBehind="ExecutionRequestAccessForm.aspx.cs" Inherits="IT_ADMIN.ExecutionRequestAccessForm" ValidateRequest="false" Async="true" %>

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
                    window.location.href = 'ExecutionRequestAccessForm.aspx';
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
                    window.location.href = 'ExecutionRequestAccessForm.aspx';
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
                    window.location.href = 'ExecutionRequestAccessForm.aspx';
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
                    window.location.href = 'ExecutionRequestAccessForm.aspx';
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
        function FailedExecute() {
            swal('Save Failed!', 'Please field execution date', 'error');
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
            <h1 class="page-header text-overflow" style="color: white;">Execution Request Access Form</h1>
        </div>
        <ol class="breadcrumb">
            <li class="breadcrumb-item"><a href="javascript:void(0)">Request Status</a></li>
            <li class="breadcrumb-item active"><a>Execution Request Access Form</a></li>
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
        <asp:HiddenField ID="hlbrequestdate" runat="server" />
        <asp:HiddenField ID="hlbDescription" runat="server" />
        <asp:HiddenField ID="hlbreqType" runat="server" />
        <asp:HiddenField ID="hlbTotalExecution" runat="server" />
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
                                    <legend class="scheduler-border">List of User Request Acces</legend>
                                    <div class="table-responsive">
                                        <asp:GridView ID="TableUserRequestAcces" runat="server" CssClass="table table-striped table-bordered zero-configuration table-hover text-nowrap grid" AutoGenerateColumns="False" Style="width: 100%"
                                            ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowDataBound="TableUserRequestAcces_RowDataBound" OnRowCommand="TableUserRequestAcces_RowCommand" OnSelectedIndexChanged="TableUserRequestAcces_SelectedIndexChanged">
                                            <HeaderStyle BackColor="#06183d" ForeColor="White" />
                                            <Columns>
                                                <asp:TemplateField HeaderText="Action">
                                                    <ItemTemplate>
                                                        <asp:LinkButton runat="server" ID="btnView" CommandName="lihat" CommandArgument="<%# Container.DataItemIndex %>" CssClass="btn buttonColorGridview" OnClick="btnView_Click" ToolTip="View"><i class="fa fa-edit"></i> View</asp:LinkButton>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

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
                                                <asp:BoundField DataField="status_execution" HeaderText="Execution Status" />
                                                <asp:BoundField DataField="date_execution_email" HeaderText="date_execution_email" />
                                                <asp:BoundField DataField="date_execution_yunas" HeaderText="date_execution_yunas" />
                                                <asp:BoundField DataField="date_execution_ffis" HeaderText="date_execution_ffis" />
                                                <asp:BoundField DataField="date_execution_network" HeaderText="date_execution_network" />
                                                <asp:BoundField DataField="total_execution" HeaderText="total_execution" />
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

    <!-- Req access process modal -->
    <div class="modal fade bs-example-modal-lg" id="mdlProcessRequestAccess" tabindex="-1" role="dialog" aria-hidden="true">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">

                <div class="modal-header">
                    <h4 class="modal-title" id="myModalLabel1">Execution Request Access</h4>
                    <button type="button" class="close" data-dismiss="modal">
                        <span aria-hidden="true">×</span>
                    </button>
                </div>
                <div class="modal-body">
                    <div class="row">
                        <asp:HiddenField ID="HiddenField1" runat="server" />
                        <div class='col-sm-12'>

                            <div class="form-group">
                                <div class='input-group'>
                                    <div class="col-lg-12 col-sm-12">
                                        <div class="card">
                                            <div class="social-graph-wrapper widget-facebook">
                                                <span class="s-icon"><i class="fa fa-info-circle"></i></span>
                                                <div class="d-inline-block">
                                                    <h3 class="card-title text-white">Execution Status</h3>
                                                </div>


                                            </div>
                                            <div class="row">

                                                <div class="col-3 border-right">
                                                    <div class="pt-3 pb-3 pl-0 pr-0 text-center">
                                                        <span class="s-icon"><i class="fa fa-envelope"></i></span>
                                                        <h4 class="m-1">Email</h4>
                                                        <div class="bootstrap-badge">
                                                            <asp:LinkButton ID="btnemailnotyet" runat="server" class="badge badge-pill badge-light" OnClick="btnemailnotyet_Click" Text="">Not Yet Executed</asp:LinkButton>
                                                            <span id="emaildone" runat="server" class="badge badge-pill badge-success" visible="false">Done</span>
                                                        </div>

                                                    </div>
                                                </div>
                                                <div class="col-3 border-right">
                                                    <div class="pt-3 pb-3 pl-0 pr-0 text-center">
                                                        <span class="s-icon"><i class="fa fa-desktop"></i></span>
                                                        <h4 class="m-1">FFIS</h4>
                                                        <div class="bootstrap-badge">
                                                            <asp:LinkButton ID="btnffisnotyet" runat="server" class="badge badge-pill badge-light" OnClick="btnffisnotyet_Click" Text="">Not Yet Executed</asp:LinkButton>
                                                            <span id="ffisdone" runat="server" class="badge badge-pill badge-success" visible="false">Done</span>
                                                        </div>

                                                    </div>
                                                </div>
                                                <div class="col-3 border-right">
                                                    <div class="pt-3 pb-3 pl-0 pr-0 text-center">
                                                        <span class="s-icon"><i class="fa fa-desktop"></i></span>
                                                        <h4 class="m-1">Yunas</h4>
                                                        <div class="bootstrap-badge">
                                                            <asp:LinkButton ID="btnyunasnotyet" runat="server" class="badge badge-pill badge-light" OnClick="btnyunasnotyet_Click" Text="">Not Yet Executed</asp:LinkButton>
                                                            <span id="yunasdone" runat="server" class="badge badge-pill badge-success" visible="false">Done</span>
                                                        </div>

                                                    </div>
                                                </div>
                                                <div class="col-3 border-right">
                                                    <div class="pt-3 pb-3 pl-0 pr-0 text-center">
                                                        <span class="s-icon"><i class="fa fa-random"></i></span>
                                                        <h4 class="m-1">Network/Other</h4>
                                                        <div class="bootstrap-badge">
                                                            <asp:LinkButton ID="btnnetnotyet" runat="server" class="badge badge-pill badge-light" OnClick="btnnetnotyet_Click" Text="">Not Yet Executed</asp:LinkButton>
                                                            <span id="netdone" runat="server" class="badge badge-pill badge-success" visible="false">Done</span>
                                                        </div>

                                                    </div>
                                                </div>


                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>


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

                            <div class="form-group">
                                <div class='input-group'>
                                </div>
                            </div>
                        </div>

                        <div id="login_name_email" runat="server" class='col-sm-3' visible="false">
                            Login Name Email
		<div class="form-group">
            <div class='input-group'>
                <input runat="server" id="txtLoginNameEmail" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Login Name Email">
            </div>
        </div>
                        </div>
                        <div id="password_email" runat="server" class='col-sm-3' visible="false">
                            Password Email
		<div class="form-group">
            <div class='input-group'>
                <input runat="server" id="txtPasswordEmail" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Optional">
            </div>
        </div>
                        </div>
                        <div id="date_of_filling_email" runat="server" class='col-sm-3' visible="false">
                            Date Of Execution Email
		<div class="form-group">
            <div class='input-group'>
                <input type="text" id="txtDateOfExecutionEmail" data-validate-length-range="5,15" runat="server" class="form-control input-rounded datepicker1" placeholder="Date Of Execution Email">
            </div>
        </div>
                        </div>

                        <div id="login_name_ffis" runat="server" class='col-sm-3' visible="false">
                            Login Name FFIS
		<div class="form-group">
            <div class='input-group'>
                <input runat="server" id="txtLoginNameFFIS" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Login Name FFIS">
            </div>
        </div>
                        </div>
                        <div id="password_ffis" runat="server" class='col-sm-3' visible="false">
                            Password FFIS
		<div class="form-group">
            <div class='input-group'>
                <input runat="server" id="txtPasswordFFIS" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Optional">
            </div>
        </div>
                        </div>
                        <div id="date_of_filling_ffis" runat="server" class='col-sm-3' visible="false">
                            Date Of Execution FFIS
		<div class="form-group">
            <div class='input-group'>
                <input type="text" id="txtDateOfExecutionFFIS" data-validate-length-range="5,15" runat="server" class="form-control input-rounded datepicker1" placeholder="Date Of Execution FFIS">
            </div>
        </div>
                        </div>

                        <div id="login_name_yunas" runat="server" class='col-sm-3' visible="false">
                            Login Name Yunas
		<div class="form-group">
            <div class='input-group'>
                <input runat="server" id="txtLoginNameYunas" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Login Name Yunas">
            </div>
        </div>
                        </div>
                        <div id="password_yunas" runat="server" class='col-sm-3' visible="false">
                            Password Yunas
		<div class="form-group">
            <div class='input-group'>
                <input runat="server" id="txtPasswordYunas" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Optional">
            </div>
        </div>
                        </div>
                        <div id="date_of_filling_yunas" runat="server" class='col-sm-3' visible="false">
                            Date Of Execution Yunas
		<div class="form-group">
            <div class='input-group'>
                <input type="text" id="txtDateOfExecutionYunas" data-validate-length-range="5,15" runat="server" class="form-control input-rounded datepicker1" placeholder="Date Of Execution Yunas">
            </div>
        </div>
                        </div>

                        <div id="login_name_net" runat="server" class='col-sm-3' visible="false">
                            Login Name Network/Other
		<div class="form-group">
            <div class='input-group'>
                <input runat="server" id="txtLoginNameNetwork" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Login Name Network/Other">
            </div>
        </div>
                        </div>
                        <div id="password_Network" runat="server" class='col-sm-3' visible="false">
                            Password Networ/Other
		<div class="form-group">
            <div class='input-group'>
                <input runat="server" id="txtPasswordNet" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Optional">
            </div>
        </div>
                        </div>
                        <div id="date_of_filling_net" runat="server" class='col-sm-3' visible="false">
                            Date Of Execution Network/Other
		<div class="form-group">
            <div class='input-group'>
                <input type="text" id="txtDateOfExecutionNetwork" data-validate-length-range="5,15" runat="server" class="form-control input-rounded datepicker1" placeholder="Date Of Execution Network">
            </div>
        </div>
                        </div>


                        <div class='col-sm-12'>
                            Remaks
			<div class="form-group">
                <div class='input-group'>
                    <textarea class="form-control" id="txtRemaks" runat="server" name="val-inquiry" rows="5">
					</textarea>

                </div>
            </div>
                        </div>
                        <div class='col-sm-12'>
                            <br />
                            <%--<button id="btnEmail" runat="server" type="button" onclick="<%=btnSaveExEmail.ClientID %>.click()" class="btn mb-1 btn-rounded btn-success" visible="false">
		<span class="btn-icon-left"><i class="fa fa-check color-success"></i> </span>Submit Email</button>--%>
                            <asp:Button runat="server" Visible="false" ID="btnSaveExEmail" CssClass="btn buttonColor" Text="Submit" OnClick="btnSaveExEmail_Click" OnClientClick="ShowLoading()"></asp:Button>

                        </div>
                        <div class='col-sm-12'>
                            <br />
                            <%--<button id="btnFFIS" runat="server" type="button" onclick="<%=btnSaveExFFIS.ClientID %>.click()" class="btn mb-1 btn-rounded btn-success" visible="false">
		<span class="btn-icon-left"><i class="fa fa-check color-success"></i> </span>Submit</button>--%>
                            <asp:Button runat="server" Visible="false" ID="btnSaveExFFIS" CssClass="btn buttonColor" Text="Submit" OnClick="btnSaveExFFIS_Click" OnClientClick="ShowLoading()"></asp:Button>

                        </div>
                        <div class='col-sm-12'>
                            <br />
                            <%--<button id="btnYunas" runat="server" type="button" onclick="<%=btnSaveExYunas.ClientID %>.click()" class="btn mb-1 btn-rounded btn-success" visible="false">
		<span class="btn-icon-left"><i class="fa fa-check color-success"></i> </span>Submit</button>--%>
                            <asp:Button runat="server" Visible="false" ID="btnSaveExYunas" CssClass="btn buttonColor" Text="Submit" OnClick="btnSaveExYunas_Click" OnClientClick="ShowLoading()"></asp:Button>

                        </div>
                        <div class='col-sm-12'>
                            <br />
                            <%--<button id="btnNet" runat="server" type="button" onclick="<%=btnSaveExNet.ClientID %>.click()" class="btn mb-1 btn-rounded btn-success" visible="false">
		<span class="btn-icon-left"><i class="fa fa-check color-success"></i> </span>Submit</button>--%>
                            <asp:Button runat="server" Visible="false" ID="btnSaveExNet" CssClass="btn buttonColor" Text="Submit" OnClick="btnSaveExNet_Click" OnClientClick="ShowLoading()"></asp:Button>

                        </div>


                    </div>
                </div>
                <div class="modal-footer">
                    <asp:Button runat="server" ID="btnClose" CssClass="btn buttonColor" Text="Close" OnClick="btnClose_Click"></asp:Button>

                </div>

            </div>
        </div>
    </div>
</asp:Content>
