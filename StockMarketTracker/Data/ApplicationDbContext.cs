using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using StockMarketTracker.Models;

namespace StockMarketTracker.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Stock> Stocks { get; set; }
        public DbSet<Currency> Currencies { get; set; }
        public DbSet<Commodity> Commodities { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Stock entity
            modelBuilder.Entity<Stock>()
                .HasIndex(s => s.Symbol)
                .IsUnique();

            modelBuilder.Entity<Stock>()
                .Property(s => s.Price)
                .HasPrecision(18, 2);

            // Configure Currency entity
            modelBuilder.Entity<Currency>()
                .HasIndex(c => c.Code)
                .IsUnique();

            modelBuilder.Entity<Currency>()
                .Property(c => c.ExchangeRate)
                .HasPrecision(18, 6);

            // Configure Commodity entity
            modelBuilder.Entity<Commodity>()
                .HasIndex(c => c.Symbol)
                .IsUnique();

            modelBuilder.Entity<Commodity>()
                .Property(c => c.Price)
                .HasPrecision(18, 2);
        }
    }
}