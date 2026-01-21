using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SrrEdu.Data;
using SrrEdu.Models.APP;
using SrrEdu.Models.DTO;
using SrrEdu.Services;

namespace SrrEdu.Controllers
{
    public class ProfileController : Controller
    {

        private readonly PayManDbContext _db;
        private readonly IOtpService _otpService;
        private readonly IJwtService _jwtService;

        public ProfileController(PayManDbContext db)
        {
            _db = db;
        }
        public IActionResult Index()
        {
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> GetProfile([FromBody] ProfileRequestPhone profileRequestPhone)
        {
            //var userId = Guid.Parse(User.FindFirst("uid")!.Value);

            // 🔹 Fetch Aadhaar record (if any)
            var aadhaar = await _db.aadharKycDetails
                .AnyAsync(x => x.UserPhone == profileRequestPhone.Phone && x.IsVerified);

            // 🔹 Fetch PAN verification status
            var isPanVerified = await _db.panDetails
                .AnyAsync(x => x.UserPhone == profileRequestPhone.Phone && x.IsVerified);

            // 🔹 Fetch User
            var user = await _db.pMUsers
                .Where(x => x.Phone == profileRequestPhone.Phone)
                .Select(x => new
                {
                    name = x.Name ?? "",
                    email = x.Email ?? "",
                    phone = x.Phone ?? "",
                    gender = x.Gender ?? "Male",
                    isKycCompleted = x.IsKycCompleted,
                    profileImageBase64 = x.ProfileImageUrl
                })
                .FirstOrDefaultAsync();

            if (user == null)
            {
                return Ok(new
                {
                    name = "",
                    email = "",
                    phone = "",
                    gender = "Male",
                    profileImageBase64 = "",
                    isAadhaarVerified = false,
                    isPanVerified = false,
                    isKycCompleted = false
                });
            }

            return Ok(new
            {
                user.name,
                user.email,
                user.phone,
                user.gender,

                // ✅ Aadhaar Image
                profileImageBase64 = user?.profileImageBase64 ?? "",

                // ✅ KYC Flags
                isAadhaarVerified = aadhaar != null,
                isPanVerified = isPanVerified,
                isKycCompleted = user.isKycCompleted
            });
        }


        [HttpPost]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileRequest model)
        {
            if (model == null)
                return BadRequest("Invalid request");

            if (string.IsNullOrWhiteSpace(model.Name) ||
                string.IsNullOrWhiteSpace(model.Email))
            {
                return BadRequest("Name and Email are required");
            }

            var uidClaim = User.FindFirst("uid")?.Value;
            var phone = User.FindFirst("phone")?.Value;

            if (string.IsNullOrEmpty(uidClaim))
                return Unauthorized("Invalid token");

            var userId = Guid.Parse(uidClaim);

            var istTime = TimeZoneInfo.ConvertTimeFromUtc(
                DateTime.UtcNow,
                TimeZoneInfo.FindSystemTimeZoneById("India Standard Time"));

            var user = await _db.pMUsers
                .FirstOrDefaultAsync(x => x.UserId == userId);

            bool isNewUser = false;

            if (user == null)
            {
                // 🔹 CREATE USER
                user = new PMUsers
                {
                    UserId = userId,
                    Phone = phone,
                    Name = model.Name.Trim(),
                    Email = model.Email.Trim(),
                    ProfileImageUrl = model.ProfileImageBase64, // save base64
                    IsKycCompleted = false,
                    IsActive = true,
                    Gender ="",
                    UserType = "Bc",
                    CreatedOn = istTime
                };

                await _db.pMUsers.AddAsync(user);
                isNewUser = true;
            }
            else
            {
                // 🔹 UPDATE USER
                user.Name = model.Name.Trim();
                user.Email = model.Email.Trim();

                if (!string.IsNullOrWhiteSpace(model.ProfileImageBase64))
                {
                    user.ProfileImageUrl = model.ProfileImageBase64;
                }
            }

            await _db.SaveChangesAsync();

            return Ok(new
            {
                message = "Profile saved successfully",
                isNewUser
            });
        }


    }
}
