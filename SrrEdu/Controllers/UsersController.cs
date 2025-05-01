using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using SrrEdu.Data;
using SrrEdu.Models.PayManApp;
using System.Text;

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
                    CustomerType = payManUsers.CustomerType,
                    IsActive = payManUsers.IsActive,
                };

                _context.payManUsers.Add(newDetails);
                await _context.SaveChangesAsync();

                return Ok(new { status = "success", message = "User added successfully" });
            }
            catch (Exception ex)
            {
                // Log the exception here if possible (e.g., using ILogger)
                return StatusCode(500, new { status = "error", message = "An error occurred while creating the user." });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Login([FromBody] LoginRequest1 request)
        {
            if (string.IsNullOrWhiteSpace(request.Phone))
            {
                return BadRequest(new { exists = false, message = "Phone number is required."  });
            }

            var userDetails = await _context.payManUsers
                .Where(u => u.Phone == request.Phone)
                .FirstOrDefaultAsync();

            if (userDetails == null)
            {
                return NotFound(new { exists = false, message = "User not found."  });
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




    }
}
