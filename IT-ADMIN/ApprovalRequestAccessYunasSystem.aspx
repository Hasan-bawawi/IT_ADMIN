<%@ Page Title="" Language="C#" MasterPageFile="~/Layout.Master" AutoEventWireup="true" CodeBehind="ApprovalRequestAccessYunasSystem.aspx.cs" Inherits="IT_ADMIN.ApprovalRequestAccessYunasSystem" Async="true" %>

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
                    window.location.href = 'ApprovalRequestAccessYunasSystem.aspx';
                }
            );
        }
    </script>
    <script type="text/javascript">
        function CheckApproval() {
            swal('Save Failed!', 'Please select Approval first', 'error');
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
            <h1 class="page-header text-overflow" style="color: white;">Approval Request Access Yunas</h1>
        </div>
        <ol class="breadcrumb">
            <li class="breadcrumb-item"><a href="javascript:void(0)">Approval Request</a></li>
            <li class="breadcrumb-item active"><a>Approval Request Access Yunas</a></li>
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
        <asp:HiddenField ID="hlbnameyunassystem" runat="server" />
        <asp:HiddenField ID="hlbrequestdate" runat="server" />
        <asp:HiddenField ID="hlbnote" runat="server" />


        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <rsweb:ReportViewer ID="ApproveYunasSystem" runat="server" Width="100%" Height="100%" Visible="false">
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
                                    <legend class="scheduler-border">List User Request Acces</legend>
                                    <div class="table-responsive">
                                        <asp:GridView ID="TableRequestAccesYunas" runat="server" CssClass="table table-striped table-bordered zero-configuration text-nowrap" AutoGenerateColumns="False" Style="width: 100%"
                                            ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowDataBound="TableRequestAccesYunas_RowDataBound" OnRowCommand="TableRequestAccesYunas_RowCommand" OnSelectedIndexChanged="TableRequestAccesYunas_SelectedIndexChanged">
                                            <HeaderStyle BackColor="#06183d" ForeColor="White" />
                                            <Columns>
                                                <asp:TemplateField>
                                                    <ItemTemplate>
                                                        <asp:Button Text="Approve" class="btn buttonColor" runat="server" CommandName="Select" CommandArgument="<%# Container.DataItemIndex %>" OnClick="Unnamed_Click" OnClientClick="ShowLoading()" />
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
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </fieldset>
                            </div>
                            <div class='col-sm-12'>
                                <fieldset class="scheduler-border">
                                    <legend class="scheduler-border">List Request Access Approved</legend>
                                    <div class="table-responsive">
                                        <asp:GridView ID="TableApproved" runat="server" CssClass="table table-striped table-bordered zero-configuration text-nowrap" AutoGenerateColumns="False" Style="width: 100%"
                                            ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowDataBound="TableApproved_RowDataBound" OnRowCommand="TableApproved_RowCommand" OnSelectedIndexChanged="TableApproved_SelectedIndexChanged">
                                            <HeaderStyle BackColor="#06183d" ForeColor="White" />
                                            <Columns>
                                                <asp:CommandField ShowSelectButton="True" ButtonType="Image" SelectImageUrl="~/images/download_pdf.png" SelectText="Edit" ControlStyle-ForeColor="Blue" />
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

    <script src="vendors/sweetalert.js"></script>
    <script src="vendors/sweetalert.min.js"></script>

</asp:Content>
