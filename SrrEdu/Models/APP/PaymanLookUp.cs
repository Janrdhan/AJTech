namespace SrrEdu.Models.APP
{
    public class PaymanLookUp
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public bool? PayInEnable { get; set; }
        public bool? PayOutEnable { get; set; }
        public bool? CCBillEnable { get; set; }
        public decimal? UserAvlBalance { get; set; }
        public decimal? PayoutBalance { get; set; }
        public decimal? BillAvenueBalance { get; set; }
        public decimal? InstantPayBalance { get; set; }

    }
}
