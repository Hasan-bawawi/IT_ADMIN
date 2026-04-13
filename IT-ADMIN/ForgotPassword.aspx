<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ForgotPassword.aspx.cs" Inherits="IT_ADMIN.ForgotPassword" %>

<!DOCTYPE html>
<html lang="en">
  <head>
	<meta charset="UTF-8" />
	<meta name="viewport" content="width=device-width, initial-scale=1.0" />
	<script src="https://kit.fontawesome.com/64d58efce2.js" crossorigin="anonymous"></script>
	  <link href="Scripts/style-boxlogin.css" rel="stylesheet" />
	  
	  <link rel="icon" type="image/x-icon" href="images/ylidicon.ico">
	<title>IT ADMIN SYSTEM | Forgot Password Page</title>
	  <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/sweetalert/1.1.3/sweetalert.css" />
	<script src="https://cdnjs.cloudflare.com/ajax/libs/sweetalert/1.1.3/sweetalert.min.js"></script>
	
	<link href="Theme/css/sweetalert.css" rel="stylesheet" />
	<script type="text/javascript">
		function Func() {
			swal({
				title: '',
				text: '<span style=color:blue>Submit successfully..Check your email!</span>',
				timer: '2000',
				type: 'success',
				showConfirmButton: false,
				html: true
			},
				function redirect() {
					window.location.href = 'Login.aspx';
				}
			);
		}
	</script>
	


	<script type="text/javascript">
		function Func1() {
			swal('NIK doesnt exist!', 'Please contact IT Admin ', 'error');
		}
	</script>

	<script type="text/javascript">
		function Func2() {
			swal('Registration Failed!', 'Please Select File', 'error');
		}
	</script>
	 <script type="text/javascript">
		 function Func3() {
			 swal('Registration Failed!', 'Select Only images (.jpg, .png, .gif, and .bmp)', 'error');
		 }
	 </script>
	<script type="text/javascript">
		function Func4() {
			swal('Account not found!', 'Please create account first', 'error');
		}
	</script>
	  <script type="text/javascript">
		  function Func5() {
			  swal('Registration Failed!', 'Your password confirmation does not match', 'error');
		  }
	  </script>
  </head>
	
  <body>
	<div id="container" class="container">
		<form runat="server">
		<!-- FORM SECTION -->
		<div class="row">
			<!-- SIGN UP -->
			
			<div class="col align-items-center flex-col sign-up">
				<div class="img sign-up">
				<img src="hometheme/assets/images/logohead-1.png" alt="" />
				</div>
				<div class="form-wrapper align-items-center">
					<div class="form sign-up">
						<h3>
						Forgot Password
					</h3>
						<%--<div class="input-group">
							<i class='bx bxs-user'></i>
							<input runat="server" id="txtNIK" type="text" placeholder="NIK" required="" />
						</div>--%>
						<label class="field field_v1">
						<input class="field__input" id="txtNIK" runat="server" type="text" placeholder="type your NIK...">
						<span class="field__label-wrap">
						  <span class="field__label">NIK</span>
						</span>
						</label>

						<p>
							<b>
								
							<button type="button" class="btn btn-sm btn-success shadow-sm" onclick="<%=btnCek.ClientID %>.click()">
							<i class="fa fa-search"></i>
							Cek
							</button>
							<asp:Button runat="server" Style="display: none;" ID="btnCek" OnClick="btnCek_Click"></asp:Button>
			  
							</b>
						</p>

				

			  <div class="clearfix"></div>
				<asp:HiddenField ID="HiddenField1" runat="server" />
				<asp:HiddenField ID="HiddenField2" runat="server" />
				<asp:HiddenField ID="HiddenField3" runat="server" />
				<asp:HiddenField ID="HiddenField4" runat="server" />
				<asp:HiddenField ID="HiddenField5" runat="server" />
				<asp:HiddenField ID="HiddenField6" runat="server" />
				<asp:HiddenField ID="hlbUsername" runat="server" />
				<asp:HiddenField ID="hlbPassword" runat="server" />
			 
				<label class="field field_v1">
				<input class="field__input" id="txtFullname" runat="server" type="text" placeholder="Fullname" disabled>
				<span class="field__label-wrap">
					<span class="field__label">Fullname</span>
				</span>
				</label>

				<label class="field field_v1">
				<input class="field__input" id="txtEmail" runat="server" type="text" placeholder="Email" disabled>
				<span class="field__label-wrap">
					<span class="field__label">Email</span>
				</span>
				</label>

				
			  <%--<div class="input-group">
				<input id="txtUsername1" runat="server" type="text" placeholder="Username" required="" disabled />
			  </div>
				<div class="input-group">
				<input id="txtPass1" runat="server" type="password" placeholder="Password" required="" disabled />
			  </div>
				<div class="input-group">
				<input id="txtConPass" runat="server" type="password" placeholder="Confirmasi Password" required="" disabled />
			  </div>--%>

				<p>
					<b>
						<button type="button" class="btn btn-sm btn-success shadow-sm" onclick="<%=btnSubmit.ClientID %>.click()">
						<i class="fa fa-save"></i>
						Submit
						</button>
						<asp:Button runat="server" Style="display: none;" ID="btnSubmit" OnClick="btnSubmit_Click"></asp:Button>
					</b>
				</p>

				<p>
					<b>
						<a href="Login.aspx"> Back to Login </a>
					</b>
				</p>
				
				<div class="clearfix"></div>
				<br />

				<div>
				  <h3>IT ADMIN SYSTEM</h3>
				  <p>©2020 All Rights Reserved. PT. Yusen Logistics Indonesia. Privacy and Terms</p>
				</div>
			  </div>
				</div>
			
			</div>
			<!-- END SIGN UP -->
			<!-- SIGN IN -->
			<div class="col align-items-center flex-col sign-in">
				<div class="form-wrapper align-items-center">
					<div class="form sign-in">
						<div class="input-group">
							<i class='bx bxs-user'></i>
							<input type="text" placeholder="Username">
						</div>
						<div class="input-group">
							<i class='bx bxs-lock-alt'></i>
							<input type="password" placeholder="Password">
						</div>
						<button>
							Sign in
						</button>
						<p>
							<b>
								Forgot password?
							</b>
						</p>
						<p>
							<span>
								Don't have an account?
							</span>
							<b onclick="toggle()" class="pointer">
								Sign up here
							</b>
						</p>
					</div>
				</div>
				<div class="form-wrapper">
		
				</div>
			</div>
			<!-- END SIGN IN -->
		</div>
		<!-- END FORM SECTION -->
			</form>
		<!-- CONTENT SECTION -->
		<div class="row content-row">
			<!-- SIGN IN CONTENT -->
			<div class="col align-items-center flex-col">
				<div class="text sign-in">
					
	
				</div>
				<div class="img sign-in">
		
				</div>
			</div>
			<!-- END SIGN IN CONTENT -->
			<!-- SIGN UP CONTENT -->
			<div class="col align-items-center flex-col">
				
				<%--<div class="text sign-up">
					<h2>
						Join with us
					</h2>
	
				</div>--%>
				<div class="img sign-up">
				<img src="images/img-log-yusen.png" class="image" alt="" />
				</div>
			</div>
			<!-- END SIGN UP CONTENT -->
		</div>
		<!-- END CONTENT SECTION -->
	</div>

	
	  <script src="Scripts/style-signup.js"></script>
	  
  </body>
</html>
