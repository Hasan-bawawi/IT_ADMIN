<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="IT_ADMIN.Login" %>
<!DOCTYPE html>
<html lang="en">
  <head>
	<meta charset="UTF-8" />
	<meta name="viewport" content="width=device-width, initial-scale=1.0" />
	<script src="https://kit.fontawesome.com/64d58efce2.js" crossorigin="anonymous"></script>
	<link href="Scripts/style-boxlogin.css" rel="stylesheet" />
	<link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/sweetalert/1.1.3/sweetalert.css" />
	<script src="https://cdnjs.cloudflare.com/ajax/libs/sweetalert/1.1.3/sweetalert.min.js"></script>
	<link rel="icon" href="images/favicon.ico" type="image/x-icon">
	<link href="vendors/sweetalert.css" rel="stylesheet" />
	<script type="text/javascript">
		function Func() {
			swal({
				title: 'Login Success',
				text: '<span style=color:grey>WELCOME <label id=txtFullnameUser runat="server"></label></span>',
				timer: '2000',
				type: 'success',
				showConfirmButton: false,
				html: true
			},
				function redirect() {
					window.location.href = 'Dashboard.aspx';
				}
			);
		}
	</script>

	  <script type="text/javascript">
		  function Func2() {
			  swal({
				  title: 'Login Success',
				  text: '<span style=color:grey>WELCOME <label id=txtFullnameUser2 runat="server"></label></span>',
				  timer: '2000',
				  type: 'success',
				  showConfirmButton: false,
				  html: true
			  },
				  function redirect() {
					  window.location.href = 'Dashboard2.aspx';
				  }
			  );
		  }
	  </script>

	<script type="text/javascript">
		function Func1() {
			swal('Login Failed!', 'You must enter a correct Username and/or Password. Please try again.', 'error');
		}
	</script>

	<script type="text/javascript">
        function InfoBox() {
            swal({
                title: '<strong>Perhatian!</strong>',
                text: '<strong>Welcome to IT Admin System</strong>' +
                    '<br/> ' +
                    '<br/> ' +
                    'Login sama dengan login windows pada PC/Laptop, ' +
                    '<br/> ' +
                    '<strong>Contoh -> username:YLID-NIK, password:(sama dengan password login windows pada pc/laptop).</strong>' +
					'<br/> ' +
					'atau' +
					'<br/> ' +
                    'Login menggunakan username & password yang dibuat saat <strong>Create account/Register.</strong>' +
                    '<br/> ' +
                    '<br/> ' +
                    'Jika belum bisa login menggunakan 2 langkah diatas,silahkan hubungi IT' +
                    '<br/> ' +
					'<strong>Ext. IT (JKT): 213 / 212</strong>' +
					'<br/> ' +
                    '<strong>Ext. IT (CGK): 272 / 273 / 274</strong>',
                type: 'info',
                showConfirmButton: true,
                html: true
            }
            );
        }
    </script>
	  
	
	<title>IT-ADMIN SYSTEM - Login Page</title>

  </head>
	
  <body>
	<div id="container" class="container">
		<asp:Panel DefaultButton="btnLogin" runat="server">
			<form runat="server">
				
		<!-- FORM SECTION -->
		<div class="row">
			<!-- SIGN UP -->
			<div class="col align-items-center flex-col sign-up">
				<div class="form-wrapper align-items-center">
					<div class="form sign-up">
						<div class="input-group">
							<i class='bx bxs-user'></i>
							<input type="text" placeholder="Username">
						</div>
						<div class="input-group">
							<i class='bx bx-mail-send'></i>
							<input type="email" placeholder="Email">
						</div>
						<div class="input-group">
							<i class='bx bxs-lock-alt'></i>
							<input type="password" placeholder="Password">
						</div>
						<div class="input-group">
							<i class='bx bxs-lock-alt'></i>
							<input type="password" placeholder="Confirm password">
						</div>
						<button>
							Register
						</button>
						<p>
							<span>
								Already have an account?
							</span>
							<b onclick="toggle()" class="pointer">
								Login here
							</b>
						</p>
					</div>
				</div>
			
			</div>
			<!-- END SIGN UP -->
			<!-- SIGN IN -->
			
			<div class="col align-items-center flex-col sign-in">
				<div class="form-wrapper align-items-center">
					<div class="form sign-in">
						<h2>IT ADMIN SYSTEM</h2>
						<br />
						<%--<div class="input-group">
							<input id="txtusername" runat="server" type="text" placeholder="Username" required="" />
						</div>--%>
						<div>
							<label class="field field_v1">
							<input class="field__input" id="txtusername" runat="server" type="text" placeholder="type your IDNIK...">
							<span class="field__label-wrap">
							  <span class="field__label"><i class="fa fa-user"></i>&nbsp;&nbsp;Username</span>
							</span>
							</label>
						</div>
						
						<div>
							<label class="field field_v1">
							<input class="field__input" id="txtpass" runat="server" type="password" placeholder="type your password...">
							<span class="field__label-wrap">
							  <span class="field__label"><i class="fa fa-key"></i>&nbsp;&nbsp;Password</span>
							</span>
							</label>
						</div>
						<div>
							<input type="checkbox" onchange="document.getElementById('txtpass').type = this.checked ? 'text' : 'password'">
							Show password
						</div>
						
						

						<%--<div class="input-group">
							<input id="txtpass" runat="server" type="password" placeholder="Password" required="" />
						</div>--%>
						<p>
							<b>
								<button type="button" class="btn btn-sm btn-success shadow-sm" onclick="<%=btnLogin.ClientID %>.click()">
								<i class="fa fa-sign-in"></i>
								Login
								</button>
								<asp:Button runat="server" Style="display: none;" ID="btnLogin" OnClick="btnLogin_Click"></asp:Button>
								
							</b>
						</p>
						<p>
		
						<p>
							<b>
								<a href="ForgotPassword.aspx"> Forgot Password ? </a>
							</b>
						</p>
						<p>
							<span>
								Don't have an account?
							</span>
							<a href="Register.aspx">Create Account</a>
								
							
						</p>
						<div class="clearfix"></div>
				
				<div>
				  <p>©2020 All Rights Reserved. PT. Yusen Logistics Indonesia.</p>
				</div>
					</div>
				</div>
				
			</div>
				<%--<marquee>
					<i class="fa fa-bullhorn" style="font-size:30px;color:white">&nbsp</i>
					<Label style="font-size:30px;color:#ffffff";">
						Login sama dengan login windows pada PC/Laptop 
					</Label>
					&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
					<i class="fa fa-bullhorn" style="font-size:30px;color:white">&nbsp</i>
					<Label style="font-size:30px;color:#ffffff";">
						Contoh -> Username: YLID-NIK , Password : (password sama seperti saat masuk windows di PC/Laptop)
					</Label>
					&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
					<i class="fa fa-bullhorn" style="font-size:30px;color:white">&nbsp</i>
					<Label style="font-size:30px;color:#ffffff";">
						Jika belum bisa login menggunakan YLID-NIK, segera hubungi IT
					</Label>
				</marquee>--%>
			<!-- END SIGN IN -->
		</div>
				   
		<!-- END FORM SECTION -->
			</form>
		</asp:Panel> 
		
		<!-- CONTENT SECTION -->
		<div class="row content-row">
			<!-- SIGN IN CONTENT -->
			<div class="col align-items-center flex-col">
				<%--<div class="text sign-in">
					<h2>
						Welcome Back
					</h2>
	
				</div>--%>
				<div class="img sign-in">
					<img src="images/img-log-yusen.png" class="image" alt="" />
				</div>
			</div>
			<!-- END SIGN IN CONTENT -->
			<!-- SIGN UP CONTENT -->
			<div class="col align-items-center flex-col">
				<div class="img sign-up">
				
				</div>
				<div class="text sign-up">
					
	
				</div>

			</div>
			<!-- END SIGN UP CONTENT -->
		</div>
		<!-- END CONTENT SECTION -->
	</div>

	  <script src="Scripts/style-login.js"></script>
	  <script src="vendors/sweetalert.js"></script>
	  <script src="vendors/sweetalert.min.js"></script>
  </body>
</html>



