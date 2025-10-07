
using Microsoft.AspNetCore.Mvc;
using ShoapMart.Api.DTOs;
using ShoapMart.Api.interfaces;
using ShopMart.Api.Entities;
using ShopMart.Api.DTOs;


namespace ShopMart.Api.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthRepository _IAuthrepo;
        private readonly IConfiguration _Configuration;

        private readonly IEmailRepository _IEmailrepo;


        public AuthController(IAuthRepository _IAuthrepo, IConfiguration _Configuration, IEmailRepository _IEmailrepo)
        {
            this._IAuthrepo = _IAuthrepo;
            this._Configuration = _Configuration;
            this._IEmailrepo = _IEmailrepo;
        }


        //API for registering user
        [HttpPost("/auth/register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDto registerRequestDto)
        {
            try
            {
                var Email = registerRequestDto.Email;
                bool checkMailExist = await _IAuthrepo.UserExitsAsync(Email);

                if (checkMailExist == true)
                {
                    return BadRequest("User already exists");
                }
                ApplicationUser user;

                if (registerRequestDto.Role == "User")
                {
                    user = new ApplicationUser
                    {
                        FirstName = registerRequestDto.FirstName,
                        LastName = registerRequestDto.LastName,
                        Email = registerRequestDto.Email,
                        UserName = registerRequestDto.Email,
                        PhoneNumber = registerRequestDto.PhoneNumber,
                        CustomerProfile = new Customer
                        {
                            DateOfBirth = registerRequestDto.DateOfBirth
                        }
                    };
                }
                else if (registerRequestDto.Role == "Vendor")
                {
                    user = new ApplicationUser
                    {
                        FirstName = registerRequestDto.FirstName,
                        LastName = registerRequestDto.LastName,
                        Email = registerRequestDto.Email,
                        UserName = registerRequestDto.Email,
                        PhoneNumber = registerRequestDto.PhoneNumber,
                        VendorProfile = new Vendor
                        {
                            ShoapName = registerRequestDto.ShopName,
                            IsVendorVerified = registerRequestDto.IsVendorVerified ?? true
                        }
                    };
                }
                else
                {
                    user = new ApplicationUser
                    {
                        FirstName = registerRequestDto.FirstName,
                        LastName = registerRequestDto.LastName,
                        Email = registerRequestDto.Email,
                        UserName = registerRequestDto.Email,
                        PhoneNumber = registerRequestDto.PhoneNumber
                    };
                }

                var result = await _IAuthrepo.RegisterUserAsync(user, registerRequestDto.Password, registerRequestDto.Role);


                if (!result.Succeeded)
                {
                    var errors = result.Errors.Select(e => e.Description).ToList();
                    return BadRequest(new
                    {
                        Success = false,
                        Message = "Registration failed",
                        Errors = errors
                    });
                }

                return Ok(new { Success = true, Message = "User registered successfully" });

            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Success = false,
                    Message = "An unexpected error occurred",
                    Details = ex.Message
                });
            }
        }



        [HttpPost("/auth/login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDTO loginRequestDto)
        {
            try
            {
                var token = await _IAuthrepo.LoginUserAsync(loginRequestDto);
                return Ok(new
                {
                    Success = true,
                    Token = token
                });
            }
            catch (UnauthorizedAccessException uaEx)
            {
                return Unauthorized(new
                {
                    Success = false,
                    Message = uaEx.Message
                });
            }
            catch (InvalidOperationException ioEx)
            {
                return BadRequest(new
                {
                    Success = false,
                    Message = ioEx.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Success = false,
                    Message = "An unexpected error occurred during login.",
                    Details = ex.Message
                });
            }
        }



        //API for send OTP[HttpPost("send-otp")]
        [HttpPost("auth/send-otp")]
        public async Task<IActionResult> SendOtp([FromBody] string email)
        {
            try
            {
                await _IAuthrepo.SendOtpAsync(email);
                return Ok(new { Success = true, Message = "OTP sent successfully" });
            }
            catch (UnauthorizedAccessException uaEx)
            {
                return Unauthorized(new { Success = false, Message = uaEx.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Success = false, Message = "Failed to send OTP", Details = ex.Message });
            }
        }


        //Api for validate OTP

        [HttpPost("auth/validate-otp")]
        public async Task<IActionResult> ValidateOTP([FromBody] ValidateOtpRequestDTO validateOtpRequestDTO)
        {
            try
            {
                var token = await _IAuthrepo.ValidateOtpAsync(validateOtpRequestDTO);

                return Ok(new
                {
                    Success = true,
                    Message = "OTP validated successfully",
                    Token = token
                });
            }
            catch (UnauthorizedAccessException uaEx)
            {
                return Unauthorized(new
                {
                    Success = false,
                    Message = uaEx.Message
                });
            }
            catch (InvalidOperationException ioEx)
            {
                // User has no roles assigned
                return BadRequest(new
                {
                    Success = false,
                    Message = ioEx.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Success = false,
                    Message = "An error occurred while validating OTP",
                    Details = ex.Message
                });
            }
        }

        //GOOGLE LOGIN API
        //This api is called when we click login with google button from UI
        // [HttpPost("/google-login")]


        [HttpGet("/auth/google-login")]
        public IActionResult GoogleLogin()
        {
            var clientId = _Configuration["Google:ClientId"];
            var redirectUri = "http://localhost:5143/auth/callback";
            //what access we ae requesting from google for user
            var scope = "openid email profile";

            var url =
                "https://accounts.google.com/o/oauth2/v2/auth" +
                "?response_type=code" +
                $"&client_id={clientId}" +
                $"&redirect_uri={redirectUri}" +
                $"&scope={scope}" +
                "&access_type=offline" +
                "&prompt=consent";

            return Redirect(url);
        }

        [HttpGet("/auth/callback")]
        public async Task<IActionResult> Callback(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
                return BadRequest("Authorization code is missing.");

            try
            {
                // Call service to handle Google callback and get JWT token
                var token = await _IAuthrepo.HandleGoogleCallbackAsync(code);

                if (string.IsNullOrEmpty(token))
                {
                    // If for some reason token generation failed
                    return StatusCode(500, "Failed to generate authentication token.");
                }

                // Return token to the client
                return Ok(new { success = true, Token = token });
            }
            catch (Google.Apis.Auth.InvalidJwtException)
            {
                return BadRequest($"Google token validation failed");
            }
            catch (InvalidOperationException)
            {

                return BadRequest($"Invalid or expired token");
            }
            catch (Exception)
            {
                return StatusCode(500, "An unexpected error occurred.");
            }
        }


        [HttpPost("auth/forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] string email)
        {
            try
            {
                var token = await _IAuthrepo.ForgotPasswordAsync(email);
                var encodedToken = System.Web.HttpUtility.UrlEncode(token);
                var resetLink = $"{Request.Scheme}://{Request.Host}/auth/reset-password?email={email}&token={encodedToken}";
                Console.WriteLine("reset" + resetLink);
                var htmlBody = $@"
                <h2>Password Reset Request</h2>
                <p>Hello,</p>
                <p>Click the link below to reset your password:</p>
               <p><a href=""{resetLink}"">Reset Password</a></p>

                <p>If you did not request this, please ignore this email.</p>";

                await _IEmailrepo.SendEmailAsync(email, "Reset Your Password", htmlBody, true);

                return Ok("Password reset email sent successfully.");
            }
            catch (UnauthorizedAccessException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {

                return StatusCode(500, "An error occurred while sending the email.");
            }
        }


        [HttpPost("auth/reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequestDTO resetPasswordRequestDTO)
        {
            try
            {
                var result = await _IAuthrepo.ResetPasswordAsync(resetPasswordRequestDTO);
                return Ok(new { Success = true, Message = "Password has been reset successfully." });
            }
            catch (UnauthorizedAccessException uaEx)
            {
                return Unauthorized(new { Success = false, Message = uaEx.Message });
            }
            catch (InvalidOperationException ioEx)
            {
                return BadRequest(new { Success = false, Message = ioEx.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Success = false, Message = "An error occurred while resetting the password.", Details = ex.Message });
            }

        }
    }

}