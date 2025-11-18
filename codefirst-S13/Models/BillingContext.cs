using Microsoft.EntityFrameworkCore;

namespace codefirst_S13.Models
{
    public class BillingContext : DbContext
    {
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<Detail> Details { get; set; }

        public BillingContext(DbContextOptions<BillingContext> options)
            : base(options)
        {
        }
    }
}
