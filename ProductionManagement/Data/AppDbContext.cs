using Microsoft.EntityFrameworkCore;
using ProductionManagement.Models;

namespace ProductionManagement.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Product> Products { get; set; }
        public DbSet<ProductionLine> ProductionLines { get; set; }
        public DbSet<Material> Materials { get; set; }
        public DbSet<ProductMaterial> ProductMaterials { get; set; }
        public DbSet<WorkOrder> WorkOrders { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Composite PK for join table
            modelBuilder.Entity<ProductMaterial>()
                .HasKey(pm => new { pm.ProductId, pm.MaterialId });

            modelBuilder.Entity<ProductMaterial>()
                .HasOne(pm => pm.Product)
                .WithMany(p => p.ProductMaterials)
                .HasForeignKey(pm => pm.ProductId);

            modelBuilder.Entity<ProductMaterial>()
                .HasOne(pm => pm.Material)
                .WithMany(m => m.ProductMaterials)
                .HasForeignKey(pm => pm.MaterialId);

            // WorkOrder -> ProductionLine (not the CurrentWorkOrder navigation)
            modelBuilder.Entity<WorkOrder>()
                .HasOne(wo => wo.ProductionLine)
                .WithMany(pl => pl.WorkOrders)
                .HasForeignKey(wo => wo.ProductionLineId)
                .OnDelete(DeleteBehavior.SetNull);

            // ProductionLine.CurrentWorkOrder — no cascade to avoid cycles
            modelBuilder.Entity<ProductionLine>()
                .HasOne(pl => pl.CurrentWorkOrder)
                .WithMany()
                .HasForeignKey(pl => pl.CurrentWorkOrderId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<WorkOrder>()
                .HasOne(wo => wo.Product)
                .WithMany(p => p.WorkOrders)
                .HasForeignKey(wo => wo.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ProductionLine>()
                .Property(pl => pl.EfficiencyFactor)
                .HasColumnType("real");

            modelBuilder.Entity<Material>()
                .Property(m => m.Quantity)
                .HasColumnType("numeric(18,4)");

            modelBuilder.Entity<Material>()
                .Property(m => m.MinimalStock)
                .HasColumnType("numeric(18,4)");

            modelBuilder.Entity<ProductMaterial>()
                .Property(pm => pm.QuantityNeeded)
                .HasColumnType("numeric(18,4)");
        }
    }
}
