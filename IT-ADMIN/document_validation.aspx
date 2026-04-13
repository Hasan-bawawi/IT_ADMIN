<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="document_validation.aspx.cs" Inherits="IT_ADMIN.document_validation" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=15.0.0.0, Culture=neutral, PublicKeyToken=89845DCD8080CC91" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<!DOCTYPE html>

<html>
<head runat="server">
    <meta charset="utf-8">
    <meta http-equiv="X-UA-Compatible" content="IE=edge">
    <meta name="viewport" content="width=device-width,initial-scale=1">
    <title>IT Admin System - YLID </title>
    <!-- Favicon icon -->
    <link rel="icon" href="images/favicon.ico" type="image/x-icon">
    <!-- Custom Stylesheet -->
    <link href="css/style.css" rel="stylesheet">
    <link href="./plugins/toastr/css/toastr.min.css" rel="stylesheet">
    <link href="./plugins/bootstrap-material-datetimepicker/css/bootstrap-material-datetimepicker.css" rel="stylesheet">
    <!-- Pignose Calender -->
    <link href="./plugins/pg-calendar/css/pignose.calendar.min.css" rel="stylesheet">
    <!-- Chartist -->
    <link rel="stylesheet" href="./plugins/chartist/css/chartist.min.css">
    <link rel="stylesheet" href="./plugins/chartist-plugin-tooltips/css/chartist-plugin-tooltip.css">
    <link href="./plugins/tables/css/datatable/dataTables.bootstrap4.min.css" rel="stylesheet">
    <!-- Page plugins css -->
    <link href="./plugins/clockpicker/dist/jquery-clockpicker.min.css" rel="stylesheet">
    <!-- Color picker plugins css -->
    <link href="./plugins/jquery-asColorPicker-master/css/asColorPicker.css" rel="stylesheet">
    <!-- Date picker plugins css -->
    <link href="./plugins/bootstrap-datepicker/bootstrap-datepicker.min.css" rel="stylesheet">
    <!-- Daterange picker plugins css -->
    <link href="./plugins/timepicker/bootstrap-timepicker.min.css" rel="stylesheet">
    <link href="./plugins/bootstrap-daterangepicker/daterangepicker.css" rel="stylesheet">
    <!-- Dropzone Css -->

    <link href="plugins/dropzone/dropzone.css" rel="stylesheet">

    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/sweetalert/1.1.3/sweetalert.css" />
    <script src="https://cdnjs.cloudflare.com/ajax/libs/sweetalert/1.1.3/sweetalert.min.js"></script>
    <link href="vendors/sweetalert.css" rel="stylesheet" />
    <link href="plugins/jquery-steps/css/jquery.steps.css" rel="stylesheet">
    <link href="plugins/summernote/dist/summernote.css" rel="stylesheet" />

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
        .page-head {
            background-color: #06183d; /* Change this to your desired background color */
            color: white; /* Text color for the header */
            padding: 5px 2.938rem; /* Optional padding for the header */
            height: 150px;
            position: relative;
            margin-top: -30px; /* Adjust top margin to move the header down */
            margin-left: 0px; /* Adjust left margin to move the header right */
        }

        .custom-card-body {
            position: relative;
            top: -99px; /* Adjust the top position to move the card body down */
        }
    </style>

</head>
<body>
    <form id="form1" runat="server">
        <!--*******************
		Preloader start
	********************-->

        <div id="preloader">
            <div class="loader">
                <svg class="circular" viewBox="25 25 50 50">
                    <circle class="path" cx="50" cy="50" r="20" fill="none" stroke-width="3" stroke-miterlimit="10" />
                </svg>
            </div>
        </div>

        <div id="main-wrapper">

            <!--**********************************
			Nav header start
		***********************************-->
            <div class="nav-header">
                <div class="brand-logo">
                    <a href="#">
                        <b class="logo-abbr">
                            <img src="images/logo.png" alt="">
                        </b>
                        <span class="logo-compact">
                            <img src="images/logo-compact.png" alt=""></span>
                        <span class="brand-title">
                            <img src="images/logo-text.png" alt="">
                        </span>
                    </a>
                </div>
            </div>
            <!--**********************************
			Nav header end 
		***********************************-->

            <!--**********************************
			Header start
		***********************************-->
            <div class="header">
                <div class="header-content clearfix">
                    <div class="header-left">
                        <div class="input-group icons">
                            <div class="input-group-prepend">
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <!--**********************************
			Header end ti-comment-alt
		***********************************-->

            <!--**********************************
			Content body start
		***********************************-->
            <div class="content-body">
                <div hidden="hidden">
                    <asp:HiddenField ID="hlbID" runat="server" />
                    <asp:Label ID="lblNamaBranch" runat="server" Text=""></asp:Label>
                    <asp:HiddenField ID="hlbnikitsupport" runat="server" />
                    <asp:HiddenField ID="hlbemailreporter" runat="server" />
                    <asp:HiddenField ID="hlbemailitsupport" runat="server" />
                    <asp:ScriptManager ID="ScriptManager1" runat="server">
                    </asp:ScriptManager>
                    <rsweb:ReportViewer ID="ReportViewerITHelpdesk" runat="server" Width="100%" Height="100%">
                    </rsweb:ReportViewer>
                </div>

                <div class="page-head">
                    <div id="page-title">
                        <div class="pad-all text-center">
                            <h1 style="color: white;">Document Validation for IT Admin System - YLID</h1>
                            <%--<p1>
                                Freight Forwarding Integrated System - YLID<p></p>
                            </p1>--%>
                        </div>
                    </div>
                </div>

                <div class="container-fluid">
                    <div class="row">
                        <div class="col-md-3 col-sm-3"></div>
                        <div class="col-md-6 col-sm-6">
                            <div class="card custom-card-body">
                                <div class="card-body">
                                    <div class="row">
                                        <div class='col-sm-12'>
                                            <fieldset class="scheduler-border">
                                                <legend class="scheduler-border">Document Detail</legend>
                                                <div class="control-group">
                                                    <div class="row">
                                                        <div class='col-sm-4'>
                                                            <strong>Ticket No</strong>
					                                        <div class="form-group">
                                                                <div class='input-group'>
                                                                    <input runat="server" id="txtTicketNo" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Ticket No" required="required" disabled>
                                                                </div>
                                                            </div>
                                                        </div>
                                                        <div class='col-sm-4'>
                                                            <strong>Request by</strong>
					                                        <div class="form-group">
                                                                <div class='input-group'>
                                                                    <input runat="server" id="txtRequestby" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Request by" required="required" disabled>
                                                                </div>
                                                            </div>
                                                        </div>
                                                        <div class='col-sm-4'>
                                                            <strong>Request Date</strong>
                                                            <div class="form-group">
                                                                <div class='input-group'>
                                                                    <input runat="server" id="txtRequestDate" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Request Date" required="required" disabled>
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
                        <div class="col-md-3 col-sm-3"></div>
                        <div class="col-md-3 col-sm-3"></div>
                        <div class="col-md-6 col-sm-6">
                            <div class="card custom-card-body">
                                <div class="card-body">
                                    <div class="row">
                                        <div class='col-sm-12'>
                                            <fieldset class="scheduler-border">
                                                <legend class="scheduler-border">Signature Detail</legend>
                                                <div class="control-group">
                                                    <div class="row">
                                                        <div class='col-sm-4'>
                                                            <strong>NIK</strong>
                                                        <div class="form-group">
                                                            <div class='input-group'>
                                                                <input runat="server" id="txtNIKSignature" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="NIK" required="required" disabled>
                                                            </div>
                                                        </div>
                                                        </div>
                                                        <div class='col-sm-4'>
                                                            <strong>Fullname</strong>
                                                        <div class="form-group">
                                                            <div class='input-group'>
                                                                <input runat="server" id="txtFullnameSignature" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Fullname" required="required" disabled>
                                                            </div>
                                                        </div>
                                                        </div>
                                                        <div class='col-sm-4'>
                                                            <strong>Division</strong>
                                                            <div class="form-group">
                                                                <div class='input-group'>
                                                                    <input runat="server" id="txtDivisionSignature" data-validate-length-range="5,15" type="text" class="form-control input-rounded" placeholder="Division" required="required" disabled>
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
                        <div class="col-md-3 col-sm-3"></div>
                    </div>
                </div>

            </div>
            <!--**********************************
			Content body end
		***********************************-->


            <!--**********************************
			Footer start
		***********************************-->
            <div class="footer">
                <div class="copyright">
                    <p>Copyright &copy; Designed & Developed by IT Develop Yusen Jakarta 2021</p>
                </div>
            </div>
            <!--**********************************
			Footer end
		***********************************-->
        </div>

        <!--**********************************
		Scripts
	***********************************-->
        <script src="plugins/common/common.min.js"></script>
        <script src="js/custom.min.js"></script>
        <script src="js/settings.js"></script>
        <script src="js/gleek.js"></script>
        <script src="js/styleSwitcher.js"></script>

        <script src="plugins/chart.js/Chart.bundle.min.js"></script>
        <script src="js/plugins-init/chartjs-init.js"></script>

        <!-- PNotify -->
        <link href="vendors/pnotify/dist/pnotify.css" rel="stylesheet">
        <link href="vendors/pnotify/dist/pnotify.buttons.css" rel="stylesheet">
        <link href="vendors/pnotify/dist/pnotify.nonblock.css" rel="stylesheet">
        <script src="vendors/pnotify/dist/pnotify.js"></script>
        <script src="vendors/pnotify/dist/pnotify.buttons.js"></script>
        <script src="vendors/pnotify/dist/pnotify.nonblock.js"></script>

        <!-- Chartjs -->
        <script src="./plugins/chart.js/Chart.bundle.min.js"></script>
        <!-- Circle progress -->
        <script src="./plugins/circle-progress/circle-progress.min.js"></script>
        <!-- Datamap -->
        <script src="./plugins/d3v3/index.js"></script>
        <script src="./plugins/topojson/topojson.min.js"></script>
        <script src="./plugins/datamaps/datamaps.world.min.js"></script>
        <!-- Morrisjs -->
        <script src="./plugins/raphael/raphael.min.js"></script>
        <script src="./plugins/morris/morris.min.js"></script>
        <!-- Pignose Calender -->
        <script src="./plugins/moment/moment.min.js"></script>
        <script src="./plugins/pg-calendar/js/pignose.calendar.min.js"></script>
        <!-- ChartistJS -->
        <script src="./plugins/chartist/js/chartist.min.js"></script>
        <script src="./plugins/chartist-plugin-tooltips/js/chartist-plugin-tooltip.min.js"></script>

        <script src="./plugins/tables/js/jquery.dataTables.min.js"></script>
        <script src="./plugins/tables/js/datatable/dataTables.bootstrap4.min.js"></script>
        <script src="./plugins/tables/js/datatable-init/datatable-basic.min.js"></script>

        <!-- Toastr -->
        <script src="./plugins/toastr/js/toastr.min.js"></script>
        <script src="./plugins/toastr/js/toastr.init.js"></script>
        <script src="./js/dashboard/dashboard-1.js"></script>

        <script src="./plugins/moment/moment.js"></script>
        <script src="./plugins/bootstrap-material-datetimepicker/js/bootstrap-material-datetimepicker.js"></script>
        <!-- Clock Plugin JavaScript -->
        <script src="./plugins/clockpicker/dist/jquery-clockpicker.min.js"></script>
        <!-- Color Picker Plugin JavaScript -->
        <script src="./plugins/jquery-asColorPicker-master/libs/jquery-asColor.js"></script>
        <script src="./plugins/jquery-asColorPicker-master/libs/jquery-asGradient.js"></script>
        <script src="./plugins/jquery-asColorPicker-master/dist/jquery-asColorPicker.min.js"></script>
        <!-- Date Picker Plugin JavaScript -->
        <script src="./plugins/bootstrap-datepicker/bootstrap-datepicker.min.js"></script>
        <!-- Date range Plugin JavaScript -->
        <script src="./plugins/timepicker/bootstrap-timepicker.min.js"></script>
        <script src="./plugins/bootstrap-daterangepicker/daterangepicker.js"></script>
        <script src="./plugins/moment/moment.js"></script>
        <script src="./plugins/bootstrap-material-datetimepicker/js/bootstrap-material-datetimepicker.js"></script>

        <script src="./js/plugins-init/form-pickers-init.js"></script>
        <!-- Dropzone Plugin Js -->
        <script src="../../plugins/dropzone/dropzone.js"></script>

        <!-- Datatables -->

        <link href="plugins/tables/css/datatable/dataTables.bootstrap4.min.css" rel="stylesheet">
        <script src="plugins/tables/js/jquery.dataTables.min.js"></script>
        <script src="plugins/tables/js/datatable/dataTables.bootstrap4.min.js"></script>
        <script src="plugins/tables/js/datatable-init/datatable-basic.min.js"></script>

        <script src="plugins/jquery-steps/build/jquery.steps.min.js"></script>
        <script src="plugins/jquery-validation/jquery.validate.min.js"></script>
        <script src="js/plugins-init/jquery-steps-init.js"></script>
        <script src="plugins/summernote/dist/summernote.min.js"></script>
        <script src="plugins/summernote/dist/summernote-init.js"></script>


        <script>
            (function ($) {
                "use strict"

                new quixSettings({
                    version: "light", //2 options "light" and "dark"
                    layout: "horizontal", //2 options, "vertical" and "horizontal"
                    navheaderBg: "color_1", //have 10 options, "color_1" to "color_10"
                    headerBg: "color_1", //have 10 options, "color_1" to "color_10"
                    sidebarStyle: "vertical", //defines how sidebar should look like, options are: "full", "compact", "mini" and "overlay". If layout is "horizontal", sidebarStyle won't take "overlay" argument anymore, this will turn into "full" automatically!
                    sidebarBg: "color_1", //have 10 options, "color_1" to "color_10"
                    sidebarPosition: "fixed", //have two options, "static" and "fixed"
                    headerPosition: "fixed", //have two options, "static" and "fixed"
                    containerLayout: "wide",  //"boxed" and  "wide". If layout "vertical" and containerLayout "boxed", sidebarStyle will automatically turn into "overlay".
                    direction: "ltr" //"ltr" = Left to Right; "rtl" = Right to Left
                });


            })(jQuery);
        </script>

        <script>
            $(document).ready(function () {
                $('#date').bootstrapMaterialDatePicker
                    ({
                        time: false,
                        clearButton: true
                    });
                $('#time').bootstrapMaterialDatePicker
                    ({
                        date: false,
                        shortTime: false,
                        format: 'HH:mm'
                    });
                $('#date-format').bootstrapMaterialDatePicker
                    ({
                        format: 'dddd DD MMMM YYYY - HH:mm'
                    });
                $('#date-fr').bootstrapMaterialDatePicker
                    ({
                        format: 'DD/MM/YYYY HH:mm',
                        lang: 'fr',
                        weekStart: 1,
                        cancelText: 'ANNULER',
                        nowButton: true,
                        switchOnClick: true
                    });

                $('#date-end').bootstrapMaterialDatePicker
                    ({
                        weekStart: 0, format: 'DD/MM/YYYY HH:mm'
                    });
                $('#date-start').bootstrapMaterialDatePicker
                    ({
                        weekStart: 0, format: 'DD/MM/YYYY HH:mm', shortTime: true
                    }).on('change', function (e, date) {
                        $('#date-end').bootstrapMaterialDatePicker('setMinDate', date);
                    });
                $.material.init()
            });
        </script>

        <script src="vendors/sweetalert.js"></script>
        <script src="vendors/sweetalert.min.js"></script>

    </form>
</body>
</html>
