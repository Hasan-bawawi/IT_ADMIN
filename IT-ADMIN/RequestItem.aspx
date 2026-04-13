<%@ Page Title="" Language="C#" MasterPageFile="~/Layout.Master" AutoEventWireup="true" CodeBehind="RequestItem.aspx.cs" Inherits="IT_ADMIN.RequestItem" ValidateRequest="false" Async="true" %>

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

            .lang-toggle{
                display:flex;
                align-items:center;
                gap:8px;
                font-weight:600;
            }

            /* switch container */
            .switch {
                position: relative;
                display: inline-block;
                width: 44px;
                height: 22px;
            }

            /* hide checkbox */
            .switch input {
                opacity: 0;
                width: 0;
                height: 0;
            }

            /* slider background */
            .slider {
                position: absolute;
                cursor: pointer;
                top: 0;
                left: 0;
                right: 0;
                bottom: 0;
                background-color: #ccc;
                border-radius: 20px;
                transition: .3s;
            }

            /* toggle circle */
            .slider:before {
                position: absolute;
                content: "";
                height: 16px;
                width: 16px;
                left: 3px;
                bottom: 3px;
                background-color: white;
                border-radius: 50%;
                transition: .3s;
            }

            /* checked state */
            input:checked + .slider {
                background-color: #ff6d10;
            }

            input:checked + .slider:before {
                transform: translateX(22px);
            }

            button:disabled {
                opacity: 0.5;
                cursor: not-allowed;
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
        function CheckSameApprovalAndRequester() {
            swal('Save Failed!', 'Requester and Superior cannot be the same', 'error');
        }
    </script>


    <script type="text/javascript">

        function showTermsModal() {

           


            $('#termsModal').modal({
                backdrop: 'static',
                keyboard: false
            });


        /*    $('#termsModal').modal('show');*/

        }

        function agreeAndSave() {

            //if (!document.getElementById("chkAgree").checked) {

            //    alert("Please agree to the Terms & Conditions first.");

            //    return;

            //} else {

            debugger

            safeInput();

            var chk = document.getElementById("chkEnglish");
            var hdn = document.getElementById("<%= hdnLang.ClientID %>");

            if (chk && hdn) {

                hdn.value = chk.checked ? "EN" : "ID";

            }
            ShowLoading();

            __doPostBack('<%= btnSave.UniqueID %>', '');

        }

    </script>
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
                    window.location.href = 'RequestItem.aspx';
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
                    window.location.href = 'RequestItem.aspx';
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
                    window.location.href = 'RequestItem.aspx';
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
            var txt = document.getElementById('<%=txtRemaks.ClientID%>');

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
            <h1 class="page-header text-overflow" style="color: white;">Request Item</h1>
        </div>
        <ol class="breadcrumb">
            <li class="breadcrumb-item"><a href="javascript:void(0)">Request Form</a></li>
            <li class="breadcrumb-item active"><a>Request Item</a></li>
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
        <asp:HiddenField ID="hlbTittle" runat="server" />
        <asp:HiddenField ID="hlbTicketNoReqNewItem" runat="server" />
        <asp:Image ID="imgQRCode" runat="server" />
        <asp:HiddenField ID="txtTicketNo" runat="server" />
        <asp:HiddenField ID="hdnLang" runat="server" />
    </div>
    <div hidden="hidden">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <rsweb:ReportViewer ID="ReportViewerRequestItem" runat="server" Width="100%" Height="100%">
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
                                    <legend class="scheduler-border">Input Request Item Form</legend>
                                    <div class="control-group">
                                        <div class="row">
                                            <div class='col-sm-4'>
                                                Request Date
											<div class="form-group">
                                                <div class='input-group'>
                                                    <input runat="server" id="txtReqDate" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Request Date" required="required" disabled>
                                                </div>
                                            </div>
                                            </div>
                                    <%--  <div class='col-sm-3'>
                                                Ticket No.
											<div class="form-group">
                                                <div class='input-group'>
                                                    <input runat="server" id="txtTicketNo" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Ticket No" required="required" disabled>
                                                </div>
                                            </div>
                                            </div>--%>
                                            <div class='col-sm-6'></div>
                                            <div class='col-sm-3'>
                                                Computer Name
											<div class="form-group">
                                                <div class='input-group'>
                                                    <input runat="server" id="txtCompName" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Computer Name">
                                                </div>
                                            </div>
                                            </div>
                                            <div class='col-sm-3'>
                                                Description
											<div class="form-group">
                                                <div class='input-group'>
                                                    <asp:DropDownList ID="ddlDescription" class="form-control custom-select mr-sm-2" AppendDataBoundItems="true"
                                                        runat="server" OnSelectedIndexChanged="ddlDescription_SelectedIndexChanged">
                                                        <asp:ListItem Enabled="true" Text="Select Problem" Value="-1"></asp:ListItem>
                                                        <asp:ListItem Text="SOFTWARE PROBLEM" Value="1"></asp:ListItem>
                                                        <asp:ListItem Text="HARDWARE PROBLEM" Value="2"></asp:ListItem>
                                                        <asp:ListItem Text="REINSTALL/MOVING DATA" Value="3"></asp:ListItem>
                                                        <asp:ListItem Text="OTHER PROBLEM" Value="4"></asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                            </div>
                                            <div class='col-sm-6'></div>
                                            <div class='col-sm-6'>
                                                Item
											<div class="form-group">
                                                <div class='input-group'>
                                                    <%--<input runat="server" id="txtNamaBarang" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Item" required="required" disabled >--%>
                                                    <asp:DropDownList ID="ddlNamaBarang" class="selectpicker form-control" data-show-subtext="true" data-live-search="true" AppendDataBoundItems="true"
                                                        runat="server" OnSelectedIndexChanged="ddlNamaBarang_SelectedIndexChanged">
                                                        <asp:ListItem Text="" Value=""></asp:ListItem>
                                                    </asp:DropDownList>
<%--                                                    <div class="input-group-append">
                                                        <button type="button" class="btn buttonColor" onclick="<%=btnItemNew.ClientID %>.click()">
                                                            <i class="fa fa-plus-circle"></i>Add New Item</button>
                                                        <asp:Button runat="server" Style="display: none;" ID="btnItemNew" OnClick="btnItemNew_Click"></asp:Button>
                                                    </div>--%>

                                                </div>
                                            </div>
                                            </div>
<%--                                            <div class='col-sm-6'>
                                                <label style="color: white;">.</label>
                                                <div class="form-group">
                                                    <div class='input-group'>
                                                        <label style="color: red;">*Jika Barang (Item) tidak ada didalam list item,silahkan klik tombol "Add New Item"</label>
                                                    </div>
                                                </div>
                                            </div>--%>
                                            <div class='col-sm-3'>
                                                Quantity
											<div class="form-group">
                                                <div class='input-group'>
                                                    <input runat="server" id="txtJumlahItem" data-validate-length-range="5,15" type="number" class="form-control input-rounded" placeholder="Quantity" onkeypress="return isNumberKey(event)">
                                                </div>
                                            </div>
                                            </div>
                                            <div class='col-sm-6'></div>
                                            <div class='col-sm-12'>
                                                Note
											<div class="form-group">
                                                <div class='input-group'>
                                                    <textarea class="form-control h-150px" rows="2" id="txtRemaks" runat="server" ></textarea>
                                                     <%--required="required"--%>
                                                </div>
                                            </div>
                                            </div>
                                            <div class='col-sm-3'>
                                                Approved by
											<div class="input-group">

                                                <input runat="server" id="txtApprover" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Approved by" required="required" disabled>
                                                <div class="input-group-append">
<%--                                                    <button type="button" class="btn buttonColor" onclick="<%=btnApp.ClientID %>.click()">
                                                        <i class="fa fa-plus-circle"></i>Add</button>--%>
                                                    <button type="button" class="btn buttonColor"
                                                        onclick="safeInput(); <%=btnApp.ClientID %>.click();">
                                                        <i class="fa fa-plus-circle"></i>Add
                                                    </button>
                                                    <asp:Button runat="server" Style="display: none;" ID="btnApp" OnClick="btnApp_Click"></asp:Button>
                                                </div>
                                            </div>
                                            </div>
                                            <div class='col-sm-3'>
                                                IT Support
											<div class="input-group">

                                                <input runat="server" id="txtITSupport" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="IT Support" required="required" disabled>
                                                <div class="input-group-append">
<%--                                                    <button type="button" class="btn buttonColor" onclick="<%=btnITsupport.ClientID %>.click()">
                                                        <i class="fa fa-plus-circle"></i>Add</button>--%>
                                                     <button type="button" class="btn buttonColor"
                                                        onclick="safeInput(); <%=btnITsupport.ClientID %>.click();">
                                                        <i class="fa fa-plus-circle"></i>Add
                                                    </button>
                                                    <asp:Button runat="server" Style="display: none;" ID="btnITsupport" OnClick="btnITsupport_Click"></asp:Button>
                                                </div>
                                            </div>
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
                                                Division
											<div class="form-group">
                                                <div class='input-group'>
                                                    <input runat="server" id="txtDivision" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Division" required="required" disabled>
                                                </div>
                                            </div>
                                            </div>
                                            <div class='col-sm-3'>
                                                &nbsp;
<%--											<div class="form-group">
                                                <div class='input-group'>
                                                    <button type="button" onclick="<%=btnSave.ClientID %>.click()" class="btn mb-1 buttonColor">
                                                        Save
													<span class="btn-icon-right"><i class="fa fa-save"></i></span>
                                                    </button>
                                                    <asp:Button runat="server" Style="display: none;" ID="btnSave" OnClick="btnSave_Click" OnClientClick="ShowLoading()"></asp:Button>
                                                </div>
                                            </div>--%>
                                                <div class="form-group">
                                                        <div class='input-group'>
                                                            <button type="button" onclick="showTermsModal()" class="btn mb-1 buttonColor">
                                                                Save
                                                                <span class="btn-icon-right"><i class="fa fa-save"></i></span>
                                                            </button>
                                                            <asp:Button runat="server" Style="display:none;" ID="btnSave"  OnClick="btnSave_Click" />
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
                                        <asp:GridView ID="TableRequestItem" runat="server" CssClass="table table-striped table-bordered zero-configuration table-hover text-nowrap" AutoGenerateColumns="False" Style="width: 100%"
                                            ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowCommand="TableRequestItem_RowCommand" OnSelectedIndexChanged="TableRequestItem_SelectedIndexChanged">
                                            <HeaderStyle BackColor="#06183d" ForeColor="White" />
                                            <Columns>
                                                <asp:TemplateField HeaderText="Action">
                                                    <ItemTemplate>
                                                        <asp:LinkButton runat="server" ID="btnCancel" CommandName="Batal" CommandArgument="<%# Container.DataItemIndex %>" CssClass="btn buttonColorGridview" OnClick="btnCancel_Click" OnClientClick="ShowLoading()" ToolTip="Cancel"><i class="fa fa-remove"></i> Cancel Form</asp:LinkButton>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="ticket_no" HeaderText="Ticket No." />
                                                <asp:BoundField DataField="nik_requester" HeaderText="NIK Requester" />
                                                <asp:BoundField DataField="RequestBy" HeaderText="Request by" />
                                                <asp:BoundField DataField="nik_approver" HeaderText="NIK Approver" />
                                                <asp:BoundField DataField="ApproveBy" HeaderText="Approved by" />
                                                <asp:BoundField DataField="computer_name" HeaderText="Computer Name" />
                                                <asp:BoundField DataField="request_description" HeaderText="Description" />
                                                <asp:BoundField DataField="note" HeaderText="Note" />
                                                <asp:BoundField DataField="request_date" HeaderText="Request Date" />
                                                <asp:BoundField DataField="finish_date" HeaderText="Finish Date" />
                                                <asp:BoundField DataField="kode_barang" HeaderText="Item Code" />
                                                <asp:BoundField DataField="Item" HeaderText="Item" />
                                                <%--<asp:BoundField DataField="Merk" HeaderText="Merk" />
										        <asp:BoundField DataField="Tipe" HeaderText="Tipe" />--%>
                                                <asp:BoundField DataField="jumlah_item" HeaderText="Quantity" />
                                                <asp:BoundField DataField="nik_itsupport" HeaderText="NIK Support" />
                                                <asp:BoundField DataField="SupportBy" HeaderText="Support by" />
                                                <asp:BoundField DataField="status_req" HeaderText="Request Status" />
                                                <asp:BoundField DataField="status_approve" HeaderText="Approval Status" />
                                                <asp:BoundField DataField="status_item" HeaderText="Item Status" />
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

    <!-- modal term and cons -->

  <div class="modal fade" id="termsModal" tabindex="-1">
  <div class="modal-dialog modal-lg">
    <div class="modal-content">

      <div class="modal-header">
        <h5 class="modal-title" id="tittle">Perjanjian</h5>


        <button type="button"
        class="close"
        onclick="resetTermsModal()"
        data-dismiss="modal"
        aria-label="Close">
        <span aria-hidden="true">&times;</span>
    </button>
      </div>

      <div class="modal-body">

        <div id="termsText">

           <p id="termsID" style="color:red;font-weight:bold">
            Pihak Penandatangan bertanggung jawab untuk memastikan bahwa setiap aset Perusahaan yang dipinjamkan atau akses ke sistem
            perusahaan yang diberikan, beserta setiap data Perusahaan yang terdapat di dalamnya, dilindungi dari kehilangan, pencurian, akses tidak sah, pengungkapan, atau pelanggaran data.
            </p>

            <p id="termsID2" style="color:red;font-weight:bold">
            Apabila Pihak Penandatangan melaksanakan Perjanjian ini dalam kapasitas sebagai atasan, Pihak Penandatangan harus memastikan bahwa pengguna akan 
            menjaga aset yang dipinjamkan atau akses ke sistem perusahaan yang diberikan dengan benar dan mematuhi semua persyaratan kerahasiaan dan perlindungan data Perusahaan.
            </p>

        </div>



        <div class="form-check mt-3">
            <input type="checkbox" id="chkAgree" class="form-check-input">
            <label class="form-check-label" style="font-weight:bold">
               Saya menyetujui perjanjian ini
            </label>
        </div>

      </div>
      

        <div class="modal-footer d-flex justify-content-between align-items-center">

              <div class="lang-toggle">
                    <span>ID</span>

                    <label class="switch">
                        <input type="checkbox" id="chkEnglish" >
                        <span class="slider"></span>
                    </label>

                    <span>ENG</span>
                </div>

           
            <button class="btn buttonColor" id="btnAgree" onclick="agreeAndSave()" disabled>Agree & Save</button>

        </div>

    </div>
  </div>
</div>




    <!-- Item modal -->
    <div class="modal fade bs-example-modal-lg" id="mdlBarang" tabindex="-1" role="dialog" aria-hidden="true">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">

                <div class="modal-header">
                    <h4 class="modal-title" id="myModalLabel">List Item</h4>
                    <button type="button" class="close" data-dismiss="modal">
                        <span aria-hidden="true">×</span>
                    </button>
                </div>
                <div class="modal-body">
                    <div class="x_content">
                        <div class="row">
                            <div class="col-sm-12">
                                <div class="card-box table-responsive">


                                    <asp:GridView ID="TableBarang" runat="server" CssClass="table table-striped table-bordered zero-configuration table-hover text-nowrap" AutoGenerateColumns="False" Style="width: 100%"
                                        ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowDataBound="TableBarang_RowDataBound" OnRowCommand="TableBarang_RowCommand" OnSelectedIndexChanged="TableBarang_SelectedIndexChanged">
                                        <HeaderStyle BackColor="#06183d" ForeColor="White" />
                                        <Columns>
                                            <asp:CommandField ShowSelectButton="True" ButtonType="Image" SelectImageUrl="~/images/adddoc.png" SelectText="Edit" ControlStyle-ForeColor="Blue" />
                                            <asp:BoundField DataField="Code" HeaderText="Code" />
                                            <asp:BoundField DataField="Item" HeaderText="Item" />
                                            <asp:BoundField DataField="Categories" HeaderText="Categories" />
                                            <asp:BoundField DataField="Merk" HeaderText="Merk" />
                                            <asp:BoundField DataField="Type" HeaderText="Type" />
                                            <asp:BoundField DataField="Total Stock" HeaderText="Total Stock" />
                                            <asp:BoundField DataField="Status Item" HeaderText="Item Status" />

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
                                            <asp:CommandField ShowSelectButton="True" ButtonType="Image" SelectImageUrl="~/images/adddoc.png" SelectText="Edit" ControlStyle-ForeColor="Blue" />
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

    <!-- Request New Item modal -->
    <div class="modal fade bs-example-modal-lg" id="mdlReqNewItem" tabindex="-1" role="dialog" aria-hidden="true">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">

                <div class="modal-header">
                    <h4 class="modal-title" id="mdlReqNewItem1">Input request new item (*Hanya untuk Item/Barang yang tidak ada di list Item)</h4>
                    <button type="button" class="close" data-dismiss="modal">
                        <span aria-hidden="true">×</span>
                    </button>
                </div>
                <div class="modal-body">
                    <div class="container">
                        <div class="row">
                            <div class='col-sm-3'>
                                Item Name
										<div class="form-group">
                                            <div class='input-group'>
                                                <input runat="server" id="txtItemName" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Item Name">
                                            </div>
                                        </div>
                            </div>
                            <div class='col-sm-3'>
                                Quantity
										<div class="form-group">
                                            <div class='input-group'>
                                                <input runat="server" id="txtQuantityReqNew" data-validate-length-range="5,15" type="number" class="form-control input-rounded" placeholder="Quantity" onkeypress="return isNumberKey(event)">
                                            </div>
                                        </div>
                            </div>
                            <div class='col-sm-6'>
                                Note
										<div class="form-group">
                                            <div class='input-group'>
                                                <input runat="server" id="txtNote" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Note">
                                            </div>
                                        </div>
                            </div>

                            <div class='col-sm-12'>

                                <%--<button type="button" onclick="<%=btnSubmit.ClientID %>.click()" class="btn mb-1 buttonColor">
										<span class="btn-icon-left"><i class="fa fa-save color-success"></i> </span>Submit</button>
										<asp:Button runat="server" Style="display: none;" ID="btnSubmit" OnClick="btnSubmit_Click"></asp:Button>--%>

                                <button type="button" onclick="<%=btnSubmit.ClientID %>.click()" class="btn mb-1 buttonColor">
                                    Submit
										<span class="btn-icon-right"><i class="fa fa-check-circle"></i></span>
                                </button>
                                <asp:Button runat="server" Style="display: none;" ID="btnSubmit" OnClick="btnSubmit_Click"></asp:Button>

                            </div>

                        </div>
                    </div>

                </div>
                <div class="modal-footer">
                    <button type="button" class="btn buttonColor" data-dismiss="modal">Close</button>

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

    <script type="text/javascript">

     $(document).ready(function () {

            $("#chkEnglish").change(function () {
         
                if ($(this).is(":checked")) {

                    $("#termsID").text(
                        "The signing party is responsible for ensuring that any Company assets loaned or access to company systems provided, including any Company data contained therein, are protected from loss, theft, unauthorized access, disclosure, or data breach."
                    );

                    $("#termsID2").text(
                        "If the signing party executes this agreement in the capacity of a supervisor, the signing party must ensure that the user properly safeguards the loaned assets or access to company systems and complies with all confidentiality and company data protection requirements."
                    );


                    $("#tittle").text(
                        "AGREEMENT"
                    );

                    $(".form-check-label").text(
                        "I agree to this agreement"
                    );
                }
                else {

                    $("#termsID").text(
                        "Pihak Penandatangan bertanggung jawab untuk memastikan bahwa setiap aset Perusahaan yang dipinjamkan atau akses ke sistem perusahaan yang diberikan, beserta setiap data Perusahaan yang terdapat di dalamnya, dilindungi dari kehilangan, pencurian, akses tidak sah, pengungkapan, atau pelanggaran data."
                    );

                    $("#termsID2").text(
                        "Apabila Pihak Penandatangan melaksanakan Perjanjian ini dalam kapasitas sebagai atasan, Pihak Penandatangan harus memastikan bahwa pengguna akan menjaga aset yang dipinjamkan atau akses ke sistem perusahaan yang diberikan dengan benar dan mematuhi semua persyaratan kerahasiaan dan perlindungan data Perusahaan."
                    );

                    $("#tittle").text(
                        "PERJANJIAN"
                    );

                    $(".form-check-label").text(
                        "Saya menyetujui perjanjian ini"
                    );

                }

            });

      });

     function resetTermsModal() {

            document.getElementById("chkAgree").checked = false;

            document.getElementById("btnAgree").disabled = true;

            document.getElementById("chkEnglish").checked = false;

            document.getElementById("termsID").innerText =
                "Pihak Penandatangan bertanggung jawab untuk memastikan bahwa setiap aset Perusahaan yang dipinjamkan atau akses ke sistem perusahaan yang diberikan, beserta setiap data Perusahaan yang terdapat di dalamnya, dilindungi dari kehilangan, pencurian, akses tidak sah, pengungkapan, atau pelanggaran data.";

            document.getElementById("termsID2").innerText =
                "Apabila Pihak Penandatangan melaksanakan Perjanjian ini dalam kapasitas sebagai atasan, Pihak Penandatangan harus memastikan bahwa pengguna akan menjaga aset yang dipinjamkan atau akses ke sistem perusahaan yang diberikan dengan benar dan mematuhi semua persyaratan kerahasiaan dan perlindungan data Perusahaan.";

             $("#tittle").text(
                 "PERJANJIAN"
             );

             $(".form-check-label").text(
                 "Saya menyetujui perjanjian ini"
             );

           
        }
    </script>

    <script type="text/javascript">

      $(document).ready(function () {

         $("#chkAgree").change(function () {

             debugger
                const btn = document.getElementById("btnAgree");

                if (this.checked) {
                    btn.disabled = false;
                } else {
                    btn.disabled = true;
                }

          });
      });
      
    </script>
<%-- <script type="text/javascript">
     window.onload = function () {
         var chk = document.getElementById("chkEnglish");
         document.getElementById("<%= hdnLang.ClientID %>").value = chk.checked ? "EN" : "ID";
     };
 </script>--%>
    <script type="text/javascript">
        function isNumberKey(evt) {
            var charCode = (evt.which) ? evt.which : evt.keyCode
            if (charCode > 31 && (charCode < 48 || charCode > 57))
                return false;
            return true;
        }
    </script>

</asp:Content>
