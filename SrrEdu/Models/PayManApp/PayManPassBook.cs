namespace SrrEdu.Models.PayManApp
{
    public class PayManPassBook
    {
        public DateTime? DateTime { get; set; }
        public string? Details { get; set; }
        public string? UpiRef { get; set; }
        public string? Tag { get; set; }
        public string? AccountName { get; set; }
        public decimal? Amount { get; set; }
        public bool IsCredit { get; set; }
        public decimal? AvailableBalance { get; set; }
        public decimal? Comm {  get; set; }
        public string? Status { get; set; }
    }
}
