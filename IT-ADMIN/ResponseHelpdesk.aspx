<%@ Page Title="" Language="C#" MasterPageFile="~/Layout.Master" AutoEventWireup="true" CodeBehind="ResponseHelpdesk.aspx.cs" Inherits="IT_ADMIN.ResponseHelpdesk" Async="true" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/sweetalert/1.1.3/sweetalert.css" />
    <script src="https://cdnjs.cloudflare.com/ajax/libs/sweetalert/1.1.3/sweetalert.min.js"></script>

    <link href="OtherThemes/acorn/scripts/sweetalert.css" rel="stylesheet" />
    <script type="text/javascript">
        function Func() {
            swal({
                title: 'Sent Success',
                text: 'Reminder Email Successfully Sent',
                timer: '2000',
                type: 'success',
                showConfirmButton: false,
                html: true
            },
                function redirect() {
                    window.location.href = 'ResponseHelpdesk.aspx';
                }
            );
        }
    </script>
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
                    window.location.href = 'ResponseHelpdesk.aspx';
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
                    window.location.href = 'ResponseHelpdesk.aspx';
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
                    window.location.href = 'ResponseHelpdesk.aspx';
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
                    window.location.href = 'ResponseHelpdesk.aspx';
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
            swal('Save Failed!', 'Request Form Not Yet Approve or has been Finish!', 'error');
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
            <h1 class="page-header text-overflow" style="color: white;">IT Helpdesk</h1>
        </div>
        <ol class="breadcrumb">
            <li class="breadcrumb-item"><a href="javascript:void(0)">Request Status</a></li>
            <li class="breadcrumb-item active"><a>IT Helpdesk</a></li>
        </ol>
    </div>

    <div hidden="hidden">
        <asp:HiddenField ID="hlbID" runat="server" />
        <asp:Label ID="lblNamaBranch" runat="server" Text=""></asp:Label>
        <asp:HiddenField ID="hlbnikreporter" runat="server" />
        <asp:HiddenField ID="hlbnikitsupport" runat="server" />
        <asp:HiddenField ID="hlbemailreporter" runat="server" />
        <asp:HiddenField ID="hlbemailitsupport" runat="server" />
        <asp:HiddenField ID="hlbTicketNo" runat="server" />

        <asp:HiddenField ID="hlbPICHelpdesk" runat="server" />
        <asp:HiddenField ID="hlbdate_report" runat="server" />
        <asp:HiddenField ID="hlbReporter" runat="server" />
        <asp:HiddenField ID="hlbtype" runat="server" />
        <asp:HiddenField ID="hlbpriority" runat="server" />
        <asp:HiddenField ID="hlbstatus" runat="server" />
        <asp:HiddenField ID="hlbsubject" runat="server" />
        <asp:HiddenField ID="hlbinquiry" runat="server" />
        <asp:HiddenField ID="hlbreply" runat="server" />
        <asp:HiddenField ID="hlbadm_note" runat="server" />
        <asp:HiddenField ID="hlbdate_close" runat="server" />

        <%--<asp:ScriptManager ID="ScriptManager1" runat="server">
		</asp:ScriptManager>
		<rsweb:ReportViewer ID="ReportViewerITHelpdesk" runat="server" Width="100%" Height="100%">
		</rsweb:ReportViewer>--%>
    </div>

    <div class="container-fluid">
        <div class="row">
            <div class="col-md-12 col-sm-12 ">
                <div class="card custom-card-body">
                    <div class="card-body">
                        <div class="row">
                            <div class='col-sm-12'>
                                <fieldset class="scheduler-border">
                                    <legend class="scheduler-border">List of Ticket IT Helpdesk Open</legend>
                                    <div class="table-responsive">
                                        <asp:GridView ID="TableITHelpdesk" runat="server" CssClass="table table-striped table-bordered zero-configuration table-hover text-nowrap grid" AutoGenerateColumns="False" Style="width: 100%"
                                            ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowCommand="TableITHelpdesk_RowCommand" OnSelectedIndexChanged="TableITHelpdesk_SelectedIndexChanged">
                                            <HeaderStyle BackColor="#06183d" ForeColor="White" />
                                            <Columns>
                                                <asp:TemplateField HeaderText="Action">
                                                    <ItemTemplate>
                                                        <asp:LinkButton runat="server" ID="btnViewOpenTicket" CommandName="lihat" CommandArgument="<%# Container.DataItemIndex %>" CssClass="btn buttonColorGridview" OnClick="btnViewOpenTicket_Click" ToolTip="View"><i class="fa fa-edit"></i> View</asp:LinkButton>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="ticket_no" HeaderText="Ticket No." />
                                                <asp:BoundField DataField="nik_reporter" HeaderText="NIK Reporter" />
                                                <asp:BoundField DataField="Reporter" HeaderText="Reporter" />
                                                <asp:BoundField DataField="PICHelpdesk" HeaderText="PICHelpdesk" />
                                                <asp:BoundField DataField="Email" HeaderText="Email" />
                                                <asp:BoundField DataField="Section" HeaderText="Section" />
                                                <asp:BoundField DataField="type" HeaderText="Type" />
                                                <asp:BoundField DataField="priority" HeaderText="Priority" />
                                                <asp:BoundField DataField="category" HeaderText="Category" />
                                                <asp:BoundField DataField="subject" HeaderText="Subject" />
                                                <asp:BoundField DataField="atachment" HeaderText="Atachment" />
                                                <asp:BoundField DataField="date_report" HeaderText="Date of Report" />
                                                <asp:BoundField DataField="date_close" HeaderText="Date of Close" />
                                                <asp:BoundField DataField="status" HeaderText="Status" />
                                                <asp:BoundField DataField="inquiry" HeaderText="Inquiry" />
                                                <asp:BoundField DataField="reply" HeaderText="Reply" />
                                                <asp:BoundField DataField="adm_note" HeaderText="Administrator Note" />
                                                <asp:BoundField DataField="nama_branch" HeaderText="Branch" />
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </fieldset>
                            </div>
                            <div class='col-sm-12'>
                                <fieldset class="scheduler-border">
                                    <legend class="scheduler-border">List of Ticket need to be Closed by User</legend>
                                    <div class="table-responsive">
                                        <asp:GridView ID="TableTicketTobeClosedByUser" runat="server" CssClass="table table-striped table-bordered zero-configuration table-hover text-nowrap grid" AutoGenerateColumns="False" Style="width: 100%"
                                            ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowCommand="TableTicketTobeClosedByUser_RowCommand" OnSelectedIndexChanged="TableTicketTobeClosedByUser_SelectedIndexChanged">
                                            <HeaderStyle BackColor="#06183d" ForeColor="White" />
                                            <Columns>
                                                <asp:TemplateField HeaderText="Action">
                                                    <ItemTemplate>
                                                        <asp:LinkButton runat="server" ID="btnViewCloseTicket" CommandName="lihat" CommandArgument="<%# Container.DataItemIndex %>" CssClass="btn buttonColorGridview" OnClick="btnViewCloseTicket_Click" OnClientClick="ShowLoading()" ToolTip="Send"><i class="fa fa-paper-plane"></i> Send Reminder</asp:LinkButton>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="ticket_no" HeaderText="Ticket No." />
                                                <asp:BoundField DataField="Reporter" HeaderText="Reporter" />
                                                <asp:BoundField DataField="PICHelpdesk" HeaderText="PICHelpdesk" />
                                                <asp:BoundField DataField="status" HeaderText="Status By IT" />
                                                <asp:BoundField DataField="confirm_close_status" HeaderText="Confirmation Close By User" />
                                                <asp:BoundField DataField="category" HeaderText="Category" />
                                                <asp:BoundField DataField="subject" HeaderText="Subject" />
                                                <asp:BoundField DataField="atachment" HeaderText="Atachment" />
                                                <asp:BoundField DataField="date_report" HeaderText="Date of Report" />
                                                <asp:BoundField DataField="date_start" HeaderText="Date of Start" />
                                                <asp:BoundField DataField="date_close" HeaderText="Date of Close" />
                                                <asp:BoundField DataField="inquiry" HeaderText="Inquiry" />
                                                <asp:BoundField DataField="reply" HeaderText="Reply" />
                                                <asp:BoundField DataField="Email" HeaderText="Email" />
                                                <asp:BoundField DataField="type" HeaderText="Type" />
                                                <asp:BoundField DataField="priority" HeaderText="Priority" />
                                                <asp:BoundField DataField="adm_note" HeaderText="Administrator Note" />
                                                <asp:BoundField DataField="Auto Confirm Close Date" HeaderText="Auto Confirm Close Date" />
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


</asp:Content>
