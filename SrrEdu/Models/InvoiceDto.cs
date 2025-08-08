using SrrEdu.Models.PayManApp;

namespace SrrEdu.Models
{
    public class InvoiceDto
    {
        public string InvoiceNo { get; set; }
        public string Date { get; set; }
        public string TransactionId { get; set; }
        public decimal SubTotal { get; set; }
        public decimal CGST { get; set; }
        public decimal SGST { get; set; }
        public decimal Total { get; set; }
        public List<LineItemDto> LineItems { get; set; }
    }
}
