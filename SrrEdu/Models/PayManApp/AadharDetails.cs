namespace SrrEdu.Models.PayManApp
{
    public class AadharDetails
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string? Phone { get; set; }
        public string? AadharNo { get; set; }
        public string? AadharRefId { get; set; }
        public string? Otp { get; set; }
        public string? Name { get; set; }
        public string? Address { get; set; }
        public bool? Status { get; set; }
        public DateTime? Created { get; set; }
    }
    public class SignedDocument
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public byte[] DocumentData { get; set; }
        public string SigningDetails { get; set; }
    }

}
