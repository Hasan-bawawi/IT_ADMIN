<%@ Page Title="" Language="C#" MasterPageFile="~/Layout.Master" AutoEventWireup="true" CodeBehind="ExecutionReqAccessIT.aspx.cs" Inherits="IT_ADMIN.ExecutionReqAccessIT" Async="true" %>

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
       .action-cell {
             display: flex;
             justify-content: center;   
             align-items: center;       
             height: 100%;
         }
         
        .btn-send-orange {
            background-color: #ff6d10;
            color: white;
            border: none;
        }
        .btn-send-orange:hover {
            background-color: #f2bd9b;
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
                    window.location.href = 'ExecutionReqAccessIT.aspx';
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
                    window.location.href = 'ExecutionReqAccessIT.aspx';
                }
            );
        }
    </script>
    <script type="text/javascript">
        function FuncSendReminder() {
            swal({
                title: 'Send Success',
                text: 'Email Successfully Sending!',
                timer: '2000',
                type: 'success',
                showConfirmButton: false,
                html: true,
            },
                function redirect() {
                    window.location.href = 'ExecutionReqAccessIT.aspx';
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
                        window.location.href = 'ExecutionReqAccessIT.aspx';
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
                    window.location.href = 'ExecutionReqAccessIT.aspx';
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
                    window.location.href = 'ExecutionReqAccessIT.aspx';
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
        function FailedExecute() {
            swal('Save Failed!', 'Please field execution date', 'error');
        }
    </script>
    <script type="text/javascript">
        function CheckApprovalYunas() {
            swal('Your Operation Failed!', 'Yunas has not yet been approved', 'error');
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


        function handleClientClick() {

         
            var code = document.getElementById("<%= txtNote.ClientID %>");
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
             document.getElementById("<%= btnSave.ClientID %>").click();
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
            <h1 class="page-header text-overflow" style="color: white;">Request Access & Executin form </h1>
        </div>
        <ol class="breadcrumb">
            <li class="breadcrumb-item"><a href="javascript:void(0)">Request Status</a></li>
            <li class="breadcrumb-item active"><a>Request Access & Executin form</a></li>
        </ol>
    </div>

    <asp:HiddenField ID="hlbID" runat="server" />
    <asp:HiddenField ID="hblNIK" runat="server" />
    <asp:HiddenField ID="hblNIKApprover" runat="server" />
    <asp:HiddenField ID="hlbKodeAppSup" runat="server" />
    <asp:HiddenField ID="txtstatustab" runat="server" />

    <div hidden="hidden">
        <asp:Label ID="lblNamaBranch" runat="server" Text=""></asp:Label>
        <asp:HiddenField ID="hlbticketno" runat="server" />
        <asp:HiddenField ID="hlbnikrequester" runat="server" />
        <asp:HiddenField ID="hlbnikapprover" runat="server" />
        <asp:HiddenField ID="hlbniksystemowner" runat="server" />
        <asp:HiddenField ID="hlbnikappyunas" runat="server" />
        <asp:HiddenField ID="hlbemailappyunas" runat="server" />
        <asp:HiddenField ID="hlbemailapprover" runat="server" />
        <asp:HiddenField ID="hlbemailrequester" runat="server" />
        <asp:HiddenField ID="hlbemailsupport" runat="server" />
        <asp:HiddenField ID="hlbnamerequester" runat="server" />
        <asp:HiddenField ID="hlbnamesuperior" runat="server" />
        <asp:HiddenField ID="hlbnamesystemowner" runat="server" />
        <asp:HiddenField ID="hlbnameyunasapp" runat="server" />
        <asp:HiddenField ID="hlbrequestdate" runat="server" />
        <asp:HiddenField ID="hlbDescription" runat="server" />
        <asp:HiddenField ID="hlbreqType" runat="server" />
        <asp:HiddenField ID="hlbTotalExecution" runat="server" />
        <asp:HiddenField ID="hlbYunasacpted" runat="server" />
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <rsweb:ReportViewer ID="FinishRequestAccess" runat="server" Width="100%" Height="100%" Visible="false">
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
                                    <legend class="scheduler-border">List of User Request Acces Status</legend>
                                
                                    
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
                                                    <asp:ListItem Text="Must Approveed Yunas" Value="Must Approveed Yunas"></asp:ListItem>
                                                    <asp:ListItem Text="Approved (superior)" Value="Approved (superior)"></asp:ListItem>
                                                    <asp:ListItem Text="Need Approved IT" Value="Need Approved IT"></asp:ListItem>
                                                    <asp:ListItem Text="Need Execution" Value="Need Execution"></asp:ListItem>
                                                    <asp:ListItem Text="Complete" Value="Complete"></asp:ListItem>
                                                    <asp:ListItem Text="Cancel" Value="Cancel"></asp:ListItem>
                                                    
                                                </asp:DropDownList>
                                            </div>


                                            <div class="col-sm-3">
                                                <label for="ddlreqtype" style="font-weight: bold; color: black;">Type:</label>
                                                <asp:DropDownList ID="ddlreqtype" runat="server" CssClass="form-control">
                                                    <asp:ListItem Text="All" Value="All"></asp:ListItem>
                                                    <asp:ListItem Text="CREATE" Value="CREATE"></asp:ListItem>
                                                    <asp:ListItem Text="DELETE" Value="DELETE"></asp:ListItem>                                                   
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
                                    
                                <%--<button type="button" onclick="<%=btnCancel.ClientID %>.click()" class="btn mb-1 buttonColor">Cancel Form
								<span class="btn-icon-right"><i class="fa fa-remove"></i></span></button>
								<asp:Button runat="server" Style="display: none;" ID="btnCancel" OnClick="btnCancel_Click"></asp:Button>--%>
                                    <div class="table-responsive">
                                        <asp:GridView ID="TableStatusUserRequestAcces" runat="server" CssClass="table table-striped table-bordered zero-configuration table-hover text-nowrap grid" AutoGenerateColumns="False" Style="width: 100%"
                                            DataKeyNames="filing_date, note, Superior, SystemOwner, ApproverYunas, request_type, level_user, phase_usage ,EmailSystemOwner,EmailApproverYunas,EmailRequester,EmailApprover,nik_system_owner,YunasAccepted,status_execution,status_approve,status_request,date_execution_email,date_execution_yunas,date_execution_ffis,date_execution_network"
                                            ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowDataBound="TableStatusUserRequestAcces_RowDataBound" OnRowCommand="TableStatusUserRequestAcces_RowCommand" OnSelectedIndexChanged="TableStatusUserRequestAcces_SelectedIndexChanged">
                                           
                                            <HeaderStyle BackColor="#06183d" ForeColor="White" />
                                            <Columns>
                                                <%--<asp:TemplateField HeaderText="Cancel Form">
                                                    <ItemTemplate>
                                                        <asp:LinkButton runat="server" ID="btnCancel" CommandName="batal" CommandArgument="<%# Container.DataItemIndex %>" CssClass="btn buttonColorGridview" OnClick="btnCancel_Click" OnClientClick="ShowLoading()" ToolTip="Cancel Form"><i class="fa fa-remove"></i></asp:LinkButton>
                                                    </ItemTemplate>
                                                </asp:TemplateField>--%>
                                                <asp:TemplateField HeaderText="Action">
                                                    
                                                    <ItemTemplate>
                                                        <div Class="action-cell">
                                                        
                                                        <asp:LinkButton runat="server" ID="btnCancel" CommandName="batal" CommandArgument="<%# Container.DataItemIndex %>" CssClass="btn btn-danger btn-sm " OnClick="btnCancel_Click" OnClientClick="ShowLoading()" ToolTip="Cancel Form"><i class="fa fa-remove"></i></asp:LinkButton>

                                                        <asp:LinkButton runat="server" ID="btnView" CommandName="lihat" CommandArgument="<%# Container.DataItemIndex %>" CssClass="btn btn-primary btn-sm ml-2" OnClick="btnView_Click" ToolTip="View"><i class="fa fa-pencil"></i></asp:LinkButton>
                                                         
                                                        <asp:LinkButton runat="server" ID="btnExecute" CommandName="Execute" CommandArgument="<%# Container.DataItemIndex %>" CssClass="btn btn-success btn-sm ml-2" OnClick="btnExecute_Click" ToolTip="Execute"><i class="fa fa-refresh"></i></asp:LinkButton>
                                                                                                                
                                                        <asp:LinkButton runat="server" ID="btnSendEmail" CommandName="DefaultEmail" CommandArgument="<%# Container.DataItemIndex %>" CssClass="btn btn-sm ml-2 btn-send-grey" OnClick="btnSendEmail_Click" OnClientClick="ShowLoading()" ToolTip="Email"><i class="fa fa-paper-plane"></i></asp:LinkButton>
                                                        
                                                        <asp:LinkButton runat="server" ID="btnSendEmailyun" CommandName="YunasEmail" CommandArgument="<%# Container.DataItemIndex %>" CssClass="btn btn-sm ml-2 btn-send-orange" OnClick="btnSendEmail_Click"  OnClientClick="ShowLoading()" ToolTip="Email">Send Yunas <i class="fa fa-paper-plane"></i></asp:LinkButton>

                                                        
                                                        </div>
                                                    </ItemTemplate>
                                                 </asp:TemplateField>
                                                <asp:BoundField DataField="ticket_no" HeaderText="Ticket No." /> <%--1--%>
                                                <asp:BoundField DataField="filing_date" HeaderText="Request Date" /> <%--2--%>
                                                <asp:BoundField DataField="RequestBy" HeaderText="RequestBy" /> <%--3--%> 
                                                <asp:BoundField DataField="Superior" HeaderText="Superior" /> <%-- 4--%>
                                                <asp:BoundField DataField="SystemOwner" HeaderText="SystemOwner"   /> <%--5--%>                                               
                                                <asp:BoundField DataField="Status" HeaderText="Status" /> <%--6--%>
                                               <%--<asp:BoundField DataField="status_approve" HeaderText="Status Approval" />--%> <%-- 4--%>
                                               <%-- <asp:BoundField DataField="status_execution" HeaderText="Status Execution"/> --%><%--5--%>
                                               <%-- 
                                                <asp:BoundField DataField="ApproverYunas" HeaderText="ApproverYunas" Visible ="false" /> 8
                                                <asp:BoundField DataField="request_type" HeaderText="Request Type" Visible ="false" /> 10
                                                <asp:BoundField DataField="level_user" HeaderText="Level User" Visible ="false" /> 11
                                                <asp:BoundField DataField="phase_usage" HeaderText="Phase Usage" Visible ="false" /> 12
                                                <asp:BoundField DataField="note" HeaderText="Request Note" Visible ="false"  />--%> <%--13--%>                                               
                                                <asp:BoundField DataField="YUNAS" HeaderText="YUNAS" /> <%--7 14--%>
                                                <asp:BoundField DataField="EMAIL" HeaderText="EMAIL" />  <%--8 15--%>
                                                <asp:BoundField DataField="FFIS" HeaderText="FFIS" /><%-- 9 16--%>
                                                <asp:BoundField DataField="NETWORK ACCESS" HeaderText="NETWORK ACCESS" /> <%--10 17--%>
                                               <%-- <asp:BoundField DataField="EmailSystemOwner" HeaderText="EmailSystemOwner" Visible ="false"  /> 18 
                                                <asp:BoundField DataField="EmailApproverYunas" HeaderText="EmailApproverYunas" Visible ="false"  /> 19
                                                <asp:BoundField DataField="EmailRequester" HeaderText="EmailRequester" Visible ="false" /> 20
                                                <asp:BoundField DataField="EmailApprover" HeaderText="EmailApprover" Visible ="false"  /> --%> <%--21--%>
                                                <asp:BoundField DataField="note" HeaderText="Request Note" /> <%--11--%>
                                                <asp:BoundField DataField="nama_branch" HeaderText="Branch"  /> <%--12 22--%>
                                                <%--<asp:BoundField DataField="nik_system_owner" HeaderText="nik_system_owner" />--%> <%--23--%>
                                                <%--<asp:BoundField DataField="date_execution_email" HeaderText="Date execution email"  /> --%><%--10 24 --%>
                                                <%--<asp:BoundField DataField="date_execution_yunas" HeaderText="Date execution yunas"   />--%> <%--11 25--%>
                                                <%--<asp:BoundField DataField="date_execution_ffis" HeaderText="Date execution ffis" />--%> <%--12 26--%>
                                                <%--<asp:BoundField DataField="date_execution_network" HeaderText="Date execution network"/> --%><%--13 27 --%>
                                                <asp:BoundField DataField="total_execution" HeaderText="Total execution" /> <%--13 28--%>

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

    <!-- Req access process modal -->
    <div class="modal fade bs-example-modal-lg" id="mdlProcessRequestAccess1" tabindex="-1" role="dialog" aria-hidden="true">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">

                <div class="modal-header">
                    <h4 class="modal-title" id="myModalLabel2">Process Request Access</h4>
                    <button type="button" class="close" data-dismiss="modal">
                        <span aria-hidden="true">×</span>
                    </button>
                </div>
                <div class="modal-body">
                    <div class="row">
                        <asp:HiddenField ID="HiddenField1" runat="server" />

                        <div class='col-sm-3'>
                            Ticket No.
					<div class="form-group">
                        <div class='input-group'>
                            <input runat="server" id="txtNoTicket" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Ticket No." required="required" disabled>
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
                            Date of Filing
					<div class="form-group">
                        <div class='input-group'>
                            <input runat="server" id="txtDateOfFilling" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Date of Filing" required="required" disabled>
                        </div>
                    </div>
                        </div>
                        <div class='col-sm-3'>
                            System Owner
					<div class="input-group">

                        <input runat="server" id="txtSystemOwner" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="System Owner" required="required" disabled>
                        <div class="input-group-append">
                            <button type="button" class="btn buttonColor" onclick="<%=btnEditSystemOwner.ClientID %>.click()">
                                <i class="fa fa-edit"></i>Edit</button>
                            <asp:Button runat="server" Style="display: none;" ID="btnEditSystemOwner" OnClick="btnEditSystemOwner_Click"></asp:Button>
                        </div>
                    </div>
                        </div>

                    <div class='col-sm-12'>
                            Note
					<div class="form-group">
                        <div class='input-group'>
                            <textarea class="form-control" id="txtNote" runat="server" name="val-inquiry" rows="5" placeholder="Note" ></textarea>
                           <%-- required="required"--%>
                        </div>
                    </div>
                        </div>

                        <div class='col-sm-3'>
                            <br />
                            <button type="button"  onclick="handleClientClick()" class="btn mb-1 buttonColor">
                                Save
							<span class="btn-icon-right"><i class="fa fa-save"></i></span>
                            </button>
                            <asp:Button runat="server" Style="display: none;" ID="btnSave" OnClick="btnSave_Click" OnClientClick="ShowLoading()"></asp:Button>

                            </div>

                        </div>

                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn buttonColor" data-dismiss="modal">Close</button>

                </div>

            </div>
        </div>
    <%--</div>--%>


       <!-- Req access process modal -->
   <div class="modal fade bs-example-modal-lg" id="mdlexe" tabindex="-1" role="dialog" aria-hidden="true">
       <div class="modal-dialog modal-lg">
           <div class="modal-content">

               <div class="modal-header">
                   <h4 class="modal-title" id="myModalLabel1">Execution Request Access</h4>
                   <button type="button" class="close" data-dismiss="modal">
                       <span aria-hidden="true">×</span>
                   </button>
               </div>
               <div class="modal-body">
                   <div class="row">
                       <asp:HiddenField ID="HiddenField2" runat="server" />
                       <div class='col-sm-12'>

                           <div class="form-group">
                               <div class='input-group'>
                                   <div class="col-lg-12 col-sm-12">
                                       <div class="card">
                                           <div class="social-graph-wrapper widget-facebook">
                                               <span class="s-icon"><i class="fa fa-info-circle"></i></span>
                                               <div class="d-inline-block">
                                                   <h3 class="card-title text-white">Execution Status</h3>
                                               </div>


                                           </div>
                                           <div class="row">

                                               <div class="col-3 border-right">
                                                   <div class="pt-3 pb-3 pl-0 pr-0 text-center">
                                                       <span class="s-icon"><i class="fa fa-envelope"></i></span>
                                                       <h4 class="m-1">Email</h4>
                                                       <div class="bootstrap-badge">
                                                           <asp:LinkButton ID="btnemailnotyet" runat="server" class="badge badge-pill badge-light" OnClick="btnemailnotyet_Click" Text="">Not Yet Executed</asp:LinkButton>
                                                           <span id="emaildone" runat="server" class="badge badge-pill badge-success" visible="false">Done</span>
                                                       </div>

                                                   </div>
                                               </div>
                                               <div class="col-3 border-right">
                                                   <div class="pt-3 pb-3 pl-0 pr-0 text-center">
                                                       <span class="s-icon"><i class="fa fa-desktop"></i></span>
                                                       <h4 class="m-1">FFIS</h4>
                                                       <div class="bootstrap-badge">
                                                           <asp:LinkButton ID="btnffisnotyet" runat="server" class="badge badge-pill badge-light" OnClick="btnffisnotyet_Click" Text="">Not Yet Executed</asp:LinkButton>
                                                           <span id="ffisdone" runat="server" class="badge badge-pill badge-success" visible="false">Done</span>
                                                       </div>

                                                   </div>
                                               </div>
                                               <div class="col-3 border-right">
                                                   <div class="pt-3 pb-3 pl-0 pr-0 text-center">
                                                       <span class="s-icon"><i class="fa fa-desktop"></i></span>
                                                       <h4 class="m-1">Yunas</h4>
                                                       <div class="bootstrap-badge">
                                                           <asp:LinkButton ID="btnyunasnotyet" runat="server" class="badge badge-pill badge-light" OnClick="btnyunasnotyet_Click" Text="">Not Yet Executed</asp:LinkButton>
                                                           <span id="yunasdone" runat="server" class="badge badge-pill badge-success" visible="false">Done</span>
                                                       </div>

                                                   </div>
                                               </div>
                                               <div class="col-3 border-right">
                                                   <div class="pt-3 pb-3 pl-0 pr-0 text-center">
                                                       <span class="s-icon"><i class="fa fa-random"></i></span>
                                                       <h4 class="m-1">Network/Other</h4>
                                                       <div class="bootstrap-badge">
                                                           <asp:LinkButton ID="btnnetnotyet" runat="server" class="badge badge-pill badge-light" OnClick="btnnetnotyet_Click" Text="">Not Yet Executed</asp:LinkButton>
                                                           <span id="netdone" runat="server" class="badge badge-pill badge-success" visible="false">Done</span>
                                                       </div>

                                                   </div>
                                               </div>


                                           </div>
                                       </div>
                                   </div>
                               </div>
                           </div>
                       </div>


                       <div class='col-sm-3'>
                           Ticket No.
		<div class="form-group">
               <div class='input-group'>
                   <input runat="server" id="txtNoTicketex" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Ticket No." required="required" disabled>
               </div>
           </div>
                       </div>

                       <div class='col-sm-3'>
                           Request By
		<div class="form-group">
               <div class='input-group'>
                   <input runat="server" id="txtRequesterex" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Request By" required="required" disabled>
               </div>
           </div>
                       </div>

                       <div class='col-sm-3'>
                           Date of Filing
		<div class="form-group">
               <div class='input-group'>
                   <input runat="server" id="txtDateOfFillingex" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Date of Filing" required="required" disabled>
               </div>
           </div>
                       </div>
                       <div class='col-sm-3'>

                           <div class="form-group">
                               <div class='input-group'>
                               </div>
                           </div>
                       </div>

                       <div id="login_name_email" runat="server" class='col-sm-3' visible="false">
                           Login Name Email
	<div class="form-group">
           <div class='input-group'>
               <input runat="server" id="txtLoginNameEmail" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Login Name Email">
           </div>
       </div>
                       </div>
                       <div id="password_email" runat="server" class='col-sm-3' visible="false">
                           Password Email
	<div class="form-group">
           <div class='input-group'>
               <input runat="server" id="txtPasswordEmail" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Optional">
           </div>
       </div>
                       </div>
                       <div id="date_of_filling_email" runat="server" class='col-sm-3' visible="false">
                           Date Of Execution Email
	<div class="form-group">
           <div class='input-group'>
               <input type="text" id="txtDateOfExecutionEmail" data-validate-length-range="5,15" runat="server" class="form-control input-rounded datepicker1" placeholder="Date Of Execution Email">
           </div>
       </div>
                       </div>

                       <div id="login_name_ffis" runat="server" class='col-sm-3' visible="false">
                           Login Name FFIS
	<div class="form-group">
           <div class='input-group'>
               <input runat="server" id="txtLoginNameFFIS" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Login Name FFIS">
           </div>
       </div>
                       </div>
                       <div id="password_ffis" runat="server" class='col-sm-3' visible="false">
                           Password FFIS
	<div class="form-group">
           <div class='input-group'>
               <input runat="server" id="txtPasswordFFIS" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Optional">
           </div>
       </div>
                       </div>
                       <div id="date_of_filling_ffis" runat="server" class='col-sm-3' visible="false">
                           Date Of Execution FFIS
	<div class="form-group">
           <div class='input-group'>
               <input type="text" id="txtDateOfExecutionFFIS" data-validate-length-range="5,15" runat="server" class="form-control input-rounded datepicker1" placeholder="Date Of Execution FFIS">
           </div>
       </div>
                       </div>

                       <div id="login_name_yunas" runat="server" class='col-sm-3' visible="false">
                           Login Name Yunas
	<div class="form-group">
           <div class='input-group'>
               <input runat="server" id="txtLoginNameYunas" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Login Name Yunas">
           </div>
       </div>
                       </div>
                       <div id="password_yunas" runat="server" class='col-sm-3' visible="false">
                           Password Yunas
	<div class="form-group">
           <div class='input-group'>
               <input runat="server" id="txtPasswordYunas" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Optional">
           </div>
       </div>
                       </div>
                       <div id="date_of_filling_yunas" runat="server" class='col-sm-3' visible="false">
                           Date Of Execution Yunas
	<div class="form-group">
           <div class='input-group'>
               <input type="text" id="txtDateOfExecutionYunas" data-validate-length-range="5,15" runat="server" class="form-control input-rounded datepicker1" placeholder="Date Of Execution Yunas">
           </div>
       </div>
                       </div>

                       <div id="login_name_net" runat="server" class='col-sm-3' visible="false">
                           Login Name Network/Other
	<div class="form-group">
           <div class='input-group'>
               <input runat="server" id="txtLoginNameNetwork" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Login Name Network/Other">
           </div>
       </div>
                       </div>
                       <div id="password_Network" runat="server" class='col-sm-3' visible="false">
                           Password Networ/Other
	<div class="form-group">
           <div class='input-group'>
               <input runat="server" id="txtPasswordNet" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Optional">
           </div>
       </div>
                       </div>
                       <div id="date_of_filling_net" runat="server" class='col-sm-3' visible="false">
                           Date Of Execution Network/Other
	<div class="form-group">
           <div class='input-group'>
               <input type="text" id="txtDateOfExecutionNetwork" data-validate-length-range="5,15" runat="server" class="form-control input-rounded datepicker1" placeholder="Date Of Execution Network">
           </div>
       </div>
                       </div>

       <div class='col-sm-12'> Note
		<div class="form-group">
               <div class='input-group'>
                   <textarea class="form-control" id="txtNoteexe" runat="server" name="val-inquiry" rows="5" disabled></textarea>
               </div>
           </div>
        </div>
       
       <div class='col-sm-12'> Remaks
		<div class="form-group">
               <div class='input-group'>
                   <textarea class="form-control" id="txtRemaks" runat="server" name="val-inquiry" rows="5"></textarea>
               </div>
           </div>
        </div>
                       <div class='col-sm-12'>
                           <br />
                           <%--<button id="btnEmail" runat="server" type="button" onclick="<%=btnSaveExEmail.ClientID %>.click()" class="btn mb-1 btn-rounded btn-success" visible="false">
	<span class="btn-icon-left"><i class="fa fa-check color-success"></i> </span>Submit Email</button>--%>
                           <asp:Button runat="server" Visible="false" ID="btnSaveExEmail" CssClass="btn buttonColor" Text="Submit" OnClick="btnSaveExEmail_Click" OnClientClick="ShowLoading()"></asp:Button>

                       </div>
                       <div class='col-sm-12'>
                           <br />
                           <%--<button id="btnFFIS" runat="server" type="button" onclick="<%=btnSaveExFFIS.ClientID %>.click()" class="btn mb-1 btn-rounded btn-success" visible="false">
	<span class="btn-icon-left"><i class="fa fa-check color-success"></i> </span>Submit</button>--%>
                           <asp:Button runat="server" Visible="false" ID="btnSaveExFFIS" CssClass="btn buttonColor" Text="Submit" OnClick="btnSaveExFFIS_Click" OnClientClick="ShowLoading()"></asp:Button>

                       </div>
                       <div class='col-sm-12'>
                           <br />
                           <%--<button id="btnYunas" runat="server" type="button" onclick="<%=btnSaveExYunas.ClientID %>.click()" class="btn mb-1 btn-rounded btn-success" visible="false">
	<span class="btn-icon-left"><i class="fa fa-check color-success"></i> </span>Submit</button>--%>
                           <asp:Button runat="server" Visible="false" ID="btnSaveExYunas" CssClass="btn buttonColor" Text="Submit" OnClick="btnSaveExYunas_Click" OnClientClick="ShowLoading()"></asp:Button>

                       </div>
                       <div class='col-sm-12'>
                           <br />
                           <%--<button id="btnNet" runat="server" type="button" onclick="<%=btnSaveExNet.ClientID %>.click()" class="btn mb-1 btn-rounded btn-success" visible="false">
	<span class="btn-icon-left"><i class="fa fa-check color-success"></i> </span>Submit</button>--%>
                           <asp:Button runat="server" Visible="false" ID="btnSaveExNet" CssClass="btn buttonColor" Text="Submit" OnClick="btnSaveExNet_Click" OnClientClick="ShowLoading()"></asp:Button>

                       </div>


                   </div>
               </div>
<%--               <div class="modal-footer">
                   <asp:Button runat="server" ID="btnClose" CssClass="btn buttonColor" Text="Close" OnClick="btnClose_Click"></asp:Button>
               </div>--%>

           </div>
       </div>
   </div>



    <!-- ITSupport modal -->
    <div class="modal fade bs-example-modal-lg" id="mdlITSupport" tabindex="-1" role="dialog" aria-hidden="true">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">

                <div class="modal-header">
                    <h4 class="modal-title" id="myModalLabel3">List System Owner (IT)</h4>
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



    <script type="text/javascript" src="vendors/date/JS/jquery-1.10.2.min.js"></script>
     <script>

     $(window).on('load', function () {

             var tableId = '#<%= TableStatusUserRequestAcces.ClientID %>';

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
    <script>
        $(document).ready(function () {
            $(".datepicker1").datepicker({ format: 'mm/dd/yyyy', autoclose: true, todayBtn: 'linked' })
        });
    </script>

    <script src="plugins/tables/js/datatable/dataTables.fixedColumns.min.js"></script>
    <script src="plugins/tables/js/datatable/dataTables.fixedColumns.js"></script>

    <script type="text/javascript">
        $(document).ready(function () {
            //$(".grid").DataTable(
            //    {
            //        scrollY: "500px",
            //        scrollY: true,
            //        scrollCollapse: true,
            //        paging: false
            //        //fixedColumns: {
            //        //	left: 2
            //        //}

            //    });

            $(".grid").DataTable({
                scrollY: "500px",
                scrollX: true,
                scrollCollapse: true,
                paging: true
            });
        });
    </script>

    <!--**********************************
    Modal Confirm Yunas
    ***********************************-->
    <div class="modal fade bs-example-modal-lg" id="mdlConfirmYunas" tabindex="-1" role="dialog" aria-hidden="true" data-backdrop="false">
        <div class="modal-dialog modal-dialog-centered">
            <div class="modal-content">
                <div class="modal-header justify-content-center">
                    <asp:Image ID="Image1" runat="server" Width="20%" Height="90%" ImageUrl="~/images/info.png" />
                </div>
                <div class="modal-body text-center">
                    <h3>Yunas has not yet been approved, click Send to reminder.</h3>
                </div>
                <div class="modal-footer justify-content-center">
                    <button type="button" onclick="<%=btnSend.ClientID %>.click()" class="btn btn-danger">Send</button>
                    <asp:Button runat="server" Style="display: none;" ID="btnSend" OnClick="btnSend_Click"></asp:Button>
                    <button type="button" class="btn btn-secondary" data-dismiss="modal">Close</button>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
