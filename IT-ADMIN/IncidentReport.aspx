<%@ Page Title="" Language="C#" MasterPageFile="~/Layout.Master" AutoEventWireup="true" CodeBehind="IncidentReport.aspx.cs" Inherits="IT_ADMIN.IncidentReport" EnableEventValidation="false" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=15.0.0.0, Culture=neutral, PublicKeyToken=89845DCD8080CC91" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/sweetalert/1.1.3/sweetalert.css" />
    <script src="https://cdnjs.cloudflare.com/ajax/libs/sweetalert/1.1.3/sweetalert.min.js"></script>

    <link href="OtherThemes/acorn/scripts/sweetalert.css" rel="stylesheet" />
    <script type="text/javascript">
        function Func() {
            swal({
                title: 'Sent Success',
                text: 'Reminder Email Successfully Sent',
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

    <script>
        $(document).ready(function () {
            $(".datepicker1").datepicker({ format: 'mm/dd/yyyy', autoclose: true, todayBtn: 'linked' })
        });
    </script>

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
            <h1 class="page-header text-overflow" style="color: white;">Incident Report</h1>
        </div>
        <ol class="breadcrumb">
            <li class="breadcrumb-item"><a href="javascript:void(0)">Home</a></li>
            <li class="breadcrumb-item"><a href="javascript:void(0)">Log Book</a></li>
            <li class="breadcrumb-item active"><a>Incident Report</a></li>
        </ol>
    </div>

    <div hidden="hidden">
        <asp:HiddenField ID="hlbID" runat="server" />
        <asp:Label ID="lblNamaBranch" runat="server" Text=""></asp:Label>
        <asp:HiddenField ID="hlbnikreporter" runat="server" />
        <asp:HiddenField ID="hlbnikAcknowledge" runat="server" />
        <asp:HiddenField ID="hlbemailreporter" runat="server" />
        <asp:HiddenField ID="hlbemailitsupport" runat="server" />
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <rsweb:ReportViewer ID="ReportViewerIncidentReport" runat="server" Width="100%" Height="100%">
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
                                    <legend class="scheduler-border">Input Incident Of Report</legend>
                                    <div class="row">
                                        <asp:HiddenField ID="HiddenField1" runat="server" />
                                        <div class='col-sm-3'>
                                            Report No
                                            <div class="form-group">
                                                <div class='input-group'>
                                                    <input runat="server" id="txtReportNo" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Report No" required="required" disabled>
                                                </div>
                                            </div>
                                        </div>
                                        <div class='col-sm-3'>
                                            Report Date
                                            <div class="form-group">
                                                <div class='input-group'>
                                                    <input runat="server" id="txtReportDate" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Report Date" required="required" disabled>
                                                </div>
                                            </div>
                                        </div>
                                        <div class='col-sm-3'>
                                            Report Time
                                            <div class="form-group">
                                                <div class='input-group'>
                                                    <input runat="server" id="txtReportTime" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Report Time" required="required" disabled>
                                                </div>
                                            </div>
                                        </div>

                                        <div class='col-sm-3'>

                                            <div class="form-group">
                                                <div class='input-group'>
                                                </div>
                                            </div>
                                        </div>


                                        <div class='col-sm-3'>
                                            Report By
                                            <div class="form-group">
                                                <div class='input-group'>
                                                    <input runat="server" id="txtReportBy" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Report By" required="required" disabled>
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
                                            Location
                                            <div class="form-group">
                                                <div class='input-group'>
                                                    <input runat="server" id="txtLocation" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Branch" required="required" disabled>
                                                </div>
                                            </div>
                                        </div>

                                        <div class='col-sm-3'>
                                            Department
                                            <div class="form-group">
                                                <div class='input-group'>
                                                    <input runat="server" id="txtDepartment" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Department" required="required" disabled>
                                                </div>
                                            </div>
                                        </div>

                                        <div class='col-sm-3'>
                                            Type Of Incident
                                            <div class="form-group">
                                                <div class='input-group'>
                                                    <div class="form-check mb-3">
                                                        <label>
                                                            <asp:CheckBox runat="server" ID="ckIncident" />Incident</label>
                                                    </div>
                                                    <div class="form-check mb-3">
                                                        <label>
                                                            <asp:CheckBox runat="server" ID="ckNearMiss" />Near Miss</label>
                                                    </div>
                                                    <div class="form-check mb-3">
                                                        <label>
                                                            <asp:CheckBox runat="server" ID="ckSafety" />Safety</label>
                                                    </div>
                                                    <div class="form-check mb-3">
                                                        <label>
                                                            <asp:CheckBox runat="server" ID="ckOther" />Other</label>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                        <%--<asp:RequiredFieldValidator ErrorMessage="Required" ControlToValidate="ddlType" InitialValue="0" runat="server" ForeColor="Red" />--%>
                                        <div class='col-sm-9'>

                                            <div class="form-group">
                                                <div class='input-group'>
                                                </div>
                                            </div>
                                        </div>
                                        <div class='col-sm-12'>
                                            Problem
                                            <div class="form-group">
                                                <div class='input-group'>
                                                    <textarea class="form-control" id="txtProblem" runat="server" name="val-inquiry" rows="5" placeholder="What happened? Report any details that may have contributed to the incident"></textarea>

                                                </div>
                                            </div>
                                        </div>

                                        <div class='col-sm-12'>
                                            Problem Outcome
                                            <div class="form-group">
                                                <div class='input-group'>
                                                    <textarea class="form-control" id="txtProblemOutcome" runat="server" name="val-inquiry" rows="5" placeholder="Describe  the outcome: harm/health effects/damage."></textarea>

                                                </div>
                                            </div>
                                        </div>

                                        <div class='col-sm-12'>
                                            Corrective Measures
                                            <div class="form-group">
                                                <div class='input-group'>
                                                    <textarea class="form-control" id="txtCorrectiveMeasures" runat="server" name="val-inquiry" rows="5" placeholder="Describe corrective measures taken to address immediate hazards related to incident."></textarea>

                                                </div>
                                            </div>
                                        </div>

                                        <div class='col-sm-12'>
                                            Corrective Measures Attachment (Before)
                                            <div class="form-group">
                                                <div class='input-group'>

                                                    <asp:FileUpload ID="FileUpload1" runat="server" ToolTip="Select Only PDF File" />
                                                </div>
                                            </div>
                                        </div>
                                        <div class='col-sm-12'>
                                            Corrective Measures Attachment (After)
                                            <div class="form-group">
                                                <div class='input-group'>

                                                    <asp:FileUpload ID="FileUpload2" runat="server" ToolTip="Select Only PDF File" />
                                                </div>
                                            </div>
                                        </div>

                                        <div class='col-sm-12'>
                                            <br />
                                            <button type="button" onclick="<%=btnSubmit.ClientID %>.click()" class="btn mb-1 buttonColor">
                                                Submit
                                                <span class="btn-icon-right"><i class="fa fa-save"></i></span>
                                            </button>
                                            <asp:Button runat="server" Style="display: none;" ID="btnSubmit" OnClick="btnSubmit_Click"></asp:Button>

                                        </div>

                                        <div class='col-sm-12'>

                                            <div class="form-group">
                                                <div class='input-group'>
                                                </div>
                                            </div>
                                        </div>

                                    </div>
                                </fieldset>
                            </div>

                            <div class='col-sm-12'>
                                <fieldset class="scheduler-border">
                                    <legend class="scheduler-border">History Report of Incident</legend>
                                    <div class="table-responsive">
                                        <asp:GridView ID="TableHistoryReportIncident" runat="server" CssClass="table table-striped table-bordered zero-configuration text-nowrap" AutoGenerateColumns="False" Style="width: 100%"
                                            ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowDataBound="TableHistoryReportIncident_RowDataBound" OnRowCommand="TableHistoryReportIncident_RowCommand" OnSelectedIndexChanged="TableHistoryReportIncident_SelectedIndexChanged">
                                            <HeaderStyle BackColor="#06183d" ForeColor="White" />
                                            <Columns>
                                                <asp:TemplateField HeaderText="Action">
                                                    <ItemTemplate>
                                                        <asp:Button Text="Form" class="btn buttonColor" runat="server" CommandName="Form" CommandArgument="<%# Container.DataItemIndex %>" OnClick="Form_Click" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Action">
                                                    <ItemTemplate>
                                                        <asp:Button Text="Attachment Before" class="btn buttonColor" runat="server" CommandName="Attachment Before" CommandArgument="<%# Container.DataItemIndex %>" OnClick="AttachmentBefore_Click" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Action">
                                                    <ItemTemplate>
                                                        <asp:Button Text="Attachment After" class="btn buttonColor" runat="server" CommandName="Attachment After" CommandArgument="<%# Container.DataItemIndex %>" OnClick="AttachmentAfter_Click" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="report_no" HeaderText="Report No." />
                                                <asp:BoundField DataField="ReportDate" HeaderText="Report Date" />
                                                <asp:BoundField DataField="report_time" HeaderText="Report Time" />
                                                <asp:BoundField DataField="nik_reporter" HeaderText="NIK Reporter" />
                                                <asp:BoundField DataField="ReportBy" HeaderText="ReportBy" />
                                                <asp:BoundField DataField="problem" HeaderText="Problem" />
                                                <asp:BoundField DataField="problem_outcome" HeaderText="Problem Outcome" />
                                                <asp:BoundField DataField="corrective_measures" HeaderText="Corrective Measures" />
                                                <asp:BoundField DataField="cm_attachment_before" HeaderText="Attachmant Before" />
                                                <asp:BoundField DataField="FileUpload_before" HeaderText="FileUpload Before" />
                                                <asp:BoundField DataField="FileFormat_before" HeaderText="FileFormat Before" />
                                                <asp:BoundField DataField="cm_attachment_after" HeaderText="Attachmant After" />
                                                <asp:BoundField DataField="FileUpload_after" HeaderText="FileUpload After" />
                                                <asp:BoundField DataField="FileFormat_after" HeaderText="FileFormat After" />
                                                <asp:BoundField DataField="incident" HeaderText="Incident" />
                                                <asp:BoundField DataField="near_miss" HeaderText="Near Miss" />
                                                <asp:BoundField DataField="safety" HeaderText="Safety" />
                                                <asp:BoundField DataField="other" HeaderText="Other" />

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
