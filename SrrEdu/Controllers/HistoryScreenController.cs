using Microsoft.AspNetCore.Mvc;
using SrrEdu.Data;
using SrrEdu.Models.PayManApp;

namespace SrrEdu.Controllers
{
    public class HistoryScreenController : Controller
    {

        private readonly PayManDbContext _context;
        public HistoryScreenController(PayManDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult GetTransactions([FromQuery] string phone)
        {
            var transactions = _context.payManHistories.Where(t => t.UserPhone == phone).ToList();

            //// Dummy data, filtered by phone for simulation
            //var transactions = new List<TransactionHistory>
            //{
            //    new TransactionHistory
            //    {
            //        Id= "11111",
            //        Phone = "9999999999",
            //        Amount = 150,
            //        Type = "Mobile Recharge",
            //        Status = "Success",
            //        Date = DateTime.Now.AddDays(-1),
            //        ImageUrl = "https://via.placeholder.com/50",
            //        Mode ="PayIn"
            //    },
            //    new TransactionHistory
            //    {
            //         Id= "11112",
            //        Phone = "9999999999",
            //        Amount = 800,
            //        Type = "Bill Payment",
            //        Status = "Failed",
            //        Date = DateTime.Now.AddDays(-2),
            //        ImageUrl = "https://via.placeholder.com/50",
            //        Mode ="PayIn"
            //    },
            //    new TransactionHistory
            //    {
            //         Id="11113",
            //        Phone = "8888888888",
            //        Amount = 300,
            //        Type = "Bank Transfer",
            //        Status = "Success",
            //        Date = DateTime.Now.AddDays(-3),
            //        ImageUrl = "https://via.placeholder.com/50",
            //        Mode ="PayOut"
            //    }
            //};

            // Filter by phone
            var result = transactions;

            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetTransactionDetails(string id, string mode)
        {
            // Simulate async behavior
            await Task.Delay(100);

            // Dummy transaction object
            var transaction = new
            {
                Id = id,
                TransactionId = "TXN123456789",
                Amount = 1250.00m,
                Account = "XXXX-XXXX-1234",
                UTR = "UTR12345678",
                ReceiverName = "John Doe",
                VPA = "john@upi",
                Date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                Type = mode, // use 'PayIn', 'PayOut', etc. from query param
                Status = "Success"
            };

            return Ok(transaction);
        }

    }
}
