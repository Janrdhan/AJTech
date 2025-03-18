namespace SrrEdu.Models
{
    public class PaymentRequestModel
    {
        public string Key { get; set; }
        public string TxnId { get; set; }
        public string Amount { get; set; }
        public string ProductInfo { get; set; }
        public string FirstName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Udf1 { get; set; }
        public string Udf2 { get; set; }
        public string Udf3 { get; set; }
        public string Udf4 { get; set; }
        public string Udf5 { get; set; }
        public string Udf6 { get; set; }
        public string Udf7 { get; set; }
        public string Udf8 { get; set; }
        public string Udf9 { get; set; }
        public string Udf10 { get; set; }
        public string Salt { get; set; }
        public string Hash { get; set; } // Added missing Hash property
    }

    public class PaymentViewModel
    {
        public string Status { get; set; }
        public int Amount { get; set; }
        public string CardNumber { get; set; }
    }

    public class PaymentResponse
    {
        public bool Status { get; set; }
        public List<PaymentDetails> Msg { get; set; }
    }

    public class PaymentDetails
    {
        public string TxnId { get; set; }
        public string FirstName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Key { get; set; }
        public string Mode { get; set; }
        public string UnmappedStatus { get; set; }
        public string CardCategory { get; set; }
        public string AddedOn { get; set; }
        public string PaymentSource { get; set; }
        public string PGType { get; set; }
        public string BankRefNum { get; set; }
        public string BankCode { get; set; }
        public string Error { get; set; }
        public string ErrorMessage { get; set; }
        public string NameOnCard { get; set; }
        public string UpiVa { get; set; }
        public string CardNum { get; set; }
        public string IssuingBank { get; set; }
        public string EasepayId { get; set; }
        public decimal Amount { get; set; }
        public decimal NetAmountDebit { get; set; }
        public decimal CashBackPercentage { get; set; }
        public decimal DeductionPercentage { get; set; }
        public string MerchantLogo { get; set; }
        public string Surl { get; set; }
        public string Furl { get; set; }
        public string ProductInfo { get; set; }
        public string Udf10 { get; set; }
        public string Udf9 { get; set; }
        public string Udf8 { get; set; }
        public string Udf7 { get; set; }
        public string Udf6 { get; set; }
        public string Udf5 { get; set; }
        public string Udf4 { get; set; }
        public string Udf3 { get; set; }
        public string Udf2 { get; set; }
        public string Udf1 { get; set; }
        public string CardType { get; set; }
        public string Hash { get; set; }
        public string Status { get; set; }
        public string BankName { get; set; }
        public string AuthCode { get; set; }
        public string AuthRefNum { get; set; }
    }

}
