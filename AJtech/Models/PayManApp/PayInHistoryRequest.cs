namespace SrrEdu.Models.PayManApp
{
    public class PayInHistoryRequest
    {
        public string Phone { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }
}
