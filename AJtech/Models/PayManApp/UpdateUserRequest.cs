namespace SrrEdu.Models.PayManApp
{
    public class UpdateUserRequest
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string CustomerType { get; set; }
        public string Margin { get; set; }
        public bool IsActive { get; set; }
        public bool? PayIn { get; set; }
        public bool? PayOut { get; set; }
        public bool? CCBill { get; set; }
    }
}
