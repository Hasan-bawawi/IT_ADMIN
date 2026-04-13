<%@ Page Title="" Language="C#" MasterPageFile="~/Layout.Master" AutoEventWireup="true" CodeBehind="RequestAccessConfiguration.aspx.cs" Inherits="IT_ADMIN.RequestAccessConfiguration" Async="true" %>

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
                    window.location.href = 'RequestAccessConfiguration.aspx';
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
                    window.location.href = 'RequestAccessConfiguration.aspx';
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
                    window.location.href = 'RequestAccessConfiguration.aspx';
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
            <li class="breadcrumb-item"><a href="javascript:void(0)">Request Form</a></li>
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
        <asp:HiddenField ID="txtTicketNo" runat="server" />

    </div>
    <div hidden="hidden">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <rsweb:ReportViewer ID="ReportViewerRequestAccessConfiguration" runat="server" Width="100%" Height="100%">
        </rsweb:ReportViewer>
    </div>
    <asp:HiddenField ID="HiddenField1" runat="server" />

    <div class="container-fluid">
        <div class="row">
            <div class="col-md-12 col-sm-12 ">
                <div class="card custom-card-body">
                    <div class="card-body">
                        <div class="row">
                            <div class='col-sm-12'>
                                <fieldset class="scheduler-border">
                                    <legend class="scheduler-border">Input Request Access Configuration</legend>
                                    <div class="control-group">
                                        <div class="row">
                                            <div class='col-sm-3'>
                                                Request Date
											<div class="form-group">
                                                <div class='input-group'>
                                                    <%--<input type="text" id="" data-validate-length-range="5,15" runat="server" class="form-control input-rounded datepicker1" placeholder="Request Date" >--%>
                                                    <input runat="server" id="txtReqDate" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Request Date" required="required" disabled>
                                                </div>
                                            </div>
                                            </div>

                                        <%--   <div class='col-sm-3'>
                                                Ticket No
											<div class="form-group">
                                                <div class='input-group'>
                                                    <input runat="server" id="txtTicketNo" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Ticket No" required="required" disabled>
                                                </div>
                                            </div>
                                            </div>--%>

                                            <div class='col-sm-4'>
                                                Finish Plan Date
										<div class="form-group">
                                            <div class='input-group'>
                                                <input type="text" id="txtFinishPlanDate" data-validate-length-range="5,15" runat="server" class="form-control input-rounded datepicker1" placeholder="Finish Plan Date">
                                            </div>
                                        </div>
                                            </div>
                                            <div class='col-sm-3'></div>
                                            <div class='col-sm-3'>
                                                Request By
											<div class="form-group">
                                                <div class='input-group'>
                                                    <input runat="server" id="txtRequester" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Request By" required="required" disabled>
                                                </div>
                                            </div>
                                            </div>

                                            <div class='col-sm-3'>
                                                Division
											<div class="form-group">
                                                <div class='input-group'>
                                                    <input runat="server" id="txtDivision" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Division" required="required" disabled>
                                                </div>
                                            </div>
                                            </div>
                                            <div class='col-sm-3'>
                                                Approve By
											<div class="form-group">
                                                <div class='input-group'>
                                                    <asp:DropDownList ID="ddlApprover" class="form-control custom-select mr-sm-2" AppendDataBoundItems="true"
                                                        runat="server" OnSelectedIndexChanged="ddlApprover_SelectedIndexChanged">
                                                        <asp:ListItem Enabled="true" Text="Select Approver" Value="-1"></asp:ListItem>
                                                        <asp:ListItem Text="DUDY SETIADI" Value="880123"></asp:ListItem>
                                                        <asp:ListItem Text="IBNU ALDHILA ABDI" Value="890141"></asp:ListItem>

                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                            </div>

                                            <div class='col-sm-3'></div>
                                            <div class='col-sm-3'>
                                                Device Type
											<div class="form-group">
                                                <div class='input-group'>
                                                    <asp:DropDownList ID="ddlDeviceType" class="form-control custom-select mr-sm-2" AppendDataBoundItems="true"
                                                        runat="server" OnSelectedIndexChanged="ddlDeviceType_SelectedIndexChanged">
                                                        <asp:ListItem Enabled="true" Text="Select Device" Value="-1"></asp:ListItem>
                                                        <asp:ListItem Text="Network Device" Value="1"></asp:ListItem>
                                                        <asp:ListItem Text="Server" Value="2"></asp:ListItem>

                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                            </div>

                                            <div class='col-sm-6'>
                                                Detail Device
											<div class="form-group">
                                                <div class='input-group'>
                                                    <input runat="server" id="txtDetailDevice" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Detail Device" required="required">
                                                </div>
                                            </div>
                                            </div>

                                            <div class='col-sm-3'>
                                                Location
											<div class="form-group">
                                                <div class='input-group'>
                                                    <asp:DropDownList ID="ddlLocation" class="form-control custom-select mr-sm-2" AppendDataBoundItems="true"
                                                        runat="server" OnSelectedIndexChanged="ddlLocation_SelectedIndexChanged">
                                                        <asp:ListItem Enabled="true" Text="Select Location" Value="-1"></asp:ListItem>
                                                        <asp:ListItem Text="YLID-JKT" Value="1"></asp:ListItem>
                                                        <asp:ListItem Text="YLID-CGK" Value="2"></asp:ListItem>
                                                        <asp:ListItem Text="YLID-SUB" Value="3"></asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                            </div>

                                            <div class='col-sm-12'>
                                                Description
											<div class="form-group">
                                                <div class='input-group'>
                                                    <%--<input runat="server" id="" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Description" required="required" >--%>
                                                    <textarea class="form-control h-150px" rows="2" id="txtDescription" runat="server" required="required"></textarea>
                                                </div>
                                            </div>
                                            </div>
                                            <div class='col-sm-12'>
                                                Remaks
											<div class="form-group">
                                                <div class='input-group'>
                                                    <%--<input runat="server" id="" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Remaks" required="required" >--%>
                                                    <textarea class="form-control h-150px" rows="2" id="txtRemaks" runat="server" required="required"></textarea>
                                                </div>
                                            </div>
                                            </div>
                                            <div class='col-sm-12' hidden="hidden">
                                                Attachment
											<div class="form-group">
                                                <div class='input-group'>

                                                    <asp:FileUpload ID="FileUpload1" runat="server" ToolTip="Select Only PDF File" />
                                                </div>
                                            </div>
                                            </div>
                                            <div class='col-sm-12'>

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
                                </fieldset>
                            </div>

                            <div class='col-sm-12'>
                                <fieldset class="scheduler-border">
                                    <legend class="scheduler-border">List Request Access Configuration</legend>
                                    <div class="table-responsive">
                                        <asp:GridView ID="TableRequestAccessConfiguration" runat="server" CssClass="table table-striped table-bordered zero-configuration table-hover text-nowrap" AutoGenerateColumns="False" Style="width: 100%"
                                            ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowCommand="TableRequestAccessConfiguration_RowCommand" OnSelectedIndexChanged="TableRequestAccessConfiguration_SelectedIndexChanged">
                                            <HeaderStyle BackColor="#06183d" ForeColor="White" />
                                            <Columns>
                                                <%--<asp:CommandField ShowSelectButton="True" buttontype="Image" SelectImageUrl="~/images/cancel.png" SelectText="Edit" ControlStyle-ForeColor="Blue"/>--%>
                                                <asp:BoundField DataField="ticket_no" HeaderText="Ticket No." />
                                                <asp:BoundField DataField="request_date" HeaderText="Request Date" />
                                                <asp:BoundField DataField="finish_plan_date" HeaderText="Finish plan date" />
                                                <asp:BoundField DataField="RequestBy" HeaderText="RequestBy" />
                                                <asp:BoundField DataField="ApproveBy" HeaderText="ApproveBy" />
                                                <asp:BoundField DataField="type_device" HeaderText="Tipe Device" />
                                                <asp:BoundField DataField="detail_device" HeaderText="Detail Device" />
                                                <asp:BoundField DataField="description" HeaderText="Description" />
                                                <asp:BoundField DataField="remaks" HeaderText="Remaks" />
                                                <asp:BoundField DataField="location" HeaderText="Location" />
                                                <asp:BoundField DataField="status_approve" HeaderText="status_approve" />
                                                <asp:BoundField DataField="FileUpload" HeaderText="FileUpload" />
                                                <asp:BoundField DataField="FileFormat" HeaderText="FileFormat" />
                                                <asp:BoundField DataField="AttachmentName" HeaderText="AttachmentName" />
                                                <asp:BoundField DataField="status_config" HeaderText="Status Config" />
                                                <asp:BoundField DataField="finish_actual_date" HeaderText="Finish actual date" />
                                                <asp:BoundField DataField="result_config" HeaderText="Result Config" />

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

    <script type="text/javascript" src="vendors/date/JS/jquery-1.10.2.min.js"></script>

    <script>
        $(document).ready(function () {
            $(".datepicker1").datepicker({ format: 'mm/dd/yyyy', autoclose: true, todayBtn: 'linked' })
        });
    </script>

</asp:Content>
