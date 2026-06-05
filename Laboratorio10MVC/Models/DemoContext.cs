using Microsoft.EntityFrameworkCore;

namespace Laboratorio10MVC.Models
{
    
    public class DemoContext : DbContext
    {

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=LAPTOP-03TNJH2D\\MSSQLSERVER2017 ;Database=Lab10DB; " +
                "Integrated Security=True;Trust Server Certificate=True ");
        }
        public DemoContext(DbContextOptions<DemoContext> options) : base(options)
        {
        }
        public DbSet<Product> Products { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<Detail> Details { get; set; }


    }
}
