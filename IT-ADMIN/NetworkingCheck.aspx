<%@ Page Title="" Language="C#" MasterPageFile="~/Layout.Master" AutoEventWireup="true" CodeBehind="NetworkingCheck.aspx.cs" Inherits="IT_ADMIN.NetworkingCheck" %>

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
                text: 'Network Checking Successfully Updated',
                timer: '2000',
                type: 'success',
                showConfirmButton: false,
                html: true
            },
                function redirect() {
                    window.location.href = 'NetworkingCheck.aspx';
                }
            );
        }
    </script>
    <script type="text/javascript">
        function FuncSave() {
            swal({
                title: 'Save Success',
                text: 'Network Checking Successfully Submit',
                timer: '2000',
                type: 'success',
                showConfirmButton: false,
                html: true
            },
                function redirect() {
                    window.location.href = 'NetworkingCheck.aspx';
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
            <h1 class="page-header text-overflow" style="color: white;">Networking Check</h1>
        </div>
        <ol class="breadcrumb">
            <li class="breadcrumb-item"><a href="javascript:void(0)">Home</a></li>
            <li class="breadcrumb-item"><a href="javascript:void(0)">Log Book</a></li>
            <li class="breadcrumb-item active"><a>Networking Check</a></li>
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
    <div class='col-sm-3' hidden>
        PIC
		<div class="form-group">
            <div class='input-group'>
                <input runat="server" id="txtPICUpdate" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="PIC" required="required" disabled>
            </div>
        </div>
    </div>
    <div class='col-sm-3' hidden>
        Section
		<div class="form-group">
            <div class='input-group'>
                <input runat="server" id="txtSectionUpdate" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Section" required="required" disabled>
            </div>
        </div>
    </div>
    <div class='col-sm-3' hidden>
        Location
		<div class="form-group">
            <div class='input-group'>
                <input runat="server" id="txtLocationUpdate" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Location" required="required" disabled>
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
                                                    <i class="fa fa-plus-circle"></i>&nbsp;&nbsp;New</button>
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
                                                        <i class="fa fa-search"></i>Check</button>
                                                    <asp:Button runat="server" Style="display: none;" ID="btnCheck" OnClick="btnCheck_Click"></asp:Button>
                                                </div>
                                            </div>
                                        </div>
                                            </div>
                                            <br />
                                            <div class="col-sm-12">
                                                <div class="card">
                                                    <div class="card-body">
                                                        <div runat="server" id="btnGenerateReport">
                                                            <button type="button" class="btn buttonColor" onclick="<%=btnGeneratePDF.ClientID %>.click()">
                                                                <i class="fa fa-file-pdf-o"></i>Get .pdf</button>
                                                            <asp:Button runat="server" Style="display: none;" ID="btnGeneratePDF" OnClick="btnGeneratePDF_Click"></asp:Button>

                                                            <button type="button" class="btn buttonColor" onclick="<%=btnGenerateExcel.ClientID %>.click()">
                                                                <i class="fa fa-file-excel-o"></i>Get .xlsx</button>
                                                            <asp:Button runat="server" Style="display: none;" ID="btnGenerateExcel" OnClick="btnGenerateExcel_Click"></asp:Button>
                                                        </div>
                                                        <div class="table-responsive">
                                                            <asp:GridView ID="TableNetworkingLog" runat="server" CssClass="table table-striped table-bordered table-hover zero-configuration" AutoGenerateColumns="False" Style="width: 100%"
                                                                ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowDataBound="TableNetworkingLog_RowDataBound" OnRowCommand="TableNetworkingLog_RowCommand" OnSelectedIndexChanged="TableNetworkingLog_SelectedIndexChanged">
                                                                <HeaderStyle BackColor="#06183d" ForeColor="White" />
                                                                <Columns>
                                                                    <asp:TemplateField HeaderText="Edit">
                                                                        <ItemTemplate>
                                                                            <asp:LinkButton runat="server" ID="btnEdit" CommandName="Ubah" CommandArgument="<%# Container.DataItemIndex %>" CssClass="btn buttonColorGridview" OnClick="btnEdit_Click" ToolTip="Edit"><i class="fa fa-edit"></i> Edit</asp:LinkButton>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="Download Document">
                                                                        <ItemTemplate>
                                                                            <asp:LinkButton runat="server" ID="btnDownload" CommandName="Download" CommandArgument="<%# Container.DataItemIndex %>" CssClass="btn buttonColorGridview" OnClick="btnDownload_Click" ToolTip="Download"><i class="fa fa-download"></i> Download</asp:LinkButton>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:BoundField DataField="check_date" HeaderText="Date" />
                                                                    <asp:BoundField DataField="PIC" HeaderText="Last Updated" />
                                                                    <asp:TemplateField HeaderText="JKT-HO" ItemStyle-HorizontalAlign="Center">
                                                                        <ItemTemplate>
                                                                            <asp:CheckBox ID="chkJKTHO" runat="server" Checked='<%# Eval("jkt_ho") %>' Enabled="false" />
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="SOEWARNA" ItemStyle-HorizontalAlign="Center">
                                                                        <ItemTemplate>
                                                                            <asp:CheckBox ID="chkSOEWARNA" runat="server" Checked='<%# Eval("soewarna") %>' Enabled="false" />
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="AIR CARGO" ItemStyle-HorizontalAlign="Center">
                                                                        <ItemTemplate>
                                                                            <asp:CheckBox ID="chkAIRCARGO" runat="server" Checked='<%# Eval("air_cargo") %>' Enabled="false" />
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="CIBITUNG" ItemStyle-HorizontalAlign="Center">
                                                                        <ItemTemplate>
                                                                            <asp:CheckBox ID="chkcibitung" runat="server" Checked='<%# Eval("cibitung") %>' Enabled="false" />
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="SURABAYA" ItemStyle-HorizontalAlign="Center">
                                                                        <ItemTemplate>
                                                                            <asp:CheckBox ID="chksurabaya" runat="server" Checked='<%# Eval("surabaya") %>' Enabled="false" />
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="SEMARANG" ItemStyle-HorizontalAlign="Center">
                                                                        <ItemTemplate>
                                                                            <asp:CheckBox ID="chksemarang" runat="server" Checked='<%# Eval("semarang") %>' Enabled="false" />
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:BoundField DataField="Section" HeaderText="Section" />
                                                                    <asp:BoundField DataField="location" HeaderText="location" />
                                                                    <asp:BoundField DataField="remaks_ho" HeaderText="remaks_ho" />
                                                                    <asp:BoundField DataField="remaks_soewarna" HeaderText="remaks_soewarna" />
                                                                    <asp:BoundField DataField="remaks_aircargo" HeaderText="remaks_aircargo" />
                                                                    <asp:BoundField DataField="remaks_cibitung" HeaderText="remaks_cibitung" />
                                                                    <asp:BoundField DataField="remaks_surabaya" HeaderText="remaks_surabaya" />
                                                                    <asp:BoundField DataField="remaks_semarang" HeaderText="remaks_semarang" />
                                                                    <asp:BoundField DataField="id" HeaderText="id" />
                                                                    <%--<asp:BoundField DataField="status_check" HeaderText="Check Status" />--%>
                                                                </Columns>
                                                            </asp:GridView>
                                                        </div>
                                                    </div>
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
                    <h4 class="modal-title" id="myModalLabel112a">Add Networking Checklist</h4>
                    <%--<button type="button" class="close" data-dismiss="modal"><span aria-hidden="true">×</span>
			</button>--%>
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
                            <div class='col-sm-12' id="divJKTHO" runat="server">
                                JKT-HO
					<div class="input-group mb-3">
                        <div class="input-group-prepend">
                            <div class="input-group-text">
                                <asp:CheckBox runat="server" ID="ckJKTHO" Checked="false" />
                            </div>
                        </div>
                        <input runat="server" id="txtRemaksJKTHO" type="text" class="form-control" placeholder="Remaks">
                    </div>
                            </div>
                            <div class='col-sm-12' id="divSOEWARNA" runat="server">
                                SOEWARNA
					<div class="input-group mb-3">
                        <div class="input-group-prepend">
                            <div class="input-group-text">
                                <asp:CheckBox runat="server" ID="ckSoewarna" Checked="false" />
                            </div>
                        </div>
                        <input runat="server" id="txtRemaksSoewarna" type="text" class="form-control" placeholder="Remaks">
                    </div>
                            </div>
                            <div class='col-sm-12' id="divAirCargo" runat="server">
                                AIR CARGO
					<div class="input-group mb-3">
                        <div class="input-group-prepend">
                            <div class="input-group-text">
                                <asp:CheckBox runat="server" ID="ckAirCargo" Checked="false" />
                            </div>
                        </div>
                        <input runat="server" id="txtRemaksAirCargo" type="text" class="form-control" placeholder="Remaks">
                    </div>
                            </div>
                            <div class='col-sm-12' id="divCBT" runat="server">
                                CIBITUNG
					<div class="input-group mb-3">
                        <div class="input-group-prepend">
                            <div class="input-group-text">
                                <asp:CheckBox runat="server" ID="ckCibitung" Checked="false" />
                            </div>
                        </div>
                        <input runat="server" id="txtRemaksCibitung" type="text" class="form-control" placeholder="Remaks">
                    </div>
                            </div>
                            <div class='col-sm-12' id="divSUB" runat="server">
                                SURABAYA
					<div class="input-group mb-3">
                        <div class="input-group-prepend">
                            <div class="input-group-text">
                                <asp:CheckBox runat="server" ID="ckSurabaya" Checked="false" />
                            </div>
                        </div>
                        <input runat="server" id="txtRemaksSurabaya" type="text" class="form-control" placeholder="Remaks">
                    </div>
                            </div>
                            <div class='col-sm-12' id="divSRG" runat="server">
                                SEMARANG
					<div class="input-group mb-3">
                        <div class="input-group-prepend">
                            <div class="input-group-text">
                                <asp:CheckBox runat="server" ID="ckSemarang" Checked="false" />
                            </div>
                        </div>
                        <input runat="server" id="txtRemaksSemarang" type="text" class="form-control" placeholder="Remaks">
                    </div>
                            </div>
                            <div class='col-sm-12'>
                                Upload Document
					<div class="form-group">
                        <div class='input-group'>
                            <asp:FileUpload ID="FileUploadDocument" AllowMultiple="true" runat="server" />
                            <asp:Label ID="label2" runat="server" ForeColor="Green"></asp:Label>
                            <asp:HiddenField ID="hlbUploadOK" runat="server" />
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

    <!--**********************************
			Modal Edit
		***********************************-->
    <div class="modal fade bs-example-modal-lg" id="mdlEditLog" tabindex="-1" role="dialog" aria-hidden="true" data-backdrop="false">
        <div class="modal-dialog modal-dialog-centered">
            <div class="modal-content">

                <div class="modal-header">
                    <h4 class="modal-title" id="myModalLabel112sa">Edit Networking Checklist</h4>
                    <%--<button type="button" class="close" data-dismiss="modal"><span aria-hidden="true">×</span>
			</button>--%>
                </div>
                <div class="modal-body">
                    <div class="x_content">
                        <div class="row">
                            <asp:HiddenField ID="lblID" runat="server" />
                            <div class='col-sm-12'>
                                Checked Date
					<div class="form-group">
                        <div class='input-group'>
                            <input type="text" id="txtChackedDateUpdate" data-validate-length-range="5,15" runat="server" class="form-control input-rounded datepicker2" placeholder="Checked Date">
                        </div>
                    </div>
                            </div>
                            <div class='col-sm-12' id="divJKTHOUpdate" runat="server">
                                JKT-HO
					<div class="input-group mb-3">
                        <div class="input-group-prepend">
                            <div class="input-group-text">
                                <asp:CheckBox runat="server" ID="ckJKTHOUpdate" />
                            </div>
                        </div>
                        <input runat="server" id="txtRemaksJKTHOUpdate" type="text" class="form-control" placeholder="Remaks">
                    </div>
                            </div>
                            <div class='col-sm-12' id="divSOEWARNAUpdate" runat="server">
                                SOEWARNA
					<div class="input-group mb-3">
                        <div class="input-group-prepend">
                            <div class="input-group-text">
                                <asp:CheckBox runat="server" ID="ckSoewarnaUpdate" />
                            </div>
                        </div>
                        <input runat="server" id="txtRemaksSoewarnaUpdate" type="text" class="form-control" placeholder="Remaks">
                    </div>
                            </div>
                            <div class='col-sm-12' id="divAirCargoUpdate" runat="server">
                                AIR CARGO
					<div class="input-group mb-3">
                        <div class="input-group-prepend">
                            <div class="input-group-text">
                                <asp:CheckBox runat="server" ID="ckAirCargoUpdate" />
                            </div>
                        </div>
                        <input runat="server" id="txtRemaksAirCargoUpdate" type="text" class="form-control" placeholder="Remaks">
                    </div>
                            </div>
                            <div class='col-sm-12' id="divCBTUpdate" runat="server">
                                CIBITUNG
					<div class="input-group mb-3">
                        <div class="input-group-prepend">
                            <div class="input-group-text">
                                <asp:CheckBox runat="server" ID="ckCibitungUpdate" />
                            </div>
                        </div>
                        <input runat="server" id="txtRemaksCibitungUpdate" type="text" class="form-control" placeholder="Remaks">
                    </div>
                            </div>
                            <div class='col-sm-12' id="divSUBUpdate" runat="server">
                                SURABAYA
					<div class="input-group mb-3">
                        <div class="input-group-prepend">
                            <div class="input-group-text">
                                <asp:CheckBox runat="server" ID="ckSurabayaUpdate" />
                            </div>
                        </div>
                        <input runat="server" id="txtRemaksSurabayaUpdate" type="text" class="form-control" placeholder="Remaks">
                    </div>
                            </div>
                            <div class='col-sm-12' id="divSRGUpdate" runat="server">
                                SEMARANG
					<div class="input-group mb-3">
                        <div class="input-group-prepend">
                            <div class="input-group-text">
                                <asp:CheckBox runat="server" ID="ckSemarangUpdate" />
                            </div>
                        </div>
                        <input runat="server" id="txtRemaksSemarangUpdate" type="text" class="form-control" placeholder="Remaks">
                    </div>
                            </div>
                            <div class='col-sm-12'>
                                List of Uploaded Files :
					<div class="form-group">
                        <div class='input-group'>
                            <asp:Label ID="lblFilesUploaded" runat="server"></asp:Label>
                        </div>
                    </div>
                            </div>
                            <div class='col-sm-12'>
                                Upload Document
					<div class="form-group">
                        <div class='input-group'>
                            <asp:FileUpload ID="FileUpdateUploadDocument" AllowMultiple="true" runat="server" />
                            <asp:Label ID="label3" runat="server" ForeColor="Green"></asp:Label>
                            <asp:HiddenField ID="hlbUploadUpdateOK" runat="server" />
                        </div>
                    </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" onclick="<%=btnUpdate.ClientID %>.click()" class="btn mb-1 buttonColor">
                        Update
			<span class="btn-icon-right"><i class="fa fa-refresh"></i></span>
                    </button>
                    <asp:Button runat="server" Style="display: none;" ID="btnUpdate" OnClick="btnUpdate_Click"></asp:Button>
                    <button type="button" onclick="<%=btnCloseModalEdit.ClientID %>.click()" class="btn mb-1 buttonColor">
                        Close
			<span class="btn-icon-right"><i class="fa fa-remove"></i></span>
                    </button>
                    <asp:Button runat="server" Style="display: none;" ID="btnCloseModalEdit" OnClick="btnCloseModalEdit_Click"></asp:Button>
                </div>
            </div>
        </div>
    </div>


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
    <script>
        function showSucces() {
            toastr.options = {
                "closeButton": true,
                "debug": false,
                "progressBar": true,
                "preventDuplicates": false,
                "positionClass": "toast-bottom-right",
                "showDuration": "400",
                "hideDuration": "1000",
                "timeOut": "7000",
                "extendedTimeOut": "1000",
                "showEasing": "swing",
                "hideEasing": "linear",
                "showMethod": "fadeIn",
                "hideMethod": "fadeOut"
            }
            toastr["success"]("SAVE SUCCESS, Data Successfully Submited");

        }
    </script>
    <script>
        function showUpdate() {
            toastr.options = {
                "closeButton": true,
                "debug": false,
                "progressBar": true,
                "preventDuplicates": false,
                "positionClass": "toast-bottom-right",
                "showDuration": "400",
                "hideDuration": "1000",
                "timeOut": "7000",
                "extendedTimeOut": "1000",
                "showEasing": "swing",
                "hideEasing": "linear",
                "showMethod": "fadeIn",
                "hideMethod": "fadeOut"
            }
            toastr["success"]("UPDATE SUCCESS, Data Successfully Submited");

        }
    </script>
</asp:Content>
