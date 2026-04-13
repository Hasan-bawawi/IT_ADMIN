<%@ Page Title="" Language="C#" MasterPageFile="~/Layout.Master" AutoEventWireup="true" CodeBehind="ManageRoles.aspx.cs" Inherits="IT_ADMIN.ManageRoles" %>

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
                text: 'Role Successfully Updated',
                timer: '2000',
                type: 'success',
                showConfirmButton: false,
                html: true,
            },
                function redirect() {
                    window.location.href = 'ManageRoles.aspx';
                }
            );
        }
    </script>
    <script type="text/javascript">
        function FuncSave() {
            swal({
                title: 'Save Success',
                text: 'Role Successfully Save',
                timer: '2000',
                type: 'success',
                showConfirmButton: false,
                html: true,
            },
                function redirect() {
                    window.location.href = 'ManageRoles.aspx';
                }
            );
        }
    </script>
    <script type="text/javascript">
        function FuncDelete() {
            swal({
                title: 'Delete Success',
                text: 'Role Has been Delete',
                timer: '2000',
                type: 'success',
                showConfirmButton: false,
                html: true,
            },
                function redirect() {
                    window.location.href = 'ManageRoles.aspx';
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
            <h1 class="page-header text-overflow" style="color: white;">Manage Roles</h1>
        </div>
        <ol class="breadcrumb">
            <li class="breadcrumb-item"><a href="javascript:void(0)">User Management</a></li>
            <li class="breadcrumb-item active"><a>Manage Roles</a></li>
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

    </div>

    <div class="container-fluid">
        <div class="row">
            <div class="col-md-12 col-sm-12 ">
                <div class="card custom-card-body">
                    <div class="card-body">
                        <div class="row">
                            <div class='col-sm-12'>
                                <fieldset class="scheduler-border">
                                    <legend class="scheduler-border">User Access Role</legend>
                                    <div class="control-group">
                                        <div class="row">
                                            <div class='col-sm-3'>
                                                NIK
											<div class="input-group">
                                                <input runat="server" id="txtNIK" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="NIK" required="required" disabled>
                                                <div class="input-group-append">
                                                    <button type="button" class="btn buttonColor" onclick="<%=btnUser.ClientID %>.click()">
                                                        <i class="fa fa-plus-circle"></i>Add</button>
                                                    <asp:Button runat="server" Style="display: none;" ID="btnUser" OnClick="btnUser_Click"></asp:Button>
                                                </div>
                                            </div>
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
                                                Section
											<div class="form-group">
                                                <div class='input-group'>
                                                    <input runat="server" id="txtSection" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Section" required="required" disabled>
                                                </div>
                                            </div>
                                            </div>
                                            <div class='col-sm-3'>
                                                Divison
											<div class="form-group">
                                                <div class='input-group'>
                                                    <input runat="server" id="txtDivision" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Division" required="required" disabled>
                                                </div>
                                            </div>
                                            </div>
                                            <div class='col-sm-3'>
                                                Level Access
											<div class="form-group">
                                                <div class='input-group'>
                                                    <asp:DropDownList ID="ddlLevelAccess" class="form-control custom-select mr-sm-2" AppendDataBoundItems="true"
                                                        runat="server" OnSelectedIndexChanged="ddlLevelAccess_SelectedIndexChanged">
                                                        <asp:ListItem Enabled="true" Text="Select Level" Value="0"></asp:ListItem>
                                                        <asp:ListItem Text="SUPER ADMIN" Value="1"></asp:ListItem>
                                                        <asp:ListItem Text="ADMIN" Value="2"></asp:ListItem>
                                                        <asp:ListItem Text="USER" Value="3"></asp:ListItem>
                                                    </asp:DropDownList>

                                                </div>
                                            </div>
                                            </div>
                                            <div class='col-sm-9'>
                                                User Access Role 
											<div class="form-group">
                                                <div class='input-group'>
                                                    <%--<div class="form-check mb-3">
														<label><asp:CheckBox runat="server" ID="ckAdmin"/>Administrator</label>
													</div>
													<div class="form-check mb-3">
														<label><asp:CheckBox runat="server" ID="ckUserNormal"/>User Normal</label>
													</div>--%>
                                                    <div class="form-check mb-3">
                                                        <label>
                                                            <asp:CheckBox runat="server" ID="ckUserYunas" />User Approval Yunas</label>
                                                    </div>
                                                    <div class="form-check mb-3">
                                                        <label>
                                                            <asp:CheckBox runat="server" ID="ckUserReqDevSystem" />User Request On System</label>
                                                    </div>
                                                </div>
                                            </div>
                                            </div>
                                            <div class='col-sm-3' id="divBtnSave" runat="server" visible="true">
                                                &nbsp;
										<div class="form-group">
                                            <div class='input-group'>
                                                <button type="button" onclick="<%=btnSubmit.ClientID %>.click()" class="btn mb-1 buttonColor">
                                                    Save
												<span class="btn-icon-right"><i class="fa fa-save"></i></span>
                                                </button>
                                                <asp:Button runat="server" Style="display: none;" ID="btnSubmit" OnClick="btnSubmit_Click"></asp:Button>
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
            </div>
        </div>
    </div>

    <!-- Roles modal -->
    <div class="modal fade bs-example-modal-lg" id="mdlEmployees" tabindex="-1" role="dialog" aria-hidden="true">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">

                <div class="modal-header">
                    <h4 class="modal-title" id="myModalLabel1">List of User Access Role</h4>
                    <button type="button" class="close" data-dismiss="modal">
                        <span aria-hidden="true">×</span>
                    </button>
                </div>
                <div class="modal-body">
                    <div class="row">
                        <div class="table-responsive">
                            <asp:GridView ID="TableEmployees" runat="server" CssClass="table table-striped table-bordered zero-configuration table-hover" AutoGenerateColumns="False" Style="width: 100%"
                                ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowDataBound="TableEmployees_RowDataBound" OnRowCommand="TableEmployees_RowCommand" OnSelectedIndexChanged="TableEmployees_SelectedIndexChanged">
                                <HeaderStyle BackColor="#06183d" ForeColor="White" />
                                <Columns>
                                    <asp:CommandField ShowSelectButton="True" ButtonType="Image" SelectImageUrl="~/images/adddoc.png" SelectText="Edit" ControlStyle-ForeColor="Blue" />
                                    <asp:BoundField DataField="kode_karyawan" HeaderText="Code" />
                                    <asp:BoundField DataField="fullname" HeaderText="Fullname" />
                                    <asp:BoundField DataField="nik" HeaderText="NIK" />
                                    <asp:BoundField DataField="tittle" HeaderText="Tittle" />
                                    <asp:BoundField DataField="division" HeaderText="Division" />
                                    <asp:BoundField DataField="section" HeaderText="Section" />
                                    <asp:BoundField DataField="nama_branch" HeaderText="Branch" />
                                    <asp:BoundField DataField="status" HeaderText="Status" />
                                    <asp:BoundField DataField="email_karyawan" HeaderText="Email" />
                                    <asp:BoundField DataField="level_user" HeaderText="Level User" />
                                    <asp:BoundField DataField="user_approval_yunas" HeaderText="User Approval Yunas" />
                                    <asp:BoundField DataField="user_request_system" HeaderText="User Request System" />

                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-dismiss="modal">Close</button>

                </div>

            </div>
        </div>
    </div>

</asp:Content>
