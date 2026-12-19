using Assignment.Areas.Identity.Data;
using Assignment.Models;
using AuthSystem.Areas.Identity.Pages.Account.Manage;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Assignment.Data
{
    public class ApplicationDbContext: IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<ProductOrder>()
                .HasOne(p => p.Product)
                .WithMany(b => b.ProductOrders)
                .HasForeignKey(p => p.ProductID)
                .OnDelete(DeleteBehavior.Cascade);
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<ProductOrder> ProductOrders { get; set; }
        public DbSet<TelemetryData> TelemetryData { get; set; }


        public DbSet<PointSystem> PointSystems { get; set; }
        public DbSet<AdminLogin> Admin { get; set; }
        public DbSet<PasswordHistory> PasswordHistory { get; set; }
    }
    
}
