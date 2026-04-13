<%@ Page Title="" Language="C#" MasterPageFile="~/Layout.Master" AutoEventWireup="true" CodeBehind="OnProgressDevSystem.aspx.cs" Inherits="IT_ADMIN.OnProgressDevSystem" Async="true" %>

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
        function openAttachment() {
            debugger
            var requestNo = document.getElementById('<%= txtReqNo.ClientID %>').value;
            if (requestNo) {
                window.open('ViewAttachmentReqDev.aspx?request_no=' + encodeURIComponent(requestNo), '_blank');
            } else {
                alert("Request number not available.");
            }
        }
    </script>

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
                    window.location.href = 'OnProgressDevSystem.aspx';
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
                    window.location.href = 'OnProgressDevSystem.aspx';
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
                    window.location.href = 'OnProgressDevSystem.aspx';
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
                    window.location.href = 'OnProgressDevSystem.aspx';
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
            <h1 class="page-header text-overflow" style="color: white;">Request On System</h1>
        </div>
        <ol class="breadcrumb">
            <li class="breadcrumb-item"><a href="javascript:void(0)">Request Status</a></li>
            <li class="breadcrumb-item active"><a>Request On System</a></li>
        </ol>
    </div>

    <asp:HiddenField ID="hlbID" runat="server" />
    <asp:HiddenField ID="hblNIK" runat="server" />
    <asp:HiddenField ID="hblNIKApprover" runat="server" />
    <asp:HiddenField ID="hlbKodeAppSup" runat="server" />
    <asp:HiddenField ID="hlbStatusApprove" runat="server" />
    <asp:HiddenField ID="hlbstatus" runat="server" />
    <asp:HiddenField ID="hlbSubject" runat="server" />
    <asp:HiddenField ID="hlbITApproved" runat="server" />
    <asp:HiddenField ID="hlbstatusITApprove" runat="server" />
    <asp:HiddenField ID="lblAttachment" runat="server" />
    <div hidden="hidden">
        <asp:Label ID="lblNamaBranch" runat="server" Text=""></asp:Label>
        <asp:Label ID="lblEmailRequester" runat="server" Text=""></asp:Label>
        <asp:Label ID="lblEmailApprover" runat="server" Text=""></asp:Label>
        <asp:Label ID="lblEmailDevelop" runat="server" Text=""></asp:Label>
        <asp:Label ID="lblLvlUser" runat="server" Text=""></asp:Label>
        <asp:Label ID="lblname" runat="server" Text=""></asp:Label>
        <asp:Label ID="lbStartDate" runat="server" Text=""></asp:Label>
        <asp:Label ID="lbTargetDate" runat="server" Text=""></asp:Label>

        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <rsweb:ReportViewer ID="FinishDevSystem" runat="server" Width="100%" Height="100%" Visible="false">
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
                                    <legend class="scheduler-border">List of Progress Request On System</legend>
                                    <div class="table-responsive">
                                        <asp:GridView ID="TableProgressDevSystem" runat="server" CssClass="table table-striped table-bordered zero-configuration table-hover text-nowrap grid" AutoGenerateColumns="False" Style="width: 100%"
                                            ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowDataBound="TableProgressDevSystem_RowDataBound" OnRowCommand="TableProgressDevSystem_RowCommand" OnSelectedIndexChanged="TableProgressDevSystem_SelectedIndexChanged">
                                            <HeaderStyle BackColor="#06183d" ForeColor="White" />
                                            <Columns>
                                                <asp:TemplateField HeaderText="Action">
                                                    <ItemTemplate>
                                                        <asp:LinkButton runat="server" ID="btnView" CommandName="lihat" CommandArgument="<%# Container.DataItemIndex %>" CssClass="btn buttonColorGridview" OnClick="btnView_Click" ToolTip="View"><i class="fa fa-edit"></i> View</asp:LinkButton>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="request_no" HeaderText="Request No." />
                                                <asp:BoundField DataField="Request By" HeaderText="Request by" />
                                                <asp:BoundField DataField="Superior" HeaderText="Acknowledge by" />
                                                <asp:BoundField DataField="Approver By" HeaderText="Approved by" />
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
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <!-- Approve modal -->
    <div class="modal fade bs-example-modal-lg" id="mdlOnprogressReqDevSys" tabindex="-1" role="dialog" aria-hidden="true">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">

                <div class="modal-header">
                    <h4 class="modal-title" id="myModalLabel1">Update Status Develop System</h4>
                    <button type="button" class="close" data-dismiss="modal">
                        <span aria-hidden="true">×</span>
                    </button>
                </div>
                <div class="modal-body">
                    <div class="row">
                        <asp:HiddenField ID="HiddenField1" runat="server" />
                        <div class='col-sm-3'>
                            Request No.
					<div class="form-group">
                        <div class='input-group'>
                            <input runat="server" id="txtReqNo" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Request No." required="required" disabled>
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
                            Approve By
					<div class="form-group">
                        <div class='input-group'>
                            <input runat="server" id="txtApprover" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Approve By" required="required" disabled>
                        </div>
                    </div>
                        </div>

                        <div class='col-sm-3'>
                            Develop By
					<div class="form-group">
                        <div class='input-group'>
                            <input runat="server" id="txtDevelop" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Develop By" required="required" disabled>
                        </div>
                    </div>
                        </div>

                        <div class='col-sm-12'>
                            Subject
					<div class="form-group">
                        <div class='input-group'>
                            <input runat="server" id="txtSubject" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Subject" required="required" disabled>
                        </div>
                    </div>
                        </div>



                        <div class='col-sm-12'>
                            Detail Request
					<div class="form-group">
                        <div class='input-group'>
                            <%--<input runat="server" id="" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Detail Request" required="required" disabled>--%>
                            <textarea class="form-control" id="txtDetailRequest" runat="server" name="val-inquiry" rows="5" placeholder="Detail Request" disabled></textarea>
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

                        <div id="startdate" runat="server" class='col-sm-3'>
                            Start Date
					<div class="form-group">
                        <div class='input-group'>
                            <%--<input runat="server" id="" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Start Date" required="required" >--%>
                            <input type="text" id="txtStartDate" data-validate-length-range="5,15" runat="server" class="form-control input-rounded datepicker1" placeholder="Start Date">
                        </div>
                    </div>
                        </div>

                        <div id="targetdate" runat="server" class='col-sm-3'>
                            Target Date
					<div class="form-group">
                        <div class='input-group'>
                            <%--<input runat="server" id="" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Target Date" required="required" >--%>
                            <input type="text" id="txtTarget" data-validate-length-range="5,15" runat="server" class="form-control input-rounded datepicker1" placeholder="Target Date">
                        </div>
                    </div>
                        </div>

                        <%--<div class='col-sm-3'>
					Status Approval
					<div class="form-group">
						<div class='input-group'>
								<input runat="server" id="txtStatusApp" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Status Approval" required="required" disabled >
							</div>
						</div>
					</div>--%>

                        <div id="finishdate" runat="server" class='col-sm-3'>
                            Finish Date
					<div class="form-group">
                        <div class='input-group'>
                            <input type="text" id="txtFinish" data-validate-length-range="5,15" runat="server" class="form-control input-rounded datepicker1" placeholder="Finish Date">
                        </div>
                    </div>
                        </div>

                        <div id="golivedate" runat="server" class='col-sm-3'>
                            GoLive Date
					<div class="form-group">
                        <div class='input-group'>
                            <input type="text" id="txtGolive" data-validate-length-range="5,15" runat="server" class="form-control input-rounded datepicker1" placeholder="GoLive Date">
                        </div>
                    </div>
                        </div>

                        <div id="fileupload" runat="server" class='col-sm-3'>
                            Attachment
					<div class="form-group">
                        <div class='input-group'>

                            <asp:FileUpload ID="FileUpload1" runat="server" ToolTip="Select Only PDF File" />
                        </div>
                    </div>
                        </div>

                        <div id="remaks" runat="server" class='col-sm-6'>
                            Remaks
					<div class="form-group">
                        <div class='input-group'>
                            <input runat="server" id="txtRemaks" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Remaks" required="required">
                        </div>
                    </div>
                        </div>

                        <div id="savebtn" runat="server" class='col-sm-3'>
                            <br />
                            <%--<button type="button" onclick="<%=btnSave.ClientID %>.click()" class="btn buttonColor">
							<span class="btn-icon-left"><i class="fa fa-save color-success"></i> </span>Save</button>
							<asp:Button runat="server" Style="display: none;" ID="btnSave" OnClick="btnSave_Click"></asp:Button>--%>
                            <button type="button" onclick="<%=btnSave.ClientID %>.click()" class="btn mb-1 buttonColor">
                                Save
								<span class="btn-icon-right"><i class="fa fa-save"></i></span>
                            </button>
                            <asp:Button runat="server" Style="display: none;" ID="btnSave" OnClick="btnSave_Click" OnClientClick="ShowLoading()"></asp:Button>

                        </div>
                        
                        <div id="Attachmentviewbtn" runat="server" class='col-sm-3'>
                            <br/>
                            <button type="button" onclick="<%=btnAttachmentView.ClientID %>.click()" class="btn mb-1 btn-primary">
                                View Attachment
								<span class="btn-icon-right"><i class="fa fa-eye"></i></span>
                            </button>
                           <%-- <asp:Button runat="server" Style="display: none;" ID="btnAttachmentView" OnClick="btnAttachmentView_Click" OnClientClick="ShowLoading()"></asp:Button>--%>
                            <asp:Button ID="btnAttachmentView" runat="server"  Style="display: none;" Text ="View Attachment" OnClientClick="openAttachment(); return false;"/>

                        </div>

                        <div id="updatebtn" runat="server" class='col-sm-3'>
                            <br />
                            <%--<button type="button" onclick="<%=btnUpdate.ClientID %>.click()" class="btn buttonColor">
							<span class="btn-icon-left"><i class="fa fa-save color-success"></i> </span>Update</button>
							<asp:Button runat="server" Style="display: none;" ID="btnUpdate" OnClick="btnUpdate_Click"></asp:Button>--%>
                            <button type="button" onclick="<%=btnUpdate.ClientID %>.click()" class="btn mb-1 buttonColor">
                                Update
								<span class="btn-icon-right"><i class="fa fa-refresh"></i></span>
                            </button>
                            <asp:Button runat="server" Style="display: none;" ID="btnUpdate" OnClick="btnUpdate_Click" OnClientClick="ShowLoading()"></asp:Button>

                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn buttonColor" data-dismiss="modal">Close</button>
                </div>

            </div>
        </div>
    </div>
</asp:Content>
