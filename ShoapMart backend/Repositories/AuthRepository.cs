using System.Text.Json;
using Google.Apis.Auth;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.EntityFrameworkCore;
using ShoapMart.Api.Data;
using ShoapMart.Api.DTOs;
using ShoapMart.Api.interfaces;
using ShopMart.Api.DTOs;
using ShopMart.Api.Entities;
using ShopMart.Api.Enums;
using ShopMart.Api.Interfaces;


namespace ShoapMart.Api.Repositories
{
    public class AuthRepository : IAuthRepository
    {
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ITokenRepository _ITokenrepo;
        private readonly ShopMartContext _context;
        private readonly IOTPRepository _IOTPrepo;
        private readonly IConfiguration _configuration;
        private readonly IHttpClientFactory _httpClientFactory;

        public AuthRepository(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager,
         ITokenRepository _ITokenrepo, ShopMartContext _context, IOTPRepository _IOTPrepo, IConfiguration _configuration, IHttpClientFactory _httpClientFactory)
        {
            _roleManager = roleManager;
            _userManager = userManager;
            this._ITokenrepo = _ITokenrepo;
            this._context = _context;
            this._IOTPrepo = _IOTPrepo;
            this._configuration = _configuration;
            this._httpClientFactory = _httpClientFactory;
        }

        public async Task<IdentityResult> RegisterUserAsync(ApplicationUser user, string Password, string role)
        {
            var roleExist = await _roleManager.RoleExistsAsync(role);
            if (!roleExist)
            {
                return IdentityResult.Failed(new IdentityError { Description = $"Role {role} does not exist" });
            }
            var result = await _userManager.CreateAsync(user, Password);

            if (result.Succeeded)
            {
                if (await _roleManager.RoleExistsAsync(role))
                {
                    await _userManager.AddToRoleAsync(user, role);
                }
            }

            return result;
        }

        public async Task<bool> UserExitsAsync(string Email)
        {
            var result = await _userManager.FindByEmailAsync(Email);
            return result != null;
        }

        public async Task<string> LoginUserAsync(LoginRequestDTO loginRequestDto)
        {
            ApplicationUser? user = null;

            if (loginRequestDto.LoginMethod == LoginType.Email)
            {
                user = await _userManager.FindByEmailAsync(loginRequestDto.Email);
                if (user == null || !await _userManager.CheckPasswordAsync(user, loginRequestDto.Password))
                {
                    throw new UnauthorizedAccessException("Invalid Email or password");
                }
            }
            else if (loginRequestDto.LoginMethod == LoginType.Phone)
            {
                user = await _userManager.Users.FirstOrDefaultAsync(u => u.PhoneNumber == loginRequestDto.PhoneNumber);
                if (user == null || !await _userManager.CheckPasswordAsync(user, loginRequestDto.Password))
                {
                    throw new UnauthorizedAccessException("Invalid phone number or password");
                }
            }

            // Check roles
            var roles = await _userManager.GetRolesAsync(user);
            if (roles == null || roles.Count == 0)
            {
                throw new InvalidOperationException("User has no roles assigned");
            }

            // Generate token
            var token = _ITokenrepo.createToken(user, roles.First());
            return token;
        }

        public async Task<bool> SendOtpAsync(string email)
        {
            var user = await _userManager.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null)
                throw new UnauthorizedAccessException("User with the provided email does not exist.");

            var OTP = await _IOTPrepo.GenerateOTPAsync(email);

            var userOtp = new UserOTP
            {
                UserId = user.Id,
                Otp = OTP,
                CreatedAt = DateTime.UtcNow,
                ExpiryTime = DateTime.UtcNow.AddMinutes(5),
                IsUsed = false
            };

            _context.UserOtps.Add(userOtp);
            await _context.SaveChangesAsync();

            var sent = await _IOTPrepo.SendOTPAsync(email, OTP, user.FirstName);

            return true;
        }

        public async Task<string> ValidateOtpAsync(ValidateOtpRequestDTO validateOtpRequestDTO)
        {
            var user = await _userManager.Users.FirstOrDefaultAsync(u => u.Email == validateOtpRequestDTO.Email);
            if (user == null)
                throw new UnauthorizedAccessException("User not found");

            // Get latest unused OTP
            var userOtp = await _context.UserOtps
                .Where(o => o.UserId == user.Id && !o.IsUsed)
                .OrderByDescending(o => o.CreatedAt)
                .FirstOrDefaultAsync();

            if (userOtp == null)
                throw new UnauthorizedAccessException("Invalid or expired OTP");

            // Check OTP
            if (userOtp.Otp == validateOtpRequestDTO.Otp && userOtp.ExpiryTime > DateTime.UtcNow)
            {
                userOtp.IsUsed = true;
                await _context.SaveChangesAsync();

                // Get roles
                var roles = await _userManager.GetRolesAsync(user);
                if (roles == null || roles.Count == 0)
                    throw new InvalidOperationException("User has no roles assigned");

                // Generate token
                var token = _ITokenrepo.createToken(user, roles.First());
                return token;
            }

            // Wrong OTP: increment attempt
            userOtp.AttemptCount++;
            await _context.SaveChangesAsync();

            throw new UnauthorizedAccessException("Invalid or expired OTP");
        }

        public async Task<string> HandleGoogleCallbackAsync(string code)
        {
            var client = _httpClientFactory.CreateClient();
            var tokenRequest = new Dictionary<string, string>
            {
              { "code", code },
              { "client_id", _configuration["Google:ClientId"] },
              { "client_secret", _configuration["Google:ClientSecret"] },
              { "redirect_uri", "http://localhost:5143/auth/callback" },
              { "grant_type", "authorization_code" }
            };

            var tokenResponse = await client.PostAsync(
            "https://oauth2.googleapis.com/token",
            new FormUrlEncodedContent(tokenRequest));

            var json = await tokenResponse.Content.ReadAsStringAsync();
            var tokenData = JsonDocument.Parse(json);
            var idToken = tokenData.RootElement.GetProperty("id_token").GetString();

            // Validate Google ID token (validating jwt token received from google)
            var payload = await GoogleJsonWebSignature.ValidateAsync(idToken,
                new GoogleJsonWebSignature.ValidationSettings
                {
                    Audience = new[] { _configuration["Google:ClientId"] }
                });

            // doing db operations for user creating and returning token 
            var user = await _userManager.FindByEmailAsync(payload.Email);
            var token = string.Empty;
            if (user != null)
            {
                //checking roles for user
                var roles = await _userManager.GetRolesAsync(user);
                if (roles == null || roles.Count == 0)
                {
                    throw new InvalidOperationException("User has no roles assigned");
                }
                var role = roles.First();
                //calling function to genrate role based token (our app will create token as per our requirement)
                token = _ITokenrepo.createToken(user, role);
                return token;

            }
            var newUser = new ApplicationUser
            {
                FirstName = payload.GivenName,
                LastName = payload.FamilyName ?? "",
                Email = payload.Email,
                UserName = payload.Email,
            };

            //genrating random password for user N means it remove - from password  and password length should be 8contains 1 special character 
            var randomPassword = Guid.NewGuid().ToString("N").Substring(0, 8) + "aA1!";

            var result = await _userManager.CreateAsync(newUser, randomPassword);
            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(newUser, "User");
            }
            token = _ITokenrepo.createToken(newUser, "User");
            return token;

        }

        public async Task<string> ForgotPasswordAsync(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
            {
                throw new UnauthorizedAccessException("User with the provided email does not exist.");
            }

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);

            return token;
        }

        public async Task<bool> ResetPasswordAsync(ResetPasswordRequestDTO resetPasswordRequestDTO)
        {
            var user = await _userManager.FindByEmailAsync(resetPasswordRequestDTO.email);
            if (user == null)
            {
                throw new UnauthorizedAccessException("User with the provided email does not exist.");
            }
            var decodedToken = System.Web.HttpUtility.UrlDecode(resetPasswordRequestDTO.token);
            var result = await _userManager.ResetPasswordAsync(user, decodedToken, resetPasswordRequestDTO.password);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"Password reset failed: {errors}");
            }
            return true;
        }

    }
}