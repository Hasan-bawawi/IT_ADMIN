<%@ Page Title="" Language="C#" MasterPageFile="~/Layout.Master" AutoEventWireup="true" CodeBehind="DashboardSummary.aspx.cs" Inherits="IT_ADMIN.DashboardSummary" EnableEventValidation="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .page-head {
            background-color: #06183d; /* Change this to your desired background color */
            color: white; /* Text color for the header */
            padding: 33px 2.938rem; /* Optional padding for the header */
            height: 160px;
            position: relative;
            margin-top: 0px; /* Adjust top margin to move the header down */
            margin-left: 0px; /* Adjust left margin to move the header right */
        }

        .custom-card-body {
            position: relative;
            top: -99px; /* Adjust the top position to move the card body down */
        }
    </style>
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
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="page-head">
        <div id="page-title">
            <div class="pad-all text-center">
                <h3 style="color: white;">Welcome to IT ADMIN System - YLID</h3>
                <p1>
                    Dashboard Summary<p></p>
                </p1>
                <div class="outline-button">
                    <div class="button-group">
                        <div class="btn-group">
                            <asp:Button ID="btnJkt" runat="server" class="btn mb-1 btn-outline-warning" OnClick="btnJkt_Click" Text="YLID-JKT" />
                            <asp:Button ID="btnCGK" runat="server" class="btn mb-1 btn-outline-warning" OnClick="btnCGK_Click" Text="YLID-CGK" />
                            <asp:Button ID="btnSUBSRG" runat="server" class="btn mb-1 btn-outline-warning" OnClick="btnSUBSRG_Click" Text="YLID-SRG & SUB" />
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <div hidden="hidden">
        <asp:Label ID="lblNamaBranch" runat="server" Text=""></asp:Label>
        <asp:Label ID="lblCreateEmail" runat="server" Style="font-family: Arial,Verdana;" Text=""></asp:Label>&nbsp;<asp:Label ID="Label2" runat="server" Style="font-family: Arial,Verdana;" Text=""></asp:Label>
        <asp:Label ID="lblDeleteEmail" runat="server" Style="font-family: Arial,Verdana;" Text=""></asp:Label>&nbsp;<asp:Label ID="Label4" runat="server" Style="font-family: Arial,Verdana;" Text=""></asp:Label>
    </div>
    <div class="container-fluid mt-3">
        <div class="row">
<%--            <div class="col-sm-6">
                <fieldset class="scheduler-border">
                    <legend class="scheduler-border">Out Items Summary</legend>
                    <div class="control-group">
                        <div class="row">
                            <div class="table-responsive">
                                <asp:GridView ID="TableRequestItemSummary" runat="server" CssClass="table table-striped table-bordered zero-configuration" AutoGenerateColumns="False" Style="width: 100%"
                                    ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowDataBound="TableRequestItemSummary_RowDataBound" OnRowCommand="TableRequestItemSummary_RowCommand" OnSelectedIndexChanged="TableRequestItemSummary_SelectedIndexChanged">
                                    <HeaderStyle BackColor="#06183d" ForeColor="White" />
                                    <Columns>
                                        <asp:TemplateField HeaderText="Tools">
                                            <ItemTemplate>
                                                <asp:ImageButton ID="btnDownloadDoc" runat="server" ImageUrl="~/images/download_doc.png" OnClick="btnDownloadDoc_Click" ToolTip="Download File .xlsx" />
                                                <asp:ImageButton ID="btnViewDetail" runat="server" ImageUrl="~/images/view.png" OnClick="btnViewDetail_Click" ToolTip="View Details" />
                                                <asp:Button Text="Form" SelectImageUrl="~/images/" class="btn btn-sm btn-primary shadow-sm" runat="server" CommandName="Form" CommandArgument="<%# Container.DataItemIndex %>" OnClick="Form_Click" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:CommandField ShowSelectButton="True" buttontype="Image" SelectImageUrl="~/images/view.png" SelectText="Select" ControlStyle-ForeColor="Blue"/>
                                        <asp:BoundField DataField="item" HeaderText="Item Name" />
                                        <asp:BoundField DataField="Total Item" HeaderText="Total Item" />

                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                    </div>
                </fieldset>
            </div>--%>

       <%--     <div class="col-sm-6">--%>
                <fieldset class="scheduler-border">
                    <legend class="scheduler-border">Access Summary</legend>
                    <div class="control-group">
                        <div class="row">
                            <div class="col-sm-12">
                                <div class="table-responsive">
                                    <%--<h4 class="modal-title" id="mdSysOnProgress">Email Account</h4>--%>
                                    <asp:GridView ID="TableSummaryEmail" runat="server" CssClass="table table-striped table-bordered zero-configuration" AutoGenerateColumns="False" Style="width: 100%"
                                        ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowDataBound="TableSummaryEmail_RowDataBound" OnRowCommand="TableSummaryEmail_RowCommand" OnSelectedIndexChanged="TableSummaryEmail_SelectedIndexChanged">
                                        <HeaderStyle BackColor="#06183d" ForeColor="White" />
                                        <Columns>
                                            <asp:CommandField ShowSelectButton="True" ButtonType="Image" SelectImageUrl="~/images/download_doc.png" SelectText="Select" ControlStyle-ForeColor="Blue" />
                                            <asp:BoundField DataField="request_type" HeaderText="Request Type" />
                                            <asp:BoundField DataField="Email" HeaderText="Email" />

                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                            <div class="col-sm-12">
                                <div class="table-responsive">
                                    <%--<h4 class="modal-title" id="mdSysOnPrsogrsesss">YUNAS Account</h4>--%>
                                    <asp:GridView ID="TableSummaryYunas" runat="server" CssClass="table table-striped table-bordered zero-configuration" AutoGenerateColumns="False" Style="width: 100%"
                                        ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowDataBound="TableSummaryYunas_RowDataBound" OnRowCommand="TableSummaryYunas_RowCommand" OnSelectedIndexChanged="TableSummaryYunas_SelectedIndexChanged">
                                        <HeaderStyle BackColor="#06183d" ForeColor="White" />
                                        <Columns>
                                            <asp:CommandField ShowSelectButton="True" ButtonType="Image" SelectImageUrl="~/images/download_doc.png" SelectText="Select" ControlStyle-ForeColor="Blue" />
                                            <asp:BoundField DataField="request_type" HeaderText="Request Type" />
                                            <asp:BoundField DataField="YUNAS" HeaderText="YUNAS" />

                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                            <div class="col-sm-12">
                                <div class="table-responsive">
                                    <%--<h4 class="modal-title" id="mdSysOnProgrsesss">FFIS Account</h4>--%>
                                    <asp:GridView ID="TableSummaryFFIS" runat="server" CssClass="table table-striped table-bordered zero-configuration" AutoGenerateColumns="False" Style="width: 100%"
                                        ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowDataBound="TableSummaryFFIS_RowDataBound" OnRowCommand="TableSummaryFFIS_RowCommand" OnSelectedIndexChanged="TableSummaryFFIS_SelectedIndexChanged">
                                        <HeaderStyle BackColor="#06183d" ForeColor="White" />
                                        <Columns>
                                            <asp:CommandField ShowSelectButton="True" ButtonType="Image" SelectImageUrl="~/images/download_doc.png" SelectText="Select" ControlStyle-ForeColor="Blue" />
                                            <asp:BoundField DataField="request_type" HeaderText="Request Type" />
                                            <asp:BoundField DataField="FFIS" HeaderText="FFIS" />

                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>

                        </div>
                    </div>
                </fieldset>
<%--            </div>--%>

        </div>

    </div>

    <!-- Detail Sumary Per User modal -->
    <div class="modal fade" id="mdlDetailSummaryPerUser" tabindex="-1" role="dialog" aria-hidden="true">
        <div class="modal-dialog">
            <div class="modal-content">

                <div class="modal-header">
                    <h4 class="modal-title" id="myModalLabel1">Summary -
                        <asp:Label ID="txtItem" runat="server"></asp:Label></h4>
                    <button type="button" class="close" data-dismiss="modal">
                        <span aria-hidden="true">×</span>
                    </button>
                </div>
                <div class="modal-body">
                    <div class="row">
                        <div class="col-sm-12">
                            <fieldset class="scheduler-border">
                                <legend class="scheduler-border">Detail Per User</legend>
                                <div class="control-group">
                                    <div class="row">
                                        <div class="table-responsive">
                                            <asp:GridView ID="TableDetailSummaryPerUser" runat="server" CssClass="table table-striped table-bordered zero-configuration" AutoGenerateColumns="False" Style="width: 100%"
                                                ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowDataBound="TableDetailSummaryPerUser_RowDataBound" OnRowCommand="TableDetailSummaryPerUser_RowCommand" OnSelectedIndexChanged="TableDetailSummaryPerUser_SelectedIndexChanged">
                                                <HeaderStyle BackColor="#06183d" ForeColor="White" />
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Tools">
                                                        <ItemTemplate>
                                                            <asp:ImageButton ID="btnViewDetailPerUser" runat="server" ImageUrl="~/images/download_doc.png" OnClick="btnViewDetailPerUser_Click" ToolTip="Download Details" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:BoundField DataField="nik_requester" HeaderText="NIK" />
                                                    <asp:BoundField DataField="RequestBy" HeaderText="Requester" />
                                                    <asp:BoundField DataField="JumlahItem" HeaderText="Jumlah Item" />
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                    </div>
                                </div>
                            </fieldset>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-dismiss="modal">Close</button>

                </div>

            </div>
        </div>
    </div>



    <link href="css/style.css" rel="stylesheet">
</asp:Content>
