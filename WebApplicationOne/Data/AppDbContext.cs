using Microsoft.EntityFrameworkCore;
using WebApplicationOne.Models;

namespace WebApplicationOne.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<CustomerModel> Customers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<CustomerModel>()
                .Property(customer => customer.Password)
                .HasMaxLength(256);
        }
    }
}
