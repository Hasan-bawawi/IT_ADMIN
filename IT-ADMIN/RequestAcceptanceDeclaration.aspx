<%@ Page Title="" Language="C#" MasterPageFile="~/Layout.Master" AutoEventWireup="true" CodeBehind="RequestAcceptanceDeclaration.aspx.cs" Inherits="IT_ADMIN.RequestAcceptanceDeclaration" EnableEventValidation="false" Async="true" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=15.0.0.0, Culture=neutral, PublicKeyToken=89845DCD8080CC91" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script>
        function myPopup(myURL, title, myWidth, myHeight) {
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
    </style>
    <link href="vendors/sweetalert.css" rel="stylesheet" />

    <script type="text/javascript">
        function FuncSave() {
            swal({
                title: 'Save Success',
                text: 'Request Form Successfully Submit',
                timer: '5000',
                type: 'success',
                showConfirmButton: false,
                html: true,
            },
                function redirect() {
                    window.location.href = 'RequestAcceptanceDeclaration.aspx';
                }
            );
        }
    </script>
    <script type="text/javascript">
        function FuncUpdate() {
            swal({
                title: 'Update Success',
                text: 'Request form has been Updated',
                timer: '2000',
                type: 'success',
                showConfirmButton: false,
                html: true,
            },
                function redirect() {
                    window.location.href = 'RequestAcceptanceDeclaration.aspx';
                }
            );
        }
    </script>
    <script type="text/javascript">
        function FailedSend() {
            swal({
                title: 'Send Failed',
                text: 'Data success saved, Email send erorr!',
                timer: '2000',
                type: 'error',
                showConfirmButton: false,
                html: true,
            },
                function redirect() {
                    window.location.href = 'RequestAcceptanceDeclaration.aspx';
                }
            );
        }
    </script>
<%--    <script type="text/javascript">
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
    </script>--%>
     <script type="text/javascript">

         function handleClientClick() {

         debugger 

         var ddlitem = document.getElementById("<%= ddlItem.ClientID %>");
         var CompName = document.getElementById("<%= txtCompName.ClientID %>");
         var NoAsset = document.getElementById("<%= txtNoAsset.ClientID %>");
         var Type = document.getElementById("<%= txtType.ClientID %>");
         var Processor = document.getElementById("<%= txtProcessor.ClientID %>");
         var Memory = document.getElementById("<%= txtMemmory.ClientID %>");
         var hdd = document.getElementById("<%= txtHdd.ClientID %>");
         var remarks = document.getElementById("<%= txtRemaks.ClientID %>");
         var received = document.getElementById("<%= txtReceivedBy.ClientID %>");
         var approver = document.getElementById("<%= txtApprover.ClientID %>");
         

         if (!ddlitem  || !CompName || !NoAsset || !Type || !Processor || !Memory || !hdd || !remarks || !received || !approver) return;

         var trimmedcompname = CompName.value.trim();
         var trimmednoasset = NoAsset.value.trim();
         var trimtype = Type.value.trim();
         var trimprocs = Processor.value.trim();
         var trimmemory = Memory.value.trim();
         var trimhdd = hdd.value.trim();
         var trimremarks = remarks.value.trim();
         var trimreceived = received.value.trim();
         var trimapprver = approver.value.trim();
         var trimddlitem = ddlitem.value.trim();
   
         var isValid = true; // flag

             // ===== Finish Date =====
        if (trimddlitem === "") {
          ddlitem.style.setProperty("border", "3px solid red", "important");
          isValid = false;
        } else {
           ddlitem.style.setProperty("border", "", "important");
        }


         // ===== Finish Date =====
         if (trimmedcompname === "") {
             CompName.style.setProperty("border", "3px solid red", "important");
             isValid = false;
         } else {
             CompName.style.setProperty("border", "", "important");
         }

         // ===== Item Code =====
         if (trimmednoasset === "") {
             NoAsset.style.setProperty("border", "3px solid red", "important");
             isValid = false;
         } else {
             NoAsset.style.setProperty("border", "", "important");
         }

         // ===== Note =====
         if (trimtype === "") {
             Type.style.setProperty("border", "3px solid red", "important");
             isValid = false;
         } else {
             Type.style.setProperty("border", "", "important");
         }


         if (trimprocs === "") {
             Processor.style.setProperty("border", "3px solid red", "important");
             isValid = false;
         } else {
             Processor.style.setProperty("border", "", "important");
         }

         if (trimmemory === "") {
             Memory.style.setProperty("border", "3px solid red", "important");
             isValid = false;
         } else {
             Memory.style.setProperty("border", "", "important");
         }


         if (trimhdd === "") {
             hdd.style.setProperty("border", "3px solid red", "important");
             isValid = false;
         } else {
             hdd.style.setProperty("border", "", "important");
         }


         if (trimremarks === "") {
             remarks.style.setProperty("border", "3px solid red", "important");
             isValid = false;
         } else {
             remarks.style.setProperty("border", "", "important");
         }


         if (trimreceived === "") {
             received.style.setProperty("border", "3px solid red", "important");
             isValid = false;
         } else {
             received.style.setProperty("border", "", "important");
         }


         if (trimapprver === "") {
             approver.style.setProperty("border", "3px solid red", "important");
             isValid = false;
         } else {
             approver.style.setProperty("border", "", "important");
         }


         // Kalau ada yg salah → fokus ke yg pertama kosong
         if (!isValid) {
             if (trimmedcompname === "") Findate.focus();
             else if (trimddlitem === "") ddlitem.focus();
             else if (trimmednoasset === "") itmcode.focus();
             else if (trimtype === "") code.focus();
             else if (trimprocs === "") code.focus();
             else if (trimmemory === "") code.focus();
             else if (trimhdd === "") code.focus();
             else if (trimremarks === "") code.focus();
             else if (trimreceived === "") code.focus();
             else if (trimapprver === "") code.focus();

             return;
         }

         // Semua valid → lanjut submit
         ShowLoading();
             document.getElementById("<%= btnSave.ClientID %>").click()
                 ;
         }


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
            <h1 class="page-header text-overflow" style="color: white;">Acceptance Declaration</h1>
        </div>
        <ol class="breadcrumb">
            <li class="breadcrumb-item"><a href="javascript:void(0)">Request Form</a></li>
            <li class="breadcrumb-item active"><a>Acceptance Declaration (Admin Panel)</a></li>
        </ol>
    </div>

    <div hidden="hidden">
        <asp:HiddenField ID="lblNamaBranch" runat="server" />
        <asp:HiddenField ID="hlbID" runat="server" />
        <asp:HiddenField ID="hlbnikreceived" runat="server" />
        <asp:HiddenField ID="hlbnikapprover" runat="server" />
        <asp:HiddenField ID="hlbnikgiven" runat="server" />
        <asp:HiddenField ID="hlbemailapprover" runat="server" />
        <asp:HiddenField ID="hlbJmlStock" runat="server" />
        <asp:HiddenField ID="hlbStatusItem" runat="server" />
        <asp:HiddenField ID="hlbEmailreceivedr" runat="server" />
        <asp:HiddenField ID="hlbemailgiven" runat="server" />
        <asp:HiddenField ID="hlbTittle" runat="server" />
        <asp:HiddenField ID="hlbBranch" runat="server" />
        <asp:HiddenField ID="hlbGivenBy" runat="server" />

        <asp:HiddenField ID="hlbRequester" runat="server" />
        <asp:HiddenField ID="hlbTicketNo" runat="server" />
        <asp:HiddenField ID="hlbSuperior" runat="server" />
        <asp:HiddenField ID="hlbFillingDate" runat="server" />
        <asp:HiddenField ID="hlbSystemOwner" runat="server" />
        <asp:HiddenField ID="hlbNote" runat="server" />
        <asp:HiddenField ID="hlbEmail" runat="server" />
        <asp:HiddenField ID="txtFormNo" runat="server" />
    </div>
    <div hidden="hidden">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <rsweb:ReportViewer ID="ReportViewerAcceptanceDeclaration" runat="server" Width="100%" Height="100%">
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
                                    <legend class="scheduler-border">ACCEPTANCE OF IT EQUIPMENT DECLARATION</legend>
                                    <div class="control-group">
                                        <div class="row">
                                            <asp:HiddenField ID="HiddenField1" runat="server" />
                                            <div class='col-sm-3'>
                                                Request Date
											<div class="form-group">
                                                <div class='input-group'>
                                                    <%--<input type="text" id="" data-validate-length-range="5,15" runat="server" class="form-control input-rounded datepicker1" placeholder="Request Date" >--%>
                                                    <input runat="server" id="txtReqDate" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Request Date" required="required" disabled>
                                                </div>
                                            </div>
                                            </div>
<%--                                            <div class='col-sm-3'>
                                                Form No
											<div class="form-group">
                                                <div class='input-group'>
                                                    <input runat="server" id="txtFormNo" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Form No" required="required" disabled>
                                                </div>
                                            </div>
                                            </div>--%>
                                            <div class='col-sm-4'>
                                                &nbsp;
											<div class="form-group">
                                                <div class='input-group' runat="server" id="AddNew_">
                                                    <button type="button" onclick="<%=btnNew.ClientID %>.click()" class="btn mb-1 buttonColor">
                                                        New
													<span class="btn-icon-right"><i class="fa fa-plus-circle"></i></span>
                                                    </button>
                                                    <asp:Button runat="server" Style="display: none;" ID="btnNew" OnClick="btnNew_Click"></asp:Button>

                                                  <%--<div runat="server" id="btnCreateAcceptance">--%>
                                                    <button type="button" class="btn mb-1 ml-3 buttonColor" onclick="<%=btnNewAcceptance.ClientID %>.click()">
                                                        Old Item Acceptance
                                                     <span class="btn-icon-right"><i class="fa fa-plus-circle"></i></span>
                                                    </button>
                                                    <asp:Button runat="server" Style="display: none;" ID="btnNewAcceptance" OnClientClick="myPopup('input-new-acceptance-declaration.aspx','TimeTable', 900, 715);"></asp:Button>
                                                  <%--</div>--%>


                                                </div>
                                            </div>
                                            </div>

                                            <div class='col-sm-3'></div>
                                            <div class='col-sm-3'>
                                                Item
											<div class="form-group">
                                                <div class='input-group'>
                                                    <asp:DropDownList ID="ddlItem" class="form-control custom-select mr-sm-2" AppendDataBoundItems="true"
                                                        runat="server" OnSelectedIndexChanged="ddlItem_SelectedIndexChanged">
                                                        <asp:ListItem Enabled="true" Text="Select Item" Value=""></asp:ListItem>
                                                        <asp:ListItem Text="LAPTOP" Value="1"></asp:ListItem>
                                                        <asp:ListItem Text="PC" Value="2"></asp:ListItem>
                                                        <asp:ListItem Text="PHONE" Value="3"></asp:ListItem>
                                                        <asp:ListItem Text="PRINTER" Value="4"></asp:ListItem>
                                                        <asp:ListItem Text="PROJECTOR" Value="5"></asp:ListItem>
                                                        <asp:ListItem Text="MODEM" Value="6"></asp:ListItem>
                                                        <asp:ListItem Text="SPEAKER" Value="7"></asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                            </div>
                                            <div class='col-sm-3'>
                                                Computer Name/IMEI
											<div class="form-group">
                                                <div class='input-group'>
                                                    <input runat="server" id="txtCompName" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Computer Name/IMEI"> <%-- required="required"--%>
                                                </div>
                                            </div>
                                            </div>

                                            <div class='col-sm-2'>
                                                No.Asset/SN
											<div class="form-group">
                                                <div class='input-group'>
                                                    <input runat="server" id="txtNoAsset" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="No.Asset/SN" > <%--required="required"--%>
                                                </div>
                                            </div>
                                            </div>

                                            <div class='col-sm-4'>
                                                Type/Merk
											<div class="form-group">
                                                <div class='input-group'>
                                                    <input runat="server" id="txtType" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Type/Merk" > <%--required="required"--%>
                                                </div>
                                            </div>
                                            </div>

                                            <div class='col-sm-3'>
                                                Processor
											<div class="form-group">
                                                <div class='input-group'>
                                                    <input runat="server" id="txtProcessor" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Processor" > <%--required="required"--%>
                                                </div>
                                            </div>
                                            </div>

                                            <div class='col-sm-3'>
                                                Memory/RAM
											<div class="form-group">
                                                <div class='input-group'>
                                                    <input runat="server" id="txtMemmory" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Memory/RAM" > <%--required="required"--%>
                                                </div>
                                            </div>
                                            </div>
                                            <div class='col-sm-2'>
                                                Harddisk/SSD
											<div class="form-group">
                                                <div class='input-group'>
                                                    <input runat="server" id="txtHdd" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Harddisk/SSD" > <%--required="required"--%>
                                                </div>
                                            </div>
                                            </div>

                                            <div class='col-sm-4'>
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
                                                            <asp:CheckBox runat="server" ID="ckHeadset" />HEADSET</label>
                                                    </div>

                                                </div>
                                            </div>
                                            </div>

                                            <div class='col-sm-8'>
                                                Remaks
											<div class="form-group">
                                                <div class='input-group'>
                                                    <%--<input runat="server" id="" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Remaks" required="required" >--%>
                                                    <textarea class="form-control h-150px" rows="2" id="txtRemaks" runat="server"></textarea>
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

                                            <div class='col-sm-3'>
                                                User Received
											<div class="input-group" runat="server" id="Received_">

                                                <input runat="server" id="txtReceivedBy" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="User Received"  disabled> <%--required="required"--%>
                                                <div class="input-group-append" >
                                                    <button type="button" class="btn buttonColor" onclick="<%=btnReceived.ClientID %>.click()">
                                                        <i class="fa fa-plus-circle"></i>Add</button>
                                                    <asp:Button runat="server" Style="display: none;" ID="btnReceived" OnClick="btnReceived_Click"></asp:Button>
                                                </div>
                                            </div>
                                            </div>

                                            <div class='col-sm-3'>
                                                Acknowledged by
											<div class="input-group" runat="server" id="App_">

                                                <input runat="server" id="txtApprover" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Acknowledged by"  disabled> <%--required="required"--%>
                                                <div class="input-group-append" >
                                                    <button type="button" class="btn buttonColor" onclick="<%=btnApp.ClientID %>.click()">
                                                        <i class="fa fa-plus-circle"></i>Add</button>
                                                    <asp:Button runat="server" Style="display: none;" ID="btnApp" OnClick="btnApp_Click"></asp:Button>
                                                </div>
                                            </div>
                                            </div>


                                            <div class='col-sm-3'>
                                                Given By
											<div class="form-group">
                                                <div class='input-group'>
                                                    <input runat="server" id="txtGiven" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Given By" required="required" disabled>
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
                                            <div class='col-sm-12'></div>
                                            <div class='col-sm-12 mt-3' runat="server" id="Save_">
                                                <button type="button"  onclick="handleClientClick()"  class="btn mb-1 buttonColor"><%-- onclick="<%=btnSave.ClientID %>.click()"--%>
                                                    Save
											    <span class="btn-icon-right"><i class="fa fa-save"></i></span>
                                                </button>
                                                <asp:Button runat="server" Style="display: none;" ID="btnSave" OnClick="btnSave_Click" OnClientClick="ShowLoading()" ></asp:Button>

                                                <button type="button" onclick="<%=btnback.ClientID %>.click()" class="btn mb-1 ml-2 btn-danger">
                                                    Cancel
                                                <span class="btn-icon-right"><i class="fa fa-times"></i></span>
                                                </button>
                                                <asp:Button runat="server" Style="display: none;" ID="btnback" OnClick="btnback_Click" ></asp:Button>

<%--                                                <asp:Button runat="server" ID="btnSave"  OnClick="btnSave_Click" OnClientClick="ShowLoading()" />--%>

<%--                                             <button type="button" onclick="<%=btnUpdate.ClientID %>.click()" class="btn mb-1 buttonColor">
                                                    Update
											    <span class="btn-icon-right"><i class="fa fa-refresh"></i></span>
                                                </button>
                                                <asp:Button runat="server" Style="display: none;" ID="btnUpdate" OnClick="btnUpdate_Click" OnClientClick="ShowLoading()"></asp:Button>--%>
                                            </div>
                                        </div>
                                    </div>
                                </fieldset>
                            </div>
<%--                            <div class='col-sm-12'>
                                <fieldset class="scheduler-border">
                                    <legend class="scheduler-border">LIST FORM USER ACCEPTANCE OF IT EQUIPMENT DECLARATION</legend>
                                    <div runat="server" id="btnCreateAcceptance">
                                        <button type="button" class="btn buttonColor" onclick="<%=btnNewAcceptance.ClientID %>.click()">
                                            <i class="fa fa-edit"></i>Create Acceptance For Old Item</button>
                                        <asp:Button runat="server" Style="display: none;" ID="btnNewAcceptance" OnClientClick="myPopup('input-new-acceptance-declaration.aspx','TimeTable', 900, 715);"></asp:Button>
                                    </div>
                                    <div class="table-responsive">
                                        <asp:GridView ID="TableFormAcceptance" runat="server" CssClass="table table-striped table-bordered zero-configuration table-hover text-nowrap" AutoGenerateColumns="False" Style="width: 100%"
                                            ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowCommand="TableFormAcceptance_RowCommand" OnRowDataBound="TableFormAcceptance_RowDataBound" OnSelectedIndexChanged="TableFormAcceptance_SelectedIndexChanged">
                                            <HeaderStyle BackColor="#06183d" ForeColor="White" />
                                            <Columns>
                                                <asp:TemplateField HeaderText="Edit">
                                                    <ItemTemplate>
                                                        <asp:LinkButton runat="server" ID="btnEdit" CommandName="Ubah" CommandArgument="<%# Container.DataItemIndex %>" CssClass="btn buttonColorGridview" OnClick="btnEdit_Click" ToolTip="Edit"><i class="fa fa-edit"></i> Edit</asp:LinkButton>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Cancel">
                                                    <ItemTemplate>
                                                        <asp:LinkButton runat="server" ID="btnCancel" CommandName="Batal" CommandArgument="<%# Container.DataItemIndex %>" CssClass="btn buttonColorGridview" OnClick="btnCancel_Click" OnClientClick="ShowLoading()" ToolTip="Cancel"><i class="fa fa-remove"></i> Cancel Form</asp:LinkButton>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                               
                                                <asp:CommandField ShowSelectButton="True" buttontype="Image" HeaderText="Cancel Form" SelectImageUrl="~/images/cancel.png" SelectText="Edit" ControlStyle-ForeColor="Blue"/>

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
                                                <asp:BoundField DataField="mouse" HeaderText="Mouse" />
                                                <asp:BoundField DataField="remaks" HeaderText="Remaks" />
                                                <asp:BoundField DataField="status" HeaderText="Status" />
                                                <asp:BoundField DataField="status_approve" HeaderText="Status Approve" />
                                                <asp:BoundField DataField="EmailSupport" HeaderText="EmailSupport" />
                                                <asp:BoundField DataField="EmailRequester" HeaderText="EmailRequester" />
                                                <asp:BoundField DataField="nama_branch" HeaderText="Branch" />
                                                <asp:BoundField DataField="status_acceptance" HeaderText="Status Acceptance" />
                                                <asp:BoundField DataField="intune" HeaderText="Intune" />
                                                <asp:BoundField DataField="office_365" HeaderText="Office 365" />
                                                <asp:BoundField DataField="other" HeaderText="Other" />
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </fieldset>
                            </div>--%>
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
                    <h4 class="modal-title" id="myModalLabel1">List Acknowledged</h4>
                    <button type="button" class="close" data-dismiss="modal">
                        <span aria-hidden="true">×</span>
                    </button>
                </div>
                <div class="modal-body">
                    <div class="x_content">
                        <div class="row">
                            <div class="col-sm-12">
                                <div class="card-box table-responsive">


                                    <asp:GridView ID="TableAcknowledged" runat="server" CssClass="table table-striped table-bordered zero-configuration text-nowrap" AutoGenerateColumns="False" Style="width: 100%"
                                        ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowDataBound="TableAcknowledged_RowDataBound" OnRowCommand="TableAcknowledged_RowCommand"
                                        OnSelectedIndexChanged="TableAcknowledged_SelectedIndexChanged">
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

    <!-- TableUserReceived modal -->
    <div class="modal fade bs-example-modal-lg" id="mdlUserAll" tabindex="-1" role="dialog" aria-hidden="true">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">

                <div class="modal-header">
                    <h4 class="modal-title" id="myModalLabel3">List User</h4>
                    <button type="button" class="close" data-dismiss="modal">
                        <span aria-hidden="true">×</span>
                    </button>
                </div>
                <div class="modal-body">
                    <div class="x_content">
                        <div class="row">
                            <div class="col-sm-12">
                                <div class="card-box table-responsive">


                                    <asp:GridView ID="TableUserReceived" runat="server" CssClass="table table-striped table-bordered zero-configuration text-nowrap" AutoGenerateColumns="False" Style="width: 100%"
                                        ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowDataBound="TableUserReceived_RowDataBound" OnRowCommand="TableUserReceived_RowCommand"
                                        OnSelectedIndexChanged="TableUserReceived_SelectedIndexChanged">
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

    <!-- TableAcceptance modal -->
    <div class="modal fade bs-example-modal-lg" id="mdlEdit" tabindex="-1" role="dialog" aria-hidden="true">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">

                <div class="modal-header">
                    <h4 class="modal-title" id="myModalLabel38">Form Detail</h4>
                    <button type="button" class="close" data-dismiss="modal">
                        <span aria-hidden="true">×</span>
                    </button>
                </div>
                <div class="modal-body">
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-dismiss="modal">Close</button>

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
</asp:Content>
