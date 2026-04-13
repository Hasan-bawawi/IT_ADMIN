<%@ Page Title="" Language="C#" MasterPageFile="~/Layout.Master" AutoEventWireup="true" CodeBehind="profile.aspx.cs" Inherits="IT_ADMIN.profile" %>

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
    <script src="vendors/sweetalert.js"></script>
    <script src="vendors/sweetalert.min.js"></script>

    <script type="text/javascript">
        function FuncUpdate() {
            swal({
                title: 'Update Success',
                text: 'Signature Successfully Updated',
                timer: '2000',
                type: 'success',
                showConfirmButton: false,
                html: true,
            },
                function redirect() {
                    window.location.href = 'profile.aspx';
                }
            );
        }
    </script>
    <script type="text/javascript">
        function FailedUpload() {
            swal('Save Failed!', 'Please select the file for upload, please try again', 'error');
        }
    </script>
    <script type="text/javascript">
        function FailedUpload2() {
            swal('Save Failed!', 'Select Only images (.jpg, and .png)', 'error');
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
            <h1 class="page-header text-overflow" style="color: white;">Profile</h1>
        </div>
        <ol class="breadcrumb">
            <li class="breadcrumb-item"><a href="javascript:void(0)">Account</a></li>
            <li class="breadcrumb-item active"><a>Profile</a></li>
        </ol>
    </div>

    <div hidden="hidden">
        <asp:Label ID="lblNamaBranch" runat="server" Text=""></asp:Label>
    </div>

    <div class="container-fluid">
        <div class="row">
            <div class="col-md-6 col-sm-6 ">
                <div class="card custom-card-body">
                    <div class="card-body">
                        <div class="row">
                            <div class='col-sm-12'>
                                <fieldset class="scheduler-border">
                                    <legend class="scheduler-border">My Profile</legend>
                                    <div class="control-group">
                                        <div class="row">
                                            <div class="col-sm-12">
                                                <div class="media align-items-center mb-4">
                                                    <%--<img class="mr-3" src="images/img.png" width="80" height="80" alt="">--%>
                                                    <asp:Image ID="PhotoUser" class="mr-3" ImageUrl="~/images/img.png" runat="server" Width="80" Height="80" />
                                                    <div class="media-body">
                                                        <asp:HiddenField ID="sds" runat="server" />
                                                        <h3 class="mb-0">
                                                            <asp:Label ID="lbDetailFullname" runat="server"></asp:Label></h3>
                                                        <p class="text-muted mb-0">
                                                            <asp:Label ID="lbDetailPosition" runat="server"></asp:Label>
                                                        </p>
                                                        <p class="text-muted mb-0">
                                                            <asp:Label ID="hlbDetailNIK" runat="server"></asp:Label>
                                                        </p>
                                                        <asp:LinkButton ID="btnChangeSignature" runat="server" class="badge badge-pill badge-warning" OnClick="btnChangeSignature_Click" Text="">Change Signature</asp:LinkButton>
                                                        <asp:Image ID="imgQRCode" runat="server" />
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
			Modal Change Signature
		***********************************-->
    <div class="modal fade bs-example-modal-lg" id="mdlChangeSignature" tabindex="-1" role="dialog" aria-hidden="true" data-backdrop="false">
        <div class="modal-dialog modal-dialog-centered">
            <div class="modal-content">

                <div class="modal-header">
                    <h4 class="modal-title" id="myModalLabel112a">Upload Signature Digital</h4>
                    <button type="button" onclick="<%=btnCloseModalSignature.ClientID %>.click()" class="close"><span>×</span></button>
                    <asp:Button runat="server" Style="display: none;" ID="btnCloseModalSignature" OnClick="btnCloseModalSignature_Click"></asp:Button>
                    <%--<button type="button" class="close" data-dismiss="modal"><span aria-hidden="true">×</span>
			</button>--%>
                </div>
                <div class="modal-body">
                    <div class="x_content">
                        <div class="row">
                            <div class='col-sm-12'>
                                Choose Signature
					<div class="form-group">
                        <div class='input-group'>
                            <asp:FileUpload ID="FileUploadSignature" AllowMultiple="false" runat="server" />
                            <asp:Label ID="label1" runat="server" ForeColor="Green"></asp:Label><br />
                            <asp:HiddenField ID="UploadSignatureOK" runat="server" />
                        </div>
                    </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" onclick="<%=btnUploadSignature.ClientID %>.click()" class="btn mb-1 buttonColor">
                        Upload
			<span class="btn-icon-right"><i class="fa fa-refresh"></i></span>
                    </button>
                    <asp:Button runat="server" Style="display: none;" ID="btnUploadSignature" OnClick="btnUploadSignature_Click"></asp:Button>

                </div>
            </div>
        </div>
    </div>
</asp:Content>
