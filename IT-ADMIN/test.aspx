<%@ Page Title="" Language="C#" MasterPageFile="~/Layout.Master" AutoEventWireup="true" CodeBehind="test.aspx.cs" Inherits="IT_ADMIN.test" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
	<div class="col-lg-6">
		<div class="card">
			<div class="card-body">
				<h4 class="card-title">Doughut chart</h4>
				<canvas id="doughutChart" width="500" height="250"></canvas>
			</div>
		</div>
	</div>
	<script>
		var ctx = document.getElementById("doughutChart");
		ctx.height = 150;
		var myChart = new Chart(ctx, {
			type: 'doughnut',
			data: {
				datasets: [{
					data: [45, 25, 20, 10],
					backgroundColor: [
						"rgba(117, 113, 249,0.9)",
						"rgba(117, 113, 249,0.7)",
						"rgba(117, 113, 249,0.5)",
						"rgba(144,	104,	190,0.07)"
					],
					hoverBackgroundColor: [
						"rgba(117, 113, 249,0.9)",
						"rgba(117, 113, 249,0.7)",
						"rgba(117, 113, 249,0.5)",
						"rgba(144,	104,	190,0.7)"
					]

				}],
				labels: [
					"green",
					"green",
					"green",
					"green"
				]
			},
			options: {
				responsive: true,
			}
		});
	</script>
	<script src="plugins/common/common.min.js"></script>
	<script src="js/custom.min.js"></script>
	<script src="js/settings.js"></script>
	<script src="js/gleek.js"></script>
	<script src="js/styleSwitcher.js"></script>

	<script src="plugins/chart.js/Chart.bundle.min.js"></script>
	<script src="js/plugins-init/chartjs-init.js"></script>
	<link href="css/style.css" rel="stylesheet">
	<script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
	<script src="https://cdnjs.cloudflare.com/ajax/libs/Chart.js/2.7.2/Chart.min.js"></script>
</asp:Content>
