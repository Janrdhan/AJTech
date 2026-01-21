namespace SrrEdu.Services
{
    public class OtpService : IOtpService
    {
        public string GenerateOtp()
        {
            return new Random().Next(100000, 999999).ToString();
        }
    }
}
