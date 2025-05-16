namespace SrrEdu.Models.PayManApp
{
    public class AadharDetailDto
    {
        public string Name { get; set; }
        public string AadharNumber { get; set; }
        public string AadharFront { get; set; }  // Base64
        public string AadharBack { get; set; }   // Base64
        public string PanNumber{ get; set; }     // Base64
    }
}
