<%@ Page Title="" Language="C#" MasterPageFile="~/Layout.Master" AutoEventWireup="true" CodeBehind="RequestAccess.aspx.cs" Inherits="IT_ADMIN.RequestAccess" Async="true" %>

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

                .dataTables_filter input {
        border: 3px solid darkblue !important;
        background-color: #f0f8ff !important;
        padding: 6px 10px !important;
        font-weight: bold !important;
        height:20px;
    }
        
    /* Tambahan efek saat fokus */
    .dataTables_filter input:focus {
        outline: none;
        border-color: midnightblue !important; /* biru terang */
        box-shadow: 0 0 5px rgba(0,123,255,0.5);
    }

    </style>
    <link href="vendors/sweetalert.css" rel="stylesheet" />
    <script type="text/javascript">
        function FuncUpdate() {
            swal({
                title: 'Update Success',
                text: 'Request Form Successfully Updated',
                timer: '2000',
                type: 'success',
                showConfirmButton: false,
                html: true,
            },
                function redirect() {
                    window.location.href = 'RequestAccess.aspx';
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
                    window.location.href = 'RequestAccess.aspx';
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
                    window.location.href = 'RequestAccess.aspx';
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
        function CheckOwnerSuperior() {
            swal('Save Failed!', 'Please select Superior or System Owner first', 'error');
        }
    </script>
    <script type="text/javascript">
        function CheckTypeOfAccess() {
            swal('Save Failed!', 'Please select Type of Access first', 'error');
        }
    </script>
    <script type="text/javascript">
        function CheckSameApprovalAndRequester() {
            swal('Save Failed!', 'Requester and Superior cannot be the same', 'error');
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
        function safeInput() {
            var txt = document.getElementById('<%=txtNote.ClientID%>');

            if (!txt) return;

            txt.value = txt.value.replace(/[<>]/g, "");

            txt.value = txt.value.trim();

            txt.value = txt.value.replace(/\s+/g, " ");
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
            <h1 class="page-header text-overflow" style="color: white;">Request Access</h1>
        </div>
        <ol class="breadcrumb">
            <li class="breadcrumb-item"><a href="javascript:void(0)">Request Form</a></li>
            <li class="breadcrumb-item active"><a>Request Access</a></li>
        </ol>
    </div>


    <div hidden="hidden">
        <asp:HiddenField ID="lblNamaBranch" runat="server" />
        <asp:HiddenField ID="hlbID" runat="server" />
        <asp:HiddenField ID="hlbnikrequester" runat="server" />
        <asp:HiddenField ID="hlbnikapprover" runat="server" />
        <asp:HiddenField ID="hlbnikitsupport" runat="server" />
        <asp:HiddenField ID="hlbnikappyunas" runat="server" />
        <asp:HiddenField ID="hlbemailapprover" runat="server" />
        <asp:HiddenField ID="hlbemailrequester" runat="server" />
        <asp:HiddenField ID="hlbemailsupport" runat="server" />
        <asp:HiddenField ID="hlbStatusItem" runat="server" />
        <asp:HiddenField ID="hlbTotalCheckList" runat="server" />
        <asp:HiddenField ID="hlbTittle" runat="server" />
        <asp:HiddenField ID="hlbRequester" runat="server" />
        <asp:HiddenField ID="hlbTicketNo" runat="server" />
        <asp:HiddenField ID="hlbSuperior" runat="server" />
        <asp:HiddenField ID="hlbFillingDate" runat="server" />
        <asp:HiddenField ID="hlbSystemOwner" runat="server" />
        <asp:HiddenField ID="hlbNote" runat="server" />
        <asp:HiddenField ID="hlbemailitsupport" runat="server" />
        <asp:HiddenField ID="txtTicketNo" runat="server" />
        <asp:HiddenField ID="txtDivision" runat="server" />
        <%--<asp:HiddenField ID="EmailRequester" runat="server" />--%>
    </div>
    <div hidden="hidden">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <rsweb:ReportViewer ID="ViewRequestAccess" runat="server" Width="100%" Height="100%">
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
                                    <legend class="scheduler-border">Input Request Access Form</legend>
                                    <div class="control-group">
                                        <div class="row">
                                            <div class='col-sm-3'>
                                                Date of Filing
											<div class="form-group">
                                                <div class='input-group'>
                                                    <%--<input type="text" id="" data-validate-length-range="5,15" runat="server" class="form-control input-rounded datepicker1" placeholder="Date of Filing" >--%>
                                                    <input runat="server" id="txtFilingDate" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Request Date" required="required" disabled>
                                                </div>
                                            </div>
                                            </div>
                                            <div class='col-sm-9'></div>
                                       <%--  <div class='col-sm-3'>
                                                Ticket No.
											<div class="form-group">
                                                <div class='input-group'>
                                                    <input runat="server" id="txtTicketNo" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Ticket No." required="required" disabled>
                                                </div>
                                            </div>
                                            </div>--%>
                                            <div class='col-sm-9'></div>
                                            <div class='col-sm-12'>
                                                Type of Access 
											<div class="form-group">
                                                <div class='input-group'>
                                                    <div class="form-check mb-3">
                                                        <asp:CheckBoxList ID="chkYunas" runat="server" OnSelectedIndexChanged="chkYunas_SelectedIndexChanged"
                                                            AutoPostBack="true">
                                                            <asp:ListItem Text="YUNAS" Value="1"></asp:ListItem>
                                                        </asp:CheckBoxList>
                                                    </div>
                                                    <div class="form-check mb-3">
                                                        <label>
                                                            <asp:CheckBox runat="server" ID="ckEmail" />EMAIL</label>
                                                    </div>
                                                    <div class="form-check mb-3">
                                                        <label>
                                                            <asp:CheckBox runat="server" ID="ckFFIS" />FFIS</label>
                                                    </div>
                                                    <div class="form-check mb-3">
                                                        <label>
                                                            <asp:CheckBox runat="server" ID="ckNetworkAccess" />NETWORK ACCESS</label>
                                                    </div>
                                                </div>
                                            </div>
                                            </div>
                                            <div class='col-sm-3'>
                                                Type of Request
											<div class="form-group">
                                                <div class='input-group'>
<%--                                                    <asp:DropDownList ID="ddlRequestType" class="form-control custom-select mr-sm-2" AppendDataBoundItems="true"
                                                        runat="server" OnSelectedIndexChanged="ddlRequestType_SelectedIndexChanged" AutoPostBack="true">--%>
                                                        <asp:DropDownList 
                                                            ID="ddlRequestType"
                                                            class="form-control custom-select mr-sm-2"
                                                            runat="server"
                                                            AutoPostBack="true"
                                                            OnSelectedIndexChanged="ddlRequestType_SelectedIndexChanged"
                                                            onchange="safeInput()">

                                                        <asp:ListItem Enabled="true" Text="Select Tipe" Value="-1"></asp:ListItem>
                                                        <asp:ListItem Text="CREATE" Value="1"></asp:ListItem>
                                                        <asp:ListItem Text="DELETE" Value="2"></asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                            </div>
                                            <div class='col-sm-3'>
                                                Level User Segmentation
											<div class="form-group">
                                                <div class='input-group'>
                                                    <asp:DropDownList ID="ddlLevelUser" class="form-control custom-select mr-sm-2" AppendDataBoundItems="true"
                                                        runat="server" OnSelectedIndexChanged="ddlLevelUser_SelectedIndexChanged">
                                                        <asp:ListItem Enabled="true" Text="Select Level" Value="-1"></asp:ListItem>
                                                        <asp:ListItem Text="Super User" Value="1"></asp:ListItem>
                                                        <asp:ListItem Text="Normal User" Value="2"></asp:ListItem>
                                                        <%--<asp:ListItem Text="Trainee User" Value="3"></asp:ListItem>--%>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                            </div>
                                            <div class='col-sm-3'>
                                                Phase Usage
											<div class="form-group">
                                                <div class='input-group'>
                                                    <asp:DropDownList ID="ddlPhase" class="form-control custom-select mr-sm-2" AppendDataBoundItems="true"
                                                        runat="server" OnSelectedIndexChanged="ddlPhase_SelectedIndexChanged">
                                                        <asp:ListItem Enabled="true" Text="Select Phase" Value="-1"></asp:ListItem>
                                                        <asp:ListItem Text="Development" Value="1"></asp:ListItem>
                                                        <asp:ListItem Text="Production" Value="2"></asp:ListItem>
                                                        <asp:ListItem Text="Training" Value="3"></asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                            </div>
                                            <div class='col-sm-3'></div>
                                            <div class='col-sm-12'>
                                                <div class="form-group">
                                                    <div class='input-group'>
                                                        <asp:Label ID="lblGuidanceCreate" runat="server" ForeColor="Red" Visible="false">
                                                            <div class="alert alert-elevate alert-light alert-bold" role="alert" style="border: 2px solid #ffb822; box-shadow: 0 0 0 rgba(204,169,44, 0.4); animation: pulse 1s infinite;">
                                                                <div class="alert-text kt-font-bolder" style="color: red;">
                                                                    <strong>Create Note :</strong> 
                                                                    <br />
                                                                    1.Create Email : Ketikkan NIK & Nama Karyawan yang akan dibuatkan Email baru.
                                                                    <br />
                                                                    2.Create Email : Ketikkan nama email group sesuai divisi.
                                                                    <br />
                                                                    3.Create FFIS : Ketikkan NIK & Nama Karyawan yang akan dibuatkan akun FFIS & Access Role nya.
                                                                    <br />
                                                                    4.Create Yunas : Ketikkan NIK & Nama Karyawan yang akan dibuatkan akun Yunas & Access Role nya.
                                                                    <br />
                                                                    5.Create Network access : Ketikkan nama akses share folder sesuai divisi.
                                                                </div>
                                                            </div>
                                                        </asp:Label>
                                                        <asp:Label ID="lblGuidanceDelete" runat="server" ForeColor="Red" Visible="false">
                                                            <div class="alert alert-elevate alert-light alert-bold" role="alert" style="border: 2px solid #ffb822 ;box-shadow: 0 0 0 rgba(204,169,44, 0.4); animation: pulse 1s infinite;">
                                                                <div class="alert-text kt-font-bolder" style="color: red;">
                                                                    <strong>Delete Note :</strong>
                                                                    <br />
                                                                    1.Delete Email : Ketikkan alamat email auto forward serta periode auto forward.
                                                                    <br />
                                                                    Cantumkan tanggal penghapusan akun email dan apakah data email perlu dibackup atau tidak.
                                                                    <br />
                                                                    2.Delete FFIS : Ketikkan user account FFIS yang akan di hapus.
                                                                    <br />
                                                                    3.Delete Yunas : Ketikkan Account ID Yunas yang akan di hapus.
                                                                </div>
                                                            </div>
                                                        </asp:Label>
                                                    </div>
                                                </div>
                                            </div>
                                            <%--<div class='col-sm-12' id="divDeclaration" runat="server" visible="false">
											Declaration
											<div class="form-group">
												<div class='input-group'>
													<input runat="server" id="txtDeclaration" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Declaration" required="required" disabled >
												</div>
											</div>
										</div>--%>
                                            <div class='col-sm-9'>
                                                Note
											<div class="form-group">
                                                <div class='input-group'>
                                                    <textarea class="form-control h-150px" rows="5" id="txtNote" runat="server"></textarea>
                                                </div>
                                            </div>
                                            </div>
                                            <div class='col-sm-3'></div>
                                            <div class='col-sm-3'>
                                                Superior
											<div class="input-group">
                                                <input runat="server" id="txtSuperior" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Superior" required="required" disabled>

                                                <div class="input-group-append">
<%--                                                    <button type="button" class="btn buttonColor" onclick="<%=btnsuperior.ClientID %>.click()">
                                                        <i class="fa fa-plus-circle"></i>Add</button>--%>
                                                    <button type="button" class="btn buttonColor"
                                                        onclick="safeInput(); <%=btnsuperior.ClientID %>.click();">
                                                        <i class="fa fa-plus-circle"></i>Add
                                                    </button>
                                                    <asp:Button runat="server" Style="display: none;" ID="btnsuperior" OnClick="btnsuperior_Click"></asp:Button>
                                                </div>
                                            </div>
                                            </div>
                                            <div class='col-sm-3'>
                                                System Owner
											<div class="input-group">

                                                <input runat="server" id="txtSystemOwner" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="System Owner" required="required" disabled>
                                                <div class="input-group-append">
                                                <%--<button type="button" class="btn buttonColor" onclick="<%=btnSystemOwner.ClientID %>.click()"> 
                                                    <i class="fa fa-plus-circle"></i>Add</button>--%>
                                                    <button type="button" class="btn buttonColor"
                                                        onclick="safeInput(); <%=btnSystemOwner.ClientID %>.click();">
                                                        <i class="fa fa-plus-circle"></i>Add
                                                    </button>
                                                    <asp:Button runat="server" Style="display: none;" ID="btnSystemOwner" OnClick="btnSystemOwner_Click"></asp:Button>
                                                </div>
                                            </div>
                                            </div>
                                            <div class='col-sm-3' visible="false" id="yunasapp" runat="server">
                                                Yunas Approval
											<div class="input-group">

                                                <input runat="server" id="txtApproverYunas" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Yunas Approval" required="required" disabled>
                                                <div class="input-group-append">
                                                    <button type="button" class="btn buttonColor" onclick="<%=btnYunasApprover.ClientID %>.click()">
                                                        <i class="fa fa-plus-circle"></i>Add</button>
                                                    <asp:Button runat="server" Style="display: none;" ID="btnYunasApprover" OnClick="btnYunasApprover_Click"></asp:Button>
                                                </div>
                                            </div>
                                            </div>
                                            <div class='col-sm-6'></div>
                                            <div class='col-sm-12'>
                                                <br />
                                            </div>
                                            <div class='col-sm-3'>
                                                Request by
											<div class="form-group">
                                                <div class='input-group'>
                                                    <input runat="server" id="txtRequester" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Request By" required="required" disabled>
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
                                                Email
											<div class="form-group">
                                                <div class='input-group'>
                                                    <input runat="server" id="txtEmail" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Email" required="required" disabled>
                                                </div>
                                            </div>
                                            </div>
                                            <div class='col-sm-3'></div>
                                            <div class='col-sm-3'>
                                                &nbsp;
											<div class="form-group">
                                                <div class='input-group'>
                                                    <button type="button" class="btn buttonColor"
                                                        onclick="safeInput(); <%=btnSave.ClientID %>.click();">
                                                       Save  <i class="fa fa-save"></i> 
                                                    </button>
<%--                                                    <button type="button" onclick="<%=btnSave.ClientID %>.click()" class="btn mb-1 buttonColor">
                                                        Save
													<span class="btn-icon-right"><i class="fa fa-save"></i></span>
                                                    </button>--%>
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
                                        <asp:GridView ID="TableUserRequestAcces" runat="server" CssClass="table table-striped table-bordered zero-configuration table-hover text-nowrap" AutoGenerateColumns="False" Style="width: 100%"
                                            ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowDataBound="TableUserRequestAcces_RowDataBound" OnRowCommand="TableUserRequestAcces_RowCommand" OnSelectedIndexChanged="TableUserRequestAcces_SelectedIndexChanged">
                                            <HeaderStyle BackColor="#06183d" ForeColor="White" />
                                            <Columns>
                                                <asp:TemplateField HeaderText="Action">
                                                    <ItemTemplate>
                                                        <asp:LinkButton runat="server" ID="btnCancel" CommandName="Batal" CommandArgument="<%# Container.DataItemIndex %>" CssClass="btn buttonColorGridview" OnClick="btnCancel_Click" OnClientClick="ShowLoading()" ToolTip="Cancel"><i class="fa fa-remove"></i> Cancel Form</asp:LinkButton>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="ticket_no" HeaderText="Ticket No." />
                                                <asp:BoundField DataField="RequestBy" HeaderText="Request by" />
                                                <asp:BoundField DataField="Superior" HeaderText="Superior" />
                                                <asp:BoundField DataField="SystemOwner" HeaderText="System Owner" />
                                                <asp:BoundField DataField="ApproverYunas" HeaderText="Yunas Approval" />
                                                <asp:BoundField DataField="filing_date" HeaderText="Date of Filing" />
                                                <asp:BoundField DataField="request_type" HeaderText="Type of Request" />
                                                <asp:BoundField DataField="level_user" HeaderText="Level User" />
                                                <asp:BoundField DataField="phase_usage" HeaderText="Phase Usage" />
                                                <asp:BoundField DataField="note" HeaderText="Request Note" />
                                                <asp:BoundField DataField="YUNAS" HeaderText="YUNAS" />
                                                <asp:BoundField DataField="EMAIL" HeaderText="EMAIL" />
                                                <asp:BoundField DataField="FFIS" HeaderText="FFIS" />
                                                <asp:BoundField DataField="NETWORK ACCESS" HeaderText="NETWORK ACCESS" />
                                                <asp:BoundField DataField="status_request" HeaderText="Request Status" />
                                                <asp:BoundField DataField="status_approve" HeaderText="Approval Status" />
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

    <!-- Approver modal -->
    <div class="modal fade bs-example-modal-lg" id="mdlApprover" tabindex="-1" role="dialog" aria-hidden="true">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">

                <div class="modal-header">
                    <h4 class="modal-title" id="myModalLabel1">List Approver</h4>
                    <button type="button" class="close" data-dismiss="modal">
                        <span aria-hidden="true">×</span>
                    </button>
                </div>
                <div class="modal-body">
                    <div class="x_content">
                        <div class="row">
                            <div class="col-sm-12">
                                <div class="card-box table-responsive">


                                    <asp:GridView ID="TableApprover" runat="server" CssClass="table table-striped table-bordered zero-configuration table-hover text-nowrap" AutoGenerateColumns="False" Style="width: 100%"
                                        ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowDataBound="TableApprover_RowDataBound" OnRowCommand="TableApprover_RowCommand"
                                        OnSelectedIndexChanged="TableApprover_SelectedIndexChanged">
                                        <HeaderStyle BackColor="#06183d" ForeColor="White" />
                                        <Columns>
                                            <asp:CommandField ShowSelectButton="True" ButtonType="Image" SelectImageUrl="~/images/adddoc.png" SelectText="Select" ControlStyle-ForeColor="Blue" />
                                            <asp:BoundField DataField="kode_karyawan" HeaderText="Code" />
                                            <asp:BoundField DataField="fullname" HeaderText="Fullname" />
                                            <asp:BoundField DataField="nik" HeaderText="NIK" />
                                            <asp:BoundField DataField="tittle" HeaderText="Tittle" />
                                            <asp:BoundField DataField="division" HeaderText="Division" />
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
    <div class="modal fade bs-example-modal-lg" id="mdlITSupport" tabindex="-1" role="dialog" aria-hidden="true">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">

                <div class="modal-header">
                    <h4 class="modal-title" id="myModalLabel3">List IT Support</h4>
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

    <!-- YunasApp modal -->
    <div class="modal fade bs-example-modal-lg" id="mdlYunasApp" tabindex="-1" role="dialog" aria-hidden="true">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">

                <div class="modal-header">
                    <h4 class="modal-title" id="myModalLabel5">List Yunas Approver</h4>
                    <button type="button" class="close" data-dismiss="modal">
                        <span aria-hidden="true">×</span>
                    </button>
                </div>
                <div class="modal-body">
                    <div class="x_content">
                        <div class="row">
                            <div class="col-sm-12">
                                <div class="card-box table-responsive">


                                    <asp:GridView ID="TableYunasApprover" runat="server" CssClass="table table-striped table-bordered zero-configuration text-nowrap" AutoGenerateColumns="False" Style="width: 100%"
                                        ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowDataBound="TableYunasApprover_RowDataBound" OnRowCommand="TableYunasApprover_RowCommand"
                                        OnSelectedIndexChanged="TableYunasApprover_SelectedIndexChanged">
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
