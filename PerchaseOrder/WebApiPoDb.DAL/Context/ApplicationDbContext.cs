using Microsoft.EntityFrameworkCore;
using WebApiPoDb.Models.Entities;

namespace WebApiPoDb.DAL.Context;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<Person> Persons => Set<Person>();
    public DbSet<Customer> Customers => Set<Customer>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Person>(entity =>
        {
            entity.ToTable("Person");
            entity.HasKey(person => person.PersonId);
            entity.Property(person => person.FirstName).IsRequired().HasMaxLength(100);
            entity.Property(person => person.LastName).IsRequired().HasMaxLength(100);
            entity.Property(person => person.Email).IsRequired().HasMaxLength(256);
            entity.Property(person => person.Phone).IsRequired().HasMaxLength(32);
            entity.Property(person => person.City).IsRequired().HasMaxLength(100);
            entity.Property(person => person.Address).IsRequired().HasMaxLength(500);
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.ToTable("Customer");
            entity.HasBaseType<Person>();
            entity.Property(customer => customer.CustomerId).ValueGeneratedNever();
        });
    }
}
