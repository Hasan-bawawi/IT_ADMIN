<%@ Page Title="" Language="C#" MasterPageFile="~/Layout.Master" AutoEventWireup="true" CodeBehind="ItemOut.aspx.cs" Inherits="IT_ADMIN.ItemOut" EnableEventValidation="false" Async="true" %>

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

       /* .buttonColor2 { background-color: #06183d; color: white; }

        .buttonColor2:hover {
                background-color: #ff6d10;
                color: white;
         }*/

        .buttonColorGridview {
            background-color: #ff6d10;
            color: white;
        }

        .buttonColorGridview:hover {
            background-color: #06183d;
            color: white;
        }
        .action-cell {
             display: flex;
             justify-content: center;   
             align-items: center;       
             height: 100%;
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

         .btn-send-grey{

           background-color: #a0a0a0;
           color: black;
           border: none;
         }
         .btn-send-grey:hover {
     
            background-color: #d3d3d3;
            color: black;
 
         }
    </style>
    <link href="vendors/sweetalert.css" rel="stylesheet" />
    <script type="text/javascript" src="vendors/date/JS/jquery-1.10.2.min.js"></script>
    <script src="plugins/tables/js/datatable/dataTables.fixedColumns.min.js"></script>
    <script src="plugins/tables/js/datatable/dataTables.fixedColumns.js"></script>
    <script type="text/javascript">
        $(document).ready(function () {
            $(".grid").DataTable(
                {
                    scrollY: "500px",
                    scrollX: true,
                    scrollCollapse: true,
                    paging: true
                    //fixedColumns: {
                    //	left: 2
                    //}

                });
        });
    </script>
    <script type="text/javascript">
        function isNumberKey(evt) {
            var charCode = (evt.which) ? evt.which : evt.keyCode
            if (charCode > 31 && (charCode < 48 || charCode > 57))
                return false;
            return true;
        }
    </script>

    <script>
        $(document).ready(function () {
            $(".datepicker1").datepicker({ format: 'mm/dd/yyyy', autoclose: true, todayBtn: 'linked' })
        });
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
                    window.location.href = 'ItemOut.aspx';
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
                    window.location.href = 'ItemOut.aspx';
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
                    window.location.href = 'ItemOut.aspx';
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
                     window.location.href = 'ItemOut.aspx';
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
        function OutOfStock() {
            swal('Save Failed!', 'OUT OF STOCK', 'error');
        }
    </script>
    <script type="text/javascript">

        function handleClientClick() {
            var code = document.getElementById("<%= txtNote.ClientID %>");
            var itmcode = document.getElementById("<%= txtKodeBarang.ClientID %>");
            var Findate = document.getElementById("<%= txtFinishDate.ClientID %>");

            if (!code || !itmcode || !Findate) return;

            var trimmedValue = code.value.trim();
            var trimmedItemCode = itmcode.value.trim();
            var trimFindate = Findate.value.trim();

            var isValid = true; // flag

            // ===== Finish Date =====
            if (trimFindate === "") {
                Findate.style.setProperty("border", "3px solid red", "important");
                isValid = false;
            } else {
                Findate.style.setProperty("border", "", "important");
            }

            // ===== Item Code =====
            if (trimmedItemCode === "") {
                itmcode.style.setProperty("border", "3px solid red", "important");
                isValid = false;
            } else {
                itmcode.style.setProperty("border", "", "important");
            }

            // ===== Note =====
            if (trimmedValue === "") {
                code.style.setProperty("border", "3px solid red", "important");
                isValid = false;
            } else {
                code.style.setProperty("border", "", "important");
            }

            // Kalau ada yg salah → fokus ke yg pertama kosong
            if (!isValid) {
                if (trimFindate === "") Findate.focus();
                else if (trimmedItemCode === "") itmcode.focus();
                else if (trimmedValue === "") code.focus();
                return;
            }

            // Semua valid → lanjut submit
            ShowLoading();
            document.getElementById("<%= btnSubmit.ClientID %>").click();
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
            <h1 class="page-header text-overflow" style="color: white;">Request Item Form</h1>
        </div>
        <ol class="breadcrumb">
            <li class="breadcrumb-item"><a href="javascript:void(0)">Request Status</a></li>
            <li class="breadcrumb-item active"><a>Request Item Form</a></li>
        </ol>
    </div>


    <div hidden="hidden">
        <asp:HiddenField ID="lblNamaBranch" runat="server" />
        <asp:HiddenField ID="hlbID" runat="server" />
        <asp:HiddenField ID="hlbnikrequester" runat="server" />
        <asp:HiddenField ID="hlbnikapprover" runat="server" />
        <asp:HiddenField ID="hlbnikitsupport" runat="server" />
        <asp:HiddenField ID="hlbnikitsupportEdit" runat="server" />
        <asp:HiddenField ID="hlbemailapprover" runat="server" />
        <asp:HiddenField ID="hlbemailrequester" runat="server" />
        <asp:HiddenField ID="hlbJmlStock" runat="server" />
        <asp:HiddenField ID="hlbJmlStockReturn" runat="server" />
        <asp:HiddenField ID="txtkodestok" runat="server" />
        <asp:Image ID="imgQRCode" runat="server" />
    </div>
    <div hidden="hidden">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <rsweb:ReportViewer ID="RequestItemOut" runat="server" Width="100%" Height="100%">
        </rsweb:ReportViewer>
    </div>

    <div class="container-fluid">
        <div class="row">
            <div class="col-md-12 col-sm-12 ">
                <div class="card custom-card-body">
                    <div class="card-body">
                        <div class="row">
                            <div class='col-sm-12'>
                                <fieldset class="scheduler-border" runat="server" id="FldTabItemout">
                                    <legend class="scheduler-border">List of User Request Item Out</legend>



                                    <fieldset class="scheduler-border" runat="server" id="FldFilter" style="background-color:lightgrey">
                                        <%--<legend class="scheduler-border"></legend>--%>
                                        <div class="row mt-2">

                                            <!-- Branch -->
                                            <div class="col-sm-3">
                                                <label for="ddlBranch" style="font-weight: bold; color: black;">Branch:</label>
                                                <asp:DropDownList ID="ddlBranch" runat="server" CssClass="form-control">
                                                    <asp:ListItem Text="All" Value="All"></asp:ListItem>
                                                    <asp:ListItem Text="YLID-JKT" Value="YLID-JKT"></asp:ListItem>
                                                    <asp:ListItem Text="YLID-SUB" Value="YLID-SUB"></asp:ListItem>
                                                    <asp:ListItem Text="YLID-CBT" Value="YLID-CBT"></asp:ListItem>
                                                    <asp:ListItem Text="YLID-CGK" Value="YLID-CGK"></asp:ListItem>
                                                </asp:DropDownList>
                                            </div>

                                            <!-- Status -->
                                            <div class="col-sm-3">
                                                <label for="ddlStatus" style="font-weight: bold; color: black;">Status:</label>
                                                <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control">
                                                    <asp:ListItem Text="All" Value="All"></asp:ListItem>
                                                    <asp:ListItem Text="Not Complete" Value="Not Complete"></asp:ListItem>
                                                    <asp:ListItem Text="Need finish" Value="Need finish"></asp:ListItem>
                                                    <asp:ListItem Text="Complete" Value="Complete"></asp:ListItem>
                                                    <asp:ListItem Text="Complete - RETURN" Value="Complete - RETURN"></asp:ListItem>
                                                    <asp:ListItem Text="Cancel" Value="Cancel"></asp:ListItem>
                                                </asp:DropDownList>
                                            </div>


                                            <div class="col-sm-2 d-flex align-items-end">
                                               <%-- <label>&nbsp;</label>--%>
                                                <button type="button" class="btn buttonColor mb-1" onclick="<%=btnFilter.ClientID %>.click()">
                                                    <i class="fa fa-filter"></i> 
                                                </button>
                                                <asp:Button ID="btnFilter" runat="server" Style="display:none;" OnClick="btnFilter_Click"/>
                                            </div>



                                        </div>
                                    </fieldset>




                                    <div class="table-responsive">
                                        <asp:GridView ID="TableRequestItemOut" runat="server" CssClass="table table-striped table-bordered zero-configuration table-hover text-nowrap grid" AutoGenerateColumns="False" Style="width: 100%"
                                            DataKeyNames="status_req,status_approve,status_item,EmailRequester,EmailSupport,EmailApprover,nik_requester,nik_approver,nik_itsupport"
                                            ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowCommand="TableRequestItemOut_RowCommand" OnSelectedIndexChanged="TableRequestItemOut_SelectedIndexChanged" OnRowDataBound="TableRequestItemOut_RowDataBound">
                                            <HeaderStyle BackColor="#06183d" ForeColor="White" />
                                            <Columns>
                                               <%--<asp:TemplateField HeaderText="Cancel Form">
                                                    <ItemTemplate>
                                                        <asp:LinkButton runat="server" ID="btnCancel" CommandName="batal" CommandArgument="<%# Container.DataItemIndex %>" CssClass="btn buttonColorGridview" OnClick="btnCancel_Click" OnClientClick="ShowLoading()" ToolTip="Cancel Form"><i class="fa fa-remove"></i></asp:LinkButton>
                                                    </ItemTemplate>
                                                </asp:TemplateField>--%>
                                                <%--<asp:TemplateField HeaderText="Action">
                                                    <ItemTemplate>
                                                        <asp:LinkButton runat="server" ID="btnView" CommandName="lihat" CommandArgument="<%# Container.DataItemIndex %>" CssClass="btn buttonColorGridview" OnClick="btnView_Click" ToolTip="View"><i class="fa fa-edit"></i> View</asp:LinkButton>
                                                    </ItemTemplate>
                                                </asp:TemplateField>--%>


                                                 <asp:TemplateField HeaderText="Action">
                                                    
                                                    <ItemTemplate>
                                                        <div Class="action-cell">
                                                        
                                                        <asp:LinkButton runat="server" ID="btnCancel" CommandName="batal" CommandArgument="<%# Container.DataItemIndex %>" CssClass="btn btn-danger btn-sm " OnClick="btnCancel_Click" OnClientClick="ShowLoading()" ToolTip="Cancel Form"><i class="fa fa-remove"></i></asp:LinkButton>

                                                        <asp:LinkButton runat="server" ID="btnView" CommandName="lihat" CommandArgument="<%# Container.DataItemIndex %>" CssClass="btn btn-success btn-sm ml-2" OnClick="btnView_Click" ToolTip="View"><i class="fa fa-refresh"></i></asp:LinkButton>
                                                         
                                                        <asp:LinkButton runat="server" ID="btnSendEmail" CommandName="DefaultEmail" CommandArgument="<%# Container.DataItemIndex %>" CssClass="btn btn-sm ml-2 btn-send-grey" OnClick="btnSendEmail_Click" OnClientClick="ShowLoading()" ToolTip="Email"><i class="fa fa-paper-plane"></i></asp:LinkButton>   
                                                        
                                                        </div>
                                                    </ItemTemplate>
                                                 </asp:TemplateField>
                                                <asp:BoundField DataField="ticket_no" HeaderText="Ticket No." /> <%--1--%>
                                                <asp:BoundField DataField="request_date" HeaderText="Request Date" /> <%--2--%>
                                                <asp:BoundField DataField="finish_date" HeaderText="Finish Date" /> <%--3--%>
                                                <asp:BoundField DataField="Status" HeaderText="Status" /> <%--4--%>
                                               <%-- <asp:BoundField DataField="nik_requester" HeaderText="NIK Requester" />--%>
                                                <asp:BoundField DataField="RequestBy" HeaderText="Request By" /> <%--5--%>
                                               <%-- <asp:BoundField DataField="EmailRequester" HeaderText="EmailRequester" />--%>
                                               <%-- <asp:BoundField DataField="nik_approver" HeaderText="NIK Approver" />--%>
                                                <asp:BoundField DataField="ApproveBy" HeaderText="Approve By" /> <%--6--%>
                                                <asp:BoundField DataField="SupportBy" HeaderText="Support By" /> <%--7--%>
                                               <%-- <asp:BoundField DataField="EmailApprover" HeaderText="EmailApprover" />--%>
                                                <asp:BoundField DataField="computer_name" HeaderText="Computer Name" /> <%--8--%>
                                                
                                                <asp:BoundField DataField="request_description" HeaderText="Description" /> <%--9--%>
                                                <asp:BoundField DataField="note" HeaderText="Note" /> <%--10--%>
                                                <%--<asp:BoundField DataField="request_date" HeaderText="Request Date" />--%>
                                               
                                                <asp:BoundField DataField="kode_barang" HeaderText="Code Item" /> <%--11--%>
                                                <asp:BoundField DataField="Item" HeaderText="Item" /> <%--12--%>
                                                <asp:BoundField DataField="jumlah_item" HeaderText="Quantity" /> <%--13--%>
                                                <%--<asp:BoundField DataField="nik_itsupport" HeaderText="NIK Support" />--%>  
                                                <%--<asp:BoundField DataField="EmailSupport" HeaderText="EmailSupport" />--%>
                                                <%--<asp:BoundField DataField="status_req" HeaderText="Status Request" />--%>
                                                <%--<asp:BoundField DataField="status_approve" HeaderText="Status Approve" />--%>
                                                <asp:BoundField DataField="nama_branch" HeaderText="Branch" /> <%--14--%>
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </fieldset>
                            </div>

                            <div class='col-sm-12'>
                                <fieldset class="scheduler-border" runat="server" id="FldReqitem">
                                    <legend class="scheduler-border">Input Data Request Item</legend>
                                    <div class="control-group">
                                        <div class="row">
                                            <asp:HiddenField ID="HiddenField2" runat="server" />
                                            <div class='col-sm-3'>
                                                Ticket No.
					                        <div class="form-group">
                                                <div class='input-group'>
                                                    <input runat="server" id="txtTicketNo" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Ticket No." required="required" disabled>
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
                                            <div class='col-sm-6'></div>
                                            <div class='col-sm-3'>
                                                Item
											<div class="input-group">

                                                <input runat="server" id="txtNamaBarang" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Item" required="required" disabled>
                                                <div class="input-group-append">
                                                    <button type="button" class="btn buttonColor" onclick="<%=btnEditItem.ClientID %>.click()">
                                                        <i class="fa fa-edit"></i>Edit</button>
                                                    <asp:Button runat="server" Style="display: none;" ID="btnEditItem" OnClick="btnEditItem_Click"></asp:Button>
                                                </div>
                                            </div>
                                            </div>

                                            <div class='col-sm-3'>
                                                Item Code
											<div class="input-group">

                                                <input runat="server" id="txtKodeBarang" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Item Code"  disabled> <%--required="required"--%>
                                                <div class="input-group-append">
                                                    <button type="button" class="btn buttonColor" onclick="<%=btnAdd.ClientID %>.click()">
                                                        <i class="fa fa-plus-circle"></i>Add</button>
                                                    <asp:Button runat="server" Style="display: none;" ID="btnAdd" OnClick="btnAdd_Click"></asp:Button>
                                                </div>
                                            </div>
                                            </div>

                                            <div class='col-sm-3'>
                                                Merk
											<div class="form-group">
                                                <div class='input-group'>
                                                    <input runat="server" id="txtMerk" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Merk" required="required" disabled>
                                                </div>
                                            </div>
                                            </div>
                                            <div class='col-sm-3'>
                                                Quantity
											<div class="input-group">

                                                <input runat="server" id="txtJmlItem" data-validate-length-range="5,15" type="number" class="form-control input-rounded" placeholder="Quantity" onkeypress="return isNumberKey(event)" disabled>
                                                <div class="input-group-append">
                                                    <button type="button" class="btn buttonColor" onclick="<%=btnEditQuantity.ClientID %>.click()">
                                                        <i class="fa fa-edit"></i>Edit</button>
                                                    <asp:Button runat="server" Style="display: none;" ID="btnEditQuantity" OnClick="btnEditQuantity_Click"></asp:Button>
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
                                                Finish Date
										<div class="form-group">
                                            <div class='input-group'>
                                                <input type="text" id="txtFinishDate" data-validate-length-range="5,15" runat="server" class="form-control input-rounded datepicker1" placeholder="Finish Date" disabled>
                                            </div>
                                        </div>
                                            </div>
                                            <div class='col-sm-6'></div>
                                            <div class='col-sm-12'>
                                                Note
											<div class="form-group">
                                                <div class='input-group'>
                                                    <%--<input runat="server" id="" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Note" required="required">--%>
                                                    <textarea class="form-control" id="txtNote" runat="server" name="val-inquiry" rows="5" placeholder="Note"></textarea>
                                                    <%--required="required"--%>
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
											<div class="input-group">

                                                <input runat="server" id="txtSupportIT" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Support By" required="required" disabled>
                                                <div class="input-group-append">
                                                    <button type="button" class="btn buttonColor" onclick="<%=btnEdit.ClientID %>.click()">
                                                        <i class="fa fa-edit"></i>Edit</button>
                                                    <asp:Button runat="server" Style="display: none;" ID="btnEdit" OnClick="btnEdit_Click"></asp:Button>
                                                </div>
                                            </div>
                                            </div>
                                            <div class='col-sm-3'></div>
                                            <div class='col-sm-3'>
                                                <%--<button type="button" onclick="<%=btnSubmit.ClientID %>.click()" class="btn buttonColor">
										        <span class="btn-icon-left"><i class="fa fa-save color-success"></i> </span>Save</button>
										       <asp:Button runat="server" Style="display: none;" ID="btnSubmit" OnClick="btnSubmit_Click"></asp:Button>--%>
                                                <button type="button" onclick="handleClientClick()"  class="btn mb-1 buttonColor">   <%--onclick="<%=btnSubmit.ClientID %>.click()"--%>
                                                    Save
										        <span class="btn-icon-right"><i class="fa fa-save"></i></span>
                                                </button>
                                                <asp:Button runat="server" Style="display: none;" ID="btnSubmit" OnClick="btnSubmit_Click" OnClientClick="ShowLoading()"></asp:Button>
                                                                                            
                                              <%--  <div class='col-sm-auto' id="divBtnBack" runat="server" visible="false">--%>
                                                <button type="button" onclick="<%=btnBack.ClientID %>.click()" class="btn mb-1 ml-3 btn-danger">
                                                    Cancel
                                                    <span class="btn-icon-right"><i class="fa fa-close"></i></span>
                                                </button>
                                                <asp:Button runat="server" Style="display: none;" ID="btnBack" OnClick="btnBack_Click"></asp:Button>                                            
                                               <%-- </div>--%>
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
    <!-- Item modal -->
    <div class="modal fade" id="mdlBarang" tabindex="-1" role="dialog" aria-hidden="true">
        <div class="modal-dialog mw-100">
            <div class="modal-content container">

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


                                    <asp:GridView ID="TableBarang" runat="server" CssClass="table table-striped table-bordered zero-configuration text-nowrap" AutoGenerateColumns="False" Style="width: 100%"
                                        ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowDataBound="TableBarang_RowDataBound" OnRowCommand="TableBarang_RowCommand" OnSelectedIndexChanged="TableBarang_SelectedIndexChanged">
                                        <HeaderStyle BackColor="#06183d" ForeColor="White" />
                                        <Columns>
                                            <asp:TemplateField HeaderText="ADD">
                                                <ItemTemplate>
                                                    <asp:Button Text="Stock Regular" class="btn btn-sm btn-primary shadow-sm" runat="server" CommandName="Stock Regular" CommandArgument="<%# Container.DataItemIndex %>" OnClick="StockRegular_Click" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                         <%--<asp:TemplateField HeaderText="ADD">
                                                <ItemTemplate>
                                                    <asp:Button Text="Stock Return" class="btn btn-sm btn-primary shadow-sm" runat="server" CommandName="Stock Return" CommandArgument="<%# Container.DataItemIndex %>" OnClick="StockReturn_Click" />
                                                </ItemTemplate>
                                            </asp:TemplateField>--%>
                                            <asp:BoundField DataField="Status Item" HeaderText="Status Item" />
                                            <asp:BoundField DataField="Code" HeaderText="Stok Code" />
                                            <asp:BoundField DataField="item_code" HeaderText="Item Code" />
                                            <asp:BoundField DataField="Item" HeaderText="Item" />
                                            <asp:BoundField DataField="Categories" HeaderText="Categories" />
                                            <asp:BoundField DataField="Merk" HeaderText="Merk" />
                                            <asp:BoundField DataField="Type" HeaderText="Type" />
                                            <asp:BoundField DataField="Total Stock" HeaderText="Total Stock Regular" />
                                           <%--<asp:BoundField DataField="Total Stock Return" HeaderText="Total Stock Return" />--%>
                                            <asp:BoundField DataField="nama_branch" HeaderText="Branch" /> 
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


                                    <asp:GridView ID="TableITSupport" runat="server" CssClass="table table-striped table-bordered zero-configuration text-nowrap" AutoGenerateColumns="False" Style="width: 100%"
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

    <!-- Item modal -->
    <div class="modal fade bs-example-modal-lg" id="mdlItem" tabindex="-1" role="dialog" aria-hidden="true">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">

                <div class="modal-header">
                    <h4 class="modal-title" id="myModalLabel23">List Item</h4>
                    <button type="button" class="close" data-dismiss="modal">
                        <span aria-hidden="true">×</span>
                    </button>
                </div>
                <div class="modal-body">
                    <div class="x_content">
                        <div class="row">
                            <div class="col-sm-12">
                                <div class="card-box table-responsive">


                                    <asp:GridView ID="TableItem" runat="server" CssClass="table table-striped table-bordered zero-configuration text-nowrap" AutoGenerateColumns="False" Style="width: 100%"
                                        ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowDataBound="TableItem_RowDataBound" OnRowCommand="TableItem_RowCommand"
                                        OnSelectedIndexChanged="TableItem_SelectedIndexChanged">
                                        <HeaderStyle BackColor="#06183d" ForeColor="White" />
                                        <Columns>
                                            <asp:CommandField ShowSelectButton="True" ButtonType="Image" SelectImageUrl="~/images/adddoc.png" SelectText="Select" ControlStyle-ForeColor="Blue" />

                                            <asp:BoundField DataField="nama_barang" HeaderText="Item" />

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
 <script>

        $(window).on('load', function () {

         var tableId = '#<%= TableRequestItemOut.ClientID %>';

         if ($(tableId).length > 0) {

             $(tableId).DataTable({
                 stateSave: true,
                 destroy: true,
                 order: [[1, 'desc']],
                 columnDefs: [
                     { orderable: false, targets: 0 }
                 ]
             });

         }

     });
</script>
</asp:Content>
