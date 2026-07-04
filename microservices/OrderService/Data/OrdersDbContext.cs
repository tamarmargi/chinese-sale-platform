using Microsoft.EntityFrameworkCore;
using OrderService.Models;

namespace OrderService.Data
{
    public class OrdersDbContext : DbContext
    {
        public OrdersDbContext(DbContextOptions<OrdersDbContext> options) : base(options)
        {
        }

        public DbSet<Purchase> Purchases { get; set; }
        public DbSet<Package> Packages { get; set; }
        public DbSet<PurchasePackage> PurchasePackages { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<PurchasePackage>()
                .HasKey(pp => new { pp.PurchaseId, pp.PackageId });

            modelBuilder.Entity<PurchasePackage>()
                .HasOne(pp => pp.Purchase)
                .WithMany(p => p.PurchasePackages)
                .HasForeignKey(pp => pp.PurchaseId);

            modelBuilder.Entity<PurchasePackage>()
                .HasOne(pp => pp.Package)
                .WithMany()
                .HasForeignKey(pp => pp.PackageId);
        }
    }
}
