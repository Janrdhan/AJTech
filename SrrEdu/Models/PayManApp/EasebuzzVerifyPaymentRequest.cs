namespace SrrEdu.Models.PayManApp
{
    public class EasebuzzVerifyPaymentRequest
    {
        public string Txnid { get; set; }
        public string Phone { get; set; }
        public string CardNumber { get; set; }
        public string Amount { get; set; }
        public string Gateway { get; set; }

        public string? CreditCardNum { get; set; }
        public string? CreditCardHolderName { get; set; }
        public string? CardholderMobileNo { get; set; }
    }
}
