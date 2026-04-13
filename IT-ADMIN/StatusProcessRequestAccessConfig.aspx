<%@ Page Title="" Language="C#" MasterPageFile="~/Layout.Master" AutoEventWireup="true" CodeBehind="StatusProcessRequestAccessConfig.aspx.cs" Inherits="IT_ADMIN.StatusProcessRequestAccessConfig" Async="true" %>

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
                    window.location.href = 'StatusProcessRequestAccessConfig.aspx';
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
                    window.location.href = 'StatusProcessRequestAccessConfig.aspx';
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
                    window.location.href = 'StatusProcessRequestAccessConfig.aspx';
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
                    window.location.href = 'StatusProcessRequestAccessConfig.aspx';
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
            <h1 class="page-header text-overflow" style="color: white;">Request Access Configuration</h1>
        </div>
        <ol class="breadcrumb">
            <li class="breadcrumb-item"><a href="javascript:void(0)">Request Status</a></li>
            <li class="breadcrumb-item active"><a>Request Access Configuration</a></li>
        </ol>
    </div>

    <div hidden="hidden">
        <asp:HiddenField ID="lblNamaBranch" runat="server" />
        <asp:HiddenField ID="hlbID" runat="server" />
        <asp:HiddenField ID="hlbnikrequester" runat="server" />
        <asp:HiddenField ID="hlbnikapprover" runat="server" />
        <asp:HiddenField ID="hlbnikitsupport" runat="server" />
        <asp:HiddenField ID="hlbemailapprover" runat="server" />
        <asp:HiddenField ID="hlbJmlStock" runat="server" />
        <asp:HiddenField ID="hlbStatusItem" runat="server" />
        <asp:HiddenField ID="hlbEmailRequester" runat="server" />
        <asp:HiddenField ID="hlbreqdate" runat="server" />
        <asp:HiddenField ID="hlbitem" runat="server" />
        <asp:HiddenField ID="hlbitsupport" runat="server" />
        <asp:HiddenField ID="hlbrequester" runat="server" />
        <asp:HiddenField ID="hlbapprover" runat="server" />
    </div>
    <div hidden="hidden">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <rsweb:ReportViewer ID="ReportViewerStatusRequestAccessConfiguration" runat="server" Width="100%" Height="100%">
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
                                    <legend class="scheduler-border">Status Request Acces Configuration</legend>
                                    <div class="table-responsive">
                                        <asp:GridView ID="TableStatusUserRequestAccesConfig" runat="server" CssClass="table table-striped table-bordered zero-configuration table-hover text-nowrap grid" AutoGenerateColumns="False" Style="width: 100%"
                                            ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowDataBound="TableStatusUserRequestAccesConfig_RowDataBound" OnRowCommand="TableStatusUserRequestAccesConfig_RowCommand" OnSelectedIndexChanged="TableStatusUserRequestAccesConfig_SelectedIndexChanged">
                                            <HeaderStyle BackColor="#06183d" ForeColor="White" />
                                            <Columns>
                                                <asp:TemplateField HeaderText="Action">
                                                    <ItemTemplate>
                                                        <asp:LinkButton runat="server" ID="btnView" CommandName="lihat" CommandArgument="<%# Container.DataItemIndex %>" CssClass="btn buttonColorGridview" OnClick="btnView_Click" ToolTip="View"><i class="fa fa-edit"></i> View</asp:LinkButton>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="ticket_no" HeaderText="Ticket No." />
                                                <asp:BoundField DataField="request_date" HeaderText="Request Date" />
                                                <asp:BoundField DataField="finish_plan_date" HeaderText="Finish plan date" />
                                                <asp:BoundField DataField="RequestBy" HeaderText="RequestBy" />
                                                <asp:BoundField DataField="ApproveBy" HeaderText="Approve By" />
                                                <asp:BoundField DataField="type_device" HeaderText="Tipe Device" />
                                                <asp:BoundField DataField="detail_device" HeaderText="Detail Device" />
                                                <asp:BoundField DataField="description" HeaderText="Description" />
                                                <asp:BoundField DataField="remaks" HeaderText="Remaks" />
                                                <asp:BoundField DataField="location" HeaderText="Location" />
                                                <asp:BoundField DataField="status_approve" HeaderText="Status Approve" />
                                                <asp:BoundField DataField="FileUpload" HeaderText="FileUpload" />
                                                <asp:BoundField DataField="FileFormat" HeaderText="FileFormat" />
                                                <asp:BoundField DataField="AttachmentName" HeaderText="AttachmentName" />
                                                <asp:BoundField DataField="status_config" HeaderText="Status Config" />
                                                <asp:BoundField DataField="finish_actual_date" HeaderText="Finish actual date" />
                                                <asp:BoundField DataField="result_config" HeaderText="Result Config" />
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
    <div class="modal fade bs-example-modal-lg" id="mdlStatusAccessConfig" tabindex="-1" role="dialog" aria-hidden="true">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">

                <div class="modal-header">
                    <h4 class="modal-title" id="myModalLabel1">Input Status Access Configuration</h4>
                    <button type="button" class="close" data-dismiss="modal">
                        <span aria-hidden="true">×</span>
                    </button>
                </div>
                <div class="modal-body">
                    <div class="row">
                        <asp:HiddenField ID="HiddenField1" runat="server" />

                        <div class='col-sm-3'>
                            Request Date
					<div class="form-group">
                        <div class='input-group'>
                            <%--<input type="text" id="" data-validate-length-range="5,15" runat="server" class="form-control input-rounded datepicker1" placeholder="Request Date" >--%>
                            <input runat="server" id="txtReqDate" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Request Date" required="required" disabled>
                        </div>
                    </div>
                        </div>

                        <div class='col-sm-3'>
                            Ticket No
					<div class="form-group">
                        <div class='input-group'>
                            <input runat="server" id="txtTicketNo" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Ticket No" required="required" disabled>
                        </div>
                    </div>
                        </div>

                        <div class='col-sm-3'>
                            Finish Plan Date
					<div class="form-group">
                        <div class='input-group'>
                            <input runat="server" id="txtFinishPlanDate" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Finish Plan Date" required="required" disabled>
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
                            Device Type
					<div class="form-group">
                        <div class='input-group'>
                            <input runat="server" id="txtDeviceType" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Device Type" required="required" disabled>
                        </div>
                    </div>
                        </div>

                        <div class='col-sm-6'>
                            Detail Device
					<div class="form-group">
                        <div class='input-group'>
                            <input runat="server" id="txtDetailDevice" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Detail Device" required="required" disabled>
                        </div>
                    </div>
                        </div>
                        <div class='col-sm-3'>
                            Location
					<div class="form-group">
                        <div class='input-group'>
                            <input runat="server" id="txtLocation" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Location" required="required" disabled>
                        </div>
                    </div>
                        </div>

                        <div class='col-sm-6'>
                            Description
					<div class="form-group">
                        <div class='input-group'>
                            <%--<input runat="server" id="" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Description" required="required" disabled>--%>
                            <textarea class="form-control h-150px" rows="2" id="txtDescription" runat="server" required="required" disabled></textarea>
                        </div>
                    </div>
                        </div>
                        <div class='col-sm-6'>
                            Remaks
					<div class="input-group">

                        <%--<input runat="server" id="" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Remaks" required="required" disabled >--%>
                        <textarea class="form-control h-150px" rows="2" id="txtRemaks" runat="server" required="required" disabled></textarea>
                        <div class="input-group-append">
                            <button type="button" class="btn buttonColor" onclick="<%=btnEditRemaks.ClientID %>.click()">
                                <i class="fa fa-pencil-square-o"></i>Edit</button>
                            <asp:Button runat="server" Style="display: none;" ID="btnEditRemaks" OnClick="btnEditRemaks_Click"></asp:Button>
                        </div>
                    </div>
                        </div>

                        <div class='col-sm-6'>
                            Result Configuration
					<div class="form-group">
                        <div class='input-group'>
                            <%--<input runat="server" id="" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Description" required="required">--%>
                            <textarea class="form-control h-150px" rows="2" id="txtResult" runat="server" required="required"></textarea>
                        </div>
                    </div>
                        </div>

                        <div class='col-sm-3'>
                            Finish Actual Date
					<div class="form-group">
                        <div class='input-group'>
                            <input type="text" id="txtFinishActualDate" data-validate-length-range="5,15" runat="server" class="form-control input-rounded datepicker1" placeholder="Finish Actual Date">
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

                        <div class='col-sm-3'>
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
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn buttonColor" data-dismiss="modal">Close</button>

                </div>

            </div>
        </div>
    </div>
</asp:Content>
