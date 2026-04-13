<%@ Page Title="" Language="C#" MasterPageFile="~/Layout.Master" AutoEventWireup="true" CodeBehind="DetailTicketHelpdesk.aspx.cs" Inherits="IT_ADMIN.DetailTicketHelpdesk" Async="true" %>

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
                    window.location.href = 'ResponseHelpdesk.aspx';
                }
            );
        }
    </script>
    <script type="text/javascript">
        function FuncSave() {
            swal({
                title: 'Save Success',
                text: 'Form Successfully Submit',
                timer: '2000',
                type: 'success',
                showConfirmButton: false,
                html: true,
            },
                function redirect() {
                    window.location.href = 'ResponseHelpdesk.aspx';
                }
            );
        }
    </script>
    <script type="text/javascript">
        function FuncDelete() {
            swal({
                title: 'Cancel Success',
                text: 'Request Form has been canceled',
                timer: '2000',
                type: 'success',
                showConfirmButton: false,
                html: true,
            },
                function redirect() {
                    window.location.href = 'ResponseHelpdesk.aspx';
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
                    window.location.href = 'ResponseHelpdesk.aspx';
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
            swal('Save Failed!', 'Request Form Not Yet Approve or has been Finish!', 'error');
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
        function CheckEmptyNote() {
            swal('Save Failed!', 'Field Adm Note can not empty', 'error');
        }
    </script>
    <script type="text/javascript">
        function CheckEmptyInq() {
            swal('Save Failed!', 'Field Inquery can not empty', 'error');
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
    <script type="text/javascript" src="vendors/date/JS/jquery-1.10.2.min.js"></script>

    <%--<script>
        $(document).ready(function () {
            $(".datepicker1").datepicker({ format: 'mm/dd/yyyy', autoclose: true, todayBtn: 'linked' })
        });
    </script>--%>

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

        function handleClientClick() {


           var code = document.getElementById("<%= txtReply.ClientID %>");
           if (!code) return;

           var trimmedValue = code.value.trim();

           if (trimmedValue === "") {
               code.style.setProperty("border", "3px solid red", "important");

               var visual = code.closest(".bootstrap-select");
               if (visual) {
                   var btn = visual.querySelector("button");
                   if (btn) btn.style.setProperty("border", "3px solid red", "important");
               }

               code.focus();
               return; 
           } else {
               code.style.setProperty("border", "", "important");

               var visual = code.closest(".bootstrap-select");
               if (visual) {
                   var btn = visual.querySelector("button");
                   if (btn) btn.style.setProperty("border", "", "important");
               }
           }

          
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
            <h1 class="page-header text-overflow" style="color: white;">Ticket Helpdesk</h1>
        </div>
        <ol class="breadcrumb">
            <li class="breadcrumb-item"><a href="javascript:void(0)">Status Request</a></li>
            <li class="breadcrumb-item active"><a>Detail Ticket Helpdesk</a></li>
        </ol>
    </div>

    <div hidden="hidden">
        <asp:HiddenField ID="hlbID" runat="server" />
        <asp:Label ID="lblNamaBranch" runat="server" Text=""></asp:Label>
        <asp:HiddenField ID="hlbnikreporter" runat="server" />
        <asp:HiddenField ID="hlbnikitsupport" runat="server" />
        <asp:HiddenField ID="hlbniksupportedit" runat="server" />
        <asp:HiddenField ID="hlbnamesupportedit" runat="server" />
        <asp:HiddenField ID="hlbemailreporter" runat="server" />
        <asp:HiddenField ID="hlbemailitsupport" runat="server" />
        <asp:HiddenField ID="hlbTicketNo" runat="server" />
        <asp:HiddenField ID="hlbEdit" runat="server" />
        <asp:HiddenField ID="hlbEditSubject" runat="server" />
        <asp:HiddenField ID="hlbEditInquiry" runat="server" />
        <%--<asp:ScriptManager ID="ScriptManager1" runat="server">
		</asp:ScriptManager>
		<rsweb:ReportViewer ID="ReportViewerITHelpdesk" runat="server" Width="100%" Height="100%">
		</rsweb:ReportViewer>--%>
    </div>

    <div class="container-fluid">
        <div class="row">
            <div class="col-md-12 col-sm-12 ">
                <div class="card custom-card-body">
                    <div class="card-body">
                        <div class="row">
                            <div class='col-sm-12'>
                                <fieldset class="scheduler-border">
                                    <legend class="scheduler-border">Respond Ticket Helpdesk</legend>
                                    <div class="control-group">
                                        <div class="row">
                                            <asp:HiddenField ID="HiddenField1" runat="server" />
                                            <div class='col-sm-3'>
                                                Report Date
					                        <div class="form-group">
                                                <div class='input-group'>
                                                    <input runat="server" id="txtReportDate" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Report Date" required="required" disabled>
                                                </div>
                                            </div>
                                            </div>
                                            <div class='col-sm-3'>
                                                Ticket No
					                        <div class="form-group">
                                                <div class='input-group'>
                                                    <input runat="server" id="txtTicketNo" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Ticket No" required="required" disabled>
                                                </div>
                                            </div>
                                            </div>    
                                            <div class='col-sm-3'>
                                               NIK Reporter
					                        <div class="form-group">
                                                <div class='input-group'>
                                                    <input runat="server" id="txtnikreporter" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="NIK Reporter" required="required" disabled>
                                                </div>
                                            </div>
                                            </div>
                                            <div class='col-sm-10'></div>
                                            <div class='col-sm-3'>
                                                Fullname
											<div class="form-group">
                                                <div class='input-group'>
                                                    <input runat="server" id="txtFullname" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Fullname" required="required" disabled>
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

                                            <div class='col-sm-3'>
                                                Branch
											<div class="form-group">
                                                <div class='input-group'>
                                                    <input runat="server" id="txtBranch" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Branch" required="required" disabled>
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
                                                Type
											<div class="form-group">
                                                <div class='input-group'>
                                                    <input runat="server" id="txtType" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Type" required="required" disabled>
                                                </div>
                                            </div>
                                            </div>

                                            <div class='col-sm-3'>
                                                Priority
											<div class="form-group">
                                                <div class='input-group'>
                                                    <input runat="server" id="txtPriority" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Priority" required="required" disabled>
                                                </div>
                                            </div>
                                            </div>

                                            <div class='col-sm-3'>
                                                Helpdesk PIC
											<div class="form-group">
                                                <div class='input-group'>
                                                    <input runat="server" id="txtPICHelpdesk" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="PIC Helpdesk" required="required" disabled>
                                                    <div class="input-group-append">
                                                        <button type="button" class="btn buttonColor" onclick="<%=btnAddITSupport.ClientID %>.click()">
                                                            <i class="fa fa-edit"></i>Edit</button>
                                                        <asp:Button runat="server" Style="display: none;" ID="btnAddITSupport" OnClick="btnAddITSupport_Click"></asp:Button>
                                                    </div>
                                                </div>
                                            </div>
                                            </div>
                                            <div class='col-sm-3'>
                                                CC Email
				                                <div class="form-group">
                                                    <div class='input-group'>
                                                        <input runat="server" id="txtCCEmail" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="CC Email" required="required" disabled>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class='col-sm-12'>
                                                Subject
											<div class="form-group">
                                                <div class='input-group'>
                                                    <input runat="server" id="txtSubject" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Subject" required="required">
                                                    <%--<button type="button" class="btn btn-secondary" onclick="<%=btnEditSubject.ClientID %>.click()">
													<i class="fa fa-edit"></i>  Edit</button>
													<asp:Button runat="server" Style="display: none;" ID="btnEditSubject" OnClick="btnEditSubject_Click"></asp:Button>--%>
                                                </div>
                                            </div>
                                            </div>

                                            <div class='col-sm-12'>
                                                Inquiry
											<div class="form-group">
                                                <div class='input-group'>
                                                    <textarea class="form-control" id="txtInquiry" runat="server" name="val-inquiry" rows="5" placeholder="What problem you would like to report?"></textarea>
                                                    <%--<button type="button" class="btn btn-secondary" onclick="<%=btnEditInquiry.ClientID %>.click()">
													<i class="fa fa-edit"></i>  Edit</button>
													<asp:Button runat="server" Style="display: none;" ID="btnEditInquiry" OnClick="btnEditInquiry_Click"></asp:Button>--%>
                                                </div>
                                            </div>
                                            </div>

                                            <div class='col-sm-12'>
                                                <%--required="required"--%>
                                                Reply
											<div class="form-group">
                                                <div class='input-group'>
                                                    <textarea class="form-control" id="txtReply" runat="server" name="val-inquiry" rows="5" placeholder="Respond to the problem..." ></textarea>

                                                </div>
                                            </div>
                                            </div>
                                            <div class='col-sm-12'>
                                               <%-- required="required"--%>
                                                Administrator Note
											<div class="form-group">
                                                <div class='input-group'>
                                                    <textarea class="form-control" id="txtAdmNote" runat="server" name="val-inquiry" rows="5" placeholder="Give a note to the Reporter..."></textarea>

                                                </div>
                                            </div>
                                            </div>
                                            <div class='col-sm-3'>
                                                Start Date
											<div class="form-group">
                                                <div class='input-group'>
                                                    <%--<input type="text" id="txtDateClose" data-validate-length-range="5,15" runat="server" class="form-control input-rounded datepicker1" placeholder="Date of Closed" >--%>
                                                    <input type="text" id="txtStartDate" data-validate-length-range="5,15" runat="server" class="form-control input-rounded datepicker1" placeholder="Start Date">
                                                </div>
                                            </div>
                                            </div>
                                            <div class='col-sm-3'>
                                                Close Date
											<div class="form-group">
                                                <div class='input-group'>
                                                    <%--<input type="text" id="txtDateClose" data-validate-length-range="5,15" runat="server" class="form-control input-rounded datepicker1" placeholder="Date of Closed" >--%>
                                                    <input type="text" id="txtDateClose" data-validate-length-range="5,15" runat="server" class="form-control input-rounded datepicker1" placeholder="Date of Closed">
                                                </div>
                                            </div>
                                            </div>
                                            <div class='col-sm-3'>
                                                Category
											<div class="form-group">
                                                <div class='input-group'>
                                                    <asp:DropDownList ID="ddlCategory" class="form-control custom-select mr-sm-2" AppendDataBoundItems="true"
                                                        runat="server" OnSelectedIndexChanged="ddlCategory_SelectedIndexChanged">
                                                        <asp:ListItem Enabled="true" Text="Select Category" Value="0"></asp:ListItem>
                                                        <asp:ListItem Text="User Unknow" Value="1"></asp:ListItem>
                                                        <asp:ListItem Text="User Request" Value="2"></asp:ListItem>
                                                        <asp:ListItem Text="Networking" Value="3"></asp:ListItem>
                                                        <asp:ListItem Text="Email" Value="4"></asp:ListItem>
                                                        <asp:ListItem Text="Hardware" Value="5"></asp:ListItem>
                                                        <asp:ListItem Text="Software" Value="6"></asp:ListItem>
                                                        <asp:ListItem Text="YUNAS" Value="7"></asp:ListItem>
                                                        <asp:ListItem Text="Local System" Value="8"></asp:ListItem>
                                                        <asp:ListItem Text="GRIFFIN" Value="9"></asp:ListItem>
                                                        <asp:ListItem Text="Third Party" Value="10"></asp:ListItem>
                                                        <asp:ListItem Text="Other Problem" Value="11"></asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                            </div>
                                            <%--<asp:RequiredFieldValidator ErrorMessage="Required" ControlToValidate="ddlCategory" InitialValue="0" runat="server" ForeColor="Red" />--%>

                                            <div class='col-sm-3'>
                                                Status
											<div class="form-group">
                                                <asp:DropDownList ID="ddlStatus" class="form-control custom-select mr-sm-2" AppendDataBoundItems="true"
                                                    runat="server" OnSelectedIndexChanged="ddlStatus_SelectedIndexChanged">
                                                    <asp:ListItem Enabled="true" Text="Open" Value="0"></asp:ListItem>
                                                    <asp:ListItem Text="Close" Value="1"></asp:ListItem>
                                                    <asp:ListItem Text="Cancel" Value="2"></asp:ListItem>


                                                </asp:DropDownList>
                                            </div>
                                            </div>
                                            <%--<asp:RequiredFieldValidator ErrorMessage="Required" ControlToValidate="ddlStatus" InitialValue="0" runat="server" ForeColor="Red" />--%>

                                            <div class='col-sm-3'>
                                                Attachment
											<div class="form-group">
                                                <div class='input-group'>

                                                    <asp:FileUpload ID="FileUpload1" runat="server" ToolTip="Select Only PDF File" />
                                                </div>
                                            </div>
                                            </div>
                                            <div class='col-sm-12'>
                                                <br />
                                                <%--<button type="button" onclick="<%=btnSubmit.ClientID %>.click()" class="btn mb-1 btn-rounded btn-success">
										<span class="btn-icon-left"><i class="fa fa-save color-success"></i> </span>Submit</button>
										<asp:Button runat="server" Style="display: none;" ID="btnSubmit" OnClick="btnSubmit_Click"></asp:Button>--%>
                                                <button type="button" onclick="handleClientClick()" class="btn mb-1 buttonColor">
                                                    Submit
											     <span class="btn-icon-right"><i class="fa fa-save"></i></span>
                                                </button>
                                                <asp:Button runat="server" Style="display: none;" ID="btnSubmit" OnClick="btnSubmit_Click" OnClientClick="ShowLoading()"></asp:Button>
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
                    <button type="button" class="btn buttonColor" data-dismiss="modal">Close</button>

                </div>

            </div>
        </div>
    </div>

    <link href="./plugins/tables/css/datatable/dataTables.bootstrap4.min.css" rel="stylesheet">
    <script src="./plugins/tables/js/jquery.dataTables.min.js"></script>
    <script src="./plugins/tables/js/datatable/dataTables.bootstrap4.min.js"></script>
    <script src="./plugins/tables/js/datatable-init/datatable-basic.min.js"></script>

    <script type="text/javascript" src="vendors/date/JS/jquery-1.10.2.min.js"></script>
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/sweetalert/1.1.3/sweetalert.css" />
    <script src="https://cdnjs.cloudflare.com/ajax/libs/sweetalert/1.1.3/sweetalert.min.js"></script>

    <link href="OtherThemes/acorn/scripts/sweetalert.css" rel="stylesheet" />

    <script>
        $(document).ready(function () {
            $(".datepicker1").bootstrapMaterialDatePicker({ format: 'MM/DD/YYYY HH:mm:ss', autoclose: true, todayBtn: 'linked' })
        });
    </script>
    <script type="text/javascript">
        function Func() {
            swal({
                title: 'SAVE SUCCESS',
                text: 'Ticket Helpdesk Successfully Submited',
                timer: '2000',
                type: 'success',
                showConfirmButton: false,
                html: true
            },
                function redirect() {
                    window.location.href = 'ResponseHelpdesk.aspx';
                }
            );
        }
    </script>
</asp:Content>
