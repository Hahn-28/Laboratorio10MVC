namespace Laboratorio10MVC.Models
{
    public class Invoice
    {
        public int InvoiceID { get; set; }
        public DateTime Date { get; set; }
        public string InvoiceNumber { get; set; }
        public decimal Total { get; set; }
        
        // Llave foranea
        public Customer Customer { get; set; }
        public int CustomerID { get; set; }


    }
}
