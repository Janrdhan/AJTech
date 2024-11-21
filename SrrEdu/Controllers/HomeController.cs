using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Razorpay.Api;
using SrrEdu.Models;
using System.Diagnostics;

namespace SrrEdu.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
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
            return View();
        }

        [HttpPost]
        public async Task<JsonResult> IntiatePayment(int amount, string cardnumber, string selectedgateway)
        {
            var key = "rzp_live_vFGMDy7p89ud40";
            var secrate = "e6GShvsrvi1PrymKNHV74esm";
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
                var key = "rzp_live_vFGMDy7p89ud40";
                var secrate = "e6GShvsrvi1PrymKNHV74esm";
                RazorpayClient _razorpayClient = new RazorpayClient(key, secrate);

                Utils.verifyPaymentSignature(attributes);
                var order = _razorpayClient.Order.Fetch(razorpay_order_id);
                var payment = _razorpayClient.Payment.Fetch(razorpay_payment_id);
                var razorPayCard = _razorpayClient.Card.FetchCardDetails(razorpay_payment_id);
                var dhsds = payment["status"];
                var dsjf = razorPayCard["issuer"];
                var hdsj = razorPayCard["network"];
                var hcc = razorPayCard["sub_type"] == null ? null: razorPayCard["sub_type"];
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

        public IActionResult About()
        {
            return View();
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
    }
}
