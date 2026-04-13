<%@ Page Title="" Language="C#" MasterPageFile="~/Layout.Master" AutoEventWireup="true" CodeBehind="PhaseType.aspx.cs" Inherits="IT_ADMIN.PhaseType" %>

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
        function FuncUpdate() {
            swal({
                title: 'Update Success',
                text: 'Data Successfully Updated',
                timer: '2000',
                type: 'success',
                showConfirmButton: false,
                html: true,
            },
                function redirect() {
                    window.location.href = 'PhaseType.aspx';
                }
            );
        }
    </script>
    <script type="text/javascript">
        function FuncSave() {
            swal({
                title: 'Save Success',
                text: 'Data Successfully Submit',
                timer: '2000',
                type: 'success',
                showConfirmButton: false,
                html: true,
            },
                function redirect() {
                    window.location.href = 'PhaseType.aspx';
                }
            );
        }
    </script>
    <script type="text/javascript">
        function FuncDelete() {
            swal({
                title: 'Delete Success',
                text: 'Data Has been Delete',
                timer: '2000',
                type: 'success',
                showConfirmButton: false,
                html: true,
            },
                function redirect() {
                    window.location.href = 'PhaseType.aspx';
                }
            );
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
            <h1 class="page-header text-overflow" style="color: white;">Phase Type</h1>
        </div>
        <ol class="breadcrumb">
            <li class="breadcrumb-item"><a href="javascript:void(0)">Project Time Table</a></li>
            <li class="breadcrumb-item active"><a>Phase Type</a></li>
        </ol>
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
                                    <legend class="scheduler-border">Input Data Phase Type</legend>
                                    <div class="control-group">
                                        <div class="row">
                                            <div class='col-sm-3' hidden="hidden">
                                                Code
											<div class="form-group">
                                                <div class='input-group'>
                                                    <input runat="server" id="txtCode" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Input Rounded" disabled>
                                                </div>
                                            </div>
                                            </div>
                                            <div class='col-sm-3'>
                                                <div class="form-group">
                                                    <div class='input-group'>
                                                        <input runat="server" id="txtPhaseTypeName" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Phase Type Name" required="required">
                                                    </div>
                                                </div>
                                            </div>
                                            <div class='col-sm-6' id="divBtnSave" runat="server" visible="true">
                                                <button type="button" onclick="<%=btnSave.ClientID %>.click()" class="btn mb-1 buttonColor">
                                                    Save
											<span class="btn-icon-right"><i class="fa fa-save"></i></span>
                                                </button>
                                                <asp:Button runat="server" Style="display: none;" ID="btnSave" OnClick="btnSave_Click"></asp:Button>
                                                <button type="button" onclick="<%=btnUpdate.ClientID %>.click()" class="btn mb-1 buttonColor">
                                                    Update
											<span class="btn-icon-right"><i class="fa fa-refresh"></i></span>
                                                </button>
                                                <asp:Button runat="server" Style="display: none;" ID="btnUpdate" OnClick="btnUpdate_Click"></asp:Button>
                                                <button type="button" onclick="<%=btnDelete.ClientID %>.click()" class="btn mb-1 buttonColor">
                                                    Delete
											<span class="btn-icon-right"><i class="fa fa-remove"></i></span>
                                                </button>
                                                <asp:Button runat="server" Style="display: none;" ID="btnDelete" OnClick="btnDelete_Click"></asp:Button>
                                            </div>

                                        </div>
                                    </div>
                                </fieldset>
                            </div>
                            <div class='col-sm-12'>
                                <fieldset class="scheduler-border">
                                    <legend class="scheduler-border">List of Phase Type</legend>
                                    <div class="table-responsive">
                                        <asp:GridView ID="TablePhaseType" runat="server" CssClass="table table-striped table-bordered zero-configuration table-hover text-nowrap" AutoGenerateColumns="False" Style="width: 100%"
                                            ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowCommand="TablePhaseType_RowCommand" OnSelectedIndexChanged="TablePhaseType_SelectedIndexChanged">
                                            <HeaderStyle BackColor="#06183d" ForeColor="White" />
                                            <Columns>
                                                <asp:CommandField ShowSelectButton="True" ButtonType="Image" SelectImageUrl="~/images/edit.png" SelectText="Edit" ControlStyle-ForeColor="Blue" />
                                                <asp:BoundField DataField="id" HeaderText="ID" />
                                                <asp:BoundField DataField="phase_type_name" HeaderText="Phase Type Name" />
                                                <asp:BoundField DataField="nama_branch" HeaderText="Branch" />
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

</asp:Content>
