namespace SrrEdu.Models.PayManApp
{
    public class EditUserDto
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool IsAdmin { get; set; }
        public bool AadharVerified { get; set; }
    }
}
