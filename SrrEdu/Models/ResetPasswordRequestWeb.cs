namespace SrrEdu.Models
{
    public class ResetPasswordRequestWeb
    {
        public string Mobile { get; set; }
        public string Otp { get; set; }
        public string NewPassword { get; set; }
    }
}
