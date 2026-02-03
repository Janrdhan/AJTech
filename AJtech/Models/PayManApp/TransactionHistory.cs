namespace SrrEdu.Models.PayManApp
{
    public class TransactionHistory
    {
        public string Id { get; set; }
        public string Phone { get; set; }
        public decimal Amount { get; set; }
        public string Type { get; set; }
        public string Status { get; set; }
        public DateTime Date { get; set; }
        public string ImageUrl { get; set; }
        public string Mode { get; set; }
    }
}
