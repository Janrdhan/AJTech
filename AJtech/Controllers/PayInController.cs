using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.VisualBasic;
using Newtonsoft.Json;
using SrrEdu.Data;
using SrrEdu.Models;
using SrrEdu.Models.PayManApp;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace SrrEdu.Controllers
{
    public class PayInController : Controller
    {
        private readonly PayManDbContext _context;
        private readonly IConfiguration _configuration;
        public PayInController(PayManDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> VerifyOTP([FromBody] OTPRequest request)
        {
            // Find user by phone number
            var userDetails = await _context.payManUsers
                                            .Where(t => t.Phone == request.Phone)
                                            .FirstOrDefaultAsync();

            if (userDetails == null)
            {
                return NotFound(new { message = "User not found" });
            }

            if (userDetails.OtpLoginEnabled == true)
            {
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
                }
                else
                {
                    return BadRequest(new { message = "Invalid OTP" });
                }
            }
            else
            {
                // Validate OTP - Replace this with your OTP validation logic
                if (request.Otp != userDetails.UserPin)
                {
                    return BadRequest(new { message = "Invalid OTP" });
                }
            }

                

            // Generate JWT token upon successful OTP validation
            string token = GenerateJwtToken(request.Phone);

            return Ok(new { token });
        }

        private string GenerateJwtToken(string phone)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("paymanfintechsolutionltd_@1234567890"));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: "https://srredu.in",
                audience: "https://srredu.in",
                claims: new[]
                {
            new Claim(JwtRegisteredClaimNames.Sub, phone),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
                },
                expires: DateTime.UtcNow.AddMinutes(60),  // Use TimeSpan directly
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }


        [HttpGet]
        [Authorize]
        public IActionResult ValidateToken()
        {
            var phoneNumber = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(phoneNumber))
                return Unauthorized(new { isValid = false });

            return Ok(new { isValid = true, phone = phoneNumber });
        }



        [HttpPost]
        public async Task<IActionResult> PayIn([FromBody] PayInRequest request)
        {
            if (string.IsNullOrEmpty(request.CardNumber) ||
                string.IsNullOrEmpty(request.MobileNumber) ||
                string.IsNullOrEmpty(request.GatewayType))
            {
                return BadRequest(new { message = "All fields are required!" });
            }

            var trnsOrderId = "SRREDU" + DateTime.Now.ToString("yyyyMMddHHmmss");
            var paymentRequest = new PaymentRequestModel
            {
                Key = "LON4M5HEY",
                //Key = "ME14ZU401V",
                TxnId = trnsOrderId,
                Amount = "10",
                ProductInfo = "SRR EDU",
                FirstName = "Jurra",
                Phone = "9849800697",
                Email = "jurrajanardhan@gmail.com",
                Udf1 = "",
                Udf2 = "",
                Udf3 = "",
                Udf4 = "",
                Udf5 = "",
                Udf6 = "",
                Udf7 = "",
                Udf8 = "",
                Udf9 = "",
                Udf10 = "",
                Salt = "WANNC3KTX"
                //Salt = "XJ500ZMY3F"
            };

            paymentRequest.Hash = GenerateHash(paymentRequest);
            var paymentUrl = await SendPaymentRequest(paymentRequest);

            if (!string.IsNullOrEmpty(paymentUrl))
            {
                //var kfjs = "https://testpay.easebuzz.in/pay/" + paymentUrl;
                var kfjs = "https://pay.easebuzz.in/pay/" + paymentUrl;
                return Json(new { Success = true, paymenturl = kfjs });
            }







            // Dummy response (Replace with actual payment gateway integration)
            var transactionId = Guid.NewGuid().ToString();
            return Ok(new
            {
                message = "Payment initiated successfully",
                transactionId,
                gateway = request.GatewayType
            });
        }

        static string GenerateHash(PaymentRequestModel request)
        {
            string hashSequence = $"{request.Key}|{request.TxnId}|{request.Amount}|{request.ProductInfo}|{request.FirstName}|{request.Email}|{request.Udf1}|{request.Udf2}|{request.Udf3}|{request.Udf4}|{request.Udf5}|{request.Udf6}|{request.Udf7}|{request.Udf8}|{request.Udf9}|{request.Udf10}|{request.Salt}";
            using (var sha512 = SHA512.Create())
            {
                byte[] hashBytes = sha512.ComputeHash(Encoding.UTF8.GetBytes(hashSequence));
                return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
            }
        }

        public async Task<string> SendPaymentRequest(PaymentRequestModel requestModel)
        {
            using (var client = new HttpClient())
            {
                var parameters = new Dictionary<string, string>
        {
            { "key", requestModel.Key },
            { "txnid", requestModel.TxnId },
            { "amount", requestModel.Amount },
            { "productinfo", requestModel.ProductInfo },
            { "furl", "https://srredu.in/Home/EbuzzPaymentFailure?txtId="+requestModel.TxnId },
            { "surl", "https://srredu.in/Home/EbuzzPaymentSuccess?txtId="+requestModel.TxnId },
            //{ "furl", "https://localhost:7131/Home/EbuzzPaymentFailure?txtId="+requestModel.TxnId },
            //{ "surl", "https://localhost:7131/Home/EbuzzPaymentSuccess?txtId="+requestModel.TxnId },
            { "phone", requestModel.Phone },
            { "firstname", requestModel.FirstName },
            { "email", requestModel.Email },
            { "udf1", requestModel.Udf1 },
            { "udf2", requestModel.Udf2 },
            { "udf3", requestModel.Udf3 },
            { "udf4", requestModel.Udf4 },
            { "udf5", requestModel.Udf5 },
            { "udf6", requestModel.Udf6 },
            { "udf7", requestModel.Udf7 },
            { "udf8", requestModel.Udf8 },
            { "udf9", requestModel.Udf9 },
            { "udf10", requestModel.Udf10 },
            { "hash", requestModel.Hash }
        };

                var request = new HttpRequestMessage
                {
                    Method = System.Net.Http.HttpMethod.Post,
                    RequestUri = new Uri("https://testpay.easebuzz.in/payment/initiateLink"),
                    // RequestUri = new Uri("https://pay.easebuzz.in/payment/initiateLink"),
                    Headers = { { "Accept", "application/json" } },
                    Content = new FormUrlEncodedContent(parameters)
                };

                using (var response = await client.SendAsync(request))
                {
                    response.EnsureSuccessStatusCode();
                    var body = await response.Content.ReadAsStringAsync();

                    var jsonResponse = JsonConvert.DeserializeObject<dynamic>(body);
                    if (jsonResponse != null && jsonResponse.status == 1)
                    {
                        return jsonResponse.data.ToString();
                    }

                    return null;
                }
            }
        }

        public async Task<IActionResult> SendPaymentRequest1(PaymentRequestModel requestModel)
        {
            using (var client = new HttpClient())
            {
                var parameters = new Dictionary<string, string>
        {
            { "key", requestModel.Key },
            { "txnid", requestModel.TxnId },
            { "amount", requestModel.Amount },
            { "productinfo", requestModel.ProductInfo },
            { "furl", "https://srredu.in/Home/EbuzzPaymentFailure?txtId="+requestModel.TxnId },
            { "surl", "https://srredu.in/Home/EbuzzPaymentSuccess?txtId="+requestModel.TxnId },
            //{ "furl", "https://localhost:7131/Home/EbuzzPaymentFailure?txtId="+requestModel.TxnId },
            //{ "surl", "https://localhost:7131/Home/EbuzzPaymentSuccess?txtId="+requestModel.TxnId },
            { "phone", requestModel.Phone },
            { "firstname", requestModel.FirstName },
            { "email", requestModel.Email },
            { "udf1", requestModel.Udf1 },
            { "udf2", requestModel.Udf2 },
            { "udf3", requestModel.Udf3 },
            { "udf4", requestModel.Udf4 },
            { "udf5", requestModel.Udf5 },
            { "udf6", requestModel.Udf6 },
            { "udf7", requestModel.Udf7 },
            { "udf8", requestModel.Udf8 },
            { "udf9", requestModel.Udf9 },
            { "udf10", requestModel.Udf10 },
            { "hash", requestModel.Hash }
        };

                var request = new HttpRequestMessage
                {
                    Method = System.Net.Http.HttpMethod.Post,
                    RequestUri = new Uri("https://testpay.easebuzz.in/payment/initiateLink"),
                    // RequestUri = new Uri("https://pay.easebuzz.in/payment/initiateLink"),
                    Headers = { { "Accept", "application/json" } },
                    Content = new FormUrlEncodedContent(parameters)
                };

                using (var response = await client.SendAsync(request))
                {
                    response.EnsureSuccessStatusCode();
                    return Ok(await response.Content.ReadAsStringAsync());
                }
            }
        }


        [HttpPost]
        public async Task<IActionResult> InitiatePayment([FromBody] EasebuzzPayment easebuzzPayment)
        {
            if (easebuzzPayment == null)
            {
                return BadRequest("Invalid payment request.");
            }

            var userDetails = await _context.payManUsers
                .Where(t => t.Phone == easebuzzPayment.Phone)
                .FirstOrDefaultAsync();

            if (userDetails == null)
            {
                return BadRequest("User not found.");
            }

            var gateWayDetails = await _context.payManGateways.FirstOrDefaultAsync();

            if (gateWayDetails == null)
            {
                return BadRequest("Payment gateway not configured.");
            }

            var trnsOrderId = "SRREDU" + DateTime.UtcNow.ToString("yyyyMMddHHmmss");

            var clientKey = gateWayDetails.Easebuzz1 == true
                ? _configuration["Easebuzz1:Key"]
                : _configuration["Easebuzz2:Key"];

            var clientSalt = gateWayDetails.Easebuzz1 == true
                ? _configuration["Easebuzz1:Salt"]
                : _configuration["Easebuzz2:Salt"];

            var requestModel = new PaymentRequestModel
            {
                Key = clientKey,
                TxnId = trnsOrderId,
                Amount = easebuzzPayment.Amount,
                ProductInfo = "SRR EDU",
                FirstName = easebuzzPayment.holderName,
                Phone = easebuzzPayment.cardHolderNumber,
                Email = easebuzzPayment.holderEmail,
                Udf1 = "",
                Udf2 = "",
                Udf3 = "",
                Udf4 = "",
                Udf5 = "",
                Udf6 = "",
                Udf7 = "",
                Udf8 = "",
                Udf9 = "",
                Udf10 = "",
                Salt = clientSalt
            };

            var paymentHash = GenerateHash(requestModel); // This should be your implemented hash method

            var parameters = new Dictionary<string, string>
    {
        { "key", requestModel.Key },
        { "txnid", requestModel.TxnId },
        { "amount", requestModel.Amount },
        { "productinfo", requestModel.ProductInfo },
        { "firstname", requestModel.FirstName },
        { "phone", requestModel.Phone },
        { "email", requestModel.Email },
        { "udf1", requestModel.Udf1 },
        { "udf2", requestModel.Udf2 },
        { "udf3", requestModel.Udf3 },
        { "udf4", requestModel.Udf4 },
        { "udf5", requestModel.Udf5 },
        { "udf6", requestModel.Udf6 },
        { "udf7", requestModel.Udf7 },
        { "udf8", requestModel.Udf8 },
        { "udf9", requestModel.Udf9 },
        { "udf10", requestModel.Udf10 },
        { "hash", paymentHash },
        { "surl", "https://srredu.in/Home/EbuzzPaymentSucces1s?txtId=" + requestModel.TxnId },
        { "furl", "https://srredu.in/Home/EbuzzPaymentFailur1e?txtId=" + requestModel.TxnId }
    };

            try
            {
                using (var client = new HttpClient())
                {
                    var request = new HttpRequestMessage
                    {
                        Method = HttpMethod.Post,
                        RequestUri = new Uri("https://pay.easebuzz.in/payment/initiateLink"),
                        Headers = { { "Accept", "application/json" } },
                        Content = new FormUrlEncodedContent(parameters)
                    };

                    using (var response = await client.SendAsync(request))
                    {
                        var responseContent = await response.Content.ReadAsStringAsync();

                        if (!response.IsSuccessStatusCode)
                        {
                            // Log failure response if needed
                            return StatusCode((int)response.StatusCode, "Easebuzz API error: " + responseContent);
                        }

                        // Optionally parse and log jsonResponse here
                      //  var jsonResponse = JsonConvert.DeserializeObject<dynamic>(responseContent);
                        return Ok(responseContent);
                    }
                }
            }
            catch (Exception ex)
            {
                // Log exception details
                return StatusCode(500, "Internal Server Error: " + ex.Message);
            }
        }


        [HttpPost]
        public async Task<IActionResult> VerifyPayment([FromBody] EasebuzzVerifyPaymentRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Txnid) || string.IsNullOrWhiteSpace(request.Phone))
                return BadRequest("Invalid payment verification request.");

            var gateWayDetails = await _context.payManGateways.FirstOrDefaultAsync();
            if (gateWayDetails == null)
                return BadRequest("Payment gateway configuration missing.");

            var userDetails = await _context.payManUsers.FirstOrDefaultAsync(t => t.Phone == request.Phone);
            if (userDetails == null)
                return NotFound("User not found.");

            var easebuzzGateway = await _context.payManGateways.FirstOrDefaultAsync(t => t.GatewayName == "Easebuzz");
            if (easebuzzGateway == null)
                return BadRequest("Easebuzz gateway not found.");

            var clientKey = gateWayDetails.Easebuzz1 == true ? _configuration["Easebuzz1:Key"] : _configuration["Easebuzz2:Key"];
            var clientSalt = gateWayDetails.Easebuzz1 == true ? _configuration["Easebuzz1:Salt"] : _configuration["Easebuzz2:Salt"];

            string hash = GenerateHash(clientKey, request.Txnid, clientSalt);

            using var client = new HttpClient();
            var httpRequest = new HttpRequestMessage
            {
                Method = HttpMethod.Post,
                RequestUri = new Uri("https://dashboard.easebuzz.in/transaction/v2.1/retrieve"),
                Headers = { { "Accept", "application/json" } },
                Content = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            { "txnid", request.Txnid },
            { "key", clientKey },
            { "hash", hash }
        })
            };

            using var response = await client.SendAsync(httpRequest);
            string apiResponse = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                return StatusCode((int)response.StatusCode, "Payment verification failed: " + apiResponse);

            var paymentResponse = JsonConvert.DeserializeObject<TransactionResponse>(apiResponse);
            if (paymentResponse?.Msg == null || !paymentResponse.Msg.Any())
                return BadRequest("Invalid response from Easebuzz.");

            var msg = paymentResponse.Msg[0];

            var existing = await _context.payManPayIns
                .FirstOrDefaultAsync(t => t.EasePayId == msg.EasePayId);

            if (existing == null)
            {
                var istTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, TimeZoneInfo.FindSystemTimeZoneById("India Standard Time"));
                decimal amount = Convert.ToDecimal(msg.Amount);
                decimal margin = Convert.ToDecimal(userDetails.Margin ?? "0");

                var bankName = msg.CardDetails?.BankName ?? "";
                var cardType = msg.CardDetails?.IsCorporate ?? "";
                var cardBrand = msg.CardDetails?.CardBrand ?? "";

                // Dynamic Margin Rules
                if (cardType.Equals("true", StringComparison.OrdinalIgnoreCase))
                    margin = (decimal)(userDetails.CarporateCardMarigin ?? 0);
                else if (cardBrand.Equals("MasterCard", StringComparison.OrdinalIgnoreCase))
                    margin = (decimal)(userDetails.MasterMarigin ?? 0);
                else if (bankName.Contains("HDFC", StringComparison.OrdinalIgnoreCase))
                    margin = (decimal)(userDetails.HdfcMargin ?? 0);

                var payIn = new PayManPayIn
                {
                    UserId = userDetails.Id,
                    UserPhone = request.Phone,
                    TxnId = msg.TxnId,
                    EasePayId = msg.EasePayId,
                    Email = msg.Email,
                    CardNumber = msg.CardNum,
                    EaseCardNum = userDetails.Email,
                    Amount = amount,
                    Gateway = easebuzzGateway.Easebuzz1 == true ? "Easebuzz1" : "Easebuzz2",
                    BankName = bankName,
                    CardBrand = cardBrand,
                    IsCorporate = cardType,
                    PayInCommission = amount * margin / 100,
                    PaymanCommission = amount * easebuzzGateway.PaymanComm / 100,
                    Created = istTime,
                    Status = msg.Status == "success",
                    Result = msg.Status,
                    Device = "Mobile",
                    CreditCardHolderNum = request.CreditCardNum == null ? "N/A" : request.CreditCardNum,
                    CreditCardHolderName = request.CreditCardHolderName == null ? "N/A" : request.CreditCardHolderName,
                    CardholderMobileNo = request.CardholderMobileNo == null ? "N/A" : request.CardholderMobileNo,
                };

                _context.payManPayIns.Add(payIn);
                await _context.SaveChangesAsync();

                var avlAmount = await GetUserWalletAmount(request.Phone);

                var payInHistory = new PayManHistory
                {
                    UserId = userDetails.Id,
                    UserPhone = request.Phone,
                    TxnId = msg.EasePayId,
                    Amount = amount,
                    CardNumber = request.CardNumber,
                    Mode = "PayIn",
                    Status = msg.Status == "success",
                    Created = istTime,
                    AvlBalance = Convert.ToDecimal(avlAmount),
                    PayInId = payIn.Id
                };

                _context.payManHistories.Add(payInHistory);
                await _context.SaveChangesAsync();
            }

            return Ok(new
            {
                status = msg.Status,
                message = "Payment verified.",
                data = paymentResponse
            });
        }


        [HttpPost]
        public IActionResult ProcessPayment([FromBody] JsonElement paymentData)
        {
            try
            {
                // Deserialize JSON to C# object
                var paymentResponse = System.Text.Json.JsonSerializer.Deserialize<PaymentResponseRoot>(paymentData.GetRawText());

                if (paymentResponse == null || paymentResponse.Payment_Response == null)
                    return BadRequest("Invalid JSON structure");

                // Extract payment status
                string status = paymentResponse.Payment_Response.Status;
                return Ok(new { message = "Payment processed successfully", status });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Error processing payment", error = ex.Message });
            }
        }

        public string GenerateHash(string key, string txnid, string salt)
        {
            string hashString = $"{key}|{txnid}|{salt}"; // Concatenate in required format

            using (SHA512 sha512 = SHA512.Create())
            {
                byte[] hashBytes = sha512.ComputeHash(Encoding.UTF8.GetBytes(hashString));
                StringBuilder hashStringBuilder = new StringBuilder();
                foreach (byte b in hashBytes)
                {
                    hashStringBuilder.Append(b.ToString("x2")); // Convert to hexadecimal
                }
                return hashStringBuilder.ToString();
            }
        }


        public async Task<ActionResult> EbuzzPaymentSuccess(string txtId = null)
        {
            var key = "LON4M5HEY"; // Your API Key
            var salt = "WANNC3KTX"; // Your API Keysalt

            //var key = "ME14ZU401V"; // Your API Key
            //var salt = "XJ500ZMY3F"; // Your API Keysalt
            TransactionResponse paymentResponse = new TransactionResponse();

            string hash = GenerateHash(key, txtId ?? "", salt); // Generate hash

            // API Request to Easebuzz
            using (var client = new HttpClient())
            {
                var request = new HttpRequestMessage
                {
                    Method = System.Net.Http.HttpMethod.Post,
                    //RequestUri = new Uri("https://testdashboard.easebuzz.in/transaction/v2.1/retrieve"),
                    RequestUri = new Uri("https://dashboard.easebuzz.in/transaction/v2.1/retrieve"),
                    Headers =
            {
                { "Accept", "application/json" }
            },
                    Content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                { "txnid", txtId ?? string.Empty },  // Ensure non-null value
                { "key", key },
                { "hash", hash }
            })
                };

                using (var response = await client.SendAsync(request))
                {
                    response.EnsureSuccessStatusCode();
                    string apiResponse = await response.Content.ReadAsStringAsync();

                    paymentResponse = JsonConvert.DeserializeObject<TransactionResponse>(apiResponse);

                    // Optionally, you can pass the response to the view
                    ViewBag.ApiResponse = apiResponse;
                }
            }

            return View(paymentResponse);
        }

        [HttpPost]
        public IActionResult GetPayInHistory([FromBody] PayInHistoryRequest request)
        {
            if (string.IsNullOrEmpty(request.Phone))
                return BadRequest(new { success = false, message = "Phone number is required" });

            if (request.StartDate == null || request.EndDate == null)
                return BadRequest(new { success = false, message = "Start and End dates are required" });

            var startDate = request.StartDate.Date;
            var endDate = request.EndDate.Date;

            
    var transactions = _context.payManPayIns
        .Where(t =>
            t.UserPhone == request.Phone &&
            EF.Functions.DateDiffDay(startDate, t.Created) >= 0 &&
            EF.Functions.DateDiffDay(t.Created, endDate) >= 0)
        .OrderByDescending(t => t.Created)
                .Select(t => new
                {
                    t.Amount,
                    t.EasePayId,
                    t.CardNumber,
                    t.UserPhone,
                    t.Email,
                    t.PayInCommission,
                    CreatedDate = t.Created.HasValue ? t.Created.Value.ToString("yyyy-MM-ddTHH:mm:ssZ") : "NA",
                    t.Status,
                    t.Result
                })
                .ToList();

            return Ok(new { success = true, data = transactions });
        }


        [HttpPost]
        public IActionResult GetPayOutHistory([FromBody] PayOutHistoryRequest request)
        {
            if (string.IsNullOrEmpty(request.Phone))
                return BadRequest(new { success = false, message = "Phone number is required" });

            if (request.StartDate == null || request.EndDate == null)
                return BadRequest(new { success = false, message = "Start and End dates are required" });

            var startDate = request.StartDate.Date;
            var endDate = request.EndDate.Date;

            var transactions = _context.payManPayOuts
                .Where(t =>
                    t.UserPhone == request.Phone &&
            EF.Functions.DateDiffDay(startDate, t.DateTime) >= 0 &&
            EF.Functions.DateDiffDay(t.DateTime, endDate) >= 0).OrderByDescending(t => t.DateTime)
                .Select(t => new
                {
                    t.Amount,
                    t.RefId,
                    t.AccountNo,
                    t.UserPhone,
                    t.Email,
                    t.AccountHolderName,
                    t.IfscCode,
                    t.PayoutCommission,
                    CreatedDate = t.DateTime.HasValue ? t.DateTime.Value.ToString("yyyy-MM-ddTHH:mm:ssZ") : "NA",
                    t.Status,
                    t.Result,
                    t.PayOutType
                })
                .ToList();

            return Ok(new { success = true, data = transactions });
        }

        [HttpGet]
        public async Task<IActionResult> GetPassbook(string phone, string? startDate, string? endDate)
        {
            // 🔸 Fake user lookup by phone
            var user = await GetUserByPhone(phone);
            if (user == null)
            {
                return NotFound("User not found");
            }

            // 🔸 Fake transaction list (replace with DB query)
            var allTransactions = await GetTransactionsForPhone(phone);

            // 🔸 Optional filtering by date range
            DateTime? start = string.IsNullOrWhiteSpace(startDate) ? null : DateTime.Parse(startDate).Date;
            DateTime? end = string.IsNullOrWhiteSpace(endDate) ? null : DateTime.Parse(endDate).Date;

            var filtered = allTransactions
                .Where(t => (!start.HasValue || t.DateTime?.Date >= start.Value) &&
                            (!end.HasValue || t.DateTime?.Date <= end.Value))
                .OrderByDescending(t => t.DateTime)
                .ToList();


            // 🔸 Totals
            decimal totalPaid = (decimal)filtered.Where(t => !t.IsCredit).Sum(t => t.Amount);
            decimal totalReceived = (decimal)filtered.Where(t => t.IsCredit).Sum(t => t.Amount);
            int paidCount = filtered.Count(t => !t.IsCredit);
            int receivedCount = filtered.Count(t => t.IsCredit);

            return Ok(new
            {
                user,
                transactions = filtered,
                totalPaid,
                totalReceived,
                totalPaidCount = paidCount,
                totalReceivedCount = receivedCount
            });
        }

        private async Task<PassBookUserModel> GetUserByPhone(string phone)
        {

            var userDetails = await _context.payManUsers
                                            .FirstOrDefaultAsync(t => t.Phone == phone);
            // Replace with DB logic
            var users = new List<PassBookUserModel>
        {
            new PassBookUserModel { Name = userDetails.FirstName, Phone = userDetails.Phone, Email = userDetails.Email }
        };
            return users.FirstOrDefault(u => u.Phone == phone);
        }

        private async Task<List<PayManPassBook>> GetTransactionsForPhone(string phone)
        {
            var payinTransections = _context.payManPayIns
     .Where(t => t.UserPhone == phone && t.Status == true)
     .ToList();

            var payOutTransections = _context.payManPayOuts
                .Where(t => t.UserPhone == phone && t.Status == true)
                .ToList();

            var histories = _context.payManHistories
                .Where(t => t.UserPhone == phone && t.Status == true)
                .ToList();

            var payOutTransections1 = _context.payManPayOuts
            .Where(t => t.UserPhone == phone)
            .ToList();

            var payinlist = histories.Select(t =>
            {
                var isCredit = t.Mode == "PayIn" || t.Mode == "Refund";
                var payIn = payinTransections.FirstOrDefault(p => p.EasePayId == t.TxnId);
                var payOut = t.Mode == "CC Bill" ? payOutTransections.FirstOrDefault(p => p.PayOutId == t.TxnId) : payOutTransections.FirstOrDefault(p => p.RefId == t.TxnId); 

                string status;
                if (t.Mode == "PayIn")
                {
                    status = payIn?.Result ?? "";
                }
                else
                {
                    if (t.TxnId == "00")
                    {
                        // Adjust this logic if payinid is an actual property
                        var ndbjs = payOutTransections1.FirstOrDefault(p => p.Id == t.PayInId);
                        status = ndbjs?.Result ?? "";
                    }
                    else
                    {
                        status = payOut?.Result ?? "";
                    }
                }

                return new PayManPassBook
                {
                    DateTime = t.Created,
                    Amount = t.Amount,
                    Details = t.Mode == "PayIn" ? "PAYMAN" : payOut?.AccountHolderName ?? "",
                    UpiRef = t.TxnId,
                    AccountName = t.Mode == "PayIn" ? payIn?.BankName ?? "" : payOut?.AccountNo ?? "",
                    Tag = t.Mode,
                    IsCredit = isCredit,
                    AvailableBalance = t.AvlBalance,
                    Comm = t.Mode == "PayIn" ? payIn?.PayInCommission ?? 0 : payOut?.PayoutCommission ?? 0,
                    Status = status
                };
            }).ToList();

            return payinlist;
        }


        public async Task<string> GetUserWalletAmount(string phone)
        {
            var userDetails = await _context.payManUsers
                                            .FirstOrDefaultAsync(t => t.Phone == phone);
            if (userDetails == null)
                return "User not found";

            var payIns = await _context.payManPayIns.Where(t => t.UserPhone == phone && t.Status == true).ToListAsync();
            var accountVerifications = await _context.payManBeneficiaryAccounts.Where(t => t.UserPhone == phone && t.VerficationFlag == "Y").ToListAsync();
            var payOuts = await _context.payManPayOuts.Where(t => t.UserPhone == phone && t.Status == true).ToListAsync();

            decimal totalPayIn = payIns.Sum(t => t.Amount ?? 0);
            decimal payInCommission = payIns.Sum(t => t.PayInCommission ?? 0);
            decimal accountCommission = accountVerifications.Sum(t => t.VerificationComm ?? 0);
            decimal payOutCommission = payOuts.Sum(t => t.PayoutCommission ?? 0);
            decimal totalPayOut = payOuts.Sum(t => t.Amount ?? 0);

            decimal totalDeductions = payInCommission + accountCommission + payOutCommission + totalPayOut;
            decimal walletAmount = totalPayIn - totalDeductions;

            return walletAmount.ToString("0.00");
        }


        [HttpGet]
        public async Task<IActionResult> GetUserHistory(string phone)
        {
            if (string.IsNullOrEmpty(phone))
                return BadRequest(new { success = false, message = "Phone number is required" });

            // Get user balance (replace with your real logic)
            var availableAmount = await GetUserWalletAmount(phone); // You must implement this method

            // Fetch PayIn and PayOut transactions
            var payIns = await _context.payManPayIns
                .Where(t => t.UserPhone == phone)
                .OrderByDescending(t => t.Created)
                .Take(20)
                .Select(t => new
                {
                    Amount = t.Amount,
                    Date = t.Created.HasValue ? t.Created.Value.ToString("yyyy-MM-ddTHH:mm:ssZ") : "NA",
                    Ref = t.EasePayId,
                    Type = t.Gateway
                })
                .ToListAsync();

            var payOuts = await _context.payManPayOuts
                .Where(t => t.UserPhone == phone)
                .OrderByDescending(t => t.DateTime)
                .Take(20)
                .Select(t => new
                {
                    Amount = t.Amount,
                    Date = t.DateTime.HasValue ? t.DateTime.Value.ToString("yyyy-MM-ddTHH:mm:ssZ") : "NA",
                    Ref = t.RefId,
                    Type = t.PayOutType
                })
                .ToListAsync();

            return Ok(new
            {
                success = true,
                availableBalance = availableAmount,
                payInHistory = payIns,
                payOutHistory = payOuts
            });
        }

        [HttpGet]
        public IActionResult GetInvoiceDetails([FromQuery] string txn)
        {
            if (string.IsNullOrWhiteSpace(txn) || txn != "TXN0987654321")
            {
                return NotFound(new { Message = "Invoice not found" });
            }

            var invoice = new
            {
                InvoiceNo = "CC/INV/2025/001",
                Date = "08-Aug-2025",
                TransactionId = txn,
                From = new
                {
                    Name = "XYZ Payment Solutions Pvt. Ltd.",
                    Address = "123, MG Road, Bengaluru - 560001",
                    GSTIN = "29ABCDE1234F1Z5"
                },
                To = new
                {
                    Name = "Mr. Ajay Kumar",
                    Address = "Vavilapally, Karimnagar, Telangana – 505001",
                    GSTIN = "[Enter GSTIN]"
                },
                LineItems = new[] {
                new { SNo = 1, Service = "Credit Card Bill Payment Fee", HsnSac = "997158", Qty = 1, UnitPrice = 300.00m, Amount = 300.00m }
            },
                CGST = 27.00m,
                SGST = 27.00m,
                Total = 354.00m
            };

            return Ok(invoice);
        }


        [HttpGet]
        public IActionResult ViewInvoice([FromQuery] string txn)
        {
            if (string.IsNullOrWhiteSpace(txn) || txn != "TXN0987654321")
                return Content("Invoice not found");

            // In real app, fetch from DB
            var invoice = new
            {
                InvoiceNo = "CC/INV/2025/001",
                Date = "08-Aug-2025",
                TransactionId = txn,
                Amount = 354.00m
            };

            return View(invoice);
        }

    }
}
