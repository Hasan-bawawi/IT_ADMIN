<%@ Page Title="" Language="C#" MasterPageFile="~/Layout.Master" AutoEventWireup="true" CodeBehind="backup_db_checking.aspx.cs" Inherits="IT_ADMIN.backup_db_checking" %>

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

        .container {
            display: block;
            position: relative;
            padding-left: 35px;
            margin-bottom: 20px;
            cursor: pointer;
            font-size: 25px;
        }

            /* Hide the default checkbox */
            .container input {
                visibility: hidden;
                cursor: pointer;
            }

        /* Create a custom checkbox */
        .mark {
            position: absolute;
            top: 0;
            left: 0;
            height: 25px;
            width: 25px;
            background-color: lightgray;
        }

        .container:hover input ~ .mark {
            background-color: gray;
        }

        .container input:checked ~ .mark {
            background-color: blue;
        }

        /* Create the mark/indicator (hidden when not checked) */
        .mark:after {
            content: "";
            position: absolute;
            display: none;
        }

        /* Show the mark when checked */
        .container input:checked ~ .mark:after {
            display: block;
        }

        /* Style the mark/indicator */
        .container .mark:after {
            left: 9px;
            top: 5px;
            width: 5px;
            height: 10px;
            border: solid white;
            border-width: 0 3px 3px 0;
            transform: rotate(45deg);
        }
    </style>

    <link href="vendors/sweetalert.css" rel="stylesheet" />
    <script type="text/javascript">
        function FuncUpdate() {
            swal({
                title: 'Update Success',
                text: 'Backup DB Checking Successfully Updated',
                timer: '2000',
                type: 'success',
                showConfirmButton: false,
                html: true
            },
                function redirect() {
                    window.location.href = 'backup_db_checking.aspx';
                }
            );
        }
    </script>
    <script type="text/javascript">
        function FuncSave() {
            swal({
                title: 'Save Success',
                text: 'Backup DB Checking Successfully Submit',
                timer: '2000',
                type: 'success',
                showConfirmButton: false,
                html: true
            },
                function redirect() {
                    window.location.href = 'backup_db_checking.aspx';
                }
            );
        }
    </script>
    <script type="text/javascript">
        function DuplicateDate() {
            swal('Save Failed!', 'The date you entered already has data, please enter another date', 'error');
        }
    </script>
    <script type="text/javascript">
        function EmptyDate() {
            swal('Save Failed!', 'Please select date!', 'error');
        }
    </script>
    <script type="text/javascript">
        function FailedUpload() {
            swal('Save Failed!', 'Please select the file for upload, please try again', 'error');
        }
    </script>
    <script type="text/javascript">
        function FailedMaximumUpload() {
            swal('Save Failed!', 'Please select Maximum (6) files', 'error');
        }
    </script>
    <script type="text/javascript">
        function FailedMustBePDF() {
            swal('Save Failed!', 'file type must be .png or .xlsx or .pdf and .jpg', 'error');
        }
    </script>
    <script type="text/javascript">
        function FailedMaxSize() {
            swal('Save Failed!', 'files not uploded size is greater then(2)MB', 'error');
        }
    </script>
    <script type="text/javascript">
        function FailedDownload() {
            swal('Download Failed!', 'files not found', 'error');
        }
    </script>
    <script type="text/javascript" src="vendors/date/JS/jquery-1.10.2.min.js"></script>

    <script>
        $(document).ready(function () {
            $(".datepicker1").datepicker({ format: 'mm/yyyy', viewMode: "months", minViewMode: "months", autoclose: true, todayBtn: 'linked' })
        });
    </script>
    <script>
        $(document).ready(function () {
            $(".datepicker2").datepicker({ format: 'mm/dd/yyyy', autoclose: true, todayBtn: 'linked' })
        });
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
            <h1 class="page-header text-overflow" style="color: white;">Backup DB Check</h1>
        </div>
        <ol class="breadcrumb">
            <li class="breadcrumb-item"><a href="javascript:void(0)">Home</a></li>
            <li class="breadcrumb-item"><a href="javascript:void(0)">Log Book</a></li>
            <li class="breadcrumb-item active"><a>Backup DB Check</a></li>
        </ol>
    </div>

    <div hidden="hidden">
        <asp:HiddenField ID="hlbID" runat="server" />
        <asp:Label ID="lblNamaBranch" runat="server" Text=""></asp:Label>
        <asp:HiddenField ID="hlbnikpic" runat="server" />
        <asp:HiddenField ID="hlbResult" runat="server" />
        <asp:HiddenField ID="hlbResultUpdate" runat="server" />
        <asp:HiddenField ID="hlbemailreporter" runat="server" />
        <asp:HiddenField ID="hlbemailitsupport" runat="server" />
        <rsweb:ReportViewer ID="ReportViewerNetworkingCheck" runat="server" Width="100%" Height="100%">
        </rsweb:ReportViewer>
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <div class='col-sm-3' hidden>
            PIC
		<div class="form-group">
            <div class='input-group'>
                <input runat="server" id="txtPIC" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="PIC" required="required" disabled>
            </div>
        </div>
        </div>
        <div class='col-sm-3' hidden>
            Section
		<div class="form-group">
            <div class='input-group'>
                <input runat="server" id="txtSection" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Section" required="required" disabled>
            </div>
        </div>
        </div>
        <div class='col-sm-3' hidden>
            Location
		<div class="form-group">
            <div class='input-group'>
                <input runat="server" id="txtLocation" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Location" required="required" disabled>
            </div>
        </div>
        </div>
    </div>

    <div class="container-fluid">
        <div class="row">
            <div class="col-md-12 col-sm-12 ">
                <div class="card custom-card-body">
                    <div class="card-body">
                        <div class="row">
                            <div class='col-sm-12'>
                                <fieldset class="scheduler-border">
                                    <legend class="scheduler-border">Create & Filter</legend>
                                    <div class="control-group">
                                        <div class="row">
                                            <div class='col-sm-12'>
                                                <button type="button" class="btn buttonColor" onclick="<%=btnNew.ClientID %>.click()">
                                                    <i class="fa fa-plus-circle"></i>&nbsp;New</button>
                                                <asp:Button runat="server" Style="display: none;" ID="btnNew" OnClick="btnNew_Click"></asp:Button>
                                            </div>
                                            <div class='col-sm-12'>
                                                <br />
                                            </div>
                                            <div class='col-sm-3'>
                                                Filter by Month
									            <div class="form-group">
                                                    <div class='input-group'>
                                                        <input type="text" id="txtMonth" data-validate-length-range="5,15" runat="server" class="form-control input-rounded datepicker1" placeholder="Month of log">
                                                        <div class="input-group-append">
                                                            <button type="button" class="btn buttonColor" onclick="<%=btnCheck.ClientID %>.click()">
                                                                <i class="fa fa-search"></i>&nbsp;Check</button>
                                                            <asp:Button runat="server" Style="display: none;" ID="btnCheck" OnClick="btnCheck_Click"></asp:Button>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </fieldset>
                            </div>
                            <div class='col-sm-12'>
                                <fieldset class="scheduler-border">
                                    <legend class="scheduler-border">List of Backup DB Check
                                        &nbsp;&nbsp;
                                        <button type="button" class="btn buttonColor" onclick="<%=btnGeneratePDF.ClientID %>.click()">
                                            <i class="fa fa-file-pdf-o"></i>&nbsp;&nbsp;Get .pdf</button>
                                        <asp:Button runat="server" Style="display: none;" ID="btnGeneratePDF" OnClick="btnGeneratePDF_Click"></asp:Button>

                                        <button type="button" class="btn buttonColor" onclick="<%=btnGenerateExcel.ClientID %>.click()">
                                            <i class="fa fa-file-excel-o"></i>&nbsp;&nbsp;Get .xlsx</button>
                                        <asp:Button runat="server" Style="display: none;" ID="btnGenerateExcel" OnClick="btnGenerateExcel_Click"></asp:Button>
                                    </legend>
                                    <div class="control-group">
                                        <div class="row">
                                            <div class='col-sm-12' id="tblIT_JKT" runat="server" visible="false">
                                                <div class="table-responsive">
                                                    <asp:GridView ID="TableBackupDBLogJKT" runat="server" CssClass="table table-striped table-bordered table-hover zero-configuration" AutoGenerateColumns="False" Style="width: 100%"
                                                        ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowDataBound="TableBackupDBLogJKT_RowDataBound" OnRowCommand="TableBackupDBLogJKT_RowCommand" OnSelectedIndexChanged="TableBackupDBLogJKT_SelectedIndexChanged">
                                                        <HeaderStyle BackColor="#06183d" ForeColor="White" />
                                                        <Columns>
                                                            <asp:TemplateField HeaderText="Edit">
                                                                <ItemTemplate>
                                                                    <asp:LinkButton runat="server" ID="btnEditJKT" CommandName="Ubah" CommandArgument="<%# Container.DataItemIndex %>" CssClass="btn buttonColorGridview" OnClick="btnEditJKT_Click" ToolTip="Edit"><i class="fa fa-edit"></i> Edit</asp:LinkButton>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:BoundField DataField="id" HeaderText="id" />
                                                            <asp:BoundField DataField="check_date" HeaderText="Date" />
                                                            <asp:TemplateField HeaderText="FFIS" ItemStyle-HorizontalAlign="Center">
                                                                <ItemTemplate>
                                                                    <asp:CheckBox ID="chkFFIS" runat="server" Checked='<%# Eval("ffis") %>' Enabled="false" />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:BoundField DataField="pic_ffis" HeaderText="PIC FFIS" />
                                                            <asp:TemplateField HeaderText="LMS" ItemStyle-HorizontalAlign="Center">
                                                                <ItemTemplate>
                                                                    <asp:CheckBox ID="chkLMS" runat="server" Checked='<%# Eval("lms") %>' Enabled="false" />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:BoundField DataField="pic_lms" HeaderText="PIC LMS" />
                                                            <asp:TemplateField HeaderText="IT Admin" ItemStyle-HorizontalAlign="Center">
                                                                <ItemTemplate>
                                                                    <asp:CheckBox ID="chkITAdmin" runat="server" Checked='<%# Eval("it_admin") %>' Enabled="false" />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:BoundField DataField="pic_itadmin" HeaderText="PIC ITAdmin" />
                                                            <asp:TemplateField HeaderText="HR System" ItemStyle-HorizontalAlign="Center">
                                                                <ItemTemplate>
                                                                    <asp:CheckBox ID="chkHRSystem" runat="server" Checked='<%# Eval("hr_system") %>' Enabled="false" />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:BoundField DataField="pic_hr_system" HeaderText="PIC HRSystem" />
                                                            <asp:TemplateField HeaderText="PEB OFF" ItemStyle-HorizontalAlign="Center">
                                                                <ItemTemplate>
                                                                    <asp:CheckBox ID="chkPEBOFF" runat="server" Checked='<%# Eval("peb_off") %>' Enabled="false" />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:BoundField DataField="pic_peb_off" HeaderText="PIC PEB OFF" />
                                                            <asp:TemplateField HeaderText="PIB OFF" ItemStyle-HorizontalAlign="Center">
                                                                <ItemTemplate>
                                                                    <asp:CheckBox ID="chkPIBOFF" runat="server" Checked='<%# Eval("pib_off") %>' Enabled="false" />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:BoundField DataField="pic_pib_off" HeaderText="PIC PIB OFF" />
                                                            <asp:TemplateField HeaderText="Manifest OFF Export" ItemStyle-HorizontalAlign="Center">
                                                                <ItemTemplate>
                                                                    <asp:CheckBox ID="chkManifestOFFExport" runat="server" Checked='<%# Eval("manifest_off_export") %>' Enabled="false" />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:BoundField DataField="pic_manifest_off_export" HeaderText="PIC Manifest OFF Export" />
                                                            <asp:TemplateField HeaderText="Manifest OFF Import" ItemStyle-HorizontalAlign="Center">
                                                                <ItemTemplate>
                                                                    <asp:CheckBox ID="chkManifestOFFImport" runat="server" Checked='<%# Eval("manifest_off_import") %>' Enabled="false" />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:BoundField DataField="pic_manifest_off_import" HeaderText="PIC Manifest OFF Import" />
                                                        </Columns>
                                                    </asp:GridView>
                                                </div>
                                            </div>

                                            <div class='col-sm-12' id="tblIT_CGK" runat="server" visible="false">
                                                <div class="table-responsive">
                                                    <asp:GridView ID="TableBackupDBLogCGK" runat="server" CssClass="table table-striped table-bordered table-hover zero-configuration" AutoGenerateColumns="False" Style="width: 100%"
                                                        ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowDataBound="TableBackupDBLogCGK_RowDataBound" OnRowCommand="TableBackupDBLogCGK_RowCommand" OnSelectedIndexChanged="TableBackupDBLogCGK_SelectedIndexChanged">
                                                        <HeaderStyle BackColor="#06183d" ForeColor="White" />
                                                        <Columns>
                                                            <asp:TemplateField HeaderText="Edit">
                                                                <ItemTemplate>
                                                                    <asp:LinkButton runat="server" ID="btnEditCGK" CommandName="Ubah" CommandArgument="<%# Container.DataItemIndex %>" CssClass="btn buttonColorGridview" OnClick="btnEditCGK_Click" ToolTip="Edit"><i class="fa fa-edit"></i> Edit</asp:LinkButton>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:BoundField DataField="id" HeaderText="id" />
                                                            <asp:BoundField DataField="check_date" HeaderText="Date" />
                                                            <asp:TemplateField HeaderText="TPS Online" ItemStyle-HorizontalAlign="Center">
                                                                <ItemTemplate>
                                                                    <asp:CheckBox ID="chkTPSOnline" runat="server" Checked='<%# Eval("tps_online") %>' Enabled="false" />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:BoundField DataField="pic_tps_online" HeaderText="PIC TPS Online" />
                                                            <asp:TemplateField HeaderText="PDR" ItemStyle-HorizontalAlign="Center">
                                                                <ItemTemplate>
                                                                    <asp:CheckBox ID="chkPDR" runat="server" Checked='<%# Eval("pdr") %>' Enabled="false" />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:BoundField DataField="pic_pdr" HeaderText="PIC PDR" />
                                                            <asp:TemplateField HeaderText="Portal" ItemStyle-HorizontalAlign="Center">
                                                                <ItemTemplate>
                                                                    <asp:CheckBox ID="chkPortal" runat="server" Checked='<%# Eval("portal") %>' Enabled="false" />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:BoundField DataField="pic_portal" HeaderText="PIC Portal" />
                                                            <asp:TemplateField HeaderText="QMS" ItemStyle-HorizontalAlign="Center">
                                                                <ItemTemplate>
                                                                    <asp:CheckBox ID="chkQMS" runat="server" Checked='<%# Eval("qms") %>' Enabled="false" />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:BoundField DataField="pic_qms" HeaderText="PIC QMS" />
                                                            <asp:TemplateField HeaderText="PEB AFF" ItemStyle-HorizontalAlign="Center">
                                                                <ItemTemplate>
                                                                    <asp:CheckBox ID="chkPEBAFF" runat="server" Checked='<%# Eval("peb_aff") %>' Enabled="false" />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:BoundField DataField="pic_peb_aff" HeaderText="PIC PEB AFF" />
                                                            <asp:TemplateField HeaderText="PIB AFF" ItemStyle-HorizontalAlign="Center">
                                                                <ItemTemplate>
                                                                    <asp:CheckBox ID="chkPIBAFF" runat="server" Checked='<%# Eval("pib_aff") %>' Enabled="false" />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:BoundField DataField="pic_pib_aff" HeaderText="PIC PIB AFF" />
                                                            <asp:TemplateField HeaderText="Manifest AFF Export" ItemStyle-HorizontalAlign="Center">
                                                                <ItemTemplate>
                                                                    <asp:CheckBox ID="chkManifestAFFExport" runat="server" Checked='<%# Eval("manifest_aff_export") %>' Enabled="false" />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:BoundField DataField="pic_manifest_aff_export" HeaderText="PIC Manifest AFF Export" />
                                                            <asp:TemplateField HeaderText="Manifest AFF Import" ItemStyle-HorizontalAlign="Center">
                                                                <ItemTemplate>
                                                                    <asp:CheckBox ID="chkManifestAFFImport" runat="server" Checked='<%# Eval("manifest_aff_import") %>' Enabled="false" />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:BoundField DataField="pic_manifest_aff_import" HeaderText="PIC Manifest AFF Import" />
                                                        </Columns>
                                                    </asp:GridView>
                                                </div>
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

    <!--**********************************
		Modal Add New
	***********************************-->
    <div class="modal fade bs-example-modal-lg" id="mdlNewLog" tabindex="-1" role="dialog" aria-hidden="true" data-backdrop="false">
        <div class="modal-dialog modal-dialog-centered">
            <div class="modal-content">

                <div class="modal-header">
                    <h4 class="modal-title" id="myModalLabel112a">Add Backup DB Checklist</h4>
                </div>
                <div class="modal-body">
                    <div class="x_content">
                        <div class="row">
                            <div class='col-sm-12'>
                                Checked Date
				                <div class="form-group">
                                    <div class='input-group'>
                                        <input type="text" id="txtCheckedDate" data-validate-length-range="5,15" runat="server" class="form-control input-rounded datepicker2" placeholder="Checked Date">
                                    </div>
                                </div>
                            </div>
                            <div class='col-sm-12' id="divHidJKT" runat="server" visible="false">
                                <div class="row">
                                    <!--**********************************
                                            YLID-JKT
                                        ***********************************-->
                                    <div class='col-sm-6' id="divFFIS" runat="server">
                                        <div class="input-group mb-3">
                                            <div class="input-group-prepend">
                                                <div class="input-group-text">
                                                    <asp:CheckBox runat="server" ID="chkFFIS" Checked="false" />
                                                </div>
                                            </div>
                                            <input runat="server" id="Text2" type="text" class="form-control" value="FFIS" disabled>
                                        </div>
                                    </div>
                                    <div class='col-sm-6' id="divLMS" runat="server">
                                        <div class="input-group mb-3">
                                            <div class="input-group-prepend">
                                                <div class="input-group-text">
                                                    <asp:CheckBox runat="server" ID="chkLMS" Checked="false" />
                                                </div>
                                            </div>
                                            <input runat="server" id="Text1" type="text" class="form-control" value="LMS" disabled>
                                        </div>
                                    </div>
                                    <div class='col-sm-6' id="divITAdmin" runat="server">
                                        <div class="input-group mb-3">
                                            <div class="input-group-prepend">
                                                <div class="input-group-text">
                                                    <asp:CheckBox runat="server" ID="chkITAdmin" Checked="false" />
                                                </div>
                                            </div>
                                            <input runat="server" id="Text3" type="text" class="form-control" value="IT Admin" disabled>
                                        </div>
                                    </div>
                                    <div class='col-sm-6' id="divHRSystem" runat="server">
                                        <div class="input-group mb-3">
                                            <div class="input-group-prepend">
                                                <div class="input-group-text">
                                                    <asp:CheckBox runat="server" ID="chkHRSystem" Checked="false" />
                                                </div>
                                            </div>
                                            <input runat="server" id="Text4" type="text" class="form-control" value="HR System" disabled>
                                        </div>
                                    </div>
                                    <div class='col-sm-6' id="divPEBOFF" runat="server">
                                        <div class="input-group mb-3">
                                            <div class="input-group-prepend">
                                                <div class="input-group-text">
                                                    <asp:CheckBox runat="server" ID="chkPEBOFF" Checked="false" />
                                                </div>
                                            </div>
                                            <input runat="server" id="Text5" type="text" class="form-control" value="PEB OFF" disabled>
                                        </div>
                                    </div>
                                    <div class='col-sm-6' id="divPIBOFF" runat="server">
                                        <div class="input-group mb-3">
                                            <div class="input-group-prepend">
                                                <div class="input-group-text">
                                                    <asp:CheckBox runat="server" ID="chkPIBOFF" Checked="false" />
                                                </div>
                                            </div>
                                            <input runat="server" id="Text6" type="text" class="form-control" value="PIB OFF" disabled>
                                        </div>
                                    </div>
                                    <div class='col-sm-6' id="divManifestOFFExport" runat="server">
                                        <div class="input-group mb-3">
                                            <div class="input-group-prepend">
                                                <div class="input-group-text">
                                                    <asp:CheckBox runat="server" ID="chkManifestOFFExport" Checked="false" />
                                                </div>
                                            </div>
                                            <input runat="server" id="Text7" type="text" class="form-control" value="Manifest OFF Export" disabled>
                                        </div>
                                    </div>
                                    <div class='col-sm-6' id="divManifestOFFImport" runat="server">
                                        <div class="input-group mb-3">
                                            <div class="input-group-prepend">
                                                <div class="input-group-text">
                                                    <asp:CheckBox runat="server" ID="chkManifestOFFImport" Checked="false" />
                                                </div>
                                            </div>
                                            <input runat="server" id="Text8" type="text" class="form-control" value="Manifest OFF Import" disabled>
                                        </div>
                                    </div>
                                </div>
                            </div>


                            <div class='col-sm-12' id="divHidCGK" runat="server" visible="false">
                                <div class="row">
                                    <!--**********************************
                                        YLID-CGK
                                    ***********************************-->
                                    <div class='col-sm-6' id="divTPSOnline" runat="server">
                                        <div class="input-group mb-3">
                                            <div class="input-group-prepend">
                                                <div class="input-group-text">
                                                    <asp:CheckBox runat="server" ID="chkTPSOnline" Checked="false" />
                                                </div>
                                            </div>
                                            <input runat="server" id="Text9" type="text" class="form-control" value="TPS Online" disabled>
                                        </div>
                                    </div>
                                    <div class='col-sm-6' id="divPDR" runat="server">
                                        <div class="input-group mb-3">
                                            <div class="input-group-prepend">
                                                <div class="input-group-text">
                                                    <asp:CheckBox runat="server" ID="chkPDR" Checked="false" />
                                                </div>
                                            </div>
                                            <input runat="server" id="Text10" type="text" class="form-control" value="PDR" disabled>
                                        </div>
                                    </div>
                                    <div class='col-sm-6' id="divPortal" runat="server">
                                        <div class="input-group mb-3">
                                            <div class="input-group-prepend">
                                                <div class="input-group-text">
                                                    <asp:CheckBox runat="server" ID="chkPortal" Checked="false" />
                                                </div>
                                            </div>
                                            <input runat="server" id="Text11" type="text" class="form-control" value="Portal" disabled>
                                        </div>
                                    </div>
                                    <div class='col-sm-6' id="divQMS" runat="server">
                                        <div class="input-group mb-3">
                                            <div class="input-group-prepend">
                                                <div class="input-group-text">
                                                    <asp:CheckBox runat="server" ID="chkQMS" Checked="false" />
                                                </div>
                                            </div>
                                            <input runat="server" id="Text12" type="text" class="form-control" value="QMS" disabled>
                                        </div>
                                    </div>
                                    <div class='col-sm-6' id="divPEBAFF" runat="server">
                                        <div class="input-group mb-3">
                                            <div class="input-group-prepend">
                                                <div class="input-group-text">
                                                    <asp:CheckBox runat="server" ID="chkPEBAFF" Checked="false" />
                                                </div>
                                            </div>
                                            <input runat="server" id="Text13" type="text" class="form-control" value="PEB AFF" disabled>
                                        </div>
                                    </div>
                                    <div class='col-sm-6' id="divPIBAFF" runat="server">
                                        <div class="input-group mb-3">
                                            <div class="input-group-prepend">
                                                <div class="input-group-text">
                                                    <asp:CheckBox runat="server" ID="chkPIBAFF" Checked="false" />
                                                </div>
                                            </div>
                                            <input runat="server" id="Text14" type="text" class="form-control" value="PIB AFF" disabled>
                                        </div>
                                    </div>
                                    <div class='col-sm-6' id="divManifestAFFExport" runat="server">
                                        <div class="input-group mb-3">
                                            <div class="input-group-prepend">
                                                <div class="input-group-text">
                                                    <asp:CheckBox runat="server" ID="chkManifestAFFExport" Checked="false" />
                                                </div>
                                            </div>
                                            <input runat="server" id="Text15" type="text" class="form-control" value="Manifest AFF Export" disabled>
                                        </div>
                                    </div>
                                    <div class='col-sm-6' id="divManifestAFFImport" runat="server">
                                        <div class="input-group mb-3">
                                            <div class="input-group-prepend">
                                                <div class="input-group-text">
                                                    <asp:CheckBox runat="server" ID="chkManifestAFFImport" Checked="false" />
                                                </div>
                                            </div>
                                            <input runat="server" id="Text16" type="text" class="form-control" value="Manifest AFF Import" disabled>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" onclick="<%=btnSave.ClientID %>.click()" class="btn mb-1 buttonColor">
                        Save
		            <span class="btn-icon-right"><i class="fa fa-save"></i></span>
                    </button>
                    <asp:Button runat="server" Style="display: none;" ID="btnSave" OnClick="btnSave_Click"></asp:Button>
                    <button type="button" onclick="<%=btnCloseModalAddNew.ClientID %>.click()" class="btn mb-1 buttonColor">
                        Close
		            <span class="btn-icon-right"><i class="fa fa-remove"></i></span>
                    </button>
                    <asp:Button runat="server" Style="display: none;" ID="btnCloseModalAddNew" OnClick="btnCloseModalAddNew_Click"></asp:Button>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
