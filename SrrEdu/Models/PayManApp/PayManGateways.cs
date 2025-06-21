namespace SrrEdu.Models.PayManApp
{
    public class PayManGateways
    {
        public Guid Id { get; set; }
        public string? GatewayName { get; set; }
        public decimal? PayInComm {  get; set; }
        public decimal? PayOutComm { get;  set; }
        public decimal? PaymanComm { get; set; }
        public DateTime? Created { get; set; }  
        public bool? Easebuzz1 { get; set; }
        public bool? Easebuzz2 { get; set; }
        public bool? RazorPay { get; set; }
    }
}
