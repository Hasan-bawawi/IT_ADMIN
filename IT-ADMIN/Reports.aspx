<%@ Page Title="" Language="C#" MasterPageFile="~/Layout.Master" AutoEventWireup="true" CodeBehind="Reports.aspx.cs" Inherits="IT_ADMIN.Reports" %>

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
    <link href="vendors/sweetalert.css" rel="stylesheet" />
    <script type="text/javascript">
        function FuncSave() {
            swal({
                title: 'Update Success',
                text: 'Ticket helpdesk successfully updated',
                timer: '2000',
                type: 'success',
                showConfirmButton: false,
                html: true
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
    <style>
        .page-head {
            background-color: #06183d; /* Change this to your desired background color */
            color: white; /* Text color for the header */
            padding: 33px 2.938rem; /* Optional padding for the header */
            height: 250px;
            position: relative;
            margin-top: 0px; /* Adjust top margin to move the header down */
            margin-left: 0px; /* Adjust left margin to move the header right */
        }

        .custom-card-body {
            position: relative;
            top: -80px; /* Adjust the top position to move the card body down */
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="page-head">
        <div id="page-title">
            <div class="pad-all text-center">
                <h3 style="color: white;">All Report IT Admin System</h3>
                <div class="outline-button">
                    <div class="button-group">
                        <div class="btn-group">
                            <asp:Button ID="btnReportReqAccess" runat="server" class="btn mb-1 btn-outline-warning" OnClick="btnReportReqAccess_Click" Text="Request Access" />
                            <asp:Button ID="btnReportReqItem" runat="server" class="btn mb-1 btn-outline-warning" OnClick="btnReportReqItem_Click" Text="Request Item" />
                            <asp:Button ID="btnReportReqOnSystem" runat="server" class="btn mb-1 btn-outline-warning" OnClick="btnReportReqOnSystem_Click" Text="Request On System" />
                            <asp:Button ID="btnReportPurchase" runat="server" class="btn mb-1 btn-outline-warning" OnClick="btnReportPurchase_Click" Text="Request Purchase" />
                            <asp:Button ID="btnReportAcceptanceDeclaration" runat="server" class="btn mb-1 btn-outline-warning" OnClick="btnReportAcceptanceDeclaration_Click" Text="Acceptance Declaration" />
                            <asp:Button ID="btnReportAccessConfig" runat="server" class="btn mb-1 btn-outline-warning" OnClick="btnReportAccessConfig_Click" Text="Access Configuration" />
                        </div>
                    </div>
                </div>
                <div class="outline-button">
                    <div class="button-group">
                        <div class="btn-group">
                            <asp:Button ID="btnReportITHelpdesk" runat="server" class="btn mb-1 btn-outline-warning" OnClick="btnReportITHelpdesk_Click" Text="IT Helpdesk" />
                            <asp:Button ID="btnReportReturn" runat="server" class="btn mb-1 btn-outline-warning" OnClick="btnReportReturn_Click" Text="Request Return" />
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <div hidden="hidden">
        <asp:Image ID="imgQRCode" runat="server" />
        <asp:HiddenField ID="hlbTicketNo" runat="server" />
        <asp:HiddenField ID="hlbNIKRequester" runat="server" />
        <asp:HiddenField ID="hlbNIKApprover" runat="server" />
        <asp:HiddenField ID="hlbNIKITSupport" runat="server" />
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
    <div class="col-md-12">
        <div class="card custom-card-body">
            <div class="card-body">
                <!-- Hidden -->
                <h3 style="color: #06183d;"><asp:Label ID="titledashboard" runat="server"></asp:Label></h3>
                <asp:HiddenField ID="lblNamaBranch" runat="server" />
                <div class="container-fluid mt-3">
                    <fieldset class="scheduler-border">
                        <legend class="scheduler-border">Report Filter</legend>
                        <div class="control-group">
                            <div class="row">
                                <div class='col-sm-3' id="datefrom" runat="server">
                                    Date From
									<div class="form-group">
                                        <div class='input-group'>
                                            <input type="text" id="txtDateFrom" data-validate-length-range="5,15" runat="server" class="form-control input-rounded datepicker1" placeholder="Date From">
                                        </div>
                                    </div>
                                </div>

                                <div class='col-sm-3' id="dateto" runat="server">
                                    Date To
									<div class="form-group">
                                        <div class='input-group'>
                                            <input type="text" id="txtDateTo" data-validate-length-range="5,15" runat="server" class="form-control input-rounded datepicker1" placeholder="Date To">
                                        </div>
                                    </div>
                                </div>

                                <div class='col-sm-3' id="divRequestType" runat="server" visible="false">
                                    Request Type
                                <div class="form-group">
                                    <div class='input-group'>
                                        <asp:DropDownList ID="ddlRequestType" class="selectpicker form-control" AppendDataBoundItems="true"
                                            runat="server" OnSelectedIndexChanged="ddlRequestType_SelectedIndexChanged">
                                            <asp:ListItem Enabled="true" Text="" Value="-1"></asp:ListItem>
                                            <asp:ListItem Text="CREATE" Value="1"></asp:ListItem>
                                            <asp:ListItem Text="DELETE" Value="2"></asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                </div>

                                <div class='col-sm-3' id="divEmail" runat="server" visible="false">
                                    Email
                                <div class="form-group">
                                    <div class='input-group'>
                                        <asp:DropDownList ID="ddlEmail" class="selectpicker form-control" AppendDataBoundItems="true"
                                            runat="server" OnSelectedIndexChanged="ddlEmail_SelectedIndexChanged">
                                            <asp:ListItem Enabled="true" Text="" Value=""></asp:ListItem>
                                            <asp:ListItem Text="YES" Value="1"></asp:ListItem>
                                            <asp:ListItem Text="NO" Value="0"></asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                </div>

                                <div class='col-sm-3' id="divYunas" runat="server" visible="false">
                                    Yunas
                                <div class="form-group">
                                    <div class='input-group'>
                                        <asp:DropDownList ID="ddlYunas" class="selectpicker form-control" AppendDataBoundItems="true"
                                            runat="server" OnSelectedIndexChanged="ddlYunas_SelectedIndexChanged">
                                            <asp:ListItem Enabled="true" Text="" Value=""></asp:ListItem>
                                            <asp:ListItem Text="YES" Value="1"></asp:ListItem>
                                            <asp:ListItem Text="NO" Value="0"></asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                </div>

                                <div class='col-sm-3' id="divFFIS" runat="server" visible="false">
                                    FFIS
                                <div class="form-group">
                                    <div class='input-group'>
                                        <asp:DropDownList ID="ddlFFIS" class="selectpicker form-control" AppendDataBoundItems="true"
                                            runat="server" OnSelectedIndexChanged="ddlFFIS_SelectedIndexChanged">
                                            <asp:ListItem Enabled="true" Text="" Value=""></asp:ListItem>
                                            <asp:ListItem Text="YES" Value="1"></asp:ListItem>
                                            <asp:ListItem Text="NO" Value="0"></asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                </div>

                                <div class='col-sm-3' id="divNetworkAccess" runat="server" visible="false">
                                    Network Access
                                <div class="form-group">
                                    <div class='input-group'>
                                        <asp:DropDownList ID="ddlNetworkAccess" class="selectpicker form-control" AppendDataBoundItems="true"
                                            runat="server" OnSelectedIndexChanged="ddlNetworkAccess_SelectedIndexChanged">
                                            <asp:ListItem Enabled="true" Text="" Value=""></asp:ListItem>
                                            <asp:ListItem Text="YES" Value="1"></asp:ListItem>
                                            <asp:ListItem Text="NO" Value="0"></asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                </div>

                                <div class='col-sm-3' id="branch" runat="server">
                                    Branch
								<div class="form-group">
                                    <div class='input-group'>
                                        <asp:DropDownList ID="ddlBranch" class="selectpicker form-control" AppendDataBoundItems="true"
                                            runat="server" OnSelectedIndexChanged="ddlBranch_SelectedIndexChanged">
                                            <asp:ListItem Enabled="true" Text="" Value="-1"></asp:ListItem>
                                            <asp:ListItem Text="YLID-JKT" Value="1"></asp:ListItem>
                                            <asp:ListItem Text="YLID-CGK" Value="2"></asp:ListItem>
                                            <asp:ListItem Text="YLID-SUB" Value="3"></asp:ListItem>
                                            <asp:ListItem Text="YLID-CBT" Value="4"></asp:ListItem>
                                            <asp:ListItem Text="YLID-SRG" Value="5"></asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                </div>


<%--                                <div class='col-sm-3' id="Branch2" runat="server" visible ="false">
                                    Branch
								<div class="form-group">
                                    <div class='input-group'>
                                        <asp:DropDownList ID="ddlBranch2" class="selectpicker form-control" AppendDataBoundItems="true"
                                            runat="server" OnSelectedIndexChanged="ddlBranch2_SelectedIndexChanged">
                                            <asp:ListItem Enabled="true" Text="" Value="-1"></asp:ListItem>
                                            <asp:ListItem Text="YLID-JKT" Value="1"></asp:ListItem>
                                            <asp:ListItem Text="YLID-CGK" Value="2"></asp:ListItem>
                                            <asp:ListItem Text="YLID-SUB" Value="3"></asp:ListItem>
                                            <asp:ListItem Text="YLID-CBT" Value="4"></asp:ListItem>
                                            <asp:ListItem Text="YLID-SRG" Value="5"></asp:ListItem>
                                            <asp:ListItem Text="ALL" Value="6"></asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                </div>--%>

                            <div class='col-sm-3' id="Branch2" runat="server">
                                Branch
                                <div class="form-group">
                                    <div class='input-group'>
                                        <asp:DropDownList ID="ddlBranch2" 
                                                          runat="server" 
                                                          CssClass="selectpicker form-control" 
                                                          AppendDataBoundItems="true"
                                                          AutoPostBack="true"
                                                          OnSelectedIndexChanged="ddlBranch2_SelectedIndexChanged">
                                            <asp:ListItem Enabled="true" Text="" Value="-1"></asp:ListItem>
                                            <asp:ListItem Text="YLID-JKT" Value="1"></asp:ListItem>
                                            <asp:ListItem Text="YLID-CGK" Value="2"></asp:ListItem>
                                            <asp:ListItem Text="YLID-SUB" Value="3"></asp:ListItem>
                                            <asp:ListItem Text="YLID-CBT" Value="4"></asp:ListItem>
                                            <asp:ListItem Text="YLID-SRG" Value="5"></asp:ListItem>
                                            <asp:ListItem Text="ALL" Value="6"></asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>


                                <div class='col-sm-3' id="TypeFil" runat="server">
                                    Type Filter
								<div class="form-group">
                                    <div class='input-group'>
                                        <asp:DropDownList ID="ddlTypefil" class="selectpicker form-control" AppendDataBoundItems="true"
                                            runat="server" OnSelectedIndexChanged="ddlTypefill_SelectedIndexChanged">
                                            <asp:ListItem Enabled="true" Text="" Value="-1"></asp:ListItem>
                                            <asp:ListItem Text="Finisih Date" Value="Findate"></asp:ListItem>
                                            <asp:ListItem Text="Request Date" Value="Reqdate"></asp:ListItem>

                                        </asp:DropDownList>
                                    </div>
                                </div>
                                </div>

                                <div class='col-sm-3' id="divRequestStatus" runat="server" visible="false">
                                    Request Status
                                <div class="form-group">
                                    <div class='input-group'>
                                        <asp:DropDownList ID="ddlRequestStatus" class="selectpicker form-control" AppendDataBoundItems="true"
                                            runat="server" OnSelectedIndexChanged="ddlRequestStatus_SelectedIndexChanged">
                                            <asp:ListItem Enabled="true" Text="" Value="-1"></asp:ListItem>
                                            <asp:ListItem Text="Complete" Value="1"></asp:ListItem>
                                            <asp:ListItem Text="Not Complete" Value="2"></asp:ListItem>
                                            <asp:ListItem Text="CANCEL" Value="3"></asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                </div>

                                <div class='col-sm-3' id="reqtype" runat="server">
                                    Request Type
								<div class="form-group">
                                    <div class='input-group'>
                                        <asp:DropDownList ID="ddlReqType" class="form-control custom-select mr-sm-2" AppendDataBoundItems="true"
                                            runat="server" OnSelectedIndexChanged="ddlReqType_SelectedIndexChanged">
                                            <asp:ListItem Enabled="true" Text="Select Request Type" Value="-1"></asp:ListItem>
                                            <asp:ListItem Text="Request Item Form" Value="1"></asp:ListItem>
                                            <asp:ListItem Text="Acceptance Declaration Form" Value="2"></asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                </div>

                                <div class='col-sm-3' id="checkReqAccess" runat="server" visible="false">
                                    &nbsp;
										<div class="form-group">
                                            <div class='input-group'>
                                                <button type="button" class="btn buttonColor" onclick="<%=btnCheckReqAccess.ClientID %>.click()">
                                                    <i class="fa fa-check-circle"></i>&nbsp;&nbsp;Check</button>
                                                <asp:Button runat="server" Style="display: none;" ID="btnCheckReqAccess" OnClick="btnCheckReqAccess_Click"></asp:Button>
                                            </div>
                                        </div>
                                </div>
                                <div class='col-sm-3' id="generateReqAccess" runat="server" visible="false">
                                    &nbsp;
										<div class="form-group">
                                            <div class='input-group'>
                                                <button type="button" onclick="<%=btnGenerateReportReqAccess.ClientID %>.click()" class="btn buttonColor">
                                                    <i class="fa fa-download"></i>&nbsp;&nbsp;Generate Report</button>
                                                <asp:Button runat="server" Style="display: none;" ID="btnGenerateReportReqAccess" OnClick="btnGenerateReportReqAccess_Click"></asp:Button>
                                            </div>
                                        </div>
                                </div>
                                <div class='col-sm-3' id="checkReqItem" runat="server" visible="false">
                                    &nbsp;
										<div class="form-group">
                                            <div class='input-group'>
                                                <button type="button" class="btn buttonColor" onclick="<%=btnCheckReqItem.ClientID %>.click()">
                                                    <i class="fa fa-check-circle"></i>&nbsp;&nbsp;Check</button>
                                                <asp:Button runat="server" Style="display: none;" ID="btnCheckReqItem" OnClick="btnCheckReqItem_Click"></asp:Button>
                                            </div>
                                        </div>
                                </div>
                                <div class='col-sm-3' id="generateReqItem" runat="server" visible="false">
                                    &nbsp;
										<div class="form-group">
                                            <div class='input-group'>
                                                <button type="button" onclick="<%=btnGenerateReportReqItem.ClientID %>.click()" class="btn buttonColor">
                                                    <i class="fa fa-download color-success"></i>&nbsp;&nbsp;Generate Report</button>
                                                <asp:Button runat="server" Style="display: none;" ID="btnGenerateReportReqItem" OnClick="btnGenerateReportReqItem_Click"></asp:Button>
                                            </div>
                                        </div>
                                </div>
                                <div class='col-sm-3' id="checkReqOnSystem" runat="server" visible="false">
                                    &nbsp;
										<div class="form-group">
                                            <div class='input-group'>
                                                <button type="button" class="btn buttonColor" onclick="<%=btnCheckReqOnSystem.ClientID %>.click()">
                                                    <i class="fa fa-check-circle"></i>&nbsp;&nbsp;Check</button>
                                                <asp:Button runat="server" Style="display: none;" ID="btnCheckReqOnSystem" OnClick="btnCheckReqOnSystem_Click"></asp:Button>
                                            </div>
                                        </div>
                                </div>
                                <div class='col-sm-3' id="generateReqOnSystem" runat="server" visible="false">
                                    &nbsp;
										<div class="form-group">
                                            <div class='input-group'>
                                                <button type="button" onclick="<%=btnGenerateReportReqOnSystem.ClientID %>.click()" class="btn buttonColor">
                                                    <i class="fa fa-download color-success"></i>&nbsp;&nbsp;Generate Report</button>
                                                <asp:Button runat="server" Style="display: none;" ID="btnGenerateReportReqOnSystem" OnClick="btnGenerateReportReqOnSystem_Click"></asp:Button>
                                            </div>
                                        </div>
                                </div>
                                <div class='col-sm-3' id="checkPurchase" runat="server" visible="false">
                                    &nbsp;
										<div class="form-group">
                                            <div class='input-group'>
                                                <button type="button" class="btn buttonColor" onclick="<%=btnCheckPurchase.ClientID %>.click()">
                                                    <i class="fa fa-check-circle"></i>&nbsp;&nbsp;Check</button>
                                                <asp:Button runat="server" Style="display: none;" ID="btnCheckPurchase" OnClick="btnCheckPurchase_Click"></asp:Button>
                                            </div>
                                        </div>
                                </div>
                                <div class='col-sm-3' id="generatePurchase" runat="server" visible="false">
                                    &nbsp;
										<div class="form-group">
                                            <div class='input-group'>
                                                <button type="button" onclick="<%=btnGenerateReportPurchase.ClientID %>.click()" class="btn buttonColor">
                                                    <i class="fa fa-download color-success"></i>&nbsp;&nbsp;Generate Report</button>
                                                <asp:Button runat="server" Style="display: none;" ID="btnGenerateReportPurchase" OnClick="btnGenerateReportPurchase_Click"></asp:Button>
                                            </div>
                                        </div>
                                </div>
                                <div class='col-sm-3' id="checkAcceptanceDeclaration" runat="server" visible="false">
                                    &nbsp;
										<div class="form-group">
                                            <div class='input-group'>
                                                <button type="button" class="btn buttonColor" onclick="<%=btnCheckAcceptanceDeclaration.ClientID %>.click()">
                                                    <i class="fa fa-check-circle"></i>&nbsp;&nbsp;Check</button>
                                                <asp:Button runat="server" Style="display: none;" ID="btnCheckAcceptanceDeclaration" OnClick="btnCheckAcceptanceDeclaration_Click"></asp:Button>
                                            </div>
                                        </div>
                                </div>
                                <div class='col-sm-3' id="generateAcceptanceDeclaration" runat="server" visible="false">
                                    &nbsp;
										<div class="form-group">
                                            <div class='input-group'>
                                                <button type="button" onclick="<%=btnGenerateAcceptanceDeclaration.ClientID %>.click()" class="btn buttonColor">
                                                    <i class="fa fa-download color-success"></i>&nbsp;&nbsp;Generate Report</button>
                                                <asp:Button runat="server" Style="display: none;" ID="btnGenerateAcceptanceDeclaration" OnClick="btnGenerateAcceptanceDeclaration_Click"></asp:Button>
                                            </div>
                                        </div>
                                </div>
                                <div class='col-sm-3' id="checkAccessConfig" runat="server" visible="false">
                                    &nbsp;
										<div class="form-group">
                                            <div class='input-group'>
                                                <button type="button" class="btn buttonColor" onclick="<%=btnCheckAccessConfig.ClientID %>.click()">
                                                    <i class="fa fa-check-circle"></i>&nbsp;&nbsp;Check</button>
                                                <asp:Button runat="server" Style="display: none;" ID="btnCheckAccessConfig" OnClick="btnCheckAccessConfig_Click"></asp:Button>
                                            </div>
                                        </div>
                                </div>
                                <div class='col-sm-3' id="generateAccessConfig" runat="server" visible="false">
                                    &nbsp;
										<div class="form-group">
                                            <div class='input-group'>
                                                <button type="button" onclick="<%=btnGenerateReportAccessConfig.ClientID %>.click()" class="btn buttonColor">
                                                    <i class="fa fa-download color-success"></i>&nbsp;&nbsp;Generate Report</button>
                                                <asp:Button runat="server" Style="display: none;" ID="btnGenerateReportAccessConfig" OnClick="btnGenerateReportAccessConfig_Click"></asp:Button>
                                            </div>
                                        </div>
                                </div>
                                <div class='col-sm-3' id="checkITHelpdesk" runat="server" visible="false">
                                    &nbsp;
										<div class="form-group">
                                            <div class='input-group'>
                                                <button type="button" class="btn buttonColor" onclick="<%=btnCheckITHelpdesk.ClientID %>.click()">
                                                    <i class="fa fa-check-circle"></i>&nbsp;&nbsp;Check</button>
                                                <asp:Button runat="server" Style="display: none;" ID="btnCheckITHelpdesk" OnClick="btnCheckITHelpdesk_Click"></asp:Button>
                                            </div>
                                        </div>
                                </div>
                                <div class='col-sm-3'>
                                </div>
                                <div class='col-sm-3' id="generateITHelpdesk" runat="server" visible="false">
                                    &nbsp;
										<div class="form-group">
                                            <div class='input-group'>
                                                <div class="btn-group" role="group" style="float: right;">
                                                    <button type="button" class="btn mb-1 buttonColor dropdown-toggle" data-toggle="dropdown" aria-haspopup="true" aria-expanded="false">Generate .pdf</button>
                                                    <div class="dropdown-menu">
                                                        <asp:LinkButton class="dropdown-item" runat="server" OnClick="btnGenerateReportITHelpdesk_Click">Without Third Party Category</asp:LinkButton>
                                                        <asp:LinkButton class="dropdown-item" runat="server" OnClick="btnGenerateReportITHelpdeskTP_Click">Only Third Party Category</asp:LinkButton>
                                                        <%-- <a class="dropdown-item" href="#" onclick="">Dropdown link</a> <a class="dropdown-item" href="#">Dropdown link</a>--%>
                                                    </div>
                                                </div>
                                                <%--<button type="button" onclick="<%=btnGenerateReportITHelpdesk.ClientID %>.click()" class="btn buttonColor">
                                                    <span class="btn-icon-left"><i class="fa fa-file-pdf-o color-success"></i></span>Generate .pdf</button>
                                                <asp:Button runat="server" Style="display: none;" ID="btnGenerateReportITHelpdesk" OnClick="btnGenerateReportITHelpdesk_Click"></asp:Button>--%>
                                            </div>
                                        </div>
                                </div>
                                <div class='col-sm-3'>
                                </div>
                                <div class='col-sm-3' id="generateITHelpdeskOnlyThirdParty" runat="server" visible="false">
                                    <%--Only Third Party Category
										<div class="form-group">
                                            <div class='input-group'>
                                                <button type="button" onclick="<%=btnGenerateReportITHelpdeskTP.ClientID %>.click()" class="btn buttonColor">
                                                    <span class="btn-icon-left"><i class="fa fa-file-pdf-o color-success"></i></span>Generate .pdf</button>
                                                <asp:Button runat="server" Style="display: none;" ID="btnGenerateReportITHelpdeskTP" OnClick="btnGenerateReportITHelpdeskTP_Click"></asp:Button>
                                            </div>
                                        </div>--%>
                                </div>
                                <div class='col-sm-3' id="checkNetworkingCheck" runat="server" visible="false">
                                    &nbsp;
										<div class="form-group">
                                            <div class='input-group'>
                                                <button type="button" class="btn buttonColor" onclick="<%=btnCheckNetworkingCheck.ClientID %>.click()">
                                                    <i class="fa fa-check-circle"></i>&nbsp;&nbsp;Check</button>
                                                <asp:Button runat="server" Style="display: none;" ID="btnCheckNetworkingCheck" OnClick="btnCheckNetworkingCheck_Click"></asp:Button>
                                            </div>
                                        </div>
                                </div>
                                <div class='col-sm-3' id="generateNetworkingCheck" runat="server" visible="false">
                                    &nbsp;
										<div class="form-group">
                                            <div class='input-group'>
                                                <button type="button" onclick="<%=btnGenerateReportNetworkingCheck.ClientID %>.click()" class="btn buttonColor">
                                                    <i class="fa fa-download color-success"></i>&nbsp;&nbsp;Generate Report</button>
                                                <asp:Button runat="server" Style="display: none;" ID="btnGenerateReportNetworkingCheck" OnClick="btnGenerateReportNetworkingCheck_Click"></asp:Button>
                                            </div>
                                        </div>
                                </div>
                                <div class='col-sm-3' id="checkReqReturn" runat="server" visible="false">
                                    &nbsp;
										<div class="form-group">
                                            <div class='input-group'>
                                                <button type="button" class="btn buttonColor" onclick="<%=btnCheckReqReturn.ClientID %>.click()">
                                                    <i class="fa fa-check-circle"></i>&nbsp;&nbsp;Check</button>
                                                <asp:Button runat="server" Style="display: none;" ID="btnCheckReqReturn" OnClick="btnCheckReqReturn_Click"></asp:Button>
                                            </div>
                                        </div>
                                </div>
                                <div class='col-sm-3' id="generateReqReturn" runat="server" visible="false">
                                    &nbsp;
										<div class="form-group">
                                            <div class='input-group'>
                                                <button type="button" onclick="<%=btnGenerateReportReqReturn.ClientID %>.click()" class="btn buttonColor">
                                                    <i class="fa fa-download color-success"></i>&nbsp;&nbsp;Generate Report</button>
                                                <asp:Button runat="server" Style="display: none;" ID="btnGenerateReportReqReturn" OnClick="btnGenerateReportReqReturn_Click"></asp:Button>
                                            </div>
                                        </div>
                                </div>
                                <div class="col-12">
                                    <div class="card">
                                        <div class="card-body">
                                            <div class="table-responsive">
                                                <asp:GridView ID="TableReportRequestAccess" runat="server" CssClass="table table-striped table-bordered zero-configuration text-nowrap" AutoGenerateColumns="False" Style="width: 100%"
                                                    ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowCommand="TableReportRequestAccess_RowCommand" OnSelectedIndexChanged="TableReportRequestAccess_SelectedIndexChanged">
                                                    <HeaderStyle BackColor="#06183d" ForeColor="White" />
                                                    <Columns>
                                                        <asp:CommandField ShowSelectButton="True" ButtonType="Image" SelectImageUrl="~/images/download_pdf.png" SelectText="Select" ControlStyle-ForeColor="Blue" />
                                                        <asp:BoundField DataField="ticket_no" HeaderText="Ticket No." />
                                                        <asp:BoundField DataField="RequestBy" HeaderText="RequestBy" />
                                                        <asp:BoundField DataField="Superior" HeaderText="Superior" />
                                                        <asp:BoundField DataField="SystemOwner" HeaderText="SystemOwner" />
                                                        <asp:BoundField DataField="ApproverYunas" HeaderText="ApproverYunas" />
                                                        <asp:BoundField DataField="filing_date" HeaderText="Date of Filing" />
                                                        <asp:BoundField DataField="request_type" HeaderText="Request Type" />
                                                        <asp:BoundField DataField="level_user" HeaderText="Level User" />
                                                        <asp:BoundField DataField="phase_usage" HeaderText="Phase Usage" />
                                                        <asp:BoundField DataField="LevelUserSegmentation" HeaderText="Level User Segmentation" />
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

                                                <asp:GridView ID="TableReportRequestItem" runat="server" CssClass="table table-striped table-bordered zero-configuration text-nowrap" AutoGenerateColumns="False" Style="width: 100%"
                                                    ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowCommand="TableReportRequestItem_RowCommand" OnSelectedIndexChanged="TableReportRequestItem_SelectedIndexChanged">
                                                    <HeaderStyle BackColor="#06183d" ForeColor="White" />
                                                    <Columns>
                                                        <asp:CommandField ShowSelectButton="True" ButtonType="Image" SelectImageUrl="~/images/download_pdf.png" SelectText="Select" ControlStyle-ForeColor="Blue" />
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
                                                        <asp:BoundField DataField="nik_requester" HeaderText="nik_requester" />
                                                        <asp:BoundField DataField="nik_approver" HeaderText="nik_approver" />
                                                        <asp:BoundField DataField="nik_itsupport" HeaderText="nik_itsupport" />
                                                    </Columns>
                                                </asp:GridView>

                                                <asp:GridView ID="TableReportRequestOnSystem" runat="server" CssClass="table table-striped table-bordered zero-configuration text-nowrap" AutoGenerateColumns="False" Style="width: 100%"
                                                    ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowCommand="TableReportRequestOnSystem_RowCommand" OnRowDataBound="TableReportRequestOnSystem_RowDataBound" OnSelectedIndexChanged="TableReportRequestOnSystem_SelectedIndexChanged">
                                                    <HeaderStyle BackColor="#06183d" ForeColor="White" />
                                                    <Columns>

                                                        <asp:TemplateField HeaderText="Form">
                                                            <ItemTemplate>
                                                                <asp:Button Text="Download Form" class="btn btn-sm btn-primary shadow-sm" runat="server" CommandName="Form" CommandArgument="<%# Container.DataItemIndex %>" OnClick="DownloadForm_Click" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Project Time Table">
                                                            <ItemTemplate>
                                                                <asp:Button Text="Download Time Table" class="btn btn-sm btn-primary shadow-sm" runat="server" CommandName="TimeTable" CommandArgument="<%# Container.DataItemIndex %>" OnClick="DownloadTimeTable_Click" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Attachment">
                                                            <ItemTemplate>
                                                                <asp:Button Text="Download Attachment" class="btn btn-sm btn-primary shadow-sm" runat="server" CommandName="Attachment" CommandArgument="<%# Container.DataItemIndex %>" OnClick="DownloadAttachmentReqDev_Click" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:BoundField DataField="request_no" HeaderText="Req.No" />
                                                        <asp:BoundField DataField="Request By" HeaderText="Request By" />
                                                        <asp:BoundField DataField="Approver By" HeaderText="Approver By" />
                                                        <asp:BoundField DataField="subject" HeaderText="Subject" />
                                                        <asp:BoundField DataField="detail_req" HeaderText="Detail Req." />
                                                        <asp:BoundField DataField="request_date" HeaderText="Req. Date" />
                                                        <asp:BoundField DataField="target_date" HeaderText="Target Date" />
                                                        <asp:BoundField DataField="finish_date" HeaderText="Finish Date" />
                                                        <asp:BoundField DataField="go_live" HeaderText="Go live" />
                                                        <asp:BoundField DataField="attachment" HeaderText="Attachment" />
                                                        <asp:BoundField DataField="format" HeaderText="Format" />
                                                        <asp:BoundField DataField="upload" HeaderText="Upload" />
                                                        <asp:BoundField DataField="status" HeaderText="Status" />
                                                        <asp:BoundField DataField="status_approve" HeaderText="Status Approval" />
                                                        <asp:BoundField DataField="remaks" HeaderText="Remaks" />
                                                        <asp:BoundField DataField="nama_branch" HeaderText="Branch" />
                                                    </Columns>
                                                </asp:GridView>

                                                <asp:GridView ID="TableReportRequestPurchase" runat="server" CssClass="table table-striped table-bordered zero-configuration text-nowrap" AutoGenerateColumns="False" Style="width: 100%"
                                                    ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowCommand="TableReportRequestPurchase_RowCommand" OnSelectedIndexChanged="TableReportRequestPurchase_SelectedIndexChanged">
                                                    <HeaderStyle BackColor="#06183d" ForeColor="White" />
                                                    <Columns>
                                                        <asp:CommandField ShowSelectButton="True" ButtonType="Image" SelectImageUrl="~/images/download_pdf.png" SelectText="Select" ControlStyle-ForeColor="Blue" />
                                                        <asp:BoundField DataField="nota" HeaderText="Nota" />
                                                        <asp:BoundField DataField="RequestBy" HeaderText="RequestBy" />
                                                        <asp:BoundField DataField="ApproveBy" HeaderText="ApproveBy" />
                                                        <asp:BoundField DataField="RequestDate" HeaderText="Request Date" />
                                                        <asp:BoundField DataField="status" HeaderText="Status Order" />
                                                        <asp:BoundField DataField="status_approve" HeaderText="Status Approval" />
                                                        <asp:BoundField DataField="nama_branch" HeaderText="Branch" />
                                                    </Columns>
                                                </asp:GridView>

                                                <asp:GridView ID="TableReportAcceptanceDeclaration" runat="server" CssClass="table table-striped table-bordered zero-configuration text-nowrap" AutoGenerateColumns="False" Style="width: 100%"
                                                    ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowCommand="TableReportAcceptanceDeclaration_RowCommand" OnSelectedIndexChanged="TableReportAcceptanceDeclaration_SelectedIndexChanged">
                                                    <HeaderStyle BackColor="#06183d" ForeColor="White" />
                                                    <Columns>
                                                        <asp:CommandField ShowSelectButton="True" ButtonType="Image" SelectImageUrl="~/images/download_pdf.png" SelectText="Select" ControlStyle-ForeColor="Blue" />
                                                        <asp:BoundField DataField="form_no" HeaderText="Form No." />
                                                        <asp:BoundField DataField="request_date" HeaderText="Req.Date" />
                                                        <asp:BoundField DataField="RecievedBy" HeaderText="RecievedBy" />
                                                        <asp:BoundField DataField="AcknowledgedBy" HeaderText="AcknowledgedBy" />
                                                        <asp:BoundField DataField="GivenBy" HeaderText="GivenBy" />
                                                        <asp:BoundField DataField="comp_name" HeaderText="Computer Name" />
                                                        <asp:BoundField DataField="item" HeaderText="Item" />
                                                        <asp:BoundField DataField="no_asset" HeaderText="Asset No." />
                                                        <asp:BoundField DataField="type_merk" HeaderText="Type/Merk" />
                                                        <asp:BoundField DataField="processor" HeaderText="Processor" />
                                                        <asp:BoundField DataField="memory" HeaderText="Memory" />
                                                        <asp:BoundField DataField="harddisk" HeaderText="Harddisk" />
                                                        <asp:BoundField DataField="charger" HeaderText="Charger" />
                                                        <asp:BoundField DataField="bag" HeaderText="Bag" />
                                                        <asp:BoundField DataField="mouse" HeaderText="Mouse" />
                                                        <asp:BoundField DataField="remaks" HeaderText="Remaks" />
                                                        <asp:BoundField DataField="status" HeaderText="Status" />
                                                        <asp:BoundField DataField="status_approve" HeaderText="Status Approve" />
                                                        <asp:BoundField DataField="nama_branch" HeaderText="Branch" />
                                                    </Columns>
                                                </asp:GridView>

                                                <asp:GridView ID="TableReportRequestAccessConfig" runat="server" CssClass="table table-striped table-bordered zero-configuration text-nowrap" AutoGenerateColumns="False" Style="width: 100%"
                                                    ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowCommand="TableReportRequestAccessConfig_RowCommand" OnRowDataBound="TableReportRequestAccessConfig_RowDataBound" OnSelectedIndexChanged="TableReportRequestAccessConfig_SelectedIndexChanged">
                                                    <HeaderStyle BackColor="#06183d" ForeColor="White" />
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="Action">
                                                            <ItemTemplate>
                                                                <asp:Button Text="Download Form" class="btn btn-sm btn-primary shadow-sm" runat="server" CommandName="Form" CommandArgument="<%# Container.DataItemIndex %>" OnClick="DownloadFormAccessConfig_Click" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Action">
                                                            <ItemTemplate>
                                                                <asp:Button Text="Download Attachment" class="btn btn-sm btn-primary shadow-sm" runat="server" CommandName="Attachment" CommandArgument="<%# Container.DataItemIndex %>" OnClick="DownloadAttachment_Click" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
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
                                                        <asp:BoundField DataField="status_approve" HeaderText="Status Approve" />
                                                        <asp:BoundField DataField="FileUpload" HeaderText="FileUpload" />
                                                        <asp:BoundField DataField="FileFormat" HeaderText="FileFormat" />
                                                        <asp:BoundField DataField="AttachmentName" HeaderText="AttachmentName" />
                                                        <asp:BoundField DataField="status_config" HeaderText="Status Config" />
                                                        <asp:BoundField DataField="finish_actual_date" HeaderText="Finish actual date" />
                                                        <asp:BoundField DataField="result_config" HeaderText="Result Config" />
                                                    </Columns>
                                                </asp:GridView>

                                                <asp:GridView ID="TableReportITHelpdesk" runat="server" CssClass="table table-striped table-bordered zero-configuration table-hover text-nowrap grid" AutoGenerateColumns="False" Style="width: 100%"
                                                    ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowDataBound="TableReportITHelpdesk_RowDataBound" OnRowCommand="TableReportITHelpdesk_RowCommand" OnSelectedIndexChanged="TableReportITHelpdesk_SelectedIndexChanged">
                                                    <HeaderStyle BackColor="#06183d" ForeColor="White" />
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="Edit">
                                                            <ItemTemplate>
                                                                <asp:LinkButton runat="server" ID="btnEditItHelpdesk" CommandName="Ubah" CommandArgument="<%# Container.DataItemIndex %>" CssClass="btn buttonColorGridview" OnClick="btnEditItHelpdesk_Click" ToolTip="Edit"><i class="fa fa-edit"></i> Edit</asp:LinkButton>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <%--<asp:CommandField ShowSelectButton="True" buttontype="Image" SelectImageUrl="~/images/download_pdf.png" SelectText="Select" ControlStyle-ForeColor="Blue"/>--%>
                                                        <asp:BoundField DataField="TicketNo" HeaderText="Ticket No." />
                                                        <asp:BoundField DataField="Target Status" HeaderText="Target Achievment" />
                                                        <asp:BoundField DataField="Type" HeaderText="Type" />
                                                        <asp:BoundField DataField="Priority" HeaderText="Priority" />
                                                        <asp:BoundField DataField="DateReport" HeaderText="Date & time Report" />
                                                        <asp:BoundField DataField="Reporter" HeaderText="Reporter" />
                                                        <asp:BoundField DataField="Branch" HeaderText="Branch" />
                                                        <asp:BoundField DataField="Section" HeaderText="Section" />
                                                        <asp:BoundField DataField="Category" HeaderText="Category" />
                                                        <asp:BoundField DataField="Subject" HeaderText="Subject" />
                                                        <asp:BoundField DataField="Inquiry" HeaderText="Inquiry" />
                                                        <asp:BoundField DataField="Reply" HeaderText="Reply" />
                                                        <asp:BoundField DataField="AdministratorNote" HeaderText="Administrator Note" />
                                                        <asp:BoundField DataField="Status" HeaderText="Status" />
                                                        <asp:BoundField DataField="date_start" HeaderText="Date & time Start" />
                                                        <asp:BoundField DataField="DateClosed" HeaderText="Date & time Closed" />
                                                        <asp:BoundField DataField="PICHelpdesk" HeaderText="PIC Helpdesk" />
                                                    </Columns>
                                                </asp:GridView>

                                                <asp:GridView ID="TableRequestItemReturn" runat="server" CssClass="table table-striped table-bordered zero-configuration table-hover text-nowrap" AutoGenerateColumns="False" Style="width: 100%"
                                                    ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowCommand="TableRequestItemReturn_RowCommand" OnSelectedIndexChanged="TableRequestItemReturn_SelectedIndexChanged">
                                                    <HeaderStyle BackColor="#06183d" ForeColor="White" />
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="Action">
                                                            <ItemTemplate>
                                                                <asp:LinkButton runat="server" ID="btnDownloadFormItem" CommandName="DownloadForm" CommandArgument="<%# Container.DataItemIndex %>" CssClass="btn buttonColorGridview" OnClick="btnDownloadFormItem_Click" ToolTip="Download Form"><i class="fa fa-download"></i> Download Form</asp:LinkButton>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:BoundField DataField="form_no" HeaderText="Form No." />
                                                        <asp:BoundField DataField="type_request" HeaderText="Request Type" />
                                                        <asp:BoundField DataField="RequestBy" HeaderText="Request By" />
                                                        <asp:BoundField DataField="Item" HeaderText="Item" />
                                                        <asp:BoundField DataField="jumlah_item" HeaderText="Quantity" />
                                                        <asp:BoundField DataField="request_date" HeaderText="Request Date" />
                                                        <asp:BoundField DataField="computer_name" HeaderText="Computer Name" />
                                                        <asp:BoundField DataField="request_description" HeaderText="Request Description" />
                                                        <asp:BoundField DataField="tgl_return" HeaderText="Return Date" />
                                                        <asp:BoundField DataField="remaks" HeaderText="Remaks" />
                                                        <asp:BoundField DataField="RecipientBy" HeaderText="RecipientBy" />
                                                        <asp:BoundField DataField="Given By" HeaderText="Given By" />
                                                        <asp:BoundField DataField="nama_branch" HeaderText="Location" />
                                                        <asp:BoundField DataField="status_item" HeaderText="Status Item" />
                                                    </Columns>
                                                </asp:GridView>

                                                <asp:GridView ID="TableFormAcceptanceReturn" runat="server" CssClass="table table-striped table-bordered zero-configuration table-hover text-nowrap" AutoGenerateColumns="False" Style="width: 100%"
                                                    ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowCommand="TableFormAcceptanceReturn_RowCommand" OnRowDataBound="TableFormAcceptanceReturn_RowDataBound" OnSelectedIndexChanged="TableFormAcceptanceReturn_SelectedIndexChanged">
                                                    <HeaderStyle BackColor="#06183d" ForeColor="White" />
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="Action">
                                                            <ItemTemplate>
                                                                <asp:LinkButton runat="server" ID="btnDownloadFormAcceptance" CommandName="DownloadForm" CommandArgument="<%# Container.DataItemIndex %>" CssClass="btn buttonColorGridview" OnClick="btnDownloadFormAcceptance_Click" ToolTip="Download Form"><i class="fa fa-download"></i> Download Form</asp:LinkButton>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:BoundField DataField="form_no" HeaderText="Form No." />
                                                        <asp:BoundField DataField="type_request" HeaderText="Request Type" />
                                                        <asp:BoundField DataField="RequestBy" HeaderText="RequestBy" />
                                                        <asp:BoundField DataField="request_date" HeaderText="Req.Date" />
                                                        <asp:BoundField DataField="comp_name" HeaderText="Computer Name" />
                                                        <asp:BoundField DataField="item" HeaderText="Item" />
                                                        <asp:BoundField DataField="type_merk" HeaderText="Type/Merk" />
                                                        <asp:BoundField DataField="no_asset" HeaderText="Asset No." />
                                                        <asp:BoundField DataField="tgl_return" HeaderText="Return Date" />
                                                        <asp:BoundField DataField="remaks" HeaderText="Remaks" />
                                                        <asp:BoundField DataField="RecipientBy" HeaderText="RecipientBy" />
                                                        <asp:BoundField DataField="Given By" HeaderText="Given By" />
                                                        <asp:BoundField DataField="nama_branch" HeaderText="Location" />
                                                        <asp:BoundField DataField="status_acceptance" HeaderText="Status Acceptance" />
                                                    </Columns>
                                                </asp:GridView>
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
    <!--**********************************
			Modal Edit ITHelpdesk
		***********************************-->
    <div class="modal fade bs-example-modal-lg" id="mdlEditITHelpdesk" tabindex="-1" role="dialog" aria-hidden="true" data-backdrop="false">
        <div class="modal-dialog modal-dialog-centered">
            <div class="modal-content">

                <div class="modal-header">
                    <h4 class="modal-title" id="myModalLabel1">Edit IT Helpdesk</h4>
                    <button type="button" onclick="<%=btnCloseModalNew.ClientID %>.click()" class="close"><span>×</span></button>
                    <asp:Button runat="server" Style="display: none;" ID="btnCloseModalNew" OnClick="btnCloseModalNew_Click"></asp:Button>
                </div>
                <div class="modal-body">
                    <div class="x_content">
                        <div class="row">
                            <div class='col-sm-12'>
                                Ticket No
					<div class="form-group">
                        <div class='input-group'>
                            <input runat="server" id="txtTicketNo" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Ticket No" required="required" disabled>
                        </div>
                    </div>
                            </div>
                            <div class='col-sm-12'>
                                Start Date
				<div class="form-group">
                    <div class='input-group'>
                        <%--<input type="text" id="txtDateClose" data-validate-length-range="5,15" runat="server" class="form-control input-rounded datepicker1" placeholder="Date of Closed" >--%>
                        <input type="text" id="txtStartDate" data-validate-length-range="5,15" runat="server" class="form-control input-rounded datepicker2" placeholder="Start Date">
                    </div>
                </div>
                            </div>
                            <div class='col-sm-12'>
                                Close Date
				<div class="form-group">
                    <div class='input-group'>
                        <%--<input type="text" id="txtDateClose" data-validate-length-range="5,15" runat="server" class="form-control input-rounded datepicker1" placeholder="Date of Closed" >--%>
                        <input type="text" id="txtDateClose" data-validate-length-range="5,15" runat="server" class="form-control input-rounded datepicker2" placeholder="Date of Closed">
                    </div>
                </div>
                            </div>
                            <div class='col-sm-12'>
                                Inquiry
					<div class="form-group">
                        <div class='input-group'>
                            <textarea class="form-control" id="txtInquiry" runat="server" name="val-inquiry" rows="5" placeholder="What problem you would like to report?"></textarea>
                            <%--<button type="button" class="btn btn-secondary" onclick="<%=btnEditInquiry.ClientID %>.click()">
							<i class="fa fa-edit"></i>  Edit</button>
							<asp:Button runat="server" Style="display: none;" ID="btnEditInquiry" OnClick="btnEditInquiry_Click"></asp:Button>--%>
                        </div>
                    </div>
                            </div>
                            <div class='col-sm-12'>
                                Category
					<div class="form-group">
                        <div class='input-group'>
                            <asp:DropDownList ID="ddlCategory" class="form-control custom-select mr-sm-2" AppendDataBoundItems="true"
                                runat="server" OnSelectedIndexChanged="ddlCategory_SelectedIndexChanged">
                                <asp:ListItem Enabled="true" Text="Select Category" Value="0"></asp:ListItem>
                                <asp:ListItem Text="User Unknow" Value="1"></asp:ListItem>
                                <asp:ListItem Text="User Request" Value="2"></asp:ListItem>
                                <asp:ListItem Text="Networking" Value="3"></asp:ListItem>
                                <asp:ListItem Text="Email" Value="4"></asp:ListItem>
                                <asp:ListItem Text="Hardware" Value="5"></asp:ListItem>
                                <asp:ListItem Text="Software" Value="6"></asp:ListItem>
                                <asp:ListItem Text="YUNAS" Value="7"></asp:ListItem>
                                <asp:ListItem Text="Local System" Value="8"></asp:ListItem>
                                <asp:ListItem Text="GRIFFIN" Value="9"></asp:ListItem>
                                <asp:ListItem Text="Third Party" Value="10"></asp:ListItem>
                                <asp:ListItem Text="Other Problem" Value="11"></asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" onclick="<%=btnSubmit.ClientID %>.click()" class="btn mb-1 buttonColor">
                        Submit
			<span class="btn-icon-right"><i class="fa fa-save"></i></span>
                    </button>
                    <asp:Button runat="server" Style="display: none;" ID="btnSubmit" OnClick="btnSubmit_Click"></asp:Button>
                    <button type="button" class="btn buttonColor" data-dismiss="modal">
                        Close
			<span class="btn-icon-right"><i class="fa fa-remove"></i></span>
                    </button>
                </div>
            </div>
        </div>
    </div>

    <script>
        $(document).ready(function () {
            $(".datepicker2").bootstrapMaterialDatePicker({ format: 'MM/DD/YYYY HH:mm:ss', autoclose: true, todayBtn: 'linked' })
        });
    </script>
</asp:Content>
