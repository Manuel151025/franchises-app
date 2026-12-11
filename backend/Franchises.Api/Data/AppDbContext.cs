using Franchises.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Franchises.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Franchise> Franchises => Set<Franchise>();

    public DbSet<Branch> Branches => Set<Branch>();

    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Franchise>(entity =>
        {
            entity.Property(f => f.Name)
                  .IsRequired()
                  .HasMaxLength(FieldLimits.NameMaxLength);

            // A franchise name must be unique in the whole system.
            entity.HasIndex(f => f.Name).IsUnique();
        });

        modelBuilder.Entity<Branch>(entity =>
        {
            entity.Property(b => b.Name)
                  .IsRequired()
                  .HasMaxLength(FieldLimits.NameMaxLength);

            // A branch name must be unique inside its franchise.
            entity.HasIndex(b => new { b.FranchiseId, b.Name }).IsUnique();

            entity.HasOne(b => b.Franchise)
                  .WithMany(f => f.Branches)
                  .HasForeignKey(b => b.FranchiseId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.Property(p => p.Name)
                  .IsRequired()
                  .HasMaxLength(FieldLimits.NameMaxLength);

            // A product name must be unique inside its branch.
            entity.HasIndex(p => new { p.BranchId, p.Name }).IsUnique();

            // Last line of defense: the database itself rejects negative stock.
            entity.ToTable(t => t.HasCheckConstraint("CK_Products_Stock_NonNegative", "Stock >= 0"));

            entity.HasOne(p => p.Branch)
                  .WithMany(b => b.Products)
                  .HasForeignKey(p => p.BranchId)
                  .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
