namespace SrrEdu.Models.APP
{
    public class OtpLog
    {
        public Guid Id { get; set; }
        public string Phone { get; set; }
        public string Otp { get; set; }
        public DateTime ExpiryTime { get; set; }
        public bool IsUsed { get; set; }
        public DateTime Created {  get; set; }
    }
}
