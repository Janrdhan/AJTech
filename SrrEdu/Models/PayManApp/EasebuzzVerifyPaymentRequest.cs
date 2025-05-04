namespace SrrEdu.Models.PayManApp
{
    public class EasebuzzVerifyPaymentRequest
    {
        public string Txnid { get; set; }
        public string Phone { get; set; }
        public string CardNumber { get; set; }
        public decimal Amount { get; set; }
        public string Gateway { get; set; }
    }
}
