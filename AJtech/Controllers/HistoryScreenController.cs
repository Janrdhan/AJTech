using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SrrEdu.Data;
using SrrEdu.Models;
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
            var transactions = _context.payManHistories.Where(t => t.UserPhone == phone).OrderByDescending(t=>t.Created).ToList();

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
        public async Task<IActionResult> GetTransactionDetails(string txnId, string mode)
        {
            if (string.IsNullOrEmpty(txnId) || string.IsNullOrEmpty(mode))
                return BadRequest(new { message = "TxnId and Mode are required" });

            object transaction = null;

            if (mode == "PayIn")
            {
                var payIn = await _context.payManPayIns.FirstOrDefaultAsync(t => t.EasePayId == txnId);
                if (payIn == null) return NotFound(new { message = "Transaction not found" });

                transaction = new TransactionResponseApp
                {
                    Id = payIn.Id,
                    TransactionId = payIn.TxnId,
                    Amount = payIn.Amount,
                    Account = payIn.EaseCardNum,
                    UTR = payIn.EaseCardNum, // Replace with actual UTR if different
                    ReceiverName = "John Doe", // Replace with actual receiver if needed
                    Phone = payIn.UserPhone,
                    VPA = payIn.Email,
                    Date = payIn.Created,
                    Type = mode,
                    Status = "Success"
                };
            }
            else if (mode == "PayOut" || mode == "CC Bill")
            {
                var payOut = await _context.payManPayOuts.FirstOrDefaultAsync(t => t.PayOutId == txnId || t.RefId == txnId);
                if (payOut == null) return NotFound(new { message = "Transaction not found" });

                transaction = new TransactionResponseApp
                {
                    Id = payOut.Id,
                    TransactionId = payOut.RefId,
                    Amount = payOut.Amount,
                    Account = payOut.AccountNo,
                    UTR = payOut.RefId,
                    ReceiverName = payOut.AccountHolderName,
                    Phone = payOut.UserPhone,
                    VPA = payOut.Email,
                    Date = payOut.DateTime,
                    Type = mode,
                    Status = "Success"
                };
            }
            else
            {
                return BadRequest(new { message = "Unsupported transaction mode" });
            }

            return Ok(transaction);
        }

    }
}
