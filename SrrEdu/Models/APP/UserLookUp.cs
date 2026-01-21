namespace SrrEdu.Models.APP
{
    public class UserLookUp
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public bool? PayIn { get; set; }
        public bool? Payout { get; set; }
        public bool? CCbill { get; set; }
        public bool? Web { get; set; }
        public bool? IsActive { get; set; }
        public bool? PineLabsPayOut { get; set; }
        public bool? CsbPayOut { get; set; }
        public bool? BillAvenueCC { get; set; }
        public bool? InstantPayCC { get; set; }
        public decimal? Margin { get; set; }
        public decimal? MasterMargin { get; set; }
        public decimal? HdfcMargin { get; set; }
        public decimal? CorporateMargin { get; set; }
        public bool? Easebuzz1 { get; set; }
        public bool? Easebuzz2 { get; set; }
        public bool? CashfreePg { get; set; }
        public bool? RazorpayUtilityPg { get; set; }
        public bool? RazorpayEduPg { get; set; }
        public bool? VeaghaPg { get; set; }
        public bool? OtpLogIn { get; set; }
    }
}
