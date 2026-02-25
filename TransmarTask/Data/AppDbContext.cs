using Microsoft.EntityFrameworkCore;
using TransmarTask.Models;

namespace TransmarTask.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Product> Products => Set<Product>();
        public DbSet<ALAssLine> ALAssLines => Set<ALAssLine>();
        public DbSet<ALWStation> ALWStations => Set<ALWStation>();
        public DbSet<ALAssLineWStationAllocation> Allocations => Set<ALAssLineWStationAllocation>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Product>().ToTable("Product").HasKey(x => x.ProductID);
            modelBuilder.Entity<ALAssLine>().ToTable("ALAssLine").HasKey(x => x.ALAssLineID);
            modelBuilder.Entity<ALWStation>().ToTable("ALWStation").HasKey(x => x.ALWStationID);
            modelBuilder.Entity<ALAssLineWStationAllocation>().ToTable("ALAssLineWStationAllocation").HasKey(x => x.ALAssLineWStationAllocationID);

            modelBuilder.Entity<ALAssLine>()
                .HasOne(x => x.Product)
                .WithMany(p => p.AssemblyLines)
                .HasForeignKey(x => x.ProductID)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ALAssLineWStationAllocation>()
                .HasOne(x => x.ALAssLine)
                .WithMany(l => l.Allocations)
                .HasForeignKey(x => x.ALAssLineID);

            modelBuilder.Entity<ALAssLineWStationAllocation>()
                .HasOne(x => x.ALWStation)
                .WithMany(w => w.Allocations)
                .HasForeignKey(x => x.ALWStationID);

            modelBuilder.Entity<ALAssLineWStationAllocation>()
                .HasIndex(x => new { x.ALAssLineID, x.ALWStationID })
                .IsUnique();

            modelBuilder.Entity<ALAssLineWStationAllocation>()
                .HasIndex(x => new { x.ALAssLineID, x.Sort });
        }
    }
}
