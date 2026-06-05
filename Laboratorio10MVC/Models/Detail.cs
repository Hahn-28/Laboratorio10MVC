namespace Laboratorio10MVC.Models
{
    public class Detail
    {
        public int DetailID { get; set; }
        public int Amount { get; set; }
        public decimal Price { get; set; }
        public decimal SubTotal { get; set; }

        public Product Product { get; set; }
        public int ProductID { get; set; }
        public Invoice Invoice { get; set; }
        public int InvoiceID { get; set; }
    }
}
