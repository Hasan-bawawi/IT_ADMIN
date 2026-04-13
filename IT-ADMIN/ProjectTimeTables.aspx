<%@ Page Title="" Language="C#" MasterPageFile="~/Layout.Master" AutoEventWireup="true" CodeBehind="ProjectTimeTables.aspx.cs" Inherits="IT_ADMIN.ProjectTimeTables" EnableEventValidation="false" Async="true" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=15.0.0.0, Culture=neutral, PublicKeyToken=89845DCD8080CC91" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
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
            <h1 class="page-header text-overflow" style="color: white;">Project Time Tables</h1>
        </div>
        <ol class="breadcrumb">
            <li class="breadcrumb-item"><a href="javascript:void(0)">Request Status</a></li>
            <li class="breadcrumb-item active"><a>Project Time Tables</a></li>
        </ol>
    </div>

    <div hidden="hidden">
        <asp:HiddenField ID="lblIDActivityPhase" runat="server" />
        <asp:HiddenField ID="lblNIK" runat="server" />
        <asp:HiddenField ID="hlbID" runat="server" />
        <asp:HiddenField ID="hlbIDDetail" runat="server" />
        <asp:HiddenField ID="hlbemail" runat="server" />
        <asp:HiddenField ID="hlbEmailPIC" runat="server" />
        <asp:HiddenField ID="hlbRequester" runat="server" />
        <asp:HiddenField ID="hlbReqDate" runat="server" />
        <asp:HiddenField ID="hlbSubject" runat="server" />
        <asp:HiddenField ID="hlbITSupport" runat="server" />
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <rsweb:ReportViewer ID="ReportViewerDetailProjectTimeTable" runat="server" Width="100%" Height="100%">
        </rsweb:ReportViewer>
    </div>
    <div hidden="hidden">
        <asp:Label ID="lblNamaBranch" runat="server" Text=""></asp:Label>
    </div>

    <div class="container-fluid">
        <div class="row">
            <div class="col-md-12 col-sm-12 ">
                <div class="card custom-card-body">
                    <div class="card-body">
                        <div class="row">
                            <div class='col-sm-12'>
                                <fieldset class="scheduler-border">
                                    <legend class="scheduler-border">List of Request Develop System</legend>
                                    <div class="table-responsive">
                                        <asp:GridView ID="TableReqDevSystem" runat="server" CssClass="table table-striped table-bordered zero-configuration text-nowrap" AutoGenerateColumns="False" Style="width: 100%"
                                            ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowCommand="TableReqDevSystem_RowCommand" OnRowDataBound="TableReqDevSystem_RowDataBound" OnSelectedIndexChanged="TableReqDevSystem_SelectedIndexChanged">
                                            <HeaderStyle BackColor="#06183d" ForeColor="White" />
                                            <Columns>
                                                <asp:TemplateField HeaderText="View Detail">
                                                    <ItemTemplate>
                                                        <asp:Button Text="Detail" class="btn buttonColor" runat="server" CommandName="Detail" CommandArgument="<%# Container.DataItemIndex %>" OnClick="Detail_Click" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Add Activity">
                                                    <ItemTemplate>
                                                        <asp:Button Text="Add Activity" class="btn buttonColor" runat="server" CommandName="Add" CommandArgument="<%# Container.DataItemIndex %>" OnClick="AddActivity_Click" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:BoundField DataField="request_no" HeaderText="Req.No" />
                                                <asp:BoundField DataField="Request By" HeaderText="Request By" />
                                                <asp:BoundField DataField="Approver By" HeaderText="Approver By" />
                                                <asp:BoundField DataField="Develop By" HeaderText="Develop By" />
                                                <asp:BoundField DataField="subject" HeaderText="Subject" />
                                                <asp:BoundField DataField="detail_req" HeaderText="Detail Req." />
                                                <asp:BoundField DataField="request_date" HeaderText="Req. Date" />
                                                <asp:BoundField DataField="start_date" HeaderText="Start Date" />
                                                <asp:BoundField DataField="target_date" HeaderText="Target Date" />
                                                <asp:BoundField DataField="finish_date" HeaderText="Finish Date" />
                                                <asp:BoundField DataField="go_live" HeaderText="Go live" />
                                                <asp:BoundField DataField="attachment" HeaderText="Attachment" />
                                                <asp:BoundField DataField="format" HeaderText="Format" />
                                                <asp:BoundField DataField="upload" HeaderText="Upload" />
                                                <asp:BoundField DataField="status" HeaderText="Status" />
                                                <asp:BoundField DataField="status_approve" HeaderText="Status Approval" />
                                                <asp:BoundField DataField="remaks" HeaderText="Remaks" />
                                                <asp:BoundField DataField="Email Request" HeaderText="Email Request" />
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </fieldset>
                            </div>
                            <div class='col-sm-12'>
                                <fieldset class="scheduler-border">
                                    <legend class="scheduler-border">Detail Time Activity</legend>
                                    <div class="table-responsive">
                                        <asp:GridView ID="TableProjectTime" runat="server" CssClass="table table-striped table-bordered zero-configuration text-nowrap" AutoGenerateColumns="False" Style="width: 100%"
                                            ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowCommand="TableProjectTime_RowCommand" OnSelectedIndexChanged="TableProjectTime_SelectedIndexChanged">
                                            <HeaderStyle BackColor="#06183d" ForeColor="White" />
                                            <Columns>
                                                <asp:TemplateField HeaderText="Add Actual End Date">
                                                    <ItemTemplate>
                                                        <asp:Button Text="Add Actual End" class="btn buttonColor" runat="server" CommandName="Actual End" CommandArgument="<%# Container.DataItemIndex %>" OnClick="AddActualEndDate_Click" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Send Email">
                                                    <ItemTemplate>
                                                        <asp:Button Text="Send Progress" class="btn buttonColor" runat="server" CommandName="Send Progress" CommandArgument="<%# Container.DataItemIndex %>" OnClick="SendProgress_Click" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="ID" HeaderText="ID" />
                                                <asp:BoundField DataField="RequestNo." HeaderText="RequestNo." />
                                                <asp:BoundField DataField="ID Activity" HeaderText="ID Activity" />
                                                <asp:BoundField DataField="Phase Name" HeaderText="Phase Name" />
                                                <asp:BoundField DataField="Activity Name" HeaderText="Activity Name" />
                                                <asp:BoundField DataField="PIC" HeaderText="PIC" />
                                                <asp:BoundField DataField="Status" HeaderText="Status" />
                                                <asp:BoundField DataField="Start Date" HeaderText="Start Date" />
                                                <asp:BoundField DataField="End Date" HeaderText="End Date" />
                                                <asp:BoundField DataField="Actual End Date" HeaderText="Actual End Date" />
                                                <asp:BoundField DataField="Work Day" HeaderText="Work Day" />
                                                <asp:BoundField DataField="Email Request" HeaderText="Email Requester" />
                                                <asp:BoundField DataField="Request Date" HeaderText="Request Date" />
                                                <asp:BoundField DataField="Subject" HeaderText="Subject" />
                                                <asp:BoundField DataField="Request by" HeaderText="Request by" />
                                                <asp:BoundField DataField="Develop by" HeaderText="Develop by" />
                                                <asp:BoundField DataField="Email PIC" HeaderText="Email PIC" />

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


    <!-- Project Time Table modal -->
    <div class="modal fade bs-example-modal-lg" id="mdlAddProject" tabindex="-1" role="dialog" aria-hidden="true">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">

                <div class="modal-header">
                    <h4 class="modal-title" id="myModalLabel1">Select Project Time Tables</h4>
                    <button type="button" class="close" data-dismiss="modal">
                        <span aria-hidden="true">×</span>
                    </button>
                </div>
                <div class="modal-body">
                    <div class="x_content">
                        <div class="row">
                            <div class='col-sm-3'>
                                Request No :
					<div class="form-group">
                        <div class='input-group'>
                            <%--<input runat="server" id="txtReqNo" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Request No." required="required" disabled >--%>
                            <label runat="server" id="lbReqNo" style="font-weight: bold" required="required"></label>
                        </div>
                    </div>
                            </div>
                            <div class='col-sm-9'></div>
                            <div class='col-sm-6'>
                                PIC
					<div class="form-group">
                        <div class='input-group'>
                            <asp:DropDownList ID="ddlPIC" class="selectpicker form-control" data-show-subtext="true" data-live-search="true" AppendDataBoundItems="true" AutoPostBack="true"
                                runat="server" OnSelectedIndexChanged="ddlPIC_SelectedIndexChanged1">
                                <asp:ListItem Text="" Value=""></asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>
                            </div>

                            <div class='col-sm-6'>
                                Status
					<div class="form-group">
                        <div class='input-group'>
                            <asp:DropDownList ID="ddlStatus" class="form-control custom-select mr-sm-2" AppendDataBoundItems="true"
                                runat="server" OnSelectedIndexChanged="ddlStatus_SelectedIndexChanged">
                                <asp:ListItem Enabled="true" Text="Select Status" Value="-1"></asp:ListItem>
                                <asp:ListItem Text="Scheduled" Value="1"></asp:ListItem>
                                <asp:ListItem Text="In Progress" Value="2"></asp:ListItem>
                                <asp:ListItem Text="Completed" Value="3"></asp:ListItem>


                            </asp:DropDownList>
                        </div>
                    </div>
                            </div>
                            <%--<div class='col-sm-6'>
					Phase Type
					<div class="form-group">
						<div class='input-group'>
							<asp:DropDownList ID="ddlPhaseType" class="form-control select2" AppendDataBoundItems="true"
							runat="server" OnSelectedIndexChanged="ddlPhaseType_SelectedIndexChanged">
							<asp:ListItem Text="" Value=""></asp:ListItem>
							</asp:DropDownList>
						</div>
					</div>
				</div>--%>
                            <div class='col-sm-6'>
                                Phase Type
					<div class="form-group">
                        <div class='input-group'>
                            <asp:DropDownList ID="ddlTypePhase" class="selectpicker form-control" data-show-subtext="true" data-live-search="true" AppendDataBoundItems="true" AutoPostBack="true"
                                runat="server" OnSelectedIndexChanged="ddlTypePhase_SelectedIndexChanged">
                                <asp:ListItem Text="" Value=""></asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>
                            </div>
                            <div class='col-sm-6'>
                                Activity Type
					<div class="input-group">

                        <input runat="server" id="txtActivityName" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Activity Type" required="required" disabled>
                        <div class="input-group-append">
                            <button type="button" class="btn btn-secondary" onclick="<%=btnAddActivity.ClientID %>.click()">
                                <i class="fa fa-plus-circle"></i>Add</button>
                            <asp:Button runat="server" Style="display: none;" ID="btnAddActivity" OnClick="btnAddActivity_Click"></asp:Button>
                        </div>
                    </div>
                            </div>

                            <div class='col-sm-6'>
                                Date Range
					<div class="input-group">
                        <input type="text" id="txtStartDate" data-validate-length-range="5,15" runat="server" class="form-control input-rounded datepicker1" placeholder="Start Date">
                        <input type="text" id="txtEndDate" data-validate-length-range="5,15" runat="server" class="form-control input-rounded datepicker1" placeholder="End Date">
                        <div class="input-group-append">
                            <button type="button" class="btn btn-secondary" onclick="<%=btnCheck.ClientID %>.click()">
                                <i class="fa fa-check-circle"></i>Check</button>
                            <asp:Button runat="server" Style="display: none;" ID="btnCheck" OnClick="btnCheck_Click"></asp:Button>
                        </div>
                    </div>
                            </div>
                            <div class='col-sm-6'>
                                Work Day
                                <asp:Label ID="Label1" runat="server" ForeColor="Red">(please click Check to get value Work Day)</asp:Label>
                                <div class="form-group">
                                    <div class='input-group'>
                                        <input runat="server" id="txtWorkday" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Work Day" required="required" disabled>
                                    </div>
                                </div>
                            </div>


                            <div class='col-sm-3'>
                                <button type="button" onclick="<%=btnSave.ClientID %>.click()" class="btn mb-1 btn-rounded btn-success">
                                    <span class="btn-icon-left"><i class="fa fa-save color-success"></i></span>Save</button>
                                <asp:Button runat="server" Style="display: none;" ID="btnSave" OnClick="btnSave_Click"></asp:Button>

                            </div>
                            <div class='col-sm-9'>
                                <asp:Label ID="lbMessegeError" runat="server" ForeColor="Red"></asp:Label>
                                <asp:Label ID="lbMessegeSuccess" runat="server" ForeColor="Green"></asp:Label>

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

    <!-- Activity modal -->
    <div class="modal fade bs-example-modal-lg" id="mdlActivityType" tabindex="-1" role="dialog" aria-hidden="true">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">

                <div class="modal-header">
                    <h4 class="modal-title" id="myModalLabel">List Activity Type</h4>
                    <button type="button" class="close" data-dismiss="modal">
                        <span aria-hidden="true">×</span>
                    </button>
                </div>
                <div class="modal-body">
                    <div class="x_content">
                        <div class="row">
                            <div class="col-sm-12">
                                <div class="card-box table-responsive">


                                    <asp:GridView ID="TableActivityType" runat="server" CssClass="table table-striped table-bordered zero-configuration text-nowrap" AutoGenerateColumns="False" Style="width: 100%"
                                        ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowDataBound="TableActivityType_RowDataBound" OnRowCommand="TableActivityType_RowCommand" OnSelectedIndexChanged="TableActivityType_SelectedIndexChanged">
                                        <HeaderStyle BackColor="#06183d" ForeColor="White" />
                                        <Columns>
                                            <asp:CommandField ShowSelectButton="True" ButtonType="Image" SelectImageUrl="~/images/adddoc.png" SelectText="Edit" ControlStyle-ForeColor="Blue" />
                                            <asp:BoundField DataField="id" HeaderText="ID" />
                                            <asp:BoundField DataField="activities_name" HeaderText="Activity Name" />
                                            <asp:BoundField DataField="phase_type_name" HeaderText="Phase Name" />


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

    <!-- PIC Table modal -->
    <div class="modal fade bs-example-modal-lg" id="mdlPIC" tabindex="-1" role="dialog" aria-hidden="true">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">

                <div class="modal-header">
                    <h4 class="modal-title" id="myModalLabelpic">Select PIC</h4>
                    <button type="button" class="close" data-dismiss="modal">
                        <span aria-hidden="true">×</span>
                    </button>
                </div>
                <div class="modal-body">
                    <div class="x_content">
                        <div class="row">
                            <div class="col-sm-12">
                                <div class="card-box table-responsive">


                                    <asp:GridView ID="TableUserPIC" runat="server" CssClass="table table-striped table-bordered zero-configuration text-nowrap" AutoGenerateColumns="False" Style="width: 100%"
                                        ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowDataBound="TableUserPIC_RowDataBound" OnRowCommand="TableUserPIC_RowCommand" OnSelectedIndexChanged="TableUserPIC_SelectedIndexChanged">
                                        <HeaderStyle BackColor="#06183d" ForeColor="White" />
                                        <Columns>
                                            <asp:CommandField ShowSelectButton="True" ButtonType="Image" SelectImageUrl="~/images/adddoc.png" SelectText="Edit" ControlStyle-ForeColor="Blue" />
                                            <asp:BoundField DataField="kode_karyawan" HeaderText="kode_karyawan" />
                                            <asp:BoundField DataField="fullname" HeaderText="Fullname" />
                                            <asp:BoundField DataField="nik" HeaderText="NIK" />
                                            <asp:BoundField DataField="tittle" HeaderText="NIK" />
                                            <asp:BoundField DataField="division" HeaderText="NIK" />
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

    <!--Add Time Activity modal -->
    <div class="modal fade bs-example-modal-lg" id="mdlAddTimeActivity" tabindex="-1" role="dialog" aria-hidden="true">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">

                <div class="modal-header">
                    <h4 class="modal-title" id="myModalLabel12">Input Activity Time</h4>
                    <button type="button" class="close" data-dismiss="modal">
                        <span aria-hidden="true">×</span>
                    </button>
                </div>
                <div class="modal-body">
                    <div class="x_content">
                        <div class="row">
                            <div class='col-sm-3'>
                                ID Activity
								<div class="form-group">
                                    <div class='input-group'>
                                        <input runat="server" id="txtIDActivity" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="ID Activity" required="required" disabled>
                                    </div>
                                </div>
                            </div>

                            <div class='col-sm-3'>
                                Activity Name
								<div class="form-group">
                                    <div class='input-group'>
                                        <input runat="server" id="txtActivity" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Activity" required="required" disabled>
                                    </div>
                                </div>
                            </div>
                            <div class='col-sm-3'>
                                Start Date
								<div class="form-group">
                                    <div class='input-group'>
                                        <input runat="server" id="txtStartDate2" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Start Date" required="required" disabled>
                                    </div>
                                </div>
                            </div>
                            <div class='col-sm-3'>
                                End Date
								<div class="form-group">
                                    <div class='input-group'>
                                        <input runat="server" id="txtEndDate2" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="End Date" required="required" disabled>
                                    </div>
                                </div>
                            </div>

                            <%-- <div class='col-sm-3'>
								Actual End Date
								<div class="form-group">
									<div class='input-group'>
										
										<input type="text" id="txtActualEndDate" data-validate-length-range="5,15" runat="server" class="form-control input-rounded datepicker1" placeholder="Actual End Date" >
									</div>
								</div>
						 </div>--%>


                            <div class='col-sm-3'>
                                Activity Date
								<div class="form-group">
                                    <div class='input-group'>
                                        <input type="text" id="txtActivityDate" data-validate-length-range="5,15" runat="server" class="form-control input-rounded datepicker1" placeholder="Activity Date">
                                    </div>
                                </div>
                            </div>

                            <div class='col-sm-3'>

                                <div class="form-group">
                                    <div class='input-group'>
                                        <button type="button" onclick="<%=btnSaveActivity.ClientID %>.click()" class="btn mb-1 btn-rounded btn-success">
                                            <span class="btn-icon-left"><i class="fa fa-save color-success"></i></span>Save</button>
                                        <asp:Button runat="server" Style="display: none;" ID="btnSaveActivity" OnClick="btnSaveActivity_Click"></asp:Button>
                                    </div>
                                </div>
                            </div>
                            <div class='col-sm-9'>
                                <asp:Label ID="lbSaveEror" runat="server" ForeColor="Red"></asp:Label>
                                <asp:Label ID="lbSaveSuccess" runat="server" ForeColor="Green"></asp:Label>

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

    <!--Add Actual End Date modal -->
    <div class="modal fade bs-example-modal-lg" id="mdlAddActualEndDate" tabindex="-1" role="dialog" aria-hidden="true">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">

                <div class="modal-header">
                    <h4 class="modal-title" id="myModalLabelActualEndate">Input Actual End Date</h4>
                    <button type="button" class="close" data-dismiss="modal">
                        <span aria-hidden="true">×</span>
                    </button>
                </div>
                <div class="modal-body">
                    <div class="x_content">
                        <div class="row">
                            <div class='col-sm-3'>
                                ID Activity
								<div class="form-group">
                                    <div class='input-group'>
                                        <input runat="server" id="txtIDActivity2" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="ID Activity" required="required" disabled>
                                    </div>
                                </div>
                            </div>

                            <div class='col-sm-3'>
                                Activity Name
								<div class="form-group">
                                    <div class='input-group'>
                                        <input runat="server" id="txtActivityName2" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Activity" required="required" disabled>
                                    </div>
                                </div>
                            </div>
                            <div class='col-sm-3'>
                                Start Date
								<div class="form-group">
                                    <div class='input-group'>
                                        <input runat="server" id="txtStartDate3" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Start Date" required="required" disabled>
                                    </div>
                                </div>
                            </div>
                            <div class='col-sm-3'>
                                End Date
								<div class="form-group">
                                    <div class='input-group'>
                                        <input runat="server" id="txtEndDate3" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="End Date" required="required" disabled>
                                    </div>
                                </div>
                            </div>

                            <%-- <div class='col-sm-3'>
								Activity Date
								<div class="form-group">
									<div class='input-group'>
										
										<input runat="server" id="txtActivityDate2" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="End Date" required="required" disabled>
									</div>
								</div>
						</div>--%>
                            <div class='col-sm-3'>
                                Actual End Date
								<div class="form-group">
                                    <div class='input-group'>
                                        <input type="text" id="txtActualEndDate" data-validate-length-range="5,15" runat="server" class="form-control input-rounded datepicker1" placeholder="Actual End Date">
                                    </div>
                                </div>
                            </div>
                            <div class='col-sm-3'>
                                Update Status
					<div class="form-group">
                        <div class='input-group'>
                            <asp:DropDownList ID="ddlUpdateStatus" class="form-control custom-select mr-sm-2" AppendDataBoundItems="true"
                                runat="server" OnSelectedIndexChanged="ddlUpdateStatus_SelectedIndexChanged">
                                <asp:ListItem Enabled="true" Text="Select Status" Value="-1"></asp:ListItem>
                                <asp:ListItem Text="Scheduled" Value="1"></asp:ListItem>
                                <asp:ListItem Text="In Progress" Value="2"></asp:ListItem>
                                <asp:ListItem Text="Completed" Value="3"></asp:ListItem>


                            </asp:DropDownList>
                        </div>
                    </div>
                            </div>
                            <div class='col-sm-3'>

                                <div class="form-group">
                                    <div class='input-group'>
                                        <button type="button" onclick="<%=btnSaveActualEndDate.ClientID %>.click()" class="btn mb-1 btn-rounded btn-success">
                                            <span class="btn-icon-left"><i class="fa fa-save color-success"></i></span>Save</button>
                                        <asp:Button runat="server" Style="display: none;" ID="btnSaveActualEndDate" OnClick="btnSaveActualEndDate_Click"></asp:Button>
                                    </div>
                                </div>
                            </div>
                            <div class='col-sm-9'>
                                <asp:Label ID="lbMsgErrorr" runat="server" ForeColor="Red"></asp:Label>
                                <asp:Label ID="lbMsgSuccess" runat="server" ForeColor="Green"></asp:Label>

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

</asp:Content>
