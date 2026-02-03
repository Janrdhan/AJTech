namespace SrrEdu.Models.PayManApp
{
    public class TransactionResponseApp
    {
        public Guid Id { get; set; }
        public string TransactionId { get; set; }
        public decimal? Amount { get; set; }
        public string Account { get; set; }
        public string UTR { get; set; }
        public string ReceiverName { get; set; }
        public string Phone { get; set; }
        public string VPA { get; set; }
        public DateTime? Date { get; set; }
        public string Type { get; set; }
        public string Status { get; set; }
    }
}
