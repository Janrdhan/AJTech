using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using SrrEdu.Data;
using SrrEdu.Models.PayManApp;
using System.Net.Mail;
using System.Net;
using System.Text;
using Org.BouncyCastle.Ocsp;
using Org.BouncyCastle.Asn1.Cmp;
using SrrEdu.Models;

namespace SrrEdu.Controllers
{
    public class UsersController : Controller
    {
        private readonly PayManDbContext _context;
  public UsersController(PayManDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateUser([FromBody] PayManUsers payManUsers)
        {
            //if (!ModelState.IsValid)
            //{
            //    return BadRequest(new { status = "error", message = "Invalid user data" });
            //}

            try
            {
                var userDetails = await _context.payManUsers.Where(t=>t.Phone == payManUsers.Phone).FirstOrDefaultAsync();

                if (userDetails != null)
                {
                    return Conflict(new { status = "error", message = "User with this phone already exists" });
                }

                var newDetails = new PayManUsers
                {
                    Phone = payManUsers.Phone,
                    FirstName = payManUsers.FirstName,
                    LastName = payManUsers.LastName,
                    Email = payManUsers.Email,
                    Margin = payManUsers.Margin,
                    UserPin = GenerateRandomPIN(4),
                    CustomerType = payManUsers.CustomerType,
                    IsActive = payManUsers.IsActive,
                    PayIn = payManUsers.PayIn,
                    PayOut = payManUsers.PayOut,
                    CCBill = payManUsers.CCBill,
                };

                _context.payManUsers.Add(newDetails);
                await _context.SaveChangesAsync();

                var body = HTMLTemp(newDetails.Phone, newDetails.UserPin);
                SendEmail(newDetails.Email, "Welcome to Payman! Your Merchant Account is Ready", body);

                return Ok(new { status = "success", message = "User added successfully" });
            }
            catch (Exception ex)
            {
                // Log the exception here if possible (e.g., using ILogger)
                return StatusCode(500, new { status = "error", message = "An error occurred while creating the user." });
            }
        }


        [HttpPost]
        public async Task<IActionResult> Register([FromBody] UserRegistrationModel model)
        {
            if (string.IsNullOrWhiteSpace(model.Phone) || model.Phone.Length != 10)
                return BadRequest(new { success = false, message = "Invalid phone number." });


            var newDetails = new PayManUsers
            {
                Phone = model.Phone,
                FirstName = model.FirstName,
                LastName = model.LastName,
                Email = model.Email,
                Margin = "1.42",
                UserPin = GenerateRandomPIN(6),
                CustomerType = "new",
                IsActive = true,
                PayIn = false,
                PayOut = false,
                CCBill = true,
                OtpLoginEnabled = false,
                App=true,
                Web=true,
                WedPWD="Welcome"
            };

            _context.payManUsers.Add(newDetails);
            await _context.SaveChangesAsync();

            var body = HTMLTemp2(newDetails.UserPin);
            SendEmail(newDetails.Email, "Welcome to Payman! Your Account is Ready", body);

            return Ok(new
            {
                success = true,
                message = "Registration successful.",
                user = model
            });
        }

        [HttpPost]
        public async Task<IActionResult> FastTrackRegister([FromBody] UserRegistrationModel model)
        {
            if (string.IsNullOrWhiteSpace(model.Phone) || model.Phone.Length != 10)
                return BadRequest(new { success = false, message = "Invalid phone number." });


            var newDetails = new PayManUsers
            {
                Phone = model.Phone,
                FirstName = model.FirstName,
                LastName = model.LastName,
                Email = model.Email,
                Margin = "1.42",
                UserPin = GenerateRandomPIN(6),
                CustomerType = "new",
                IsActive = true,
                PayIn = false,
                PayOut = false,
                CCBill = true,
                OtpLoginEnabled = false,
                App = true,
                Web = true,
                WedPWD = model.Password
            };

            _context.payManUsers.Add(newDetails);
            await _context.SaveChangesAsync();

            var body = HTMLTemp2(newDetails.UserPin);
            SendEmail(newDetails.Email, "Welcome to Payman! Your Account is Ready", body);

            return Ok(new
            {
                success = true,
                message = "Registration successful.",
                user = model
            });
        }


        [HttpPost]
        public async Task<IActionResult> Login([FromBody] LoginRequest1 request)
        {
            if (string.IsNullOrWhiteSpace(request.Phone))
            {
                return BadRequest(new { exists = false, message = "Phone number is required."  });
            }

            var userDetails = await _context.payManUsers
                .Where(u => u.Phone == request.Phone && u.IsActive == true && u.App == true)
                .FirstOrDefaultAsync();
            if(userDetails != null)
            {
                // Aadhaar check
                var aadharDetails = await _context.aadharDetails
                    .FirstOrDefaultAsync(t => t.Phone == request.Phone && t.Status == true);

                if (aadharDetails != null)
                {
                    var adharDocuments = await _context.userDocuments
                        .Where(t => t.Phone == request.Phone)
                        .Select(t => t.UserId)
                        .FirstOrDefaultAsync();

                    userDetails.IsAadherVerified = adharDocuments != null;
                }
                else
                {
                    userDetails.IsAadherVerified = false;
                }

            }

            if (userDetails == null)
            {
                return NotFound(new { exists = false, message = "User not found."  });
            }
            if(userDetails.OtpLoginEnabled == true)
            {
                userDetails.ResetOtp = GenerateRandomPIN(6);
                userDetails.OtpGeneratedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();

                var body = HTMLTemp2(userDetails.ResetOtp);  // Corrected variable name
                SendEmail(userDetails.Email, "LogIn OTP Notification - Payman Fintech", body);
            }

            // Placeholder: send OTP logic would go here

            return Ok(new { exists = true, message = "OTP sent successfully.", userDetails = userDetails });
        }

        [HttpPost]
        public async Task<IActionResult> SetPin([FromBody] SetPinRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Phone) || string.IsNullOrWhiteSpace(request.Pin))
            {
                return BadRequest(new { status = "error", message = "Phone and PIN are required." });
            }

            var user = await _context.payManUsers.FirstOrDefaultAsync(u => u.Phone == request.Phone);
            if (user == null)
            {
                return NotFound(new { status = "error", message = "User not found." });
            }

            // Optionally hash the pin here if you want to store it securely
            user.UserPin = request.Pin;  // Replace with a hashed version in production
            user.PinVerified = true;

            _context.payManUsers.Update(user);
            await _context.SaveChangesAsync();

            return Ok(new { status = "success", message = "PIN set successfully." });
        }

        [HttpPost]
        public async Task<JsonResult> AdharNumberVerify1([FromBody] AdharNumberRequest request)
        {
            // Validate if Aadhar number is provided
            if (string.IsNullOrEmpty(request.AdharNumber))
            {
                return Json(new { success = false, message = "Aadhar number is required." });
            }

            // Retrieve the userId from session
           // var userId = HttpContext.Session.GetString("UserId");

            //if (string.IsNullOrEmpty(userId))
            //{
            //    return Json(new { success = false, message = "User not found in session." });
            //}

            // Aadhar verification API URL
            var url = "https://api.cashfree.com/verification/offline-aadhaar/otp";

            // Payload to send to the API
            var payload = new { aadhaar_number = request.AdharNumber };

            // CashFree API credentials
            var clientId = "CF678492CQOFTSG8OI4S73DVFVN0";
            var clientSecret = "cfsk_ma_prod_1a60ece5af3976c5258d7afd8aa0a8eb_063c29b6";

            try
            {
                // Using HttpClient to call the external service
                using (var client = new HttpClient())
                {
                    // Set request headers
                    client.DefaultRequestHeaders.Clear();
                    client.DefaultRequestHeaders.Add("x-client-id", clientId);
                    client.DefaultRequestHeaders.Add("x-client-secret", clientSecret);
                    client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));

                    // Convert the payload object to JSON
                    var jsonPayload = System.Text.Json.JsonSerializer.Serialize(payload);
                    var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

                    // Send the POST request
                    HttpResponseMessage response = await client.PostAsync(url, content);

                    // Check if the response is successful
                    if (!response.IsSuccessStatusCode)
                    {
                        return Json(new { success = false, message = "Failed to send OTP. Please try again." });
                    }

                    // Read and deserialize the response
                    string responseText = await response.Content.ReadAsStringAsync();
                    var otpResponse = JsonConvert.DeserializeObject<OtpResponse>(responseText);

                    // Check the response from CashFree
                    if (otpResponse != null && otpResponse.Status == "success")
                    {
                        // Return success with OTP response
                        return Json(new { success = true, result = otpResponse });
                    }
                    else
                    {
                        // Return failure with the error message from CashFree
                        return Json(new { success = false, message = otpResponse?.Message ?? "Unknown error occurred." });
                    }
                }
            }
            catch (Exception ex)
            {
                // Log the exception and return a failure message
                return Json(new { success = false, message = $"An error occurred: {ex.Message}" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> SendResetPinMail([FromBody] ResetPinRequest request)
        {
            if (string.IsNullOrEmpty(request.Phone))
                return BadRequest(new { status = "fail", message = "Phone number is required." });

            try
            {
                var userDetails = request.Divice == "Web" ? await _context.payManUsers
                                                .FirstOrDefaultAsync(t => t.Email == request.Phone) : await _context.payManUsers
                                                .FirstOrDefaultAsync(t => t.Phone == request.Phone);

                if (userDetails == null)
                {
                    return NotFound(new { status = "fail", message = "User not found." });
                }

                // Optionally generate a new PIN (if you want to reset it)
                if(request.Divice == "Web")
                {
                    userDetails.WedPWD = null;
                }
                else
                {
                    userDetails.UserPin = null;
                }
                 
                userDetails.ResetOtp = GenerateRandomPIN(6);
                userDetails.OtpGeneratedAt = DateTime.UtcNow;
                 await _context.SaveChangesAsync();

                var body = HTMLTemp1(userDetails.ResetOtp);  // Corrected variable name
                SendEmail(userDetails.Email, "Password Reset Notification - Payman Fintech", body);

                return Ok(new { status = "success", message = "Reset mail sent successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { status = "fail", message = $"Error sending email: {ex.Message}" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> ChangePin([FromBody] ChangePinRequest request)
        {
            if (string.IsNullOrEmpty(request.Phone) || string.IsNullOrEmpty(request.CurrentPin) || string.IsNullOrEmpty(request.NewPin))
            {
                return BadRequest(new { status = "fail", message = "Phone, current PIN, and new PIN are required." });
            }

            try
            {
                var user = await _context.payManUsers.FirstOrDefaultAsync(u => u.Phone == request.Phone);

                if (user == null)
                {
                    return NotFound(new { status = "fail", message = "User not found." });
                }

                if (user.UserPin != request.CurrentPin)
                {
                    return BadRequest(new { status = "fail", message = "Current PIN is incorrect." });
                }

                // Optional: validate new PIN length or complexity
                if (request.NewPin.Length != 4)
                {
                    return BadRequest(new { status = "fail", message = "PIN must be exactly 4 digits." });
                }

                user.UserPin = request.NewPin;
                await _context.SaveChangesAsync();

                return Ok(new { status = "success", message = "PIN changed successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { status = "fail", message = $"Error changing PIN: {ex.Message}" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> VerifyResetPinOTP([FromBody] VerifyOtpRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Phone) || string.IsNullOrWhiteSpace(request.Otp))
            {
                return BadRequest(new { status = "fail", message = "Phone and OTP are required." });
            }

            var userDetails = await _context.payManUsers
                                                .FirstOrDefaultAsync(t => t.Phone == request.Phone);
            if (userDetails == null)
            {
                return NotFound(new { status = "fail", message = "User not found." });
            }

            // Optional: Check OTP expiration (e.g., valid for 5 mins)
            if (userDetails.OtpGeneratedAt.HasValue && (DateTime.UtcNow - userDetails.OtpGeneratedAt.Value).TotalMinutes > 5)
            {
                return BadRequest(new { status = "fail", message = "OTP has expired." });
            }

            if (userDetails.ResetOtp == request.Otp)
            {
                // Invalidate OTP after verification
                userDetails.ResetOtp = null;
                userDetails.OtpGeneratedAt = null;
                _context.SaveChanges();

                return Ok(new { status = "success", message = "OTP verified successfully." });
            }

            return BadRequest(new { status = "fail", message = "Invalid OTP." });
        }

        public static string GenerateRandomPIN(int length)
        {
            const string validChars = "1234567890";
            StringBuilder result = new StringBuilder();
            Random random = new Random();

            for (int i = 0; i < length; i++)
            {
                result.Append(validChars[random.Next(validChars.Length)]);
            }

            return result.ToString();
        }

        public string HTMLTemp(string phoneNumber, string pin)
        {
            return @"<!DOCTYPE html>
<html lang=""en"">
<head>
    <meta charset=""UTF-8"">
    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
    <title>Merchant Onboarding Confirmation</title>
</head>
<body style=""font-family: Arial, sans-serif; color: #333; line-height: 1.6;"">

    <div style=""max-width: 600px; margin: 0 auto; padding: 20px; border: 1px solid #ddd; border-radius: 5px;"">
        <h2 style=""color: #0073e6;"">Dear Merchant,</h2>

        <p>Congratulations!!</p>

        <p>Your Merchant Onboarding Application has been successfully submitted in Payman.</p>

        <p>Use the credentials below to log in to the Payman Mobile App:</p>

        <table style=""width: 100%; margin: 20px 0; border-collapse: collapse;"">
            <tr>
                <td style=""padding: 10px; border: 1px solid #ddd;""><strong>Phone Number:</strong></td>
                <td style=""padding: 10px; border: 1px solid #ddd;"">" + phoneNumber + @"</td>
            </tr>
        </table>

        <p>If you did not make this request, or need further assistance, reach out to us:</p>
        <p>Email: <a href=""mailto:support@paymanfintech.in"" style=""color: #0073e6;"">support@paymanfintech.in</a><br>
        Call: +91 9100748033</p>

        <p style=""color: #999;"">Please do not reply to this email.</p>

        <p>Thank You,<br>
        Payman Fintech Team</p>
    </div>

</body>
</html>";
        }

        public string HTMLTemp1(string otp)
        {
            return $@"<!DOCTYPE html>
<html lang=""en"">
<head>
    <meta charset=""UTF-8"">
    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
    <title>Password Reset OTP</title>
</head>
<body style=""font-family: Arial, sans-serif; color: #333; line-height: 1.6;"">

    <div style=""max-width: 600px; margin: 0 auto; padding: 20px; border: 1px solid #ddd; border-radius: 5px;"">
        <h2 style=""color: #0073e6;"">Dear Merchant,</h2>

        <p>You have requested to reset your PIN. Please use the following 6-digit OTP to proceed:</p>

        <div style=""text-align: center; margin: 20px 0;"">
            <span style=""display: inline-block; font-size: 24px; font-weight: bold; letter-spacing: 6px; color: #0073e6;"">
                {otp}
            </span>
        </div>

        <p>This OTP is valid for the next 5 minutes. Do not share it with anyone.</p>

        <p>If you did not request this action, please contact us immediately:</p>
        <p>
            Email: <a href=""mailto:support@paymanfintech.in"" style=""color: #0073e6;"">support@paymanfintech.in</a><br>
            Call: +91 9100748033
        </p>

        <p style=""color: #999;"">This is an automated email. Please do not reply to this message.</p>

        <p>Thank you,<br>
        Payman Fintech Team</p>
    </div>

</body>
</html>";
        }

        public string HTMLTemp2(string otp)
        {
            return $@"<!DOCTYPE html>
<html lang=""en"">
<head>
    <meta charset=""UTF-8"">
    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
    <title>Login OTP</title>
</head>
<body style=""font-family: Arial, sans-serif; color: #333; line-height: 1.6;"">

    <div style=""max-width: 600px; margin: 0 auto; padding: 20px; border: 1px solid #ddd; border-radius: 5px;"">
        <h2 style=""color: #0073e6;"">Dear Merchant,</h2>

        <p>We received a request to log in to your Payman Fintech account. Please use the following 6-digit OTP to complete your login:</p>

        <div style=""text-align: center; margin: 20px 0;"">
            <span style=""display: inline-block; font-size: 24px; font-weight: bold; letter-spacing: 6px; color: #0073e6;"">
                {otp}
            </span>
        </div>

        <p>This OTP is valid for the next 5 minutes. Please do not share it with anyone.</p>

        <p>If this login attempt was not made by you, please contact our support team immediately:</p>
        <p>
            Email: <a href=""mailto:support@paymanfintech.in"" style=""color: #0073e6;"">support@paymanfintech.in</a><br>
            Call: +91 9100748033
        </p>

        <p style=""color: #999;"">This is an automated email. Please do not reply to this message.</p>

        <p>Thank you,<br>
        Payman Fintech Team</p>
    </div>

</body>
</html>";
        }



        public void SendEmail(string toAddress, string subject, string body)
        {
            MailAddress from = new MailAddress("payman111223@gmail.com", "PAYMAN");
            List<string> toAddresses1 = new List<string>
        {
            toAddress
        };
            List<string> ccAddresses1 = new List<string>
        {
            "jurrajanardhan@gmail.com",
            "ajaykusa43@gmail.com"
        };

            MailMessage message = new MailMessage
            {
                From = from,
                Subject = subject,
                Body = body,
                IsBodyHtml = true // Set to true if your email body contains HTML
            };

            // Add multiple recipients to the To field dynamically
            foreach (string address in toAddresses1)
            {
                message.To.Add(address);
            }
            foreach (string address in ccAddresses1)
            {
                message.Bcc.Add(address);
            }

            SmtpClient smtpClient = new SmtpClient("smtp.gmail.com", 587)
            {
                Credentials = new NetworkCredential("payman111223@gmail.com", "gutwwjudtrwkdjum"),
                EnableSsl = true
            };

            try
            {
                smtpClient.Send(message);
                Console.WriteLine("Email sent successfully.");
            }
            catch (SmtpException ex)
            {
                Console.WriteLine("Error sending email: " + ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> GetUserDetails([FromBody] ResetPinRequest request)
        {
            var userDetails = await _context.payManUsers
                                            .FirstOrDefaultAsync(t => t.Phone == request.Phone);

            if (userDetails != null)
            {
                var aadharDetails = await _context.aadharDetails
                                                  .FirstOrDefaultAsync(t => t.Phone == request.Phone);

                if (aadharDetails != null)
                {
                    var user = new PersonalDetails
                    {
                        Name = userDetails.FirstName,
                        Phone = userDetails.Phone,
                        Email = userDetails.Email,
                        Address = aadharDetails.Address,
                        isAdmin = userDetails.IsAdmin == true ? true : false,
                        CustomerType = userDetails.CustomerType
                    };
                    return Ok(user);
                }
            }

            return NotFound(new { message = "User not found" });
        }

        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _context.payManUsers
                .OrderBy(t=>t.FirstName)
                .Select(u => new
                {
                    u.Id,
                    u.FirstName,
                    u.LastName,
                    u.Phone,
                    u.Email,
                    u.IsAdmin,
                    u.IsAadherVerified,
                    u.Margin,
                    u.CustomerType,
                    u.IsActive,
                    u.PayOut,
                    u.PayIn,
                    u.CCBill
                })
                .ToListAsync();

            return Ok(new
            {
                success = true,
                users = users
            });
        }

        [HttpPost]
        public async Task<IActionResult> UpdateUser([FromBody] UpdateUserRequest request)
        {
            if (request == null)
            {
                return BadRequest(new { status = "error", message = "Invalid data" });
            }

            // Find the user in the database
            var result = await _context.payManUsers.FirstOrDefaultAsync(t => t.Id == request.Id);

            if (result == null)
            {
                return NotFound(new { status = "error", message = "User not found" });
            }

            // ✅ Correctly update database entity fields
            result.FirstName = request.FirstName;
            result.LastName = request.LastName;
            result.Email = request.Email;
            result.Phone = request.Phone;
            result.CustomerType = request.CustomerType;
            result.Margin = request.Margin;
            result.IsActive = request.IsActive;
            result.PayIn = request.PayIn;
            result.PayOut = request.PayOut;
            result.CCBill = request.CCBill;

            // Save changes
            _context.payManUsers.Update(result);
            await _context.SaveChangesAsync();

            // Response based on Active flag
            if (result.IsActive ?? false)
            {
                return Ok(new { status = "success", message = "User updated successfully" });
            }
            else
            {
                return Ok(new { status = "success", message = "User deactivated successfully" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> GetAadharList([FromBody] PhoneRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Phone))
                return BadRequest("Phone is required");

            // Fetch all Aadhar entries for the phone
            var aadharList = await _context.aadharDetails
                .ToListAsync();

            if (aadharList == null || aadharList.Count == 0)
                return NotFound("Aadhar details not found for this phone.");

            // Fetch all document entries for the phone
            var aadharDocuments = await _context.userDocuments
                .ToListAsync();

            if (aadharDocuments == null || aadharDocuments.Count == 0)
                return NotFound("Document images not found for this phone.");

            // Combine both lists into DTOs
            var result = aadharList.Select(aadhar =>
            {
                var document = aadharDocuments.FirstOrDefault(d => d.Phone == aadhar.Phone);
                return new AadharDetailDto
                {
                    Name = aadhar.Name,
                    AadharNumber = aadhar.AadharNo,
                    PanNumber = document?.PanCardNumber ?? "",
                    AadharFront = Convert.ToBase64String(document?.AadharFront ?? Array.Empty<byte>()),
                    AadharBack = Convert.ToBase64String(document?.AadharBack ?? Array.Empty<byte>())
                };
            }).ToList();

            return Ok(result);
        }

        public bool VerifyOtp(string mobile, string otp)
        {
            var valid = _context.payManUsers.FirstOrDefault(t => t.Phone == mobile || t.Email == mobile);
            if(valid.ResetOtp == otp)
            {
                return true;
            }
            else
            {
                return false;
            }
           
        }

        public void UpdateUserPassword(string mobile, string newPassword)
        {
            // 🔸 Hash the new password

            // 🔸 Update DB - example with Entity Framework
            var user = _context.payManUsers.FirstOrDefault(u => u.Phone == mobile || u.Email == mobile);
            if (user != null)
            {
                user.WedPWD = newPassword;
                _context.SaveChanges();
            }
        }

        [HttpPost]
        public IActionResult ResetPassword([FromBody] ResetPasswordRequestWeb model)
        {
            if (!VerifyOtp(model.Mobile, model.Otp)) // implement this
                return Json(new { success = false, message = "Invalid OTP." });

            UpdateUserPassword(model.Mobile, model.NewPassword); // implement
            return Json(new { success = true });
        }



    }
}
