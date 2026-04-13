<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="IT_ADMIN.Register" Async="true" %>

<!DOCTYPE html>
<html lang="en">
  <head>
	<meta charset="UTF-8" />
	<meta name="viewport" content="width=device-width, initial-scale=1.0" />
	<script src="https://kit.fontawesome.com/64d58efce2.js" crossorigin="anonymous"></script>
	  <link href="Scripts/style-boxlogin.css" rel="stylesheet" />
	  
	  <link rel="icon" type="image/x-icon" href="images/ylidicon.ico">
	<title>IT-ADMIN SYSTEM || Registration Page</title>
	  <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/sweetalert/1.1.3/sweetalert.css" />
	<script src="https://cdnjs.cloudflare.com/ajax/libs/sweetalert/1.1.3/sweetalert.min.js"></script>
	
	<link href="Theme/css/sweetalert.css" rel="stylesheet" />
	<script type="text/javascript">
		function Func() {
			swal({
				title: '',
				text: '<span style=color:blue>Registration successfully</span>',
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
			swal('Registration Failed!', 'Your NIK is already registered', 'error');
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
						Create Account
					</h3>
						<%--<div class="input-group">
							<i class='bx bxs-user'></i>
							<input runat="server" id="txtNIK" type="text" placeholder="NIK" required="" />
						</div>--%>
						<label class="field field_v1">
						<input class="field__input" id="txtNIK" runat="server" type="text" placeholder="type your NIK...">
						<span class="field__label-wrap">
						  <span class="field__label"><i class="fa fa-address-card"></i>&nbsp;&nbsp;NIK</span>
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
			<div runat="server" hidden>
				<div class="input-group">
				<input id="txtBranch" runat="server" type="text" placeholder="Branch" required="" disabled />
			  </div>
				<div class="input-group">
				<input id="txtTitle" runat="server" type="text" placeholder="Title" required="" disabled />
			  </div>
			</div>
			 
				<div>
					<label class="field field_v1">
				<input class="field__input" id="txtUsername1" runat="server" type="text" placeholder="type your IDNIK..." disabled>
				<span class="field__label-wrap">
					<span class="field__label"><i class="fa fa-user"></i>&nbsp;&nbsp;Username</span>
				</span>
				</label>
				</div>

				<div>
					<label class="field field_v1">
				<input class="field__input" id="txtPass1" runat="server" type="password" placeholder="type your password..." disabled>
				<span class="field__label-wrap">
					<span class="field__label"><i class="fa fa-lock"></i>&nbsp;&nbsp;Password</span>
				</span>
				</label>
				</div>

				<div>
					<label class="field field_v1">
				<input class="field__input" id="txtConPass" runat="server" type="password" placeholder="re-type your password..." disabled>
				<span class="field__label-wrap">
					<span class="field__label"><i class="fa fa-lock"></i>&nbsp;&nbsp;Confirmation Password</span>
				</span>
				</label>
				</div>
			    
				<div class="input-group">
					Signature:
				 <asp:FileUpload ID="FileUpload1" runat="server" ToolTip="Only images (.jpg, .png, .gif, and .bmp)" />
				</div>
				<p>
					<b>

					</b>
				</p>

				
			  <%--<div class="input-group">
				<input id="txtUsername1" runat="server" type="text" placeholder="Username" required="" disabled />
			  </div>
				<div class="input-group">
				<input id="txtPass1" runat="server" type="password" placeholder="Password" required="" disabled />
			  </div>
				<div class="input-group">
				<input id="txtConPass" runat="server" type="password" placeholder="Confirmasi Password" required="" disabled />
			  </div>--%>

				
				 
				
				<br />
				<div class="clearfix"></div>
				<asp:HiddenField ID="hlbID" runat="server" />
				<asp:HiddenField ID="hlbKodeApp" runat="server" />
				<asp:HiddenField ID="hlbKodeUser" runat="server" />
				<asp:HiddenField ID="hlbKodeUser1" runat="server" />
				<asp:HiddenField ID="hlbEmail" runat="server" />
				<asp:HiddenField ID="hlbFullname" runat="server" />

			  <div>
				<button type="button" class="btn btn-sm btn-success shadow-sm" onclick="<%=btnSubmit.ClientID %>.click()">
				<i class="fa fa-save"></i>
				Submit
				</button>
				<asp:Button runat="server" Style="display: none;" ID="btnSubmit" OnClick="btnSubmit_Click"></asp:Button>
			  </div>

						<p>
							<span>
								Already have an account?
							</span>
							<a href="Login.aspx">Login here</a>
						</p>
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
				<%--<div class="text sign-in">
					<h2>
						Welcome
					</h2>
	
				</div>--%>
				<div class="img sign-in">
		
				</div>
			</div>
			<!-- END SIGN IN CONTENT -->
			<!-- SIGN UP CONTENT -->
			<div class="col align-items-center flex-col">
				<div class="img sign-up">
				<img src="images/img-log-yusen.png" class="image" alt="" />
				</div>
				<%--<div class="text sign-up">
					<h2>
						Join with us
					</h2>
	
				</div>--%>
				
			</div>
			<!-- END SIGN UP CONTENT -->
		</div>
		<!-- END CONTENT SECTION -->
	</div>

	
	  <script src="Scripts/style-signup.js"></script>
	  
  </body>
</html>