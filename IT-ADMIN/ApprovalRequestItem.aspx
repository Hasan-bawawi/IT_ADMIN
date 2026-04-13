<%@ Page Title="" Language="C#" MasterPageFile="~/Layout.Master" AutoEventWireup="true" CodeBehind="ApprovalRequestItem.aspx.cs" Inherits="IT_ADMIN.ApprovalRequestItem" Async="true" %>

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

        .btn-icon-left {
            background: transparent !important;
            width: auto !important;
            height: auto !important;
            border-radius: 0 !important;
        }

        .btn-icon-left i {
            color: white; /* atau sesuai tema */
            font-size: 16px;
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

       #termsModal {
            z-index: 1065 !important;
        }

        .modal-backdrop.show:nth-of-type(2) {
            z-index: 1060 !important;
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
                    window.location.href = 'ApprovalRequestItem.aspx';
                }
            );
        }
    </script>
    <script type="text/javascript">
        function CheckApproval() {
            swal('Save Failed!', 'Please select Approval first', 'error');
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

            debugger

            var chk = document.getElementById("chkEnglish");
            var hdn = document.getElementById("<%= hdnLang.ClientID %>");

        if (chk && hdn) {

            hdn.value = chk.checked ? "EN" : "ID";

        }
        ShowLoading();

        __doPostBack('<%= btnSave.UniqueID %>', '');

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
            <h1 class="page-header text-overflow" style="color: white;">Approval Request Item</h1>
        </div>
        <ol class="breadcrumb">
            <li class="breadcrumb-item"><a href="javascript:void(0)">Approval Request</a></li>
            <li class="breadcrumb-item active"><a>Approval Request Item</a></li>
        </ol>
    </div>


    <asp:HiddenField ID="hlbID" runat="server" />
    <asp:HiddenField ID="hlbiduser" runat="server" />
    <asp:HiddenField ID="hlbNIKApprover" runat="server" />
    <asp:HiddenField ID="hlbNIKRequester" runat="server" />
    <asp:HiddenField ID="hdnLang" runat="server" />
    <asp:HiddenField ID="hlbNIKITsupport" runat="server" />
    <div hidden="hidden">
        <asp:Label ID="lblNamaBranch" runat="server" Text=""></asp:Label>
        <asp:Label ID="lblEmailRequester" runat="server" Text=""></asp:Label>
        <asp:Label ID="lblEmailItSupport" runat="server" Text=""></asp:Label>
        <asp:Label ID="lbttd" runat="server" Text=""></asp:Label>
        <asp:Label ID="lblnik" runat="server" Text=""></asp:Label>
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <rsweb:ReportViewer ID="ApproveRequestItem" runat="server" Width="100%" Height="100%">
        </rsweb:ReportViewer>
        <rsweb:ReportViewer ID="ReportViewerRequestItem" runat="server" Width="100%" Height="100%">
        </rsweb:ReportViewer>
        <asp:Image ID="imgQRCode" runat="server" />
    </div>

    <div class="container-fluid">
        <div class="row">
            <div class="col-md-12 col-sm-12 ">
                <div class="card custom-card-body">
                    <div class="card-body">
                        <div class="row">
                            <div class='col-sm-12'>
                                <fieldset class="scheduler-border">
                                    <legend class="scheduler-border">List Request Item for Approval</legend>
                                    <div class="table-responsive">
                                        <asp:GridView ID="TableApprovalRequestItem" runat="server" CssClass="table table-striped table-bordered zero-configuration text-nowrap" AutoGenerateColumns="False" Style="width: 100%"
                                            ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowCommand="TableApprovalRequestItem_RowCommand" OnSelectedIndexChanged="TableApprovalRequestItem_SelectedIndexChanged">
                                            <HeaderStyle BackColor="#06183d" ForeColor="White" />
                                            <Columns>
                                                <asp:CommandField ShowSelectButton="True" ButtonType="Image" SelectImageUrl="~/images/view.png" SelectText="Select" ControlStyle-ForeColor="Blue" />
                                                <asp:BoundField DataField="ticket_no" HeaderText="Ticket No." />
                                                <asp:BoundField DataField="nik_requester" HeaderText="NIK Requester" />
                                                <asp:BoundField DataField="RequestBy" HeaderText="Request By" />
                                                <asp:BoundField DataField="EmailRequester" HeaderText="EmailRequester" />
                                                <asp:BoundField DataField="nik_approver" HeaderText="NIK Approver" />
                                                <asp:BoundField DataField="ApproveBy" HeaderText="Approve By" />
                                                <asp:BoundField DataField="computer_name" HeaderText="Computer Name" />
                                                <asp:BoundField DataField="request_description" HeaderText="Description" />
                                                <asp:BoundField DataField="note" HeaderText="Note" />
                                                <asp:BoundField DataField="request_date" HeaderText="Request Date" />
                                                <asp:BoundField DataField="finish_date" HeaderText="Finish Date" />
                                                <asp:BoundField DataField="kode_barang" HeaderText="Code Item" />
                                                <asp:BoundField DataField="Item" HeaderText="Item" />
                                                <%--<asp:BoundField DataField="Merk" HeaderText="Merk" />
				                                <asp:BoundField DataField="Tipe" HeaderText="Tipe" />--%>
                                                <asp:BoundField DataField="jumlah_item" HeaderText="Quantity" />
                                                <asp:BoundField DataField="nik_itsupport" HeaderText="NIK Support" />
                                                <asp:BoundField DataField="SupportBy" HeaderText="Support By" />
                                                <asp:BoundField DataField="EmailSupport" HeaderText="EmailSupport" />
                                                <asp:BoundField DataField="status_req" HeaderText="Status Request" />
                                                <asp:BoundField DataField="status_approve" HeaderText="Status Approve" />
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </fieldset>
                            </div>
                            <div class='col-sm-12'>
                                <fieldset class="scheduler-border">
                                    <legend class="scheduler-border">List Request Item Form Approved</legend>
                                    <div class="table-responsive">
                                        <asp:GridView ID="TableApprove" runat="server" CssClass="table table-striped table-bordered zero-configuration text-nowrap" AutoGenerateColumns="False" Style="width: 100%"
                                            ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowCommand="TableApprove_RowCommand" OnSelectedIndexChanged="TableApprove_SelectedIndexChanged">
                                            <HeaderStyle BackColor="#06183d" ForeColor="White" />
                                            <Columns>
                                                <asp:CommandField ShowSelectButton="True" ButtonType="Image" SelectImageUrl="~/images/download_pdf.png" SelectText="Edit" ControlStyle-ForeColor="Blue" />
                                                <asp:BoundField DataField="ticket_no" HeaderText="Ticket No." />
                                                <asp:BoundField DataField="nik_requester" HeaderText="NIK Requester" />
                                                <asp:BoundField DataField="RequestBy" HeaderText="Request By" />
                                                <asp:BoundField DataField="EmailRequester" HeaderText="EmailRequester" />
                                                <asp:BoundField DataField="nik_approver" HeaderText="NIK Approver" />
                                                <asp:BoundField DataField="ApproveBy" HeaderText="Approve By" />
                                                <asp:BoundField DataField="computer_name" HeaderText="Computer Name" />
                                                <asp:BoundField DataField="request_description" HeaderText="Description" />
                                                <asp:BoundField DataField="note" HeaderText="Note" />
                                                <asp:BoundField DataField="request_date" HeaderText="Request Date" />
                                                <asp:BoundField DataField="finish_date" HeaderText="Finish Date" />
                                                <asp:BoundField DataField="kode_barang" HeaderText="Code Item" />
                                                <asp:BoundField DataField="Item" HeaderText="Item" />
                                                <%--<asp:BoundField DataField="Merk" HeaderText="Merk" />
				                                <asp:BoundField DataField="Tipe" HeaderText="Tipe" />--%>
                                                <asp:BoundField DataField="jumlah_item" HeaderText="Quantity" />
                                                <asp:BoundField DataField="nik_itsupport" HeaderText="NIK Support" />
                                                <asp:BoundField DataField="SupportBy" HeaderText="Support By" />
                                                <asp:BoundField DataField="EmailSupport" HeaderText="EmailSupport" />
                                                <asp:BoundField DataField="status_req" HeaderText="Status Request" />
                                                <asp:BoundField DataField="status_approve" HeaderText="Status Approve" />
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

    <!-- Approve modal -->
    <div class="modal fade bs-example-modal-lg" id="mdlApproveRequestItem" tabindex="-1" role="dialog" aria-hidden="true">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">

                <div class="modal-header">
                    <h4 class="modal-title" id="myModalLabel1">Approval Request Item</h4>
                    <button type="button" class="close" data-dismiss="modal">
                        <span aria-hidden="true">×</span>
                    </button>
                </div>
                <div class="modal-body">
                    <div class="row">
                        <asp:HiddenField ID="HiddenField1" runat="server" />

                        <div class='col-sm-3'>
                            No.Approval
					<div class="form-group">
                        <div class='input-group'>
                            <input runat="server" id="txtNoApp" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="No.Approval" required="required" disabled>
                        </div>
                    </div>
                        </div>
                        <div class='col-sm-3'>
                            Ticket No.
					<div class="form-group">
                        <div class='input-group'>
                            <input runat="server" id="txtTicketNo" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Ticket No." required="required" disabled>
                        </div>
                    </div>
                        </div>
                        <div class='col-sm-3'>
                            Request By
					<div class="form-group">
                        <div class='input-group'>
                            <input runat="server" id="txtRequester" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Request By" required="required" disabled>
                        </div>
                    </div>
                        </div>


                        <%--<div class='col-sm-3'>
					Item Code
					<div class='input-group'>
							<input runat="server" id="txtItemCode" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Item" required="required" disabled >
							
						</div>
						</div>--%>


                        <div class='col-sm-3'>
                            Item
					<div class="form-group">
                        <div class='input-group'>
                            <input runat="server" id="txtNamaBarang" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Item" required="required" disabled>
                        </div>
                    </div>
                        </div>
                        <%--<div class='col-sm-3'>
					Merk
					<div class="form-group">
						<div class='input-group'>
							<input runat="server" id="txtMerk" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Merk" required="required" disabled >
							
						</div>
					</div>
				</div>--%>

                        <div class='col-sm-3'>
                            Computer Name
					<div class="form-group">
                        <div class='input-group'>
                            <input runat="server" id="txtCompName" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Computer Name" required="required" disabled>
                        </div>
                    </div>
                        </div>

                        <div class='col-sm-3'>
                            Description
					<div class="form-group">
                        <div class='input-group'>
                            <input runat="server" id="txtDescription" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Description" required="required" disabled>
                        </div>
                    </div>
                        </div>

                        <div class='col-sm-3'>
                            Quantity
					<div class="form-group">
                        <div class='input-group'>
                            <input runat="server" id="txtJumlahItem" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Quantity" required="required" disabled>
                        </div>
                    </div>
                        </div>
                        <div class='col-sm-3'>
                            Request Date
					<div class="form-group">
                        <div class='input-group'>
                            <input runat="server" id="txtReqDate" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Request Date" required="required" disabled>
                        </div>
                    </div>
                        </div>
                        <div class='col-sm-12'>
                            <a href="StatusRequestNewItems.aspx">StatusRequestNewItems.aspx</a>
                            Note
					<div class="form-group">
                        <div class='input-group'>
                            <input runat="server" id="txtRemaks" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Note" required="required" disabled>
                        </div>
                    </div>
                        </div>
                        <div class='col-sm-3'>
                            Approve By
					<div class="form-group">
                        <div class='input-group'>
                            <input runat="server" id="txtApprover" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Approve By" required="required" disabled>
                        </div>
                    </div>
                        </div>

                        <div class='col-sm-3'>
                            Support By
					<div class="form-group">
                        <div class='input-group'>
                            <input runat="server" id="txtSupportIT" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Support By" required="required" disabled>
                        </div>
                    </div>
                        </div>


                        <div class='col-sm-3'>
                            Status Approval
					<div class="form-group">
                        <div class='input-group'>
                            <asp:DropDownList ID="ddlApproval" class="form-control custom-select mr-sm-2" AppendDataBoundItems="true"
                                runat="server" OnSelectedIndexChanged="ddlApproval_SelectedIndexChanged">
                                <asp:ListItem Enabled="true" Text="Select Approval" Value="-1"></asp:ListItem>
                                <asp:ListItem Text="APPROVE" Value="1"></asp:ListItem>
                                <asp:ListItem Text="REJECT" Value="2"></asp:ListItem>
                                <asp:ListItem Text="CANCEL" Value="3"></asp:ListItem>

                            </asp:DropDownList>
                        </div>
                    </div>
                        </div>

                        <div class='col-sm-3'>
                            Approval Date
					<div class="form-group">
                        <div class='input-group'>
                            <input type="text" id="txtAppDate" data-validate-length-range="5,15" runat="server" class="form-control input-rounded datepicker1" placeholder="Approval Date">
                        </div>
                    </div>
                        </div>

<%--                        <div class='col-sm-3'>
                            <br />
                            <button type="button" onclick="<%=btnSave.ClientID %>.click()" class="btn buttonColor">
                                <span class="btn-icon-left"><i class="fa fa-save"></i></span>Save</button>
                            <asp:Button runat="server" Style="display: none;" ID="btnSave" OnClick="btnSave_Click" OnClientClick="ShowLoading()"></asp:Button>
                        </div>--%>

                        <div class='col-sm-3'>
                          
                                <button type="button" onclick="showTermsModal()" class="btn mb-1 buttonColor">
                                    Save
                                    <span class="btn-icon-right"><i class="fa fa-save"></i></span>
                                </button>
                                <asp:Button runat="server" Style="display:none;" ID="btnSave"  OnClick="btnSave_Click" />
                           
                        </div>


                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn buttonColor" data-dismiss="modal">Close</button>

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
    <script src="vendors/sweetalert.js"></script>
    <script src="vendors/sweetalert.min.js"></script>
</asp:Content>
