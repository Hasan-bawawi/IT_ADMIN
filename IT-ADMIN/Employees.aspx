<%@ Page Title="" Language="C#" MasterPageFile="~/Layout.Master" AutoEventWireup="true" CodeBehind="Employees.aspx.cs" Inherits="IT_ADMIN.Employees" %>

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

             .buttonColordel {
                 background-color: #f52f53;
                 color: white;
             }

                 .buttonColordel:hover {
                     background-color: #e6225a;
                     color: white;
                 }

             .buttonColordelGridview {
                 background-color: #e6225a;
                 color: white;
             }

                 .buttonColordelGridview:hover {
                     background-color: #f52f53;
                     color: white;
                 }

               .action-cell {            
                 display: flex;
                 justify-content: center;   
                 align-items: center;       
                 height: 100%;
            }

            .orange-dropdown {
                background-color: #ff6d10 !important;
                color: white !important;
                border: 1px solid #e25b0f !important;
                border-radius:6px !important;
             }

            /* Hover & selected option background color */
            .select2-container--default .select2-results__option--highlighted[aria-selected] {
                background-color: #06183d !important;
                color: white;
            }

            /* Optional: active selection in dropdown */
            .select2-container--default .select2-results__option[aria-selected="true"] {
                background-color: #06183d !important;
                color: white;
            }

    </style>
    <link href="vendors/sweetalert.css" rel="stylesheet" />
    <script type="text/javascript">
        function FuncUpdate() {
            swal({
                title: 'Update Success',
                text: 'Employee Data Successfully Updated',
                timer: '2000',
                type: 'success',
                showConfirmButton: false,
                html: true,
            },
                function redirect() {
                    window.location.href = 'Employees.aspx';
                }
            );
        }
    </script>
    <script type="text/javascript">
        function FuncSave() {
            swal({
                title: 'Save Success',
                text: 'Employee Data Successfully Submit',
                timer: '2000',
                type: 'success',
                showConfirmButton: false,
                html: true,
            },
                function redirect() {
                    window.location.href = 'Employees.aspx';
                }
            );
        }
    </script>
    <script type="text/javascript">
        function FuncDelete() {
            swal({
                title: 'Delete Success',
                text: 'Employee Data Has been Delete',
                timer: '2000',
                type: 'success',
                showConfirmButton: false,
                html: true,
            },
                function redirect() {
                    window.location.href = 'Employees.aspx';
                }
            );
        }
    </script>
    <script type="text/javascript">
        function DuplicateDataLegalName() {
            swal({
                type: 'error',
                title: 'Save Failed',
                text: 'Legal name already exist!',
                showConfirmButton: true
            },
                function redirect() {
                    window.location.href = 'Employees.aspx';
                }
            );
        }
    </script>

    <script type="text/javascript">
        function CheckTittle() {
            swal('Save Failed!', 'Please select Title, and try again', 'error');
        }
        function CheckEmployee() {
            swal('Save Failed!', 'Nik doesnt found or non active', 'error');
        }
    </script>  
    <script type="text/javascript">
        function CheckDivision() {
            swal('Save Failed!', 'Please select Division, and try again', 'error');
        }
    </script>
    <script type="text/javascript">
        function CheckSection() {
            swal('Save Failed!', 'Please select Section, and try again', 'error');
        }
    </script>
    <script type="text/javascript">
        function CheckBranch() {
            swal('Save Failed!', 'Please select Branch, and try again', 'error');
        }
    </script>
     <script type="text/javascript">
            function Checkemployees(msg) {
                swal('Save Failed!', msg, 'error');
            }
        </script>
    <script type="text/javascript">
        function CheckStatus() {
            swal('Save Failed!', 'Please select Status, and try again', 'error');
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
    <script type="text/javascript">

        function handleClientClick(action) {

            debugger

            var nik = document.getElementById("<%= txtNIK.ClientID %>");
             var email = document.getElementById("<%= txtEmail.ClientID %>");

            if (!nik || !email ) return;

             var trimnik = nik.value.trim();
             var trimemail = email.value.trim();

             var isValid = true; // flag

             // ===== NIK =====
            if (trimnik === "") {
                nik.style.setProperty("border", "3px solid red", "important");
                 isValid = false;
             } else {
                nik.style.setProperty("border", "", "important");
             }

            // ===== EMAIL  =====
            if (trimemail === "") {
                email.style.setProperty("border", "3px solid red", "important");
                 isValid = false;
             } else {
                email.style.setProperty("border", "", "important");
             }

             // Kalau ada yg salah → fokus ke yg pertama kosong
             if (!isValid) {
                 if (trimnik === "") nik.focus();
                 else if (trimemail === "") email.focus();
                 return;
             }

            if (action == "save") {
                document.getElementById("<%= btnSave.ClientID %>").click();

            } else {
                document.getElementById("<%= btnUpdate.ClientID %>").click();

            }
             // Semua valid → lanjut submit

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
            <h1 class="page-header text-overflow" style="color: white;">Employees</h1>
        </div>
        <ol class="breadcrumb">
            <li class="breadcrumb-item"><a href="javascript:void(0)">User Management</a></li>
            <li class="breadcrumb-item active"><a>Employees</a></li>
        </ol>
    </div>

    <div hidden="hidden">
        <asp:Label ID="lblNamaBranch" runat="server" Text=""></asp:Label>
    </div>

    <asp:HiddenField ID="hlbID" runat="server" />
    <asp:HiddenField ID="hlbemployeeHRISID" runat="server" />
    <asp:HiddenField ID="menu" runat="server" />
    <asp:HiddenField ID="ddlStatus" runat="server" />
    <asp:HiddenField ID="txtnikbfr" runat="server" />

    <div class="container-fluid">
        <div class="row">
            <div class="col-md-12 col-sm-12">
                <div class="card custom-card-body">
                    <div class="card-body">
                        <div class="row">
                            <div class='col-sm-12'>
                                <fieldset class="scheduler-border" runat="server" ID="Fldemployee">
                                   <%--<legend class="scheduler-border">Add New Employee</legend>--%>
                                   <%-- <button type="button" onclick="<%=btnNew.ClientID %>.click()" class="btn mb-1 buttonColor">
                                        Add New
								   <span class="btn-icon-right"><i class="fa fa-plus-circle"></i></span>
                                    </button>
                                    <asp:Button runat="server" Style="display: none;" ID="btnNew" OnClick="btnNew_Click"></asp:Button>--%>
                                    <div class="control-group">
                                        <div class="row">
<%--                                            <div class='col-sm-3'>
                                                NIK
											<div class="form-group ml-2">
                                                <div class='input-group'>
                                                    <input runat="server" id="txtNIK" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="NIK" required="required">
                                                </div>
                                            </div>
                                             <button type="button" onclick="<%=btnSave.ClientID %>.click()" class="btn mb-1 buttonColor">        
											 <span class="btn-icon-right"><i class="fa fa-search"></i></span>
                                             </button>
                                            </div>--%>
                                            <div class='col-sm-3'>
                                                   NIK 
                                                <div class="form-group ml-2">
                                                    <div class="input-group">
                                                        <input runat="server" id="txtNIK" 
                                                               data-validate-length-range="5,15" 
                                                               type="text" 
                                                               class="form-control input-rounded" 
                                                               placeholder="NIK">

                                                        <div class="input-group-append">
                                                            <button type="button" 
                                                                    onclick="<%=btnSearch.ClientID %>.click()" 
                                                                    class="btn buttonColor">
                                                                <i class="fa fa-search"></i>
                                                            </button>
                                                            <asp:Button runat="server" ID="btnSearch" Style="display:none;" OnClick="btnSearch_Click"></asp:Button> 
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>

                                            <div class='col-sm-3'>
                                                Fullname
											<div class="form-group">
                                                <div class='input-group'>
                                                    <input runat="server" id="txtFullname" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Fullname" required="required">
                                                     <%-- required="required"--%>
                                                </div>
                                            </div>
                                            </div>
                                            <div class='col-sm-3'>
                                                Tittle
											<div class="form-group">
                                                <div class='input-group'>
<%--                                                    <asp:DropDownList ID="ddlTitle" class="selectpicker form-control" data-show-subtext="true" data-live-search="true" AppendDataBoundItems="true"
                                                        runat="server" OnSelectedIndexChanged="ddlTitle_SelectedIndexChanged">
                                                        <asp:ListItem Enabled="true" Text="Select Title" Value="-1"></asp:ListItem>
                                                        <asp:ListItem Text="STAFF" Value="1"></asp:ListItem>
                                                        <asp:ListItem Text="ASS. SUPERVISOR" Value="2"></asp:ListItem>
                                                        <asp:ListItem Text="SUPERVISOR" Value="3"></asp:ListItem>
                                                        <asp:ListItem Text="SENIOR SUPERVISOR" Value="4"></asp:ListItem>
                                                        <asp:ListItem Text="ASS. MANAGER" Value="5"></asp:ListItem>
                                                        <asp:ListItem Text="MANAGER" Value="6"></asp:ListItem>
                                                        <asp:ListItem Text="SENIOR MANAGER" Value="7"></asp:ListItem>
                                                        <asp:ListItem Text="ASS. GENERAL MANAGER" Value="8"></asp:ListItem>
                                                        <asp:ListItem Text="GENERAL MANAGER" Value="9"></asp:ListItem>
                                                        <asp:ListItem Text="SENIOR GENERAL MANAGER" Value="10"></asp:ListItem>
                                                        <asp:ListItem Text="MARKETING ADVISOR" Value="11"></asp:ListItem>
                                                    </asp:DropDownList>--%>
                                                <input runat="server" id="ddlTitle" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Tittle" required="required">
                                                </div>
                                            </div>
                                            </div>
                                            <div class='col-sm-3'>
                                                Division
											<div class="form-group">
                                                <div class='input-group'>
<%--                                                    <asp:DropDownList ID="ddlDiv" class="selectpicker form-control" data-show-subtext="true" data-live-search="true" AppendDataBoundItems="true"
                                                        runat="server" OnSelectedIndexChanged="ddlDiv_SelectedIndexChanged">
                                                        <asp:ListItem Enabled="true" Text="Select Division" Value="-1"></asp:ListItem>
                                                        <asp:ListItem Text="ADMIN" Value="1"></asp:ListItem>
                                                        <asp:ListItem Text="AFF" Value="2"></asp:ListItem>
                                                        <asp:ListItem Text="BOD" Value="3"></asp:ListItem>
                                                        <asp:ListItem Text="FIN-ACC" Value="4"></asp:ListItem>
                                                        <asp:ListItem Text="IFF" Value="5"></asp:ListItem>
                                                        <asp:ListItem Text="IFF SALES-BD" Value="6"></asp:ListItem>
                                                        <asp:ListItem Text="LOG" Value="7"></asp:ListItem>
                                                        <asp:ListItem Text="LOG-DT" Value="8"></asp:ListItem>
                                                        <asp:ListItem Text="OFF" Value="9"></asp:ListItem>
                                                        <asp:ListItem Text="SUB-SRG" Value="10"></asp:ListItem>
                                                    </asp:DropDownList>--%>
                                              <input runat="server" id="ddlDiv" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Division" required="required">
                                                </div>
                                            </div>
                                            </div>
                                            <div class='col-sm-3'>
                                                Section
											<div class="form-group">
                                                <div class='input-group'>
 <%--                                                   <asp:DropDownList ID="ddlSection" class="selectpicker form-control" data-show-subtext="true" data-live-search="true" AppendDataBoundItems="true"
                                                        runat="server" OnSelectedIndexChanged="ddlSection_SelectedIndexChanged">
                                                        <asp:ListItem Enabled="true" Text="Select Section" Value="-1"></asp:ListItem>
                                                        <asp:ListItem Text="ACCOUNTING" Value="1"></asp:ListItem>
                                                        <asp:ListItem Text="AFF EXPORT" Value="2"></asp:ListItem>
                                                        <asp:ListItem Text="AFF IMPORT" Value="3"></asp:ListItem>
                                                        <asp:ListItem Text="BOD" Value="4"></asp:ListItem>
                                                        <asp:ListItem Text="DT" Value="5"></asp:ListItem>
                                                        <asp:ListItem Text="FINANCE" Value="6"></asp:ListItem>
                                                        <asp:ListItem Text="GA" Value="7"></asp:ListItem>
                                                        <asp:ListItem Text="HR" Value="8"></asp:ListItem>
                                                        <asp:ListItem Text="IFF BD" Value="9"></asp:ListItem>
                                                        <asp:ListItem Text="IFF PCT" Value="10"></asp:ListItem>
                                                        <asp:ListItem Text="IFF PM" Value="11"></asp:ListItem>
                                                        <asp:ListItem Text="IFF SALES" Value="12"></asp:ListItem>
                                                        <asp:ListItem Text="IFF SALES OFF PRODUCT" Value="13"></asp:ListItem>
                                                        <asp:ListItem Text="IFF SALES OUTDOOR" Value="14"></asp:ListItem>
                                                        <asp:ListItem Text="IT" Value="15"></asp:ListItem>
                                                        <asp:ListItem Text="LOG-DT ADMIN" Value="16"></asp:ListItem>
                                                        <asp:ListItem Text="LOG-DT OPERATION" Value="17"></asp:ListItem>
                                                        <asp:ListItem Text="LOG-DT PROCUREMENT" Value="18"></asp:ListItem>
                                                        <asp:ListItem Text="OFF EXPORT" Value="19"></asp:ListItem>
                                                        <asp:ListItem Text="OFF EXPORT PORT OPS" Value="20"></asp:ListItem>
                                                        <asp:ListItem Text="OFF IMPORT" Value="21"></asp:ListItem>
                                                        <asp:ListItem Text="OFF IMPORT PORT OPS" Value="22"></asp:ListItem>
                                                        <asp:ListItem Text="OFF OCM" Value="23"></asp:ListItem>
                                                        <asp:ListItem Text="OFF PM" Value="24"></asp:ListItem>
                                                        <asp:ListItem Text="OFF PROCUREMENT" Value="25"></asp:ListItem>
                                                        <asp:ListItem Text="OFF TRAFFIC" Value="26"></asp:ListItem>
                                                        <asp:ListItem Text="PC" Value="27"></asp:ListItem>
                                                        <asp:ListItem Text="SHEQ" Value="28"></asp:ListItem>
                                                        <asp:ListItem Text="SUB-SRG" Value="29"></asp:ListItem>
                                                    </asp:DropDownList>--%>
                                             <input runat="server" id="ddlSection" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Section" required="required">                                                   
                                                </div>
                                            </div>
                                            </div>
                                            <div class='col-sm-3'>
                                                Branch
											<div class="form-group">
                                                <div class='input-group'>
                                                    <asp:DropDownList ID="ddlBranch" class="form-control select2 orange-dropdown " AppendDataBoundItems="true"
                                                        runat="server" OnSelectedIndexChanged="ddlBranch_SelectedIndexChanged">
                                                        <asp:ListItem Enabled="true" Text="Select Branch" Value="-1"></asp:ListItem>
                                                        <asp:ListItem Text="YLID-JKT" Value="1"></asp:ListItem>
                                                        <asp:ListItem Text="YLID-CGK" Value="2"></asp:ListItem>
                                                        <asp:ListItem Text="YLID-SUB" Value="3"></asp:ListItem>
                                                        <asp:ListItem Text="YLID-SRG" Value="4"></asp:ListItem>
                                                        <asp:ListItem Text="YLID-CBT" Value="5"></asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                            </div>
                                 <%-- <div class='col-sm-3'>
                                                Status
											<div class="form-group">
                                                <div class='input-group'>
                                                    <asp:DropDownList ID="ddlStatus" class="form-control select2 orange-dropdown" AppendDataBoundItems="true"
                                                        runat="server" OnSelectedIndexChanged="ddlStatus_SelectedIndexChanged">
                                                        <asp:ListItem Enabled="true" Text="Select Status" Value="-1"></asp:ListItem>
                                                        <asp:ListItem Text="ACTIVE" Value="1"></asp:ListItem>
                                                        <asp:ListItem Text="NON ACTIVE" Value="2"></asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                            </div>--%>
                                            <div class='col-sm-6 mb-5'>
                                                Email
											<div class="form-group">
                                                <div class='input-group'>
                                                    <input runat="server" id="txtEmail" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Email" disabled>
                                                </div>
                                            </div>
                                            </div>

<%--                                            <div class='col-sm-3' id="divBtnSave" runat="server" visible="false">
                                            <button type="button" onclick="<%=btnSave.ClientID %>.click()" class="btn mb-1 buttonColor">
                                                    Save
											 <span class="btn-icon-right"><i class="fa fa-save"></i></span>
                                                </button>
                                                <asp:Button runat="server" Style="display: none;" ID="btnSave" OnClick="btnSave_Click"></asp:Button>
                                            </div>
                                            <div class='col-sm-3' id="divBtnUpdate" runat="server" visible="false">
                                            <button type="button" onclick="<%=btnUpdate.ClientID %>.click()" class="btn mb-1 buttonColor">
                                                    Update
											<span class="btn-icon-right"><i class="fa fa-refresh"></i></span>
                                                </button>
                                                <asp:Button runat="server" Style="display: none;" ID="btnUpdate" OnClick="btnUpdate_Click"></asp:Button> 

                                            </div>
                                            <div class='col-sm-auto' id="divBtnCancel" runat="server" visible="false">
                                                <button type="button" onclick="<%=btnCancel.ClientID %>.click()" class="btn mb-1 btn-danger">
                                                    <i class="fa fa-close"></i>
                                                </button>
                                                <asp:Button runat="server" Style="display: none;" ID="btnCancel" OnClick="btnCancel_Click"></asp:Button>
                                            </div>--%>
                                            </div>
                                         <div class="row">
                                            <div class='col-sm-auto pr-2' id="divBtnSave" runat="server" visible="false">
                                                <button type="button"   onclick="handleClientClick('save')" class="btn mb-1 ml-3 buttonColor"><%-- onclick="<%=btnSave.ClientID %>.click()"--%>
                                                    Save
                                                    <span class="btn-icon-right"><i class="fa fa-save"></i></span>
                                                </button>
                                                <asp:Button runat="server" Style="display: none;" ID="btnSave" OnClick="btnSave_Click"></asp:Button>
                                            </div>

                                            <div class='col-sm-auto pr-2' id="divBtnUpdate" runat="server" visible="false">
                                                <button type="button"  onclick="handleClientClick('update')" class="btn mb-1 ml-3 buttonColor">  <%--onclick="<%=btnUpdate.ClientID %>.click()"--%>
                                                    Update
                                                    <span class="btn-icon-right"><i class="fa fa-refresh"></i></span>
                                                </button>
                                                <asp:Button runat="server" Style="display: none;" ID="btnUpdate" OnClick="btnUpdate_Click"></asp:Button>
                                            </div>

                                             <div class='col-sm-auto' id="divBtnCancel" runat="server" visible="false">
                                                <button type="button" onclick="<%=btnCancel.ClientID %>.click()" class="btn mb-1  buttonColor">
                                                    Cancel
                                                    <span class="btn-icon-right"><i class="fa fa-close"></i></span>
                                                </button>
                                                <asp:Button runat="server" Style="display: none;" ID="btnCancel" OnClick="btnCancel_Click"></asp:Button>
                                             </div>
                                          </div>

                                    </div>
                                </fieldset>
                               
                            </div>
                            <div class='col-sm-12'>
                                <fieldset class="scheduler-border" runat="server" ID="fldlistemployees">
                                    <legend class="scheduler-border">List of Employees</legend>
                                <%--  <button type="button" onclick="<%=btnDelete.ClientID %>.click()" class="btn mb-1 buttonColordel ">Delete Employee <span class="btn-icon-right"> <i class="fa fa-trash"></i> </span>
                                    </button>
                                    <asp:Button runat="server" Style="display: none;" ID="btnDelete" OnClick="btnDelete_Click"></asp:Button>--%>
                                     
                                     <button type="button" onclick="<%=btnNew.ClientID %>.click()" class="btn mb-1 mr-2 buttonColor">
                                        Add New
								     <span class="btn-icon-right"><i class="fa fa-plus-circle"></i></span>
                                     </button>
                                     <asp:Button runat="server" ID="btnNew" Style="display:none;" OnClick="btnNew_Click"></asp:Button> 

                                    <div class="table-responsive">
                                        <asp:GridView ID="TableEmployees" runat="server" CssClass="table table-striped table-bordered zero-configuration table-hover text-nowrap grid" AutoGenerateColumns="False" Style="width: 100%"
                                              DataKeyNames="EmployeeHRISID" ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowCommand="TableEmployees_RowCommand" OnSelectedIndexChanged="TableEmployees_SelectedIndexChanged">
                                            <HeaderStyle BackColor="#06183d" ForeColor="White" />
                                            <Columns>
                                               <%-- <asp:TemplateField HeaderText="Select">
                                                    <ItemTemplate>
                                                        <asp:CheckBox ID="chkSelect" runat="server" />
                                                    </ItemTemplate> 
                                                </asp:TemplateField>--%>
                                                <asp:TemplateField HeaderText="Action">
                                                    <ItemTemplate>
                                                         <div Class="action-cell">
                                                        <asp:LinkButton runat="server" ID="btnEdit" CommandName="Ubah" CommandArgument="<%# Container.DataItemIndex %>" CssClass="btn btn-primary btn-sm" OnClick="btnEdit_Click" ToolTip="Edit"><i class="fa fa-edit"></i></asp:LinkButton>
                                                        <asp:LinkButton runat="server" ID="btnDelete" CommandName="Hapus" CommandArgument="<%# Container.DataItemIndex %>" CssClass="btn btn-danger btn-sm ml-2" OnClick="btnDelete_Click" OnClientClick="return DeleteConfirm()" ToolTip="Delete"><i class="fa fa-trash"></i></asp:LinkButton>
                                                         </div>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="kode_karyawan" HeaderText="Code" />
                                                <asp:BoundField DataField="fullname" HeaderText="Fullname" />
                                                <asp:BoundField DataField="nik" HeaderText="NIK" />
                                                <asp:BoundField DataField="tittle" HeaderText="Tittle" />
                                                <asp:BoundField DataField="division" HeaderText="Division" />
                                                <asp:BoundField DataField="section" HeaderText="Section" />
                                                <asp:BoundField DataField="nama_branch" HeaderText="Branch" />
                                                <asp:BoundField DataField="status" HeaderText="Status" />
                                                <asp:BoundField DataField="email_karyawan" HeaderText="Email" />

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
