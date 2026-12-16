using Inventory.API.Models;
using Microsoft.EntityFrameworkCore;

namespace Inventory.API.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();

    public DbSet<Company> Companies => Set<Company>();

    public DbSet<Category> Categories => Set<Category>();

    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Username must be unique
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Username)
            .IsUnique();

        modelBuilder.Entity<Company>()
            .Property(company => company.Name)
            .HasMaxLength(200);

        modelBuilder.Entity<Company>()
            .HasIndex(company => company.Name)
            .IsUnique();

        modelBuilder.Entity<User>()
            .HasOne(user => user.Company)
            .WithOne(company => company.User)
            .HasForeignKey<User>(user => user.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Company>()
            .HasMany(company => company.Categories)
            .WithOne(category => category.Company)
            .HasForeignKey(category => category.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Company>()
            .HasMany(company => company.Products)
            .WithOne(product => product.Company)
            .HasForeignKey(product => product.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Category>()
            .HasIndex(category => category.CompanyId);

        modelBuilder.Entity<Product>()
            .HasIndex(product => product.CompanyId);

        // Category (1) -> Product (*)
        modelBuilder.Entity<Category>()
            .HasMany(c => c.Products)
            .WithOne(p => p.Category)
            .HasForeignKey(p => p.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        // Price precision
        modelBuilder.Entity<Product>()
            .Property(p => p.Price)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Product>()
            .Property(p => p.MRP)
            .HasPrecision(18, 2);
    }
}
