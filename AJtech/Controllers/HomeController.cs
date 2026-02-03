using Microsoft.AspNetCore.DataProtection.KeyManagement;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Org.BouncyCastle.Asn1.X509;
using Razorpay.Api;
using SrrEdu.Data;
using SrrEdu.Models;
using SrrEdu.Models.PayManApp;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Globalization;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using static Org.BouncyCastle.Math.EC.ECCurve;

namespace SrrEdu.Controllers
{
    public class HomeController : Controller
    {
        private readonly PayManDbContext _context;
        private readonly ILogger<HomeController> _logger;
        private readonly IConfiguration _configuration;
        private string MerchantKey = "LON4M5HEY"; // Replace with actual key
        private string SaltKey = "WANNC3KTX"; // Replace with actual salt
        private string EasebuzzApiUrl = "https://testpay.easebuzz.in/payment/initiateLink"; // Use production URL for live payments

        public HomeController(ILogger<HomeController> logger, PayManDbContext context, IConfiguration configuration)
        {
            _logger = logger;
            _configuration = configuration;
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult GetAI(string courseName, string amount = null)
        {
            // Default course name
            ViewBag.CourseName = courseName ?? "Generative AI & Machine Learning Engineer";

            // Convert amount to decimal
            decimal courseFee = 0;
            if (!string.IsNullOrEmpty(amount))
            {
                decimal.TryParse(amount, out courseFee);
            }

            // Apply 10% discount
            decimal discount = (courseFee * 10) / 100;
            decimal discountedAmount = courseFee - discount;

            //// Apply GST 18%
            //decimal gst = (discountedAmount * 18) / 100;

            // Final amount
            decimal finalAmount = discountedAmount; //+ gst;

            // Pass to View
            ViewBag.CourseFee = courseFee;
            ViewBag.Discount = discount;
            ViewBag.DiscountedAmount = discountedAmount;
            //ViewBag.GST = gst;
            ViewBag.FinalAmount = finalAmount;

            return View();
        }


        public IActionResult Privacy()
        {
            return View();
        }
        public IActionResult python()
        {
            return View();
        }

        public IActionResult devops()
        {
            return View();
        }

        public IActionResult clanguage()
        {
            return View();
        }
        public IActionResult contact()
        {
            return View();
        }
        public IActionResult privacy1()
        {
            return View();

        }
        public IActionResult termsandconditions()
        {
            string salt = "XXXXXX";
            string Key = "XXXXXX";
            string env = "test";    // test for testing env and prod for production use wisely
           // Easebuzz t = new Easebuzz(salt, Key, env);


            return View();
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


        [HttpPost]
        public async Task<JsonResult> IntiatePayment(int amount, string cardnumber, string selectedgateway=null)
        {
            var key = "rzp_test_lGsdswJA3Wc7jY";
            var secrate = "a8NHWgCI8mvxEyOa1Y9vq7p8";
            RazorpayClient razorpayClient = new RazorpayClient(key, secrate);
            Dictionary<string, object> data = new Dictionary<string, object>();
            data.Add("amount", Convert.ToDecimal(amount) * 100);
            data.Add("currency", "INR");
            Order order = razorpayClient.Order.Create(data);
            ViewBag.orderId = order["id"].ToString();
            return Json(new { Success = true, OrderId = ViewBag.orderId });
        }
        [HttpGet]
        public async Task<JsonResult> ConfirmPayment(string razorpay_payment_id, string razorpay_order_id, string razorpay_signature, string amount, string enterCustomerNumber, string selectedgateway)
        {
            Dictionary<string, string> attributes = new Dictionary<string, string>();
            attributes.Add("razorpay_payment_id", razorpay_payment_id);
            attributes.Add("razorpay_order_id", razorpay_order_id);
            attributes.Add("razorpay_signature", razorpay_signature);
            //return Ok();
            try
            {
                var key = "rzp_test_lGsdswJA3Wc7jY";
                var secrate = "a8NHWgCI8mvxEyOa1Y9vq7p8";
                RazorpayClient _razorpayClient = new RazorpayClient(key, secrate);

                Utils.verifyPaymentSignature(attributes);
                var order = _razorpayClient.Order.Fetch(razorpay_order_id);
                var payment = _razorpayClient.Payment.Fetch(razorpay_payment_id);
                var razorPayCard = _razorpayClient.Card.FetchCardDetails(razorpay_payment_id);
                var dhsds = payment["status"];
                var dsjf = razorPayCard["issuer"];
                var hdsj = razorPayCard["network"];
                var hcc = razorPayCard["sub_type"] == null ? null: razorPayCard["sub_type"].Value;
                dhsds = dhsds.ToString();
                dsjf = dsjf.ToString();
                hdsj = hdsj.ToString();


                return Json(new { Success = true, paymentid = razorpay_payment_id, orderdd = razorpay_order_id, paymentstatus = dhsds, issuerbank = dsjf, issuecard= hdsj, selectedgat= selectedgateway, aamount= amount, eenterCustomerNumber= enterCustomerNumber ,cardtype = hcc });
            }
            catch (Exception ex)
            {
                //  TempData["PaymentSucess"] = "You have " + amount + " failed transection.";
                return Json(new { Success = false, Paymentid = razorpay_payment_id });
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

        public async Task<ActionResult> EbuzzPaymentSuccess(string txtId = null, string card = null, string name = null, string phonecord = null)
        {
            //var key = "LON4M5HEY"; // Your API Key
            //var salt = "WANNC3KTX"; // Your API Keysalt
            var gateWayDetails = await _context.payManGateways.FirstOrDefaultAsync();

            var clientKey = gateWayDetails.Easebuzz1 == true
               ? _configuration["Easebuzz1:Key"]
               : _configuration["Easebuzz2:Key"];

            var clientSalt = gateWayDetails.Easebuzz1 == true
                ? _configuration["Easebuzz1:Salt"]
                : _configuration["Easebuzz2:Salt"];

            var key = clientKey;// Your API Key
            var salt = clientSalt; // Your API Keysalt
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
                    paymentResponse.CardholderCrditCardNumber = card;
                    paymentResponse.CardholderName = name;
                    paymentResponse.phonecord = phonecord;
                }
            }
            if (paymentResponse.Msg[0].Email == "info@srredu.in")
            {
               return RedirectToAction("srreduStatus", "Home");
            }

            return View(paymentResponse);
        }

        public IActionResult srreduStatus()
        {
            return View();
        }

        public async Task<ActionResult> EbuzzPaymentSuccess1(string txtId = null)
        {
            //var key = "LON4M5HEY"; // Your API Key
            //var salt = "WANNC3KTX"; // Your API Keysalt

            var key = "M4Y8EY4HCZ"; // Your API Key
            var salt = "YMEII8OA63"; // Your API Keysalt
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


        public async Task<ActionResult> EbuzzPaymentFailure(string txtId=null)
        {
            //var key = "LON4M5HEY"; // Your API Key
            //var salt = "WANNC3KTX"; // Your API Keysalt

            var gateWayDetails = await _context.payManGateways.FirstOrDefaultAsync();

            var clientKey = gateWayDetails.Easebuzz1 == true
               ? _configuration["Easebuzz1:Key"]
               : _configuration["Easebuzz2:Key"];

            var clientSalt = gateWayDetails.Easebuzz1 == true
                ? _configuration["Easebuzz1:Salt"]
                : _configuration["Easebuzz2:Salt"];

            var key = clientKey;// Your API Key
            var salt = clientSalt; // Your API Keysalt
            TransactionResponse paymentResponse = new TransactionResponse();

            string hash = GenerateHash(key, txtId ?? "", salt); // Generate hash

            // API Request to Easebuzz
            using (var client = new HttpClient())
            {
                var request = new HttpRequestMessage
                {
                    Method = System.Net.Http.HttpMethod.Post,
                    // RequestUri = new Uri("https://testdashboard.easebuzz.in/transaction/v2.1/retrieve"),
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

        public async Task<ActionResult> EbuzzPaymentFailure1(string txtId = null)
        {
            //var key = "LON4M5HEY"; // Your API Key
            //var salt = "WANNC3KTX"; // Your API Keysalt

            var key = "M4Y8EY4HCZ"; // Your API Key
            var salt = "YMEII8OA63"; // Your API Keysalt
            TransactionResponse paymentResponse = new TransactionResponse();

            string hash = GenerateHash(key, txtId ?? "", salt); // Generate hash

            // API Request to Easebuzz
            using (var client = new HttpClient())
            {
                var request = new HttpRequestMessage
                {
                    Method = System.Net.Http.HttpMethod.Post,
                    // RequestUri = new Uri("https://testdashboard.easebuzz.in/transaction/v2.1/retrieve"),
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

        public async Task<IActionResult> About()
        {
            return View();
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
            { "furl", $"https://srredu.in/Home/EbuzzPaymentFailure?txtId={requestModel.TxnId}" },
            { "surl", $"https://srredu.in/Home/EbuzzPaymentSuccess?txtId={requestModel.TxnId}&card={requestModel.CritCardNum}&name={requestModel.FirstName}&phonecord={requestModel.Phone}" },
            { "phone", requestModel.Phone },
            { "firstname", requestModel.FirstName },
            { "email", requestModel.Email },
            { "udf1", requestModel.Udf1 ?? "" },
            { "udf2", requestModel.Udf2 ?? "" },
            { "udf3", requestModel.Udf3 ?? "" },
            { "udf4", requestModel.Udf4 ?? "" },
            { "udf5", requestModel.Udf5 ?? "" },
            { "udf6", requestModel.Udf6 ?? "" },
            { "udf7", requestModel.Udf7 ?? "" },
            { "udf8", requestModel.Udf8 ?? "" },
            { "udf9", requestModel.Udf9 ?? "" },
            { "udf10", requestModel.Udf10 ?? "" },
            { "hash", requestModel.Hash }
        };

                var request = new HttpRequestMessage
                {
                    Method = System.Net.Http.HttpMethod.Post,
                    RequestUri = new Uri("https://pay.easebuzz.in/payment/initiateLink"),
                    Headers = { { "Accept", "application/json" } },
                    Content = new FormUrlEncodedContent(parameters)
                };

                try
                {
                    using (var response = await client.SendAsync(request))
                    {
                        var responseBody = await response.Content.ReadAsStringAsync();

                        if (!response.IsSuccessStatusCode)
                        {
                            // Log error if needed
                            return null;
                        }

                        var jsonResponse = JsonConvert.DeserializeObject<dynamic>(responseBody);

                        if (jsonResponse != null && jsonResponse.status?.ToString() == "1")
                        {
                            return jsonResponse.data?.ToString();
                        }

                        return null;
                    }
                }
                catch (Exception ex)
                {
                    // Optional: log exception details
                    return null;
                }
            }
        }


        public async Task<string> SendPaymentRequest1(PaymentRequestModel requestModel)
        {
            using (var client = new HttpClient())
            {
                var parameters = new Dictionary<string, string>
        {
            { "key", requestModel.Key },
            { "txnid", requestModel.TxnId },
            { "amount", requestModel.Amount },
            { "productinfo", requestModel.ProductInfo },
            { "furl", $"https://srredu.in/Home/EbuzzPaymentFailure1?txtId={requestModel.TxnId}" },
            { "surl", $"https://srredu.in/Home/EbuzzPaymentSuccess1?txtId={requestModel.TxnId}" },
            { "phone", requestModel.Phone },
            { "firstname", requestModel.FirstName },
            { "email", requestModel.Email },
            { "udf1", requestModel.Udf1 ?? "" },
            { "udf2", requestModel.Udf2 ?? "" },
            { "udf3", requestModel.Udf3 ?? "" },
            { "udf4", requestModel.Udf4 ?? "" },
            { "udf5", requestModel.Udf5 ?? "" },
            { "udf6", requestModel.Udf6 ?? "" },
            { "udf7", requestModel.Udf7 ?? "" },
            { "udf8", requestModel.Udf8 ?? "" },
            { "udf9", requestModel.Udf9 ?? "" },
            { "udf10", requestModel.Udf10 ?? "" },
            { "hash", requestModel.Hash }
        };

                var request = new HttpRequestMessage
                {
                    Method = System.Net.Http.HttpMethod.Post,
                    RequestUri = new Uri("https://pay.easebuzz.in/payment/initiateLink"),
                    Headers = { { "Accept", "application/json" } },
                    Content = new FormUrlEncodedContent(parameters)
                };

                try
                {
                    using (var response = await client.SendAsync(request))
                    {
                        var responseBody = await response.Content.ReadAsStringAsync();

                        if (!response.IsSuccessStatusCode)
                        {
                            // Log error if needed
                            return null;
                        }

                        var jsonResponse = JsonConvert.DeserializeObject<dynamic>(responseBody);

                        if (jsonResponse != null && jsonResponse.status?.ToString() == "1")
                        {
                            return jsonResponse.data?.ToString();
                        }

                        return null;
                    }
                }
                catch (Exception ex)
                {
                    // Optional: log exception details
                    return null;
                }
            }
        }

        public IActionResult Refound()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }




        private string GenerateHash(EbuzzPaymentRequestModel data)
        {
            string hashString = $"{MerchantKey}|{data.TxnId}|{data.Amount}|{data.ProductInfo}|{data.Name}|{data.Email}|{SaltKey}";
            using (SHA512 sha512 = SHA512.Create())
            {
                byte[] hashBytes = sha512.ComputeHash(Encoding.UTF8.GetBytes(hashString));
                return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
            }
        }

        private string GetPaymentUrl(string env)
        {
            return env == "prod" ? "https://pay.easebuzz.in/" : "https://testpay.easebuzz.in/";
        }


        [HttpPost]
        public async Task<JsonResult> EbuzzIntiatePayment(int amount, string cardnumber, string selectedgateway = null, string phone=null, string cardHolderName = null, string cardHolderNumber = null, string critCardNumber = null)
        {

            //var userDetails = await _context.payManUsers
            //    .Where(t => t.Phone == phone)
            //    .FirstOrDefaultAsync();

            //if (userDetails == null)
            //{
            //    return Json(new { Success = false, Message = "Payment initiation failed" });
            //}

            var gateWayDetails = await _context.payManGateways.FirstOrDefaultAsync();

            if (gateWayDetails == null)
            {
                return Json(new { Success = false, Message = "Payment initiation failed" });
            }


            var clientKey = gateWayDetails.Easebuzz1 == true
                ? _configuration["Easebuzz1:Key"]
                : _configuration["Easebuzz2:Key"];

            var clientSalt = gateWayDetails.Easebuzz1 == true
                ? _configuration["Easebuzz1:Salt"]
                : _configuration["Easebuzz2:Salt"];


            var trnsOrderId = "SRREDU" + DateTime.Now.ToString("yyyyMMddHHmmss");
            var paymentRequest = new PaymentRequestModel
            {
                //Key = "LON4M5HEY",
                Key = clientKey,
                TxnId = trnsOrderId,
                Amount = amount.ToString(),
                ProductInfo = "SRR EDU",
                FirstName = cardHolderName.Trim() == null ? "Test" : cardHolderName.Trim(),
                Phone= cardHolderNumber.Trim() == null ? phone : cardHolderNumber.Trim(),
                Email = cardnumber.Trim(),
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
                //Salt = "WANNC3KTX"
                Salt = clientSalt,
                CritCardNum = critCardNumber.Trim()
            };

            paymentRequest.Hash = GenerateHash(paymentRequest);
            var paymentUrl = await SendPaymentRequest(paymentRequest);

            if (!string.IsNullOrEmpty(paymentUrl))
            {
                var fullPaymentUrl = $"https://pay.easebuzz.in/pay/{paymentUrl}";
                return Json(new { Success = true, paymenturl = fullPaymentUrl });
            }

            return Json(new { Success = false, Message = "Payment initiation failed" });
        }

        [HttpPost]
        public async Task<JsonResult> EbuzzIntiatePayment1(int amount, string cardnumber, string selectedgateway = null, string phone = null)
        {
            var trnsOrderId = "SRREDU" + DateTime.Now.ToString("yyyyMMddHHmmss");
            var paymentRequest = new PaymentRequestModel
            {
                //Key = "LON4M5HEY",
                Key = "M4Y8EY4HCZ",
                TxnId = trnsOrderId,
                Amount = amount.ToString(),
                ProductInfo = "SRR EDU",
                FirstName = selectedgateway,
                Phone = phone,
                Email = cardnumber,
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
                //Salt = "WANNC3KTX"
                Salt = "YMEII8OA63"
            };

            paymentRequest.Hash = GenerateHash(paymentRequest);
            var paymentUrl = await SendPaymentRequest1(paymentRequest);

            if (!string.IsNullOrEmpty(paymentUrl))
            {
                var fullPaymentUrl = $"https://pay.easebuzz.in/pay/{paymentUrl}";
                return Json(new { Success = true, paymenturl = fullPaymentUrl });
            }

            return Json(new { Success = false, Message = "Payment initiation failed" });
        }


    }
}
