namespace SrrEdu.Models.DTO
{
    public class UpdateProfileRequest
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string ProfileImageBase64 { get; set; } // REQUIRED for Flutter
    }

    public class ProfileRequestPhone
    {
        public string Phone { get; set; }
    }
}
