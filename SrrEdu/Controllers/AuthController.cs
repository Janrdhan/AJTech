using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SrrEdu.Data;
using SrrEdu.Models.APP;
using SrrEdu.Models.DTO;
using SrrEdu.Services;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SrrEdu.Controllers
{
    public class AuthController : Controller
    {

        private readonly PayManDbContext _db;
        private readonly IOtpService _otpService;
        private readonly IJwtService _jwtService;

        public AuthController(PayManDbContext db, IOtpService otpService, IJwtService jwtService)
        {
            _db = db;
            _otpService = otpService;
            _jwtService = jwtService;
        }

        // 1️⃣ SEND OTP
        [HttpPost]
        public async Task<IActionResult> SendOtp([FromBody] LoginRequest req)
        {
            var istTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow,
                           TimeZoneInfo.FindSystemTimeZoneById("India Standard Time"));

            var otp = _otpService.GenerateOtp();

           // await SendTemplateMessage();

            _db.OtpLogs.Add(new OtpLog
            {
                Phone = req.Phone,
                Otp = otp,
                ExpiryTime = DateTime.UtcNow.AddMinutes(5),
                Created = istTime
            });
            _db.SaveChanges();

            // 🔔 Integrate Firebase / SMS here
            return Ok(new { message = "OTP sent", otp }); // remove OTP in production
        }

        public async Task SendTemplateMessage()
        {
            var url = "https://graph.facebook.com/v22.0/829090293624254/messages";

            var payload = new
            {
                messaging_product = "whatsapp",
                to = "919849800697",
                type = "template",
                template = new
                {
                    name = "hello_world",
                    language = new { code = "en_US" }
                }
            };

            var json = System.Text.Json.JsonSerializer.Serialize(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Add("Authorization",
                    "Bearer EAAgxnTPYvj0BP8Spy2kgWqbGlzVRfNhD2ZAz4NCYLqax4lye3JFjcCQqyZCoLrj2mhWzMlGHBbjGD0hnjLPwlCOyhGgPyX1xOfgRiJHlUehvKtUgkk59TgIPefihGJyyxAjwZB7dSiUdYmXYpf1F09Jq8B6lKZBhJms2tGjlgTShTW5mvYqqbSqhJDe24oTvMAZDZD");

                var response = await client.PostAsync(url, content);
                string result = await response.Content.ReadAsStringAsync();

                Console.WriteLine(result);
            }
        }


        // 2️⃣ VERIFY OTP
        [HttpPost]
        public async Task<IActionResult> VerifyOtp([FromBody] VerifyOtpRequest req)
        {
            var istTime = TimeZoneInfo.ConvertTimeFromUtc(
                DateTime.UtcNow,
                TimeZoneInfo.FindSystemTimeZoneById("India Standard Time")
            );

            var otp = await _db.OtpLogs
                .Where(o => o.Phone == req.Phone && o.Otp == req.Otp && !o.IsUsed)
                .OrderByDescending(o => o.Id)
                .FirstOrDefaultAsync();

            if (otp == null || otp.ExpiryTime < DateTime.UtcNow)
                return Unauthorized("Invalid OTP");

            otp.IsUsed = true;

            var user = await _db.AppUser.FirstOrDefaultAsync(x => x.Phone == req.Phone);
            var isNewUser = false;

            if (user == null)
            {
                user = new AppUser
                {
                    Phone = req.Phone,
                    CreatedAt = DateTime.UtcNow // ✅ store UTC
                };

                _db.AppUser.Add(user);
                isNewUser = true;
            }

            await _db.SaveChangesAsync();

            var token = _jwtService.GenerateToken(user.Id, user.Phone);
            var refresh = _jwtService.GenerateRefreshToken();

            _db.RefreshToken.Add(new RefreshToken
            {
                UserId = user.Id,
                Token = refresh,
                ExpiresAt = DateTime.UtcNow.AddDays(7),
                IsRevoked = false,
                Created = DateTime.UtcNow
            });

            await _db.SaveChangesAsync();

            var pmUser = await _db.pMUsers
                .FirstOrDefaultAsync(t => t.Phone == user.Phone);

            return Ok(new
            {
                token,
                refreshToken = refresh,
                isNewUser,
                kycCompleted = pmUser?.IsKycCompleted ?? false,
                usertype = pmUser?.UserType ?? "",
                isactive = pmUser?.IsActive ?? false,
            });
        }

        /// 🔄 REFRESH TOKEN
        [HttpPost]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest request)
        {
            var istTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow,
                           TimeZoneInfo.FindSystemTimeZoneById("India Standard Time"));

            var storedToken = await _db.RefreshToken
                .FirstOrDefaultAsync(x =>
                    x.Token == request.RefreshToken &&
                    !x.IsRevoked &&
                    x.ExpiresAt > DateTime.UtcNow);

            if (storedToken == null)
                return Unauthorized(new { message = "Invalid refresh token" });

            var user = await _db.AppUser.FindAsync(storedToken.UserId);
            if (user == null)
                return Unauthorized();

            // 🔐 Revoke old token
            storedToken.IsRevoked = true;

            // 🔑 Generate new tokens
            var newAccessToken = _jwtService.GenerateToken(user.Id, user.Phone);
            var newRefreshToken = _jwtService.GenerateRefreshToken();

            _db.RefreshToken.Add(new RefreshToken
            {
                UserId = user.Id,
                Token = newRefreshToken,
                ExpiresAt = DateTime.UtcNow.AddDays(7),
                IsRevoked = false,
                Created = istTime
            });

            await _db.SaveChangesAsync();

            return Ok(new
            {
                accessToken = newAccessToken,
                refreshToken = newRefreshToken
            });
        }

        public IActionResult Index()
        {
            return View();
        }
    }
}
