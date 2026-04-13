<%@ Page Title="" Language="C#" MasterPageFile="~/Layout.Master" AutoEventWireup="true" CodeBehind="all_reports.aspx.cs" Inherits="IT_ADMIN.all_reports" %>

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


    <script type="text/javascript" src="vendors/date/JS/jquery-1.10.2.min.js"></script>

    <script src="plugins/tables/js/datatable/dataTables.fixedColumns.min.js"></script>
    <script src="plugins/tables/js/datatable/dataTables.fixedColumns.js"></script>

    <script type="text/javascript">
        $(document).ready(function () {
            $(".grid").DataTable(
                {
                    scrollY: "400px",
                    scrollX: true,
                    scrollCollapse: true,
                    paging: true
                    //fixedColumns: {
                    //	left: 2
                    //}

                });
        });
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div hidden="hidden">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <rsweb:ReportViewer ID="ReportViewerRequestAccess" runat="server" Width="100%" Height="100%">
        </rsweb:ReportViewer>
        <rsweb:ReportViewer ID="ReportViewerRequestItem" runat="server" Width="100%" Height="100%">
        </rsweb:ReportViewer>
        <rsweb:ReportViewer ID="ReportViewerRequestOnSystem" runat="server" Width="100%" Height="100%">
        </rsweb:ReportViewer>
        <rsweb:ReportViewer ID="ReportViewerDetailProjectTimeTable" runat="server" Width="100%" Height="100%">
        </rsweb:ReportViewer>
        <rsweb:ReportViewer ID="ReportViewerRequestPurchase" runat="server" Width="100%" Height="100%">
        </rsweb:ReportViewer>
        <rsweb:ReportViewer ID="ReportViewerAcceptanceDeclaration" runat="server" Width="100%" Height="100%">
        </rsweb:ReportViewer>
        <rsweb:ReportViewer ID="ReportViewerRequestAccessConfig" runat="server" Width="100%" Height="100%">
        </rsweb:ReportViewer>
        <rsweb:ReportViewer ID="ReportViewerReportITHelpdesk" runat="server" Width="100%" Height="100%">
        </rsweb:ReportViewer>
        <rsweb:ReportViewer ID="ReportViewerReportITHelpdeskThirdParty" runat="server" Width="100%" Height="100%">
        </rsweb:ReportViewer>
    </div>
    <div class="container-fluid">
        <div class="row">
            <div class="col-md-12">
                <div class="card">
                    <div class="card-body">
                        <div class="card card-widget">
                            <div class="card-body gradient-3">
                                <div class="media">
                                    <span class="card-widget__icon"><i class="fa fa-bar-chart menu-icon"></i></span>
                                    <div class="media-body">
                                        <h2 class="card-widget__title">Reports</h2>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <!-- Nav tabs -->
                        <div class="default-tab">
                            <ul class="nav nav-tabs mb-3" role="tablist">
                                <li class="nav-item"><a class="nav-link active" data-toggle="tab" href="#RequestAccess">Request Access</a>
                                </li>
                                <li class="nav-item"><a class="nav-link" data-toggle="tab" href="#RequestItem">Request Item</a>
                                </li>
                                <li class="nav-item"><a class="nav-link" data-toggle="tab" href="#RequestOnSystem">Request On System</a>
                                </li>
                                <li class="nav-item"><a class="nav-link" data-toggle="tab" href="#RequestPurchase">Request Purchase</a>
                                </li>
                                <li class="nav-item"><a class="nav-link" data-toggle="tab" href="#AcceptanceDeclaration">Acceptance Declaration</a>
                                </li>
                                <li class="nav-item"><a class="nav-link" data-toggle="tab" href="#AccessConfiguration">Access Configuration</a>
                                </li>
                                <li class="nav-item"><a class="nav-link" data-toggle="tab" href="#ITHelpdesk">IT Helpdesk</a>
                                </li>
                                <li class="nav-item"><a class="nav-link" data-toggle="tab" href="#RequestReturn">Request Return</a>
                                </li>
                            </ul>
                            <div class="tab-content">
                                <div class="tab-pane fade show active" id="RequestAccess" role="tabpanel">
                                    <div class="p-t-15">
                                        <div class="row">
                                            <div class='col-sm-12'>
                                                <fieldset class="scheduler-border">
                                                    <legend class="scheduler-border">Access Request Report</legend>
                                                    <div class="control-group">
                                                        <div class="row">
                                                            <div class="col-md-12 col-sm-12 ">
                                                                <div class="card">
                                                                    <div class="card-body">
                                                                        <div class="row">
                                                                            <div class="col-xl-12">
                                                                                <div class="card border-left-primary shadow h-100 py-2">
                                                                                    <div class="card-body">
                                                                                        <div class="row no-gutters align-items-center">
                                                                                            <div class="col mr-2">
                                                                                                <div class="text-xs font-weight-bold text-primary text-uppercase mb-1">Date From</div>
                                                                                                <div class="h5 mb-0 font-weight-bold text-gray-800">
                                                                                                    <asp:TextBox ID="txtDateFrom_ReqAccess" runat="server" Height="27px" type="text" class="form-control form-control-user shadow-sm datepicker1" placeholder="Enter Date From"></asp:TextBox>
                                                                                                </div>
                                                                                            </div>

                                                                                            <div class="col mr-2">
                                                                                                <div class="text-xs font-weight-bold text-primary text-uppercase mb-1">Date To</div>
                                                                                                <div class="h5 mb-0 font-weight-bold text-gray-800">
                                                                                                    <asp:TextBox ID="txtDateTo_ReqAccess" runat="server" Height="27px" type="text" class="form-control form-control-user shadow-sm datepicker1" placeholder="Enter Date To"></asp:TextBox>
                                                                                                </div>
                                                                                            </div>

                                                                                            <div class="col mr-3">
                                                                                                <div class="text-xs font-weight-bold text-primary text-uppercase mb-1">
                                                                                                    Branch
                                                                                                </div>
                                                                                                <div class="h5 mb-0 font-weight-bold text-gray-800">
                                                                                                    <asp:DropDownList ID="ddlBranch_ReqAccess" class="form-control custom-select mr-sm-2" AppendDataBoundItems="true"
                                                                                                        runat="server" OnSelectedIndexChanged="ddlBranch_ReqAccess_SelectedIndexChanged">
                                                                                                        <asp:ListItem Enabled="true" Text="Select Branch" Value="-1"></asp:ListItem>
                                                                                                        <asp:ListItem Text="YLID-JKT" Value="1"></asp:ListItem>
                                                                                                        <asp:ListItem Text="YLID-CGK" Value="2"></asp:ListItem>
                                                                                                        <asp:ListItem Text="YLID-SUB" Value="3"></asp:ListItem>
                                                                                                        <asp:ListItem Text="YLID-CBT" Value="4"></asp:ListItem>
                                                                                                        <asp:ListItem Text="YLID-SRG" Value="5"></asp:ListItem>
                                                                                                    </asp:DropDownList>
                                                                                                </div>
                                                                                            </div>

                                                                                            <div class="col mr-2">
                                                                                                <div class="text-xs font-weight-bold text-warning text-uppercase mb-1">
                                                                                                    &nbsp;
                                                                                                </div>
                                                                                                <div class="h5 mb-0 font-weight-bold text-gray-800">
                                                                                                    <button type="button" class="btn buttonColor" onclick="<%=btnCheck_ReqAccess.ClientID %>.click()">
                                                                                                        <i class="fa fa-check" aria-hidden="true"></i>
                                                                                                        Check
                                                                                                    </button>
                                                                                                    <asp:Button runat="server" Style="display: none;" ID="btnCheck_ReqAccess" OnClick="btnCheck_ReqAccess_Click"></asp:Button>
                                                                                                </div>
                                                                                            </div>
                                                                                            <div class="col mr-3">
                                                                                                <div class="text-xs font-weight-bold text-warning text-uppercase mb-1">
                                                                                                    &nbsp;
                                                                                                </div>
                                                                                                <div class="h5 mb-0 font-weight-bold text-gray-800">
                                                                                                    <button type="button" class="btn buttonColor" onclick="<%=btnGenerateReportReqAccess.ClientID %>.click()">
                                                                                                        <i class="fa fa-download" aria-hidden="true"></i>
                                                                                                        Generate .xls
                                                                                                    </button>
                                                                                                    <asp:Button runat="server" Style="display: none;" ID="btnGenerateReportReqAccess" OnClick="btnGenerateReportReqAccess_Click"></asp:Button>
                                                                                                </div>
                                                                                            </div>
                                                                                        </div>
                                                                                    </div>
                                                                                </div>
                                                                            </div>
                                                                            <div class='col-sm-12'>
                                                                                <div class="table-responsive">
                                                                                    <asp:GridView ID="TableReportRequestAccess" runat="server" CssClass="table table-striped table-bordered zero-configuration text-nowrap" AutoGenerateColumns="False" Style="width: 100%"
                                                                                        ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found">
                                                                                        <HeaderStyle BackColor="#06183d" ForeColor="White" />
                                                                                        <Columns>
                                                                                            <asp:TemplateField HeaderText="Action">
                                                                                                <ItemTemplate>
                                                                                                    <asp:LinkButton runat="server" ID="btnDownloadFormReqAccess" CommandName="Lihat" CommandArgument="<%# Container.DataItemIndex %>" CssClass="btn buttonColorGridview" OnClick="btnDownloadFormReqAccess_Click" ToolTip="Download"><i class="fa fa-download"></i> Download Form</asp:LinkButton>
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
                                                                                            <asp:BoundField DataField="EmailRequester" HeaderText="EmailRequester" />
                                                                                            <asp:BoundField DataField="DateExecutionEmail" HeaderText="DateExecutionEmail" />
                                                                                            <asp:BoundField DataField="DateExecutionYunas" HeaderText="DateExecutionYunas" />
                                                                                            <asp:BoundField DataField="DateExecutionFFIS" HeaderText="DateExecutionFFIS" />
                                                                                            <asp:BoundField DataField="DateExecutionNetwork" HeaderText="DateExecutionNetwork" />
                                                                                            <asp:BoundField DataField="login_email" HeaderText="Login email" />
                                                                                            <asp:BoundField DataField="login_yunas" HeaderText="Login yunas" />
                                                                                            <asp:BoundField DataField="login_ffis" HeaderText="Login ffis" />
                                                                                            <asp:BoundField DataField="login_network" HeaderText="Login network" />
                                                                                            <asp:BoundField DataField="nama_branch" HeaderText="Branch" />
                                                                                        </Columns>
                                                                                    </asp:GridView>
                                                                                </div>
                                                                            </div>
                                                                        </div>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </fieldset>
                                            </div>
                                        </div>
                                    </div>
                                </div>

                                <div class="tab-pane fade" id="RequestItem" role="tabpanel">
                                    <div class="p-t-15">
                                        <div class="row">
                                            <div class='col-sm-12'>
                                                <fieldset class="scheduler-border">
                                                    <legend class="scheduler-border">Item Request Report</legend>
                                                    <div class="control-group">
                                                        <div class="row">
                                                            <div class="col-md-12 col-sm-12 ">
                                                                <div class="card">
                                                                    <div class="card-body">
                                                                        <div class="row">
                                                                            <div class="col-xl-12">
                                                                                <div class="card border-left-primary shadow h-100 py-2">
                                                                                    <div class="card-body">
                                                                                        <div class="row no-gutters align-items-center">
                                                                                            <div class="col mr-2">
                                                                                                <div class="text-xs font-weight-bold text-primary text-uppercase mb-1">Date From</div>
                                                                                                <div class="h5 mb-0 font-weight-bold text-gray-800">
                                                                                                    <asp:TextBox ID="txtDateFrom_ReqItem" runat="server" Height="27px" type="text" class="form-control form-control-user shadow-sm datepicker1" placeholder="Enter Date From"></asp:TextBox>
                                                                                                </div>
                                                                                            </div>

                                                                                            <div class="col mr-2">
                                                                                                <div class="text-xs font-weight-bold text-primary text-uppercase mb-1">Date To</div>
                                                                                                <div class="h5 mb-0 font-weight-bold text-gray-800">
                                                                                                    <asp:TextBox ID="txtDateTo_ReqItem" runat="server" Height="27px" type="text" class="form-control form-control-user shadow-sm datepicker1" placeholder="Enter Date To"></asp:TextBox>
                                                                                                </div>
                                                                                            </div>

                                                                                            <div class="col mr-3">
                                                                                                <div class="text-xs font-weight-bold text-primary text-uppercase mb-1">
                                                                                                    Branch
                                                                                                </div>
                                                                                                <div class="h5 mb-0 font-weight-bold text-gray-800">
                                                                                                    <asp:DropDownList ID="ddlBranch_ReqItem" class="form-control custom-select mr-sm-2" AppendDataBoundItems="true"
                                                                                                        runat="server" OnSelectedIndexChanged="ddlBranch_ReqItem_SelectedIndexChanged">
                                                                                                        <asp:ListItem Enabled="true" Text="Select Branch" Value="-1"></asp:ListItem>
                                                                                                        <asp:ListItem Text="YLID-JKT" Value="1"></asp:ListItem>
                                                                                                        <asp:ListItem Text="YLID-CGK" Value="2"></asp:ListItem>
                                                                                                        <asp:ListItem Text="YLID-SUB" Value="3"></asp:ListItem>
                                                                                                        <asp:ListItem Text="YLID-CBT" Value="4"></asp:ListItem>
                                                                                                        <asp:ListItem Text="YLID-SRG" Value="5"></asp:ListItem>
                                                                                                    </asp:DropDownList>
                                                                                                </div>
                                                                                            </div>

                                                                                            <div class="col mr-2">
                                                                                                <div class="text-xs font-weight-bold text-warning text-uppercase mb-1">
                                                                                                    &nbsp;
                                                                                                </div>
                                                                                                <div class="h5 mb-0 font-weight-bold text-gray-800">
                                                                                                    <button type="button" class="btn buttonColor" onclick="<%=btnCheck_ReqItem.ClientID %>.click()">
                                                                                                        <i class="fa fa-check" aria-hidden="true"></i>
                                                                                                        Check
                                                                                                    </button>
                                                                                                    <asp:Button runat="server" Style="display: none;" ID="btnCheck_ReqItem" OnClick="btnCheck_ReqItem_Click"></asp:Button>
                                                                                                </div>
                                                                                            </div>
                                                                                            <div class="col mr-3">
                                                                                                <div class="text-xs font-weight-bold text-warning text-uppercase mb-1">
                                                                                                    &nbsp;
                                                                                                </div>
                                                                                                <div class="h5 mb-0 font-weight-bold text-gray-800">
                                                                                                    <button type="button" class="btn buttonColor" onclick="<%=btnGenerateReportReqItem.ClientID %>.click()">
                                                                                                        <i class="fa fa-download" aria-hidden="true"></i>
                                                                                                        Generate .xls
                                                                                                    </button>
                                                                                                    <asp:Button runat="server" Style="display: none;" ID="btnGenerateReportReqItem" OnClick="btnGenerateReportReqItem_Click"></asp:Button>
                                                                                                </div>
                                                                                            </div>
                                                                                        </div>
                                                                                    </div>
                                                                                </div>
                                                                            </div>
                                                                            <div class='col-sm-12'>
                                                                                <div class="table-responsive">
                                                                                    <asp:GridView ID="TableReportRequestItem" runat="server" CssClass="table table-striped table-bordered zero-configuration text-nowrap" AutoGenerateColumns="False" Style="width: 100%"
                                                                                        ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found">
                                                                                        <HeaderStyle BackColor="#06183d" ForeColor="White" />
                                                                                        <Columns>
                                                                                            <asp:TemplateField HeaderText="Action">
                                                                                                <ItemTemplate>
                                                                                                    <asp:LinkButton runat="server" ID="btnDownloadFormReqItem" CommandName="Lihat" CommandArgument="<%# Container.DataItemIndex %>" CssClass="btn buttonColorGridview" OnClick="btnDownloadFormReqItem_Click" ToolTip="Download"><i class="fa fa-download"></i> Download Form</asp:LinkButton>
                                                                                                </ItemTemplate>
                                                                                            </asp:TemplateField>
                                                                                                <asp:BoundField DataField="ticket_no" HeaderText="Ticket No." />
                                                                                                <asp:BoundField DataField="RequestBy" HeaderText="Request By" />
                                                                                                <asp:BoundField DataField="ApproveBy" HeaderText="Approve By" />
                                                                                                <asp:BoundField DataField="SupportBy" HeaderText="Support By" />
                                                                                                <asp:BoundField DataField="computer_name" HeaderText="Computer Name" />
                                                                                                <asp:BoundField DataField="request_description" HeaderText="Description" />
                                                                                                <asp:BoundField DataField="note" HeaderText="Note" />
                                                                                                <asp:BoundField DataField="request_date" HeaderText="Request Date" />
                                                                                                <asp:BoundField DataField="finish_date" HeaderText="Finish Date" />
                                                                                                <asp:BoundField DataField="kode_barang" HeaderText="Code Item" />
                                                                                                <asp:BoundField DataField="Item" HeaderText="Item" />
                                                                                                <asp:BoundField DataField="Merk" HeaderText="Merk" />
                                                                                                <asp:BoundField DataField="Tipe" HeaderText="Tipe" />
                                                                                                <asp:BoundField DataField="jumlah_item" HeaderText="Quantity" />
                                                                                                <asp:BoundField DataField="status_req" HeaderText="Status Request" />
                                                                                                <asp:BoundField DataField="status_approve" HeaderText="Status Approve" />
                                                                                                <asp:BoundField DataField="nama_branch" HeaderText="Branch" />
                                                                                                <asp:BoundField DataField="status_item" HeaderText="Status Item" />
                                                                                        </Columns>
                                                                                    </asp:GridView>
                                                                                </div>
                                                                            </div>
                                                                        </div>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </fieldset>
                                            </div>
                                        </div>
                                    </div>
                                </div>

                                <div class="tab-pane fade" id="RequestOnSystem" role="tabpanel">
                                    <div class="p-t-15">
                                        <div class="row">
                                            <div class='col-sm-12'>
                                                <fieldset class="scheduler-border">
                                                    <legend class="scheduler-border">Request On System Report</legend>
                                                    <div class="control-group">
                                                        <div class="row">
                                                        </div>
                                                    </div>
                                                </fieldset>
                                            </div>
                                        </div>
                                    </div>
                                </div>

                                <div class="tab-pane fade" id="RequestPurchase" role="tabpanel">
                                    <div class="p-t-15">
                                        <div class="row">
                                            <div class='col-sm-12'>
                                                <fieldset class="scheduler-border">
                                                    <legend class="scheduler-border">Purchase Request Report</legend>
                                                    <div class="control-group">
                                                        <div class="row">
                                                        </div>
                                                    </div>
                                                </fieldset>
                                            </div>
                                        </div>
                                    </div>
                                </div>

                                <div class="tab-pane fade" id="AcceptanceDeclaration" role="tabpanel">
                                    <div class="p-t-15">
                                        <div class="row">
                                            <div class='col-sm-12'>
                                                <fieldset class="scheduler-border">
                                                    <legend class="scheduler-border">Acceptance Declaration Report</legend>
                                                    <div class="control-group">
                                                        <div class="row">
                                                        </div>
                                                    </div>
                                                </fieldset>
                                            </div>
                                        </div>
                                    </div>
                                </div>

                                <div class="tab-pane fade" id="AccessConfiguration" role="tabpanel">
                                    <div class="p-t-15">
                                        <div class="row">
                                            <div class='col-sm-12'>
                                                <fieldset class="scheduler-border">
                                                    <legend class="scheduler-border">Configuration Access Report</legend>
                                                    <div class="control-group">
                                                        <div class="row">
                                                        </div>
                                                    </div>
                                                </fieldset>
                                            </div>
                                        </div>
                                    </div>
                                </div>

                                <div class="tab-pane fade" id="ITHelpdesk" role="tabpanel">
                                    <div class="p-t-15">
                                        <div class="row">
                                            <div class='col-sm-12'>
                                                <fieldset class="scheduler-border">
                                                    <legend class="scheduler-border">IT Helpdesk Report</legend>
                                                    <div class="control-group">
                                                        <div class="row">
                                                        </div>
                                                    </div>
                                                </fieldset>
                                            </div>
                                        </div>
                                    </div>
                                </div>

                                <div class="tab-pane fade" id="RequestReturn" role="tabpanel">
                                    <div class="p-t-15">
                                        <div class="row">
                                            <div class='col-sm-12'>
                                                <fieldset class="scheduler-border">
                                                    <legend class="scheduler-border">Return Report</legend>
                                                    <div class="control-group">
                                                        <div class="row">
                                                        </div>
                                                    </div>
                                                </fieldset>
                                            </div>
                                        </div>
                                    </div>
                                </div>

                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <script type="text/javascript" src="vendors/date/JS/jquery-1.10.2.min.js"></script>
    <link href="css/style.css" rel="stylesheet">
    <script>
        $(document).ready(function () {
            $(".datepicker1").datepicker({ format: 'mm/dd/yyyy', autoclose: true, todayBtn: 'linked' })
        });
    </script>
    <script>
        $(document).ready(function () {
            $(".datepicker2").datepicker({ format: 'mm/yyyy', viewMode: "months", minViewMode: "months", autoclose: true, todayBtn: 'linked' })
        });
    </script>
</asp:Content>
