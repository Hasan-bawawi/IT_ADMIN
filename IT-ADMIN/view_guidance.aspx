<%@ Page Title="" Language="C#" MasterPageFile="~/Layout.Master" AutoEventWireup="true" CodeBehind="view_guidance.aspx.cs" Inherits="IT_ADMIN.view_guidance" %>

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

        .no-border {
            border: none !important;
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
            <h1 class="page-header text-overflow" style="color: white;">IT Guidance</h1>
        </div>
        <ol class="breadcrumb">
            <li class="breadcrumb-item"><a href="javascript:void(0)">Home</a></li>
            <li class="breadcrumb-item"><a href="javascript:void(0)">Log Book</a></li>
            <li class="breadcrumb-item"><a href="it_guidance.aspx">IT Guidance</a></li>
            <li class="breadcrumb-item active"><a>Detail Guidance</a></li>
        </ol>
    </div>

    <div hidden="hidden">
        <asp:Label ID="lbkodeGuidance" runat="server" Text=""></asp:Label>
    </div>
    <div class="container-fluid">
        <div class="row">
            <div class="col-md-12 col-sm-12 ">
                <div class="card custom-card-body">
                    <div class="card-body">
                        <div class="row">
                            <div class='col-sm-12'>
                                <fieldset class="scheduler-border">
                                    <legend class="scheduler-border">
                                        <asp:Label ID="lbTittle" runat="server"></asp:Label>&nbsp;&nbsp;<asp:LinkButton ID="btnEditForm" runat="server" class="badge badge-pill badge-light" OnClick="btnEditForm_Click" Text="">Edit Guidance</asp:LinkButton>
                                    </legend>
                                    <div class="control-group">
                                        <div class="row">
                                            <div class='col-sm-5' style="float: right;">
                                                <div class="media border-bottom-1 pt-3 pb-3">
                                                    <div class="media-body">
                                                        <h5>Created by
                                                            <asp:Label runat="server" ID="txtCreateBy"></asp:Label></h5>
                                                    </div>
                                                    <span class="text-muted ">
                                                        <asp:Label runat="server" ID="txtCreateDate"></asp:Label></span>
                                                </div>
                                                <div class="media border-bottom-1 pt-3 pb-3">
                                                    <div class="media-body">
                                                        <h5>Modified by
                                                            <asp:Label runat="server" ID="txtModifby"></asp:Label></h5>
                                                    </div>
                                                    <span class="text-muted ">
                                                        <asp:Label runat="server" ID="txtModifDate"></asp:Label></span>
                                                </div>
                                            </div>

                                            <div class='col-sm-12'>
                                                <p>
                                                    <asp:Label runat="server" ID="txtIsi"></asp:Label>
                                                </p>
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
</asp:Content>
