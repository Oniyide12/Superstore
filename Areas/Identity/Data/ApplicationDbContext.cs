using System.Reflection.Emit;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Superstore.Areas.Identity.Data;
using Superstore.Models;

namespace Superstore.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }
    public DbSet<ApplicationUser> applicationUsers { get; set; }
    public DbSet<Category> categories { get; set; }
    public DbSet<Customer> customers { get; set; }
    public DbSet<Invent> invents { get; set; }
    public DbSet<Order> orders { get; set; }


    public DbSet<Product> products { get; set; }
    public DbSet<ProductCategory> productsCategory { get; set; }
    public DbSet<ProductSupplier> productsSupplier { get; set; }
    public DbSet<Sales> Sales { get; set; }

    public DbSet<Supplier> suppliers { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        // Customize the ASP.NET Identity model and override the defaults if needed.
        // For example, you can rename the ASP.NET Identity table names and more.
        // Add your customizations after calling base.OnModelCreating(builder);
        modelBuilder.Entity<ProductCategory>()
              .HasKey(pi => new { pi.ProductId, pi.CategoryId });
        modelBuilder.Entity<ProductCategory>()
            .HasOne(pi => pi.Product)
            .WithMany(p => p.productCategories)
            .HasForeignKey(pi => pi.ProductId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<ProductCategory>()
            .HasOne(pi => pi.Category)
            .WithMany(i => i.productCategories)
            .HasForeignKey(pi => pi.CategoryId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ProductSupplier>()
              .HasKey(pi => new { pi.ProductId, pi.SupplierId });
        modelBuilder.Entity<ProductSupplier>()
            .HasOne(pi => pi.Product)
            .WithMany(p => p.productSuppliers)
            .HasForeignKey(pi => pi.ProductId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<ProductSupplier>()
            .HasOne(pi => pi.Supplier)
            .WithMany(i => i.productSuppliers)
            .HasForeignKey(pi => pi.SupplierId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Invent>().HasOne(o=>o.Product).WithMany(p=>p.invents).HasForeignKey(o => o.ProductId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Invent>().HasOne(o => o.Category).WithMany(p => p.invents).HasForeignKey(o => o.CategoryId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Order>().HasOne(o => o.Product).WithMany(p => p.orders).HasForeignKey(o => o.ProductId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Order>().HasOne(o => o.Supplier).WithMany(p => p.orders).HasForeignKey(o => o.SupplierId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Sales>().HasOne(o => o.Product).WithMany(p => p.Sales).HasForeignKey(o => o.ProductId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Sales>().HasOne(o => o.Customer).WithMany(p => p.Sales).HasForeignKey(o => o.CustomerId).OnDelete(DeleteBehavior.Restrict);
    }
}
