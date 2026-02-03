namespace SrrEdu.Models.PayManApp
{
    public class LineItemDto
    {
        public int SNo { get; set; }
        public string Service { get; set; }
        public string HsnSac { get; set; }
        public int Qty { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Amount { get; set; }
    }
}
