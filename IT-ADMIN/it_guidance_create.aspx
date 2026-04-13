<%@ Page Title="Create IT Guidance" Language="C#" MasterPageFile="~/Layout.Master" AutoEventWireup="true" ValidateRequest="false" CodeBehind="it_guidance_create.aspx.cs" Inherits="IT_ADMIN.it_guidance_create" %>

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
        function FuncUpdate() {
            swal({
                title: 'Update Success',
                text: 'Guidance Successfully Updated',
                timer: '2000',
                type: 'success',
                showConfirmButton: false,
                html: true,
            },
                function redirect() {
                    window.location.href = 'it_guidance.aspx';
                }
            );
        }
    </script>
    <script type="text/javascript">
        function FuncSave() {
            swal({
                title: 'Save Success',
                text: 'Guidance Successfully Submit',
                timer: '2000',
                type: 'success',
                showConfirmButton: false,
                html: true,
            },
                function redirect() {
                    window.location.href = 'it_guidance.aspx';
                }
            );
        }
    </script>
    <script type="text/javascript">
        function FuncCancel() {
            swal({
                title: 'Cancel Success',
                text: 'Guidance has been canceled',
                timer: '2000',
                type: 'success',
                showConfirmButton: false,
                html: true,
            },
                function redirect() {
                    window.location.href = 'it_guidance.aspx';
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
        function CheckOwnerSuperior() {
            swal('Save Failed!', 'Please select Superior or System Owner first', 'error');
        }
    </script>
    <script type="text/javascript">
        function EmptyData() {
            swal('Save Failed!', 'Please check all data entry', 'error');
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
            <h1 class="page-header text-overflow" style="color: white;">IT Guidance</h1>
        </div>
        <ol class="breadcrumb">
            <li class="breadcrumb-item"><a href="javascript:void(0)">Home</a></li>
            <li class="breadcrumb-item"><a href="javascript:void(0)">Log Book</a></li>
            <li class="breadcrumb-item"><a href="it_guidance.aspx">IT Guidance</a></li>
            <li class="breadcrumb-item active"><a>Create New Guidance</a></li>
        </ol>
    </div>


    <div class="container-fluid">
        <div class="row">
            <div class="col-md-12 col-sm-12 ">
                <div class="card custom-card-body">
                    <div class="card-body">
                        <div class="row">
                            <div class='col-sm-12'>
                                <fieldset class="scheduler-border">
                                    <legend class="scheduler-border">Create New Guidance</legend>
                                    <div class="control-group">
                                        <div class="row">
                                            <div class='col-sm-3'>
                                                Category
				                                <div class="form-group">
                                                    <div class='input-group'>
                                                        <asp:DropDownList ID="ddlKategori" class="selectpicker form-control" data-show-subtext="true" data-live-search="true" AppendDataBoundItems="true"
                                                            runat="server" OnSelectedIndexChanged="ddlKategori_SelectedIndexChanged">
                                                            <asp:ListItem Text="" Value=""></asp:ListItem>
                                                        </asp:DropDownList>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class='col-sm-3'>
                                                Keyword
                                                <div class="form-group">
                                                    <div class='input-group'>
                                                        <input type="text" runat="server" class="form-control" id="KeywordGuidance" name="KeywordGuidance" placeholder="Keyword Guidance" required>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class='col-sm-3'>
                                                Title
                                                <div class="form-group">
                                                    <div class='input-group'>
                                                        <input type="text" runat="server" class="form-control" id="TitleGuidance" name="TitleGuidance" placeholder="Title Guidance" required>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class='col-sm-12'>
                                                <div class="form-group">
                                                    <textarea name="txtTest" class="summernote" validaterequestmode="Disabled"></textarea>
                                                </div>
                                            </div>
                                            <div class='col-sm-12'>
                                                <button type="button" onclick="<%=btnSubmit.ClientID %>.click()" class="btn mb-1 buttonColor">
                                                    Submit
                                                <span class="btn-icon-right"><i class="fa fa-save"></i></span>
                                                </button>
                                                <asp:Button runat="server" Style="display: none;" ID="btnSubmit" OnClick="btnSubmit_Click"></asp:Button>

                                            </div>
                                            <div hidden="hidden">
                                                <asp:Label ID="lblNamaBranch" runat="server" Text=""></asp:Label>
                                                <asp:Label ID="hlbID" runat="server" Text=""></asp:Label>
                                                <asp:Label ID="lbkodeGuidance" runat="server" Text=""></asp:Label>
                                                <asp:Label ID="hlbNIK" runat="server" Text=""></asp:Label>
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

    <script>
        $('#txtTest').html(escape($('#txtTest').summernote('code')));
    </script>
</asp:Content>
