using Microsoft.EntityFrameworkCore;

namespace Assignment.Models
{
    public class InvestmentContext : DbContext
    {
        public InvestmentContext(DbContextOptions<InvestmentContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Investment>().Property(b => b.InitialDeposit).HasPrecision(18, 2);
            modelBuilder.Entity<Investment>().Property(b => b.RegularDeposit).HasPrecision(18, 2);
        }


        public DbSet<Investment> Investments { get; set; }
    }

}
