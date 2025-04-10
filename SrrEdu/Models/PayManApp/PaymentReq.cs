namespace SrrEdu.Models.PayManApp
{
    public class PaymentReq
    {
        public string Key { get; set; }           // Merchant Key
        public string TransactionId { get; set; } // Unique Transaction ID
        public string Amount { get; set; }        // Payment Amount
        public string ProductInfo { get; set; }   // Product Description
        public string Phone { get; set; }         // User's Phone Number
        public string FirstName { get; set; }     // User's First Name
        public string Email { get; set; }         // User's Email
        public string Udf1 { get; set; } = "";    // Optional User Defined Field 1
        public string Udf2 { get; set; } = "";    // Optional User Defined Field 2
        public string Udf3 { get; set; } = "";
        public string Udf4 { get; set; } = "";
        public string Udf5 { get; set; } = "";
        public string Udf6 { get; set; } = "";
        public string Udf7 { get; set; } = "";
        public string Udf8 { get; set; } = "";
        public string Udf9 { get; set; } = "";
        public string Udf10 { get; set; } = "";
        public string Hash { get; set; }
    }
}
