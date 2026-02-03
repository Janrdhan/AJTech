namespace SrrEdu.Models.PayManApp
{
    public class ChangePinRequest
    {
        public string Phone { get; set; } = string.Empty;
        public string CurrentPin { get; set; } = string.Empty;
        public string NewPin { get; set; } = string.Empty;
    }
}
