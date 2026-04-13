<%@ Page Title="" Language="C#" MasterPageFile="~/Layout.Master" AutoEventWireup="true" CodeBehind="SendBulkMassEmail.aspx.cs" Inherits="IT_ADMIN.SendBulkMassEmail" Async="true" %>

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

    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/sweetalert/1.1.3/sweetalert.css" />
    <script src="https://cdnjs.cloudflare.com/ajax/libs/sweetalert/1.1.3/sweetalert.min.js"></script>
    <%--<link href="../build/css/custom.min.css" rel="stylesheet">--%>
    <link href="vendors/sweetalert.css" rel="stylesheet" />
    <script type="text/javascript">
        function Func() {
            swal({
                title: 'Sending Success',
                text: 'Email has been send',
                type: 'success',
                showConfirmButton: true,
                html: true
            },
                function redirect() {
                    window.location.href = 'SendBulkMassEmail.aspx';
                }
            );
        }
    </script>

    <script type="text/javascript">
        function Func2() {
            swal({
                title: 'Upload Success',
                text: 'Email ready to be sent',
                timer: '2000',
                type: 'success',
                showConfirmButton: false,
                html: true
            },
                function redirect() {
                    window.location.href = 'SendBulkMassEmail.aspx';
                }
            );
        }
    </script>

    <script type="text/javascript">
        function Func1() {
            swal('Sending Failed!', 'You must enter a correct Username and/or Password. Please try again.', 'error');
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
            <h1 class="page-header text-overflow" style="color: white;">Send Mass Email</h1>
        </div>
        <ol class="breadcrumb">
            <li class="breadcrumb-item"><a href="javascript:void(0)">User Management</a></li>
            <li class="breadcrumb-item active"><a>Send Mass Email</a></li>
        </ol>
    </div>
    <asp:HiddenField ID="txtusername" runat="server" />
    <asp:HiddenField ID="txtfullname" runat="server" />
    <asp:HiddenField ID="txtnik" runat="server" />
    <asp:HiddenField ID="txtpass" runat="server" />
    <asp:HiddenField ID="txtEmail" runat="server" />

    <div class="container-fluid">
        <div class="row">
            <div class="col-md-12 col-sm-12 ">
                <div class="card custom-card-body">
                    <div class="card-body">
                        <div class="row">
                            <div class='col-sm-12'>
                                <fieldset class="scheduler-border">
                                    <legend class="scheduler-border">Send Mass Email</legend>
                                    <div class="control-group">
                                        <div class="row">
                                            <div class='col-sm-3'>
                                                <button type="button" onclick="<%=btnDownloadTemplate.ClientID %>.click()" class="btn mb-1 buttonColor">
                                                    Download Template
											<span class="btn-icon-right"><i class="fa fa-download"></i></span>
                                                </button>
                                                <asp:Button runat="server" Style="display: none;" ID="btnDownloadTemplate" OnClick="btnDownloadTemplate_Click"></asp:Button>
                                            </div>
                                            <div class='col-sm-3'>
                                                <button type="button" onclick="<%=btnImportExcel.ClientID %>.click()" class="btn mb-1 buttonColor">
                                                    Import Excel
											<span class="btn-icon-right"><i class="fa fa-plus-circle"></i></span>
                                                </button>
                                                <asp:Button runat="server" Style="display: none;" ID="btnImportExcel" OnClick="btnImportExcel_Click"></asp:Button>
                                            </div>
                                            <div class='col-sm-3'>
                                                <button type="button" onclick="<%=btnSendEmail.ClientID %>.click()" class="btn mb-1 buttonColor">
                                                    Send Email
											<span class="btn-icon-right"><i class="fa fa-send"></i></span>
                                                </button>
                                                <asp:Button runat="server" Style="display: none;" ID="btnSendEmail" OnClick="btnSendEmail_Click"></asp:Button>
                                            </div>
                                            <div class='col-sm-6'></div>
                                            <div class='col-sm-12'>
                                                <div class="table-responsive">
                                                    <asp:GridView ID="TableEmployees" runat="server" CssClass="table table-striped table-bordered zero-configuration" AutoGenerateColumns="False" Style="width: 100%"
                                                        ShowHeaderWhenEmpty="true" EmptyDataText="No Record Found" OnRowCommand="TableEmployees_RowCommand" OnSelectedIndexChanged="TableEmployees_SelectedIndexChanged">
                                                        <HeaderStyle BackColor="#06183d" ForeColor="White" />
                                                        <Columns>
                                                            <%--<asp:CommandField ShowSelectButton="True" buttontype="Image" SelectImageUrl="~/images/edit.png" SelectText="Edit" ControlStyle-ForeColor="Blue"/>--%>
                                                            <asp:BoundField DataField="id" HeaderText="id" />
                                                            <asp:BoundField DataField="NIK" HeaderText="NIK" />
                                                            <asp:BoundField DataField="FULLNAME" HeaderText="FULLNAME" />
                                                            <asp:BoundField DataField="EMAIL" HeaderText="EMAIL" />
                                                            <asp:BoundField DataField="USERNAME" HeaderText="USERNAME" />
                                                            <asp:BoundField DataField="PASSWORD" HeaderText="PASSWORD" />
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

    <div class="modal fade" id="myModal">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header">
                    <h4 class="modal-title">Import Excel File</h4>
                    <button type="button" class="close" data-dismiss="modal">×</button>
                </div>
                <div class="modal-body">
                    <div class="row">
                        <div class="col-md-12">
                            <div class="form-group">
                                <label>Choose excel file</label>
                                <div class="input-group">
                                    <div class="custom-file">
                                        <%--<asp:FileUpload ID="FileUpload1" CssClass="custom-file-input" runat="server" />--%>
                                        <asp:FileUpload ID="FileUpload1" AllowMultiple="false" runat="server" />
                                        <%--<label class="custom-file-label"></label>  --%>
                                    </div>
                                    <label id="filename"></label>
                                    <div class="input-group-append">
                                        <%--<asp:Button ID="btnUpload" runat="server" CssClass="btn btn-outline-primary" Text="Upload" OnClick="btnUpload_Click" />  --%>
                                        <button type="button" onclick="<%=btnUpload.ClientID %>.click()" class="btn mb-1 buttonColor">
                                            Upload
														<span class="btn-icon-right"><i class="fa fa-upload"></i></span>
                                        </button>
                                        <asp:Button runat="server" Style="display: none;" ID="btnUpload" OnClick="btnUpload_Click"></asp:Button>
                                    </div>
                                </div>
                                <asp:Label ID="lblMessage" runat="server"></asp:Label>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-danger" data-dismiss="modal">Close</button>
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
    <script src="vendors/sweetalert.js"></script>
    <script src="vendors/sweetalert.min.js"></script>

    <script type="text/javascript">
        $(document).ready(function () {
            $("[id*=TableEmployees]").DataTable(
                {
                    bLengthChange: true,
                    lengthMenu: [[5, 10, -1], [5, 10, "All"]],
                    bFilter: true,
                    bSort: true,
                    bPaginate: true
                });
        });
    </script>
</asp:Content>
