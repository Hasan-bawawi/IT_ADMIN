<%@ Page Title="" Language="C#" MasterPageFile="~/Layout.Master" AutoEventWireup="true" CodeBehind="ReturnItem.aspx.cs" Inherits="IT_ADMIN.ReturnItem" Async="true" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=15.0.0.0, Culture=neutral, PublicKeyToken=89845DCD8080CC91" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script>
        function myPopup(myURL, title, myWidth, myHeight) {
            var left = (screen.width - myWidth) / 2;
            var top = (screen.height - myHeight) / 4;
            var myWindow = window.open(myURL, title, 'toolbar=no, location=no, directories=no, status=no, menubar=no, scrollbars=no, resizable=no, copyhistory=no, width=' + myWidth + ', height=' + myHeight + ', top=' + top + ', left=' + left);
        }
    </script>
    <script>
        function myPopupReqItem(myURL, title, myWidth, myHeight) {
            var left = (screen.width - myWidth) / 2;
            var top = (screen.height - myHeight) / 4;
            var myWindow = window.open(myURL, title, 'toolbar=no, location=no, directories=no, status=no, menubar=no, scrollbars=no, resizable=no, copyhistory=no, width=' + myWidth + ', height=' + myHeight + ', top=' + top + ', left=' + left);
        }
    </script>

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

            #termsModal {
                z-index: 1065 !important;
            }

            .modal-backdrop.show:nth-of-type(2) {
                z-index: 1060 !important;
            }
    </style>
    <link href="vendors/sweetalert.css" rel="stylesheet" />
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

               var chk = document.getElementById("chkEnglish");
               var hdn = document.getElementById("<%= hdnLang.ClientID %>");

           if (chk && hdn) {

               hdn.value = chk.checked ? "EN" : "ID";

           }
           ShowLoading();

           __doPostBack('<%= btnSaveYes.UniqueID %>', '');

           }

       </script>
    <script type="text/javascript">

        function validateRow(btn) {
            debugger

               var txtqty = document.getElementById('<%= txtQuantityAcceptance.ClientID %>');

               var isValid = true;


            [txtqty].forEach(function (input) {
                   if (input) input.style.border = "";
               });

              
               // Validasi Quantity
              if (!txtqty || txtqty.value.trim() === "" || parseFloat(txtqty.value) <= 0) {
                txtqty.style.border = "2px solid red";
                   isValid = false;
               }


               return isValid;
           }
    </script>
    <script type="text/javascript">
        function Func() {
            swal({
                title: 'Save Success',
                text: 'Acceptance Declaration Successfully Created',
                timer: '2000',
                type: 'success',
                showConfirmButton: true,
                html: true
            },
                function redirect() {
                    window.close();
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
                    window.location.href = 'ReturnItem.aspx';
                }
            );
        }
    </script>
    <script type="text/javascript">
        function FuncSave() {
            swal({
                title: 'Save Success',
                text: 'Return Item Successfully Submit',
                timer: '2000',
                type: 'success',
                showConfirmButton: false,
                html: true,
            },
                function redirect() {
                    window.location.href = 'ReturnItem.aspx';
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
                    window.location.href = 'ReturnItem.aspx';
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
            swal('Save Failed!', 'all field can not empty, please check all field', 'error');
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
            <h1 class="page-header text-overflow" style="color: white;">Request Return Item</h1>
        </div>
        <ol class="breadcrumb">
            <li class="breadcrumb-item"><a href="javascript:void(0)">Request Form</a></li>
            <li class="breadcrumb-item active"><a>Request Return Item</a></li>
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
        <asp:HiddenField ID="hlbnikgiven" runat="server" />
        <asp:HiddenField ID="hlbkodebarang" runat="server" />
        <asp:HiddenField ID="hdnLang" runat="server" />
    </div>
    <div hidden="hidden">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <rsweb:ReportViewer ID="ReportViewerRequestReturnItem" runat="server" Width="100%" Height="100%">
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
                                    <legend class="scheduler-border">Input Item Return</legend>
                                    <div class="control-group">
                                        <div class="row">
                                            <div class='col-sm-3'>
                                                NIK
					                        <div class="form-group">
                                                <div class='input-group'>
                                                    <input runat="server" id="txtNIK" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="NIK" required="required">
                                                </div>
                                            </div>
                                            </div>
                                            <div class='col-sm-6'>
                                                Request Type
											<div class="input-group">

                                                <asp:DropDownList ID="ddlReqType" class="form-control custom-select mr-sm-2" AppendDataBoundItems="true"
                                                    runat="server" OnSelectedIndexChanged="ddlReqType_SelectedIndexChanged">
                                                    <asp:ListItem Enabled="true" Text="Select Request Type" Value="-1"></asp:ListItem>
                                                    <asp:ListItem Text="Request Item Form" Value="1"></asp:ListItem>
                                                    <asp:ListItem Text="Acceptance Declaration Form" Value="2"></asp:ListItem>
                                                </asp:DropDownList>
                                                <div class="input-group-append">
                                                    <button type="button" class="btn buttonColor" onclick="<%=btnCheck.ClientID %>.click()">
                                                        <i class="fa fa-refresh"></i>&nbsp;&nbsp;Check</button>
                                                    <asp:Button runat="server" Style="display: none;" ID="btnCheck" OnClick="btnCheck_Click"></asp:Button>

                                                </div>
                                                <div>
                                                </div>
                                            </div>
                                            </div>

                                        </div>
                                    </div>
                                </fieldset>
                            </div>
                            <div class='col-sm-12'>
                                <fieldset class="scheduler-border">
                                    <legend class="scheduler-border">List of Request</legend>
                                    <div runat="server" id="btnCreateAcceptance">
                                        <button type="button" class="btn buttonColor" onclick="<%=btnNewAcceptance.ClientID %>.click()">
                                            <i class="fa fa-edit"></i>Create Acceptance</button>
                                        <asp:Button runat="server" Style="display: none;" ID="btnNewAcceptance" OnClick="btnNewAcceptance_Click"></asp:Button>
                                    </div>
<%--                                    <div runat="server" id="btnCreateRequestItemForm">
                                        <button type="button" class="btn buttonColor" onclick="<%=btnNewReqItem.ClientID %>.click()">
                                            <i class="fa fa-edit"></i>Create Request Item Form</button>
                                        <asp:Button runat="server" Style="display: none;" ID="btnNewReqItem" OnClick="btnNewReqItem_Click"></asp:Button>
                                    </div>--%>
                                    <div class="table-responsive">
                                        <asp:GridView ID="TableRequestItem" runat="server" CssClass="table table-striped table-bordered zero-configuration table-hover text-nowrap" AutoGenerateColumns="False" Style="width: 100%"
                                            ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowCommand="TableRequestItem_RowCommand" OnSelectedIndexChanged="TableRequestItem_SelectedIndexChanged">
                                            <HeaderStyle BackColor="#06183d" ForeColor="White" />
                                            <Columns>
                                                <asp:TemplateField HeaderText="Action">
                                                    <ItemTemplate>
                                                        <asp:LinkButton runat="server" ID="btnReturn" CommandName="Batal" CommandArgument="<%# Container.DataItemIndex %>" CssClass="btn buttonColorGridview" OnClick="btnReturn_Click" ToolTip="Return"><i class="fa fa-exchange"></i> Return Item</asp:LinkButton>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="ticket_no" HeaderText="Ticket No." />
                                                <asp:BoundField DataField="nik_requester" HeaderText="NIK Requester" />
                                                <asp:BoundField DataField="RequestBy" HeaderText="Request By" />
                                                <asp:BoundField DataField="EmailRequester" HeaderText="EmailRequester" />
                                                <asp:BoundField DataField="nik_approver" HeaderText="Nik Approver" />
                                                <asp:BoundField DataField="ApproveBy" HeaderText="ApproveBy" />
                                                <asp:BoundField DataField="EmailApprover" HeaderText="EmailApprover" />
                                                <asp:BoundField DataField="computer_name" HeaderText="Computer Name" />
                                                <asp:BoundField DataField="request_description" HeaderText="Request Description" />
                                                <asp:BoundField DataField="note" HeaderText="Note" />
                                                <asp:BoundField DataField="request_date" HeaderText="Request Date" />
                                                <asp:BoundField DataField="finish_date" HeaderText="Finish Date" />
                                                <asp:BoundField DataField="kode_barang" HeaderText="Code Item" />
                                                <asp:BoundField DataField="Item" HeaderText="Item" />
                                                <asp:BoundField DataField="jumlah_item" HeaderText="Quantity" />
                                                <asp:BoundField DataField="nik_itsupport" HeaderText="NIK Support" />
                                                <asp:BoundField DataField="SupportBy" HeaderText="Support By" />
                                                <asp:BoundField DataField="EmailSupport" HeaderText="EmailSupport" />
                                                <asp:BoundField DataField="status_req" HeaderText="Status Request" />
                                                <asp:BoundField DataField="status_approve" HeaderText="Status Approve" />
                                                <asp:BoundField DataField="nama_branch" HeaderText="Branch" />
                                                <asp:BoundField DataField="status_item" HeaderText="Status Item" />
                                            </Columns>
                                        </asp:GridView>

                                        <asp:GridView ID="TableFormAcceptance" runat="server" CssClass="table table-striped table-bordered zero-configuration table-hover text-nowrap" AutoGenerateColumns="False" Style="width: 100%"
                                            ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowCommand="TableFormAcceptance_RowCommand" OnRowDataBound="TableFormAcceptance_RowDataBound" OnSelectedIndexChanged="TableFormAcceptance_SelectedIndexChanged">
                                            <HeaderStyle BackColor="#06183d" ForeColor="White" />
                                            <Columns>
                                                <asp:TemplateField HeaderText="Action">
                                                    <ItemTemplate>
                                                        <asp:LinkButton runat="server" ID="btnReturnAcceptance" CommandName="Batal" CommandArgument="<%# Container.DataItemIndex %>" CssClass="btn buttonColorGridview" OnClick="btnReturnAcceptance_Click" ToolTip="Return"><i class="fa fa-exchange"></i> Return Item</asp:LinkButton>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="form_no" HeaderText="Form No." />
                                                <asp:BoundField DataField="request_date" HeaderText="Req.Date" />
                                                <asp:BoundField DataField="nik_received" HeaderText="NIK Requester" />
                                                <asp:BoundField DataField="RequestBy" HeaderText="RequestBy" />
                                                <asp:BoundField DataField="nik_acknowledged" HeaderText="NIK Acknowledged" />
                                                <asp:BoundField DataField="AcknowledgedBy" HeaderText="AcknowledgedBy" />
                                                <asp:BoundField DataField="nik_itsupport" HeaderText="NIK ITSupport" />
                                                <asp:BoundField DataField="SupportBy" HeaderText="SupportBy" />
                                                <asp:BoundField DataField="comp_name" HeaderText="Computer Name" />
                                                <asp:BoundField DataField="item" HeaderText="Item" />
                                                <asp:BoundField DataField="no_asset" HeaderText="Asset No." />
                                                <asp:BoundField DataField="type_merk" HeaderText="Type/Merk" />
                                                <asp:BoundField DataField="processor" HeaderText="Processor" />
                                                <asp:BoundField DataField="memory" HeaderText="Memory" />
                                                <asp:BoundField DataField="harddisk" HeaderText="Harddisk" />
                                                <asp:BoundField DataField="charger" HeaderText="Charger" />
                                                <asp:BoundField DataField="bag" HeaderText="Bag" />
                                                <asp:BoundField DataField="headset" HeaderText="Headset" />
                                                <asp:BoundField DataField="mouse" HeaderText="Mouse" />
                                                <asp:BoundField DataField="remaks" HeaderText="Remaks" />
                                                <asp:BoundField DataField="status" HeaderText="Status" />
                                                <asp:BoundField DataField="status_approve" HeaderText="Status Approve" />
                                                <asp:BoundField DataField="EmailSupport" HeaderText="EmailSupport" />
                                                <asp:BoundField DataField="EmailRequester" HeaderText="EmailRequester" />
                                                <asp:BoundField DataField="status_acceptance" HeaderText="Status Acceptance" />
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

    <!-- Return ReqItem modal -->
    <div class="modal fade bs-example-modal-lg" id="mdlReturnReqItem" tabindex="-1" role="dialog" aria-hidden="true">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">

                <div class="modal-header">
                    <h4 class="modal-title" id="myModalLabelReqItem">Input Data Return</h4>
                  <%--  <button type="button" class="close" data-dismiss="modal">
                        <span aria-hidden="true">×</span>
                    </button>--%>
                </div>
                <div class="modal-body">
                    <div class="row">
                        <asp:HiddenField ID="hlbReturnDate" runat="server" />
                        <asp:HiddenField ID="txtReturnNo" runat="server" />
                        <asp:HiddenField ID="txtReqType" runat="server" />
                        <asp:HiddenField ID="txtTicketNo" runat="server" />
                        <asp:HiddenField ID="txtGiven" runat="server" />
                        <asp:HiddenField ID="txtReciept" runat="server" />
                        <asp:HiddenField ID="txtNikGiven" runat="server" />
                        <asp:HiddenField ID="txtNikReciept" runat="server" />
                        <asp:HiddenField ID="txtEmailReciept" runat="server" />
                        <asp:HiddenField ID="txtEmailGiven" runat="server" />
                        <asp:HiddenField ID="txtEmailApprover" runat="server" />
                        <asp:HiddenField ID="txtKodeBarang" runat="server" />
                        <asp:HiddenField ID="txtApprovedBy" runat="server" />
                        <asp:HiddenField ID="txtReqDate" runat="server" />

                        <div class='col-sm-3'>
                            Item
					<div class="form-group">
                        <div class='input-group'>
                            <input runat="server" id="txtItem" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Item" required="required" disabled>
                        </div>
                    </div>
                        </div>
                        <div class='col-sm-3'>
                            Quantity
					<div class="form-group">
                        <div class='input-group'>
                            <input runat="server" id="txtQuantiy" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Quantity" required="required" disabled>
                        </div>
                    </div>
                        </div>
                        <div class='col-sm-6'>
                            Remaks
					<div class="form-group">
                        <div class='input-group'>
                            <input runat="server" id="txtRemaks" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Remaks">
                        </div>
                    </div>
                        </div>

                        <div class='col-sm-3'>

                            <%--<button type="button" onclick="<%=btnSaveYes.ClientID %>.click()" class="btn mb-1 btn-rounded btn-success">
				                <span class="btn-icon-left"><i class="fa fa-check color-success"></i> </span>Submit</button>
				                <asp:Button runat="server" Style="display: none;" ID="btnSaveYes" OnClick="btnSaveYes_Click"></asp:Button>--%>
                            <button type="button"  onclick="showTermsModal()" class="btn mb-1 buttonColor">
                                Submit
				         	<span class="btn-icon-right"><i class="fa fa-save"></i></span>
                            </button>
                            <asp:Button runat="server" Style="display: none;" ID="btnSaveYes" OnClick="btnSaveYes_Click"></asp:Button>

                        </div>

                                                        


                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn buttonColor" data-dismiss="modal">Close</button>
                </div>

            </div>
        </div>
    </div>

    <!-- Return ReqItem modal -->
    <div class="modal fade bs-example-modal-lg" id="mdlReturnReqAcceptance" tabindex="-1" role="dialog" aria-hidden="true">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">

                <div class="modal-header">
                    <h4 class="modal-title" id="myModalLabelReqAcceptance">Input Data Return</h4>
<%--                    <button type="button" class="close" data-dismiss="modal">
                        <span aria-hidden="true">×</span>
                    </button>--%>
                </div>
                <div class="modal-body">
                    <div class="row">
                        <asp:HiddenField ID="hlbReturnDateAcceptance" runat="server" />
                        <asp:HiddenField ID="txtReturnNoAcceptance" runat="server" />
                        <asp:HiddenField ID="txtReqTypeAcceptance" runat="server" />
                        <asp:HiddenField ID="txtTicketNoAcceptance" runat="server" />
                        <asp:HiddenField ID="txtGivenAcceptance" runat="server" />
                        <asp:HiddenField ID="txtRecieptAcceptance" runat="server" />
                        <asp:HiddenField ID="txtNikGivenAcceptance" runat="server" />
                        <asp:HiddenField ID="txtNikRecieptAcceptance" runat="server" />
                        <asp:HiddenField ID="txtEmailRecieptAcceptance" runat="server" />
                        <asp:HiddenField ID="txtEmailGivenAcceptance" runat="server" />
                        <asp:HiddenField ID="txtEmailApproverAcceptance" runat="server" />
                        <asp:HiddenField ID="txtKodeBarangAcceptance" runat="server" />
                        <asp:HiddenField ID="txtApprovedByAcceptance" runat="server" />
                        <asp:HiddenField ID="txtReqDateAcceptance" runat="server" />

                        <div class='col-sm-3'>
                            Item
					<div class="form-group">
                        <div class='input-group'>
                            <input runat="server" id="txtItemAcceptance" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Item" required="required" disabled>
                        </div>
                    </div>
                        </div>
                        <div class='col-sm-3'>
                            Quantity
					<div class="form-group">
                        <div class='input-group'>
<%--                            <input runat="server" id="txtQuantityAcceptance" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Quantity" disabled>--%>
                            <input runat="server" id="txtQuantityAcceptance" 
                               type="text"
                               oninput="this.value = this.value.replace(/[^0-9]/g, '')"
                               class="form-control input-rounded" 
                               value="0"
                               placeholder="Quantity" disabled>
                        </div>
                    </div>
                        </div> 
                        <div class='col-sm-6'>
                            Remaks
					<div class="form-group">
                        <div class='input-group'>
                            <input runat="server" id="txtRemaksAcceptance" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Remaks">
                        </div>
                    </div>
                        </div>

                        <div class='col-sm-3'>

                            <%--<button type="button" onclick="<%=btnSaveAcceptance.ClientID %>.click()" class="btn mb-1 btn-rounded btn-success">
				<span class="btn-icon-left"><i class="fa fa-check color-success"></i> </span>Submit</button>
				<asp:Button runat="server" Style="display: none;" ID="btnSaveAcceptance" OnClick="btnSaveAcceptance_Click"></asp:Button>--%>
                            <button type="button" onclick="<%=btnSaveAcceptance.ClientID %>.click()" class="btn mb-1 buttonColor">
                                Submit
				  	          <span class="btn-icon-right"><i class="fa fa-save"></i></span>
                            </button>
                            <asp:Button runat="server" Style="display: none;" ID="btnSaveAcceptance" OnClick="btnSaveAcceptance_Click"  OnClientClick="return validateRow(this);"></asp:Button>
                        </div>



                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn buttonColor" data-dismiss="modal">Close</button>

                </div>

            </div>
        </div>
    </div>

    <!--**********************************
			Modal New Acceptance
		***********************************-->
    <div class="modal fade bs-example-modal-lg" id="mdlAddNewAcceptance" tabindex="-1" role="dialog" aria-hidden="true" data-backdrop="false">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">
                <div class="modal-header">
                    <h4 class="modal-title" id="myModalLabel1">Create New Acceptance</h4>
                    <%--<button type="button" class="close" data-dismiss="modal"><span aria-hidden="true">×</span>
					</button>--%>
                </div>
                <div class="modal-body">
                    <div class="row">
                        <div class='col-sm-12'>
                            <fieldset class="scheduler-border">
                                <legend class="scheduler-border">Acceptance Declaration Form</legend>
                                <div class="control-group">
                                    <div class="row">
                                        <div class='col-sm-3'>
                                            Form No
										<div class="form-group">
                                            <div class='input-group'>
                                                <input runat="server" id="txtFormNo" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Form No" disabled>
                                            </div>
                                        </div>
                                        </div>

                                        <div class='col-sm-3'>
                                            Request Date
											<div class="form-group">
                                                <div class='input-group'>
                                                    <%--<input type="text" id="" data-validate-length-range="5,15" runat="server" class="form-control input-rounded datepicker1" placeholder="Request Date" >--%>
                                                    <input type="text" id="txtReqDateCreateAcceptance" data-validate-length-range="5,15" runat="server" class="form-control input-rounded datepicker1" placeholder="Request Date">
                                                </div>
                                            </div>
                                        </div>

                                        <div class='col-sm-6'></div>
                                        <div class='col-sm-3'>
                                            NIK
										<div class="form-group">
                                            <div class='input-group'>
                                                <input runat="server" id="txtNikRecivied" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Enter NIK">
                                            </div>
                                        </div>
                                        </div>

                                        <div class='col-sm-3'>
                                            Branch
											<div class="form-group">
                                                <div class='input-group'>
                                                    <asp:DropDownList ID="ddlBranch" class="form-control select2" AppendDataBoundItems="true"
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
                                        <div class='col-sm-6'></div>
                                        <div class='col-sm-3'>
                                            Item
										<div class="form-group">
                                            <div class='input-group'>
                                                <asp:DropDownList ID="ddlItem" class="form-control custom-select mr-sm-2" AppendDataBoundItems="true"
                                                    runat="server" OnSelectedIndexChanged="ddlItem_SelectedIndexChanged">
                                                    <asp:ListItem Enabled="true" Text="Select Item" Value="-1"></asp:ListItem>
                                                    <asp:ListItem Text="LAPTOP" Value="1"></asp:ListItem>
                                                    <asp:ListItem Text="PC" Value="2"></asp:ListItem>
                                                    <asp:ListItem Text="PHONE" Value="3"></asp:ListItem>
                                                    <asp:ListItem Text="PRINTER" Value="4"></asp:ListItem>
                                                    <asp:ListItem Text="MODEM" Value="4"></asp:ListItem>

                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                        </div>

                                        <div class='col-sm-3'>
                                            Computer Name/IMEI
										<div class="form-group">
                                            <div class='input-group'>
                                                <input runat="server" id="txtCompName" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Computer Name/IMEI">
                                            </div>
                                        </div>
                                        </div>

                                        <div class='col-sm-3'>
                                            No.Asset/SN
										<div class="form-group">
                                            <div class='input-group'>
                                                <input runat="server" id="txtNoAsset" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="No.Asset/SN">
                                            </div>
                                        </div>
                                        </div>

                                        <div class='col-sm-3'>
                                            Type/Merk
										<div class="form-group">
                                            <div class='input-group'>
                                                <input runat="server" id="txtType" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Type/Merk">
                                            </div>
                                        </div>
                                        </div>
                                        <div class='col-sm-3'>
                                            Processor
										<div class="form-group">
                                            <div class='input-group'>
                                                <input runat="server" id="txtProcessor" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Processor">
                                            </div>
                                        </div>
                                        </div>

                                        <div class='col-sm-3'>
                                            Memory/RAM
										<div class="form-group">
                                            <div class='input-group'>
                                                <input runat="server" id="txtMemmory" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Memory/RAM">
                                            </div>
                                        </div>
                                        </div>

                                        <div class='col-sm-3'>
                                            Harddisk/SSD
										<div class="form-group">
                                            <div class='input-group'>
                                                <input runat="server" id="txtHdd" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Harddisk/SSD">
                                            </div>
                                        </div>
                                        </div>

                                        <div class='col-sm-3'>
                                            Type of Accessoriess
										<div class="form-group">
                                            <div class='input-group'>
                                                <div class="form-check mb-3">
                                                    <label>
                                                        <asp:CheckBox runat="server" ID="ckCharger" />CHARGER</label>
                                                </div>
                                                <div class="form-check mb-3">
                                                    <label>
                                                        <asp:CheckBox runat="server" ID="ckBag" />BAG</label>
                                                </div>
                                                <div class="form-check mb-3">
                                                    <label>
                                                        <asp:CheckBox runat="server" ID="ckMouse" />MOUSE</label>
                                                </div>
                                                <div class="form-check mb-3">
                                                <label>
                                                    <asp:CheckBox runat="server" ID="ckheadset" />HEADSET</label>
                                                </div>
                                            </div>
                                        </div>
                                        </div>
                                        <div class='col-sm-4'>
                                            Additional Aplication
										<div class="form-group">
                                            <div class='input-group'>
                                                <div class="form-check mb-3">
                                                    <label>
                                                        <asp:CheckBox runat="server" ID="ckIntune" />INTUNE</label>
                                                </div>
                                                <div class="form-check mb-3">
                                                    <label>
                                                        <asp:CheckBox runat="server" ID="ckOffice365" />OFFICE 365</label>
                                                </div>
                                                <div class="form-check mb-3">
                                                    <label>
                                                        <asp:CheckBox runat="server" ID="ckOther" />OTHER</label>
                                                </div>

                                            </div>
                                        </div>
                                        </div>
                                        <div class='col-sm-12'>
                                            Remaks
										<div class="form-group">
                                            <div class='input-group'>
                                                <input runat="server" id="txtRemaksCreateAcceptance" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Remaks">
                                            </div>
                                        </div>
                                        </div>
                                        <div class='col-sm-3'>
                                            Acknowledged by
										<div class="input-group">
                                            <asp:DropDownList ID="ddlAcknowledge" class="selectpicker form-control" data-show-subtext="true" data-live-search="true" AppendDataBoundItems="true" AutoPostBack="true"
                                                runat="server" OnSelectedIndexChanged="ddlAcknowledge_SelectedIndexChanged">
                                                <asp:ListItem Text="" Value=""></asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                        </div>

                                        <div class='col-sm-3'>
                                            Given By
									<div class="form-group">
                                        <div class='input-group'>
                                            <asp:DropDownList ID="ddlGivenBy" class="selectpicker form-control" data-show-subtext="true" data-live-search="true" AppendDataBoundItems="true" AutoPostBack="true"
                                                runat="server" OnSelectedIndexChanged="ddlGivenBy_SelectedIndexChanged">
                                                <asp:ListItem Text="" Value=""></asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                        </div>

                                    </div>
                                </div>
                            </fieldset>
                        </div>
                    </div>
                </div>

                <div class="modal-footer">
                    <button type="button" onclick="<%=btnSubmitAcceptance.ClientID %>.click()" class="btn mb-1 buttonColor">
                        Submit <span class="btn-icon-right">
                            <i class="fa fa-save"></i></span>
                    </button>
                    <asp:Button runat="server" Style="display: none;" ID="btnSubmitAcceptance" OnClick="btnSubmitAcceptance_Click"></asp:Button>
                    <button type="button" onclick="<%=btnCloseModalNewAcceptance.ClientID %>.click()" class="btn mb-1 buttonColor">
                        Close <span class="btn-icon-right">
                            <i class="fa fa-close"></i></span>
                    </button>
                    <asp:Button runat="server" Style="display: none;" ID="btnCloseModalNewAcceptance" OnClick="btnCloseModalNewAcceptance_Click"></asp:Button>
                    <%--<button type="button" data-dismiss="modal" class="btn mb-1 buttonColor">Close <span class="btn-icon-right">
					<i class="fa fa-close"></i></span></button>--%>
                </div>
            </div>
        </div>
    </div>

    <!--**********************************
			Modal New Req Item
		***********************************-->
    <div class="modal fade bs-example-modal-lg" id="mdlAddNewReqItem" tabindex="-1" role="dialog" aria-hidden="true" data-backdrop="false">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">
                <div class="modal-header">
                    <h4 class="modal-title" id="myModalLabel1a">New Request Item Form</h4>
                    <%--<button type="button" class="close" data-dismiss="modal"><span aria-hidden="true">×</span>
					</button>--%>
                </div>
                <div class="modal-body">
                    <div class="row">
                        <div class='col-sm-12'>
                            <fieldset class="scheduler-border">
                                <legend class="scheduler-border">Request Item Form</legend>
                                <div class="control-group">
                                    <div class="row">
                                        <div class='col-sm-3'>
                                            Ticket No.
											<div class="form-group">
                                                <div class='input-group'>
                                                    <input runat="server" id="txtTicketNoReqItem" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Ticket No" disabled>
                                                </div>
                                            </div>
                                        </div>
                                        <div class='col-sm-3'>
                                            Request Date
											<div class="form-group">
                                                <div class='input-group'>
                                                    <%--<input type="text" id="" data-validate-length-range="5,15" runat="server" class="form-control input-rounded datepicker1" placeholder="Request Date" >--%>
                                                    <input type="text" id="txtReqDateReqItem" data-validate-length-range="5,15" runat="server" class="form-control input-rounded datepicker1" placeholder="Request Date">
                                                </div>
                                            </div>
                                        </div>
                                        <div class='col-sm-3'>
                                            Finish Date
											<div class="form-group">
                                                <div class='input-group'>
                                                    <%--<input type="text" id="" data-validate-length-range="5,15" runat="server" class="form-control input-rounded datepicker1" placeholder="Request Date" >--%>
                                                    <input type="text" id="txtFinishDate" data-validate-length-range="5,15" runat="server" class="form-control input-rounded datepicker1" placeholder="Finish Date">
                                                </div>
                                            </div>
                                        </div>
                                        <div class='col-sm-3'></div>
                                        <div class='col-sm-3'>
                                            Computer Name
											<div class="form-group">
                                                <div class='input-group'>
                                                    <input runat="server" id="txtCompNameReqItem" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Computer Name">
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
                                                    <input runat="server" id="txtNamaBarang" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Item" disabled>
                                                    <div class="input-group-append">
                                                        <button type="button" class="btn buttonColor" onclick="<%=btnItemNew.ClientID %>.click()">
                                                            <i class="fa fa-plus-circle"></i>Add New Item</button>
                                                        <asp:Button runat="server" Style="display: none;" ID="btnItemNew" OnClick="btnItemNew_Click"></asp:Button>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>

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
                                                    <textarea class="form-control h-150px" rows="2" id="txtNoteReqItem" runat="server"></textarea>
                                                </div>
                                            </div>
                                        </div>
                                        <div class='col-sm-3'>
                                            Approved by
											<div class="input-group">
                                                <asp:DropDownList ID="ddlApproved" CssClass="form-control selectpicker" data-show-subtext="true" data-live-search="true" AppendDataBoundItems="true" AutoPostBack="true"
                                                    runat="server" OnSelectedIndexChanged="ddlApproved_SelectedIndexChanged">
                                                    <asp:ListItem Text="" Value=""></asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                        </div>

                                        <div class='col-sm-3'>
                                            IT Support
										<div class="form-group">
                                            <div class='input-group'>
                                                <asp:DropDownList ID="ddlITSupport" class="selectpicker form-control" data-show-subtext="true" data-live-search="true" AppendDataBoundItems="true" AutoPostBack="true"
                                                    runat="server" OnSelectedIndexChanged="ddlITSupport_SelectedIndexChanged">
                                                    <asp:ListItem Text="" Value=""></asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                        </div>
                                        <div class='col-sm-3'>
                                            Requester
										<div class="form-group">
                                            <div class='input-group'>
                                                <asp:DropDownList ID="ddlRequester" class="selectpicker form-control" data-show-subtext="true" data-live-search="true" AppendDataBoundItems="true" AutoPostBack="true"
                                                    runat="server" OnSelectedIndexChanged="ddlRequester_SelectedIndexChanged">
                                                    <asp:ListItem Text="" Value=""></asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                        </div>
                                    </div>
                                </div>
                            </fieldset>
                        </div>
                    </div>
                </div>

                <div class="modal-footer">
                    <button type="button" onclick="<%=btnSubmitReqItem.ClientID %>.click()" class="btn mb-1 buttonColor">
                        Submit <span class="btn-icon-right">
                            <i class="fa fa-check"></i></span>
                    </button>
                    <asp:Button runat="server" Style="display: none;" ID="btnSubmitReqItem" OnClick="btnSubmitReqItem_Click"></asp:Button>
                    <button type="button" onclick="<%=btnCloseModalNewReqItem.ClientID %>.click()" class="btn mb-1 buttonColor">
                        Close <span class="btn-icon-right">
                            <i class="fa fa-close"></i></span>
                    </button>
                    <asp:Button runat="server" Style="display: none;" ID="btnCloseModalNewReqItem" OnClick="btnCloseModalNewReqItem_Click"></asp:Button>
                </div>
            </div>
        </div>
    </div>

    <!-- Item modal -->
    <div class="modal fade" id="mdlBarang" tabindex="-1" role="dialog" aria-hidden="true">
        <div class="modal-dialog mw-100">
            <div class="modal-content container">

                <div class="modal-header">
                    <h4 class="modal-title" id="myModalLabel">List Item</h4>
                    <%--<button type="button" class="close" data-dismiss="modal"><span aria-hidden="true">×</span>
						  </button>--%>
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
                    <button type="button" onclick="<%=btnCloseModalTableItem.ClientID %>.click()" class="btn mb-1 buttonColor">
                        Close <span class="btn-icon-right">
                            <i class="fa fa-close"></i></span>
                    </button>
                    <asp:Button runat="server" Style="display: none;" ID="btnCloseModalTableItem" OnClick="btnCloseModalTableItem_Click"></asp:Button>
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
</asp:Content>
