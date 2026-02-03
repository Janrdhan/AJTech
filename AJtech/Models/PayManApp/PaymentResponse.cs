namespace SrrEdu.Models.PayManApp
{
    public class PaymentResponse
    {
        public string Firstname { get; set; }
        public string Error { get; set; }
        public string Txnid { get; set; }
        public double NetAmount { get; set; }
        public string NameOnCard { get; set; }
        public string Status { get; set; }
    }

    public class PaymentResponseRoot
    {
        public string Result { get; set; }
        public PaymentResponse Payment_Response { get; set; }
    }
}
