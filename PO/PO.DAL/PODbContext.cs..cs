
using PO.Models;
using Microsoft.EntityFrameworkCore;

namespace PO.DAL;

public class PODbContext : DbContext
{
    public PODbContext()
    {
    }

    public PODbContext(DbContextOptions<PODbContext> options)
        : base(options)
    {
    }

    // Existing tables
    public DbSet<Person> Persons { get; set; }
    public DbSet<Customer> Customers { get; set; }

    // New tables
    public DbSet<Category> Categories { get; set; }
    public DbSet<Supplier> Suppliers { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Employee> Employees { get; set; }
    public DbSet<Shipper> Shippers { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderDetail> OrderDetails { get; set; }
    public DbSet<Invoice> Invoices { get; set; }

    protected override void OnConfiguring(
        DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer(
                "Server=DESKTOP-FFS1I6V\\SQLEXPRESS;Database=PODb;Integrated Security=True;Encrypt=True;TrustServerCertificate=True");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Existing Person and Customer mapping
        modelBuilder.Entity<Person>().ToTable("Persons");
        modelBuilder.Entity<Customer>().ToTable("Customers");

        modelBuilder.Entity<Person>()
            .HasKey(p => p.PersonId);

        modelBuilder.Entity<Customer>()
            .Property(c => c.CustomerId)
            .ValueGeneratedOnAdd();

        // Employee self-reference
        modelBuilder.Entity<Employee>()
            .HasOne(e => e.Manager)
            .WithMany(e => e.Subordinates)
            .HasForeignKey(e => e.ReportsTo)
            .OnDelete(DeleteBehavior.Restrict);

        // Order and Invoice (One-to-One)
        modelBuilder.Entity<Order>()
            .HasOne(o => o.Invoice)
            .WithOne(i => i.Order)
            .HasForeignKey<Invoice>(i => i.OrderId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
