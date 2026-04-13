<%@ Page Title="" Language="C#" MasterPageFile="~/Layout.Master" AutoEventWireup="true" CodeBehind="RequestDevSystem.aspx.cs" Inherits="IT_ADMIN.RequestDevSystem" Async="true" %>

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
                    window.location.href = 'RequestDevSystem.aspx';
                }
            );
        }
    </script>
    <script type="text/javascript">
        function FuncSave() {
            swal({
                title: 'Save Success',
                text: 'Request Form Successfully Submit',
                timer: '2000',
                type: 'success',
                showConfirmButton: false,
                html: true,
            },
                function redirect() {
                    window.location.href = 'RequestDevSystem.aspx';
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
                    window.location.href = 'RequestDevSystem.aspx';
                }
            );
        }
    </script>
    <script type="text/javascript">
        function CheckSameApprovalAndRequester() {
            swal('Save Failed!', 'Requester and Superior cannot be the same', 'error');
        }
    </script>
    <script type="text/javascript">
        function FailedCancel() {
            swal('Cancel Failed!', 'This form already completed / canceled / approved / rejected. Please try another form!', 'error');
        }
    </script>
    <script type="text/javascript">
        function CheckSuperior() {
            swal('Save Failed!', 'Please select superior name first', 'error');
        }
    </script>
    <script type="text/javascript">
        function CheckITSuport() {
            swal('Save Failed!', 'Please select PIC Develop first', 'error');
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
            <h1 class="page-header text-overflow" style="color: white;">Request Develop System</h1>
        </div>
        <ol class="breadcrumb">
            <li class="breadcrumb-item"><a href="javascript:void(0)">Request Form</a></li>
            <li class="breadcrumb-item active"><a>Request Develop System</a></li>
        </ol>
    </div>


    <asp:HiddenField ID="hlbID" runat="server" />
    <asp:HiddenField ID="hblNIK" runat="server" />
    <asp:HiddenField ID="hblNIKApprover" runat="server" />
    <asp:HiddenField ID="hlbKodeAppSup" runat="server" />
    <asp:HiddenField ID="hlbStatusItem" runat="server" />
    <asp:HiddenField ID="hlbEmailRequester" runat="server" />
    <asp:HiddenField ID="hlbnikitsupport" runat="server" />
    <asp:HiddenField ID="hlbEmailitsupport" runat="server" />
    <asp:HiddenField ID="hlbNikSuperior" runat="server" />
    <asp:HiddenField ID="hlbSuperior" runat="server" />
    <asp:HiddenField ID="hlbEmailSuperior" runat="server" />
    <asp:HiddenField ID="hlbReqDate" runat="server" />
    <asp:HiddenField ID="hlbSubject" runat="server" />
    <asp:HiddenField ID="hlbDevelop" runat="server" />
    <asp:HiddenField ID="hlbTittle" runat="server" />
    <asp:HiddenField ID="txtReqNo" runat="server" />
    <div hidden="hidden">
        <asp:Label ID="lblNamaBranch" runat="server" Text=""></asp:Label>
        <asp:Label ID="lblEmail" runat="server" Text=""></asp:Label>
        <asp:Label ID="lblLvlUser" runat="server" Text=""></asp:Label>
        <asp:Label ID="lblEmailITmanager" runat="server" Text="dudi.setiadi@id.yusen-logistics.com"></asp:Label>
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <rsweb:ReportViewer ID="ReportViewerReqDevSys" runat="server" Width="100%" Height="100%">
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
                                    <legend class="scheduler-border">Input Request On System Form</legend>
                                    <div class="control-group">
                                        <div class="row">
                                            <div class='col-sm-3'>
                                                Request Date
											<div class="form-group">
                                                <div class='input-group'>
                                                    <input runat="server" id="txtReqDate" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Request Date" required="required" disabled>
                                                </div>
                                            </div>
                                            </div>
                                    <%--  <div class='col-sm-3'>
                                                Request No.
											<div class="form-group">
                                                <div class='input-group'>
                                                    <input runat="server" id="txtReqNo" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Request No." required="required" disabled>
                                                </div>
                                            </div>
                                            </div>--%>
                                            <div class='col-sm-6'></div>
                                            <div class='col-sm-9'>
                                                Subject
											<div class="form-group">
                                                <div class='input-group'>
                                                    <textarea class="form-control h-150px" rows="2" id="txtSubject" runat="server" required="required"></textarea>
                                                </div>
                                            </div>
                                            </div>
                                            <div class='col-sm-3'></div>
                                            <div class='col-sm-9'>
                                                Details Of Request
											<div class="form-group">
                                                <div class='input-group'>
                                                    <textarea class="form-control h-150px" rows="4" id="txtDetailReq" runat="server" required="required"></textarea>
                                                </div>
                                            </div>
                                            </div>
                                            <div class='col-sm-3'></div>
                                            <div class='col-sm-3'>
                                                PIC Develop System
											<div class="input-group">

                                                <input runat="server" id="txtITSupport" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="PIC Develop System" required="required" disabled>
                                                <div class="input-group-append">
                                                    <button type="button" class="btn buttonColor" onclick="<%=btnITPIC.ClientID %>.click()">
                                                        <i class="fa fa-plus-circle"></i>Add</button>
                                                    <asp:Button runat="server" Style="display: none;" ID="btnITPIC" OnClick="btnITPIC_Click"></asp:Button>
                                                </div>
                                            </div>
                                            </div>
                                            <div class='col-sm-3'>
                                                Superior/Acknowledge
											<div class="input-group">

                                                <input runat="server" id="txtSuperior" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Superior/Acknowledge" required="required" disabled>
                                                <div class="input-group-append">
                                                    <button type="button" class="btn buttonColor" onclick="<%=btnSuperior.ClientID %>.click()">
                                                        <i class="fa fa-plus-circle"></i>Add</button>
                                                    <asp:Button runat="server" Style="display: none;" ID="btnSuperior" OnClick="btnSuperior_Click"></asp:Button>
                                                </div>
                                            </div>
                                            </div>
                                            <div class='col-sm-3'>
                                                Attachment
											<div class="form-group">
                                                <div class='input-group'>
                                                    <asp:FileUpload ID="FileUpload1" runat="server" ToolTip="Select Only PDF File" />
                                                </div>
                                            </div>
                                            </div>
                                            <div class='col-sm-3' hidden>
                                                Approval by IT Manager
											<div class="form-group">
                                                <div class='input-group'>
                                                    <input runat="server" value="DUDY SETIADI" id="txtAppIT" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Approval by IT Manager" required="required" disabled>
                                                </div>
                                            </div>
                                            </div>
                                            <div class='col-sm-3'></div>
                                            <div class='col-sm-12'>
                                                <br />
                                            </div>
                                            <div class='col-sm-3'>
                                                Fullname
											<div class="form-group">
                                                <div class='input-group'>
                                                    <input runat="server" id="txtFullname" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Fullname" required="required" disabled>
                                                </div>
                                            </div>
                                            </div>
                                            <div class='col-sm-3'>
                                                Title
											<div class="form-group">
                                                <div class='input-group'>
                                                    <input runat="server" id="txtTitle" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Title" required="required" disabled>
                                                </div>
                                            </div>
                                            </div>
                                            <div class='col-sm-3'>
                                                Section
											<div class="form-group">
                                                <div class='input-group'>
                                                    <input runat="server" id="txtSection" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Section" required="required" disabled>
                                                </div>
                                            </div>
                                            </div>
                                            <div class='col-sm-3'></div>
                                            <div class='col-sm-3'>
                                                &nbsp;
											<div class="form-group">
                                                <div class='input-group'>
                                                    <button type="button" onclick="<%=btnSave.ClientID %>.click()" class="btn mb-1 buttonColor">
                                                        Save
													<span class="btn-icon-right"><i class="fa fa-save"></i></span>
                                                    </button>
                                                    <asp:Button runat="server" Style="display: none;" ID="btnSave" OnClick="btnSave_Click" OnClientClick="ShowLoading()"></asp:Button>
                                                </div>
                                            </div>
                                            </div>
                                        </div>
                                    </div>
                                </fieldset>
                            </div>
                            <div class='col-sm-12'>
                                <fieldset class="scheduler-border">
                                    <legend class="scheduler-border">List History Request Form</legend>
                                    <div class="table-responsive">
                                        <asp:GridView ID="TableReqDevSystemUser" runat="server" CssClass="table table-striped table-bordered zero-configuration table-hover text-nowrap" AutoGenerateColumns="False" Style="width: 100%"
                                            ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowCommand="TableReqDevSystemUser_RowCommand" OnSelectedIndexChanged="TableReqDevSystemUser_SelectedIndexChanged">
                                            <HeaderStyle BackColor="#06183d" ForeColor="White" />
                                            <Columns>
                                                <asp:TemplateField HeaderText="Action">
                                                    <ItemTemplate>
                                                        <asp:LinkButton runat="server" ID="btnCancel" CommandName="Batal" CommandArgument="<%# Container.DataItemIndex %>" CssClass="btn buttonColorGridview" OnClick="btnCancel_Click" OnClientClick="ShowLoading()" ToolTip="Cancel"><i class="fa fa-remove"></i> Cancel Form</asp:LinkButton>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="request_no" HeaderText="Request No." />
                                                <asp:BoundField DataField="Request By" HeaderText="Request by" />
                                                <asp:BoundField DataField="Approver By" HeaderText="Approved by" />
                                                <asp:BoundField DataField="Develop By" HeaderText="Developed by" />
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
                                                <asp:BoundField DataField="Superior" HeaderText="Superior" />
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

    <!-- ITSupport modal -->
    <div class="modal fade bs-example-modal-lg" id="mdlITSupport" tabindex="-1" role="dialog" aria-hidden="true">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">

                <div class="modal-header">
                    <h4 class="modal-title" id="myModalLabel3">List PIC Develop System</h4>
                    <button type="button" class="close" data-dismiss="modal">
                        <span aria-hidden="true">×</span>
                    </button>
                </div>
                <div class="modal-body">
                    <div class="x_content">
                        <div class="row">
                            <div class="col-sm-12">
                                <div class="card-box table-responsive">


                                    <asp:GridView ID="TableITSupport" runat="server" CssClass="table table-striped table-bordered zero-configuration table-hover text-nowrap" AutoGenerateColumns="False" Style="width: 100%"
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

    <!-- ITSupport modal -->
    <div class="modal fade bs-example-modal-lg" id="mdlSuperior" tabindex="-1" role="dialog" aria-hidden="true">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">

                <div class="modal-header">
                    <h4 class="modal-title" id="myModalmdlSuperior">List Acknowledged</h4>
                    <button type="button" class="close" data-dismiss="modal">
                        <span aria-hidden="true">×</span>
                    </button>
                </div>
                <div class="modal-body">
                    <div class="x_content">
                        <div class="row">
                            <div class="col-sm-12">
                                <div class="card-box table-responsive">


                                    <asp:GridView ID="TableAcknowledged" runat="server" CssClass="table table-striped table-bordered zero-configuration table-hover text-nowrap" AutoGenerateColumns="False" Style="width: 100%"
                                        ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowDataBound="TableAcknowledged_RowDataBound" OnRowCommand="TableAcknowledged_RowCommand"
                                        OnSelectedIndexChanged="TableAcknowledged_SelectedIndexChanged">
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
</asp:Content>
