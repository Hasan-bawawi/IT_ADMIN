<%@ Page Title="" Language="C#" MasterPageFile="~/Layout.Master" AutoEventWireup="true" CodeBehind="Chart.aspx.cs" Inherits="IT_ADMIN.Chart" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
	<ol class="breadcrumb">
		<li class="breadcrumb-item"><a href="javascript:void(0)">Dashboard</a></li>
		<li class="breadcrumb-item active"><a>Chart</a></li>
	</ol>

	<div class="container-fluid">
		<div class="row">
			<div class="col-12">
				<div class="card">
					<div class="card-body">
						<h4 class="card-title">Order Summary</h4>
						<hr />
						<div class="chart-bar">
						<canvas id="myChart" style="width:100%;max-width:100%"></canvas>
							</div>
						</div>
					</div>
				</div>
			</div>
	</div>

<script src="https://cdnjs.cloudflare.com/ajax/libs/Chart.js/2.8.0/Chart.js"></script>
<script type="text/javascript">
	window.onload = function () {
		var dataitem = [];
		var totalitem = [];
		var bgClorArra = [];
		$.ajax({
			type: "POST",
			url: "Chart.aspx/GetBarData",
			contentType: "application/json;charset=utf-8",
			dataType: "json",
			success: function (result) {
				$(result.d).find("Bar").each(function () {
					var item = $(this).find('nama_barang').text();
					var count = parseInt($(this).find('jumlah_beli').text());
					dataitem.push(item);
					totalitem.push(count);
				});

				var ctx = document.getElementById("myChart");
				var myChart = new Chart(ctx, {

					type: 'horizontalBar',
					responsive: true,
					data: {
						labels: dataitem,//x
						datalabels: {
						display: true,
					},
						datasets: [
							{
								label: 'TotalItems',
								backgroundColor: '#007acc',
								hoverBackgroundColor: '#007acc',
								data: totalitem,//y
							}
						]
					},
					options: {
						legend: {
							display: false,
						},
						scales: {
							xAxes: [{
								gridLines: {
									display: false,
									drawBorder: false
								},
								ticks: {
									maxTicksLimit: 6
								},
								maxBarThickness: 25,
							}],
							yAxes: [{
								ticks: {
									min: 0,
									max: 15000,
									maxTicksLimit: 5,
									padding: 10,
								},
								gridLines: {
									color: "rgb(234, 236, 244)",
									zeroLineColor: "rgb(234, 236, 244)",
									drawBorder: false,
									borderDash: [2],
									zeroLineBorderDash: [2]
								}
							}],
						},
					}
				});
			},
		});

	}
</script>
</asp:Content>
