<%@ Page Title="" Language="C#" MasterPageFile="~/Layout.Master" AutoEventWireup="true" CodeBehind="OnProcessRequestAcceptance.aspx.cs" Inherits="IT_ADMIN.OnProcessRequestAcceptance" Async="true" %>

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
                    window.location.href = 'OnProcessRequestAcceptance.aspx';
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
                    window.location.href = 'OnProcessRequestAcceptance.aspx';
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
                    window.location.href = 'OnProcessRequestAcceptance.aspx';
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
            <h1 class="page-header text-overflow" style="color: white;">Acceptance Declaration</h1>
        </div>
        <ol class="breadcrumb">
            <li class="breadcrumb-item"><a href="javascript:void(0)">Request Form</a></li>
            <li class="breadcrumb-item active"><a>Acceptance Declaration (User Panel)</a></li>
        </ol>
    </div>

    <div hidden="hidden">
        <asp:HiddenField ID="lblNamaBranch" runat="server" />
        <asp:HiddenField ID="hlbID" runat="server" />
        <asp:HiddenField ID="hlbnikreceived" runat="server" />
        <asp:HiddenField ID="hlbnikapprover" runat="server" />
        <asp:HiddenField ID="hlbnikgiven" runat="server" />
        <asp:HiddenField ID="hlbemailapprover" runat="server" />
        <asp:HiddenField ID="hlbJmlStock" runat="server" />
        <asp:HiddenField ID="hlbStatusItem" runat="server" />
        <asp:HiddenField ID="hlbEmailreceivedr" runat="server" />
        <asp:HiddenField ID="hlbemailgiven" runat="server" />
        <asp:HiddenField ID="hlbTittle" runat="server" />
        <asp:HiddenField ID="hlbBranch" runat="server" />
        <asp:HiddenField ID="hlbFormNo" runat="server" />
        <asp:HiddenField ID="hlbApproveBy" runat="server" />
        <asp:HiddenField ID="hlbReceivedBy" runat="server" />
        <asp:HiddenField ID="hlbGivenby" runat="server" />
        <asp:HiddenField ID="hlbReceivedDate" runat="server" />
        <asp:HiddenField ID="hlbItem" runat="server" />
    </div>
    <div hidden="hidden">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <rsweb:ReportViewer ID="ReportViewerOnProcessAcceptanceDeclaration" runat="server" Width="100%" Height="100%">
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
                                    <legend class="scheduler-border">List In Progress Acceptance Declaration</legend>
                                    <div class="control-group">
                                        <div class="row">
                                            <div class='col-sm-12'>
                                                <div class="table-responsive">
                                                    <asp:GridView ID="TableFormAcceptance" runat="server" CssClass="table table-striped table-bordered zero-configuration table-hover text-nowrap" AutoGenerateColumns="False" Style="width: 100%"
                                                        ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowCommand="TableFormAcceptance_RowCommand" OnRowDataBound="TableFormAcceptance_RowDataBound" OnSelectedIndexChanged="TableFormAcceptance_SelectedIndexChanged">
                                                        <HeaderStyle BackColor="#06183d" ForeColor="White" />
                                                        <Columns>
                                                            <%--<asp:TemplateField HeaderText="Acceptance Sign">
														<ItemTemplate>
														<asp:Button Text="SIGN" class="btn btn-sm btn-primary shadow-sm" runat="server" CommandName="Select" CommandArgument="<%# Container.DataItemIndex %>" OnClick="Unnamed_Click" />
														</ItemTemplate>
													</asp:TemplateField>--%>
                                                            <asp:TemplateField HeaderText="Action">
                                                                <ItemTemplate>
                                                                    <asp:LinkButton runat="server" ID="btnSignForm" CommandName="Sign" CommandArgument="<%# Container.DataItemIndex %>" CssClass="btn buttonColorGridview" OnClick="btnSignForm_Click" ToolTip="Sign Form"><i class="fa fa-edit"></i> Sign Form</asp:LinkButton>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:BoundField DataField="form_no" HeaderText="Form No." />
                                                            <asp:BoundField DataField="request_date" HeaderText="Request Date" />
                                                            <asp:BoundField DataField="nik_received" HeaderText="NIK Requester" />
                                                            <asp:BoundField DataField="RequestBy" HeaderText="Request by" />
                                                            <asp:BoundField DataField="nik_acknowledged" HeaderText="NIK Acknowledged" />
                                                            <asp:BoundField DataField="AcknowledgedBy" HeaderText="Acknowledged by" />
                                                            <asp:BoundField DataField="nik_itsupport" HeaderText="NIK IT Support" />
                                                            <asp:BoundField DataField="SupportBy" HeaderText="Support by" />
                                                            <asp:BoundField DataField="comp_name" HeaderText="Device Name/IMEI" />
                                                            <asp:BoundField DataField="item" HeaderText="Item" />
                                                            <asp:BoundField DataField="no_asset" HeaderText="Asset No." />
                                                            <asp:BoundField DataField="type_merk" HeaderText="Brand/Type" />
                                                            <asp:BoundField DataField="processor" HeaderText="Processor" />
                                                            <asp:BoundField DataField="memory" HeaderText="Memory" />
                                                            <asp:BoundField DataField="harddisk" HeaderText="Harddisk" />
                                                            <asp:BoundField DataField="charger" HeaderText="Charger" />
                                                            <asp:BoundField DataField="bag" HeaderText="Bag" />
                                                            <asp:BoundField DataField="mouse" HeaderText="Mouse" />
                                                            <asp:BoundField DataField="headset" HeaderText="Headset" />
                                                            <asp:BoundField DataField="remaks" HeaderText="Remaks" />
                                                            <asp:BoundField DataField="status" HeaderText="Status" />
                                                            <asp:BoundField DataField="status_approve" HeaderText="Approval Status" />
                                                            <asp:BoundField DataField="EmailAcknowledged" HeaderText="Email Acknowledged" />
                                                            <asp:BoundField DataField="EmailRequester" HeaderText="Email Requester" />
                                                        </Columns>
                                                    </asp:GridView>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </fieldset>
                            </div>
                            <div class='col-sm-12'>
                                <fieldset class="scheduler-border">
                                    <legend class="scheduler-border">List History Acceptance Declaration</legend>
                                    <div class="table-responsive">
                                        <asp:GridView ID="TableHistoryFormAcceptance" runat="server" CssClass="table table-striped table-bordered zero-configuration table-hover text-nowrap" AutoGenerateColumns="False" Style="width: 100%"
                                            ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowCommand="TableHistoryFormAcceptance_RowCommand" OnRowDataBound="TableHistoryFormAcceptance_RowDataBound" OnSelectedIndexChanged="TableHistoryFormAcceptance_SelectedIndexChanged">
                                            <HeaderStyle BackColor="#06183d" ForeColor="White" />
                                            <Columns>
                                                <%--<asp:CommandField ShowSelectButton="True" HeaderText="View Details" buttontype="Image" SelectImageUrl="~/images/download_pdf.png" SelectText="Edit" ControlStyle-ForeColor="Blue"/>--%>
                                                <asp:BoundField DataField="form_no" HeaderText="Form No." />
                                                <asp:BoundField DataField="request_date" HeaderText="Request Date" />
                                                <asp:BoundField DataField="nik_received" HeaderText="NIK Requester" />
                                                <asp:BoundField DataField="RequestBy" HeaderText="Request by" />
                                                <asp:BoundField DataField="nik_acknowledged" HeaderText="NIK Acknowledged" />
                                                <asp:BoundField DataField="AcknowledgedBy" HeaderText="Acknowledged by" />
                                                <asp:BoundField DataField="nik_itsupport" HeaderText="NIK IT Support" />
                                                <asp:BoundField DataField="SupportBy" HeaderText="Support by" />
                                                <asp:BoundField DataField="comp_name" HeaderText="Device Name/IMEI" />
                                                <asp:BoundField DataField="item" HeaderText="Item" />
                                                <asp:BoundField DataField="no_asset" HeaderText="Asset No." />
                                                <asp:BoundField DataField="type_merk" HeaderText="Brand/Type" />
                                                <asp:BoundField DataField="processor" HeaderText="Processor" />
                                                <asp:BoundField DataField="memory" HeaderText="Memory" />
                                                <asp:BoundField DataField="harddisk" HeaderText="Harddisk" />
                                                <asp:BoundField DataField="charger" HeaderText="Charger" />
                                                <asp:BoundField DataField="bag" HeaderText="Bag" />
                                                <asp:BoundField DataField="mouse" HeaderText="Mouse" />
                                                <asp:BoundField DataField="headset" HeaderText="Headset" />
                                                <asp:BoundField DataField="remaks" HeaderText="Remaks" />
                                                <asp:BoundField DataField="status" HeaderText="Status" />
                                                <asp:BoundField DataField="status_approve" HeaderText="Approval Status" />
                                                <asp:BoundField DataField="status_acceptance" HeaderText="Acceptance Status" />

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
            $(".datepicker1").datepicker({ format: 'mm/dd/yyyy', timeFormat: "hh:mm:ss", autoclose: true, todayBtn: 'linked' })
        });
    </script>
</asp:Content>
