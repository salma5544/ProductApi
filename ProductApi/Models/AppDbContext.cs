using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace ProductApi.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Product> Products { get; set; }
        public DbSet<Component> Components { get; set; }
        public DbSet<SubComponent> SubComponents { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Product>()
                .Property(p => p.Price)
                .HasPrecision(18, 2); // 18 digits total, 2 after the decimal point

            modelBuilder.Entity<SubComponent>().OwnsOne(s => s.DetailSize);
            modelBuilder.Entity<SubComponent>().OwnsOne(s => s.CuttingSize);
            modelBuilder.Entity<SubComponent>().OwnsOne(s => s.FinalSize);
            modelBuilder.Entity<SubComponent>().OwnsOne(s => s.VeneerLayer);
        }
    }
}
