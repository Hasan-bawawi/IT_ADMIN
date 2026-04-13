<%@ Page Title="" Language="C#" MasterPageFile="~/Layout.Master" AutoEventWireup="true" CodeBehind="EncryptFilePDF.aspx.cs" Inherits="IT_ADMIN.EncryptFilePDF" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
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
    <style>
        .ajax__fileupload_dropzone {
            border-style: dotted;
            border-width: 1px;
            line-height: 50px;
            text-align: center;
            _text-align: left; /* IE Only */
            margin-bottom: 2px;
        }
    </style>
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
            <h1 class="page-header text-overflow" style="color: white;">Encrypt File PDF</h1>
        </div>
        <ol class="breadcrumb">
            <li class="breadcrumb-item"><a href="javascript:void(0)">Home</a></li>
            <li class="breadcrumb-item active"><a>Encrypt File PDF</a></li>
        </ol>
    </div>

    <div hidden="hidden">
        <asp:HiddenField ID="hlbID" runat="server" />
        <asp:Label ID="lblNamaBranch" runat="server" Text=""></asp:Label>
        <asp:HiddenField ID="hlbnikreporter" runat="server" />
        <asp:HiddenField ID="hlbnikitsupport" runat="server" />
        <asp:HiddenField ID="hlbemailreporter" runat="server" />
        <asp:HiddenField ID="hlbemailitsupport" runat="server" />

    </div>

    <div class="col-sm-12">
        <div class="card custom-card-body">
            <div class="card-body">
                <div style="overflow-x: auto;">

                    <asp:ScriptManager ID="ToolkitScriptManager1" runat="server">
                    </asp:ScriptManager>
                    <asp:AjaxFileUpload ID="AjaxFileUpload11" CssClass=".ajax__fileupload_dropzone" runat="server" MaximumNumberOfFiles="200" Width="1100px" OnUploadComplete="OnUploadComplete" />

                </div>
                <br />

                <button type="button" class="btn buttonColor" onclick="<%=btnSubmit.ClientID %>.click()">
                    <i class="fa fa-download" aria-hidden="true"></i>
                    Download
                </button>
                <asp:Button runat="server" Style="display: none;" ID="btnSubmit" OnClick="btnSubmit_Click"></asp:Button>


                <label id="mssgError" runat="server" visible="false">No data uploaded</label>
            </div>
        </div>
    </div>
</asp:Content>
