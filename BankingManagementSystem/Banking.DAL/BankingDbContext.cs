
using Microsoft.EntityFrameworkCore;
using Banking.Models;

namespace Banking.DAL
{
    public class BankingDbContext : DbContext
    {
        public BankingDbContext(
            DbContextOptions<BankingDbContext> options)
            : base(options)
        {
        }

        // 1. DbSet Properties

        public DbSet<Customer> Customers { get; set; }

        public DbSet<Branch> Branches { get; set; }

        public DbSet<Employee> Employees { get; set; }

        public DbSet<AccountType> AccountTypes { get; set; }

        public DbSet<Account> Accounts { get; set; }

        public DbSet<Transaction> Transactions { get; set; }

        public DbSet<Beneficiary> Beneficiaries { get; set; }

        public DbSet<Loan> Loans { get; set; }

        public DbSet<LoanPayment> LoanPayments { get; set; }

        public DbSet<DebitCard> DebitCards { get; set; }

        public DbSet<Address> Addresses { get; set; }


        // 2. Fluent API Configurations

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            // ==========================================
            // 1. CUSTOMER CONFIGURATION
            // ==========================================

            modelBuilder.Entity<Customer>()
                .ToTable("Customers")
                .HasKey(c => c.CustomerId);

            modelBuilder.Entity<Customer>()
                .Property(c => c.FirstName)
                .IsRequired()
                .HasMaxLength(50);

            modelBuilder.Entity<Customer>()
                .Property(c => c.LastName)
                .IsRequired()
                .HasMaxLength(50);

            modelBuilder.Entity<Customer>()
                .Property(c => c.Email)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<Customer>()
                .HasIndex(c => c.Email)
                .IsUnique();


            // ==========================================
            // 2. BRANCH CONFIGURATION
            // ==========================================

            modelBuilder.Entity<Branch>()
                .HasKey(b => b.BranchId);

            modelBuilder.Entity<Branch>()
                .Property(b => b.BranchName)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<Branch>()
                .HasIndex(b => b.IFSCCode)
                .IsUnique();


            // ==========================================
            // 3. EMPLOYEE CONFIGURATION
            // ==========================================

            modelBuilder.Entity<Employee>()
                .HasKey(e => e.EmployeeId);

            modelBuilder.Entity<Employee>()
                .Property(e => e.Salary)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Employee>()
                .HasOne(e => e.Branch)
                .WithMany(b => b.Employees)
                .HasForeignKey(e => e.BranchId)
                .OnDelete(DeleteBehavior.Restrict);


            // ==========================================
            // 4. ACCOUNT TYPE CONFIGURATION
            // ==========================================

            modelBuilder.Entity<AccountType>()
                .HasKey(at => at.AccountTypeId);

            modelBuilder.Entity<AccountType>()
                .Property(at => at.TypeName)
                .IsRequired()
                .HasMaxLength(50);

            modelBuilder.Entity<AccountType>()
                .Property(at => at.MinimumBalance)
                .HasPrecision(18, 2);

            modelBuilder.Entity<AccountType>()
                .Property(at => at.InterestRate)
                .HasPrecision(5, 2);


            // ==========================================
            // 5. ACCOUNT CONFIGURATION
            // ==========================================

            modelBuilder.Entity<Account>()
                .HasKey(a => a.AccountId);

            modelBuilder.Entity<Account>()
                .Property(a => a.AccountNumber)
                .IsRequired()
                .HasMaxLength(20);

            modelBuilder.Entity<Account>()
                .HasIndex(a => a.AccountNumber)
                .IsUnique();

            modelBuilder.Entity<Account>()
                .Property(a => a.Balance)
                .HasPrecision(18, 2);

            // Customer - Account

            modelBuilder.Entity<Account>()
                .HasOne(a => a.Customer)
                .WithMany(c => c.Accounts)
                .HasForeignKey(a => a.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            // Branch - Account

            modelBuilder.Entity<Account>()
                .HasOne(a => a.Branch)
                .WithMany(b => b.Accounts)
                .HasForeignKey(a => a.BranchId)
                .OnDelete(DeleteBehavior.Restrict);

            // AccountType - Account

            modelBuilder.Entity<Account>()
                .HasOne(a => a.AccountType)
                .WithMany(at => at.Accounts)
                .HasForeignKey(a => a.AccountTypeId)
                .OnDelete(DeleteBehavior.Restrict);


            // ==========================================
            // 6. TRANSACTION CONFIGURATION
            // ==========================================

            modelBuilder.Entity<Transaction>()
                .HasKey(t => t.TransactionId);

            modelBuilder.Entity<Transaction>()
                .Property(t => t.Amount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Transaction>()
                .HasIndex(t => t.TransactionReference)
                .IsUnique();

            modelBuilder.Entity<Transaction>()
                .HasOne(t => t.Account)
                .WithMany(a => a.Transactions)
                .HasForeignKey(t => t.AccountId)
                .OnDelete(DeleteBehavior.Restrict);


            // ==========================================
            // 7. BENEFICIARY CONFIGURATION
            // ==========================================

            modelBuilder.Entity<Beneficiary>()
                .HasKey(b => b.BeneficiaryId);

            modelBuilder.Entity<Beneficiary>()
                .HasOne(b => b.Customer)
                .WithMany(c => c.Beneficiaries)
                .HasForeignKey(b => b.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);


            // ==========================================
            // 8. LOAN CONFIGURATION
            // ==========================================

            modelBuilder.Entity<Loan>()
                .HasKey(l => l.LoanId);

            modelBuilder.Entity<Loan>()
                .Property(l => l.LoanAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Loan>()
                .Property(l => l.InterestRate)
                .HasPrecision(5, 2);

            modelBuilder.Entity<Loan>()
                .HasOne(l => l.Customer)
                .WithMany(c => c.Loans)
                .HasForeignKey(l => l.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);


            // ==========================================
            // 9. LOAN PAYMENT CONFIGURATION
            // ==========================================

            modelBuilder.Entity<LoanPayment>()
                .HasKey(lp => lp.LoanPaymentId);

            modelBuilder.Entity<LoanPayment>()
                .Property(lp => lp.PaymentAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<LoanPayment>()
                .Property(lp => lp.PrincipalAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<LoanPayment>()
                .Property(lp => lp.InterestAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<LoanPayment>()
                .HasOne(lp => lp.Loan)
                .WithMany(l => l.LoanPayments)
                .HasForeignKey(lp => lp.LoanId)
                .OnDelete(DeleteBehavior.Restrict);


            // ==========================================
            // 10. DEBIT CARD CONFIGURATION
            // ==========================================

            modelBuilder.Entity<DebitCard>()
                .HasKey(dc => dc.DebitCardId);

            modelBuilder.Entity<DebitCard>()
                .Property(dc => dc.CardNumber)
                .IsRequired()
                .HasMaxLength(20);

            modelBuilder.Entity<DebitCard>()
                .HasOne(dc => dc.Account)
                .WithMany(a => a.DebitCards)
                .HasForeignKey(dc => dc.AccountId)
                .OnDelete(DeleteBehavior.Restrict);


            // ==========================================
            // 11. ADDRESS CONFIGURATION
            // ==========================================

            modelBuilder.Entity<Address>()
                .HasKey(a => a.AddressId);

            modelBuilder.Entity<Address>()
                .Property(a => a.AddressLine)
                .IsRequired()
                .HasMaxLength(200);

            modelBuilder.Entity<Address>()
                .HasOne(a => a.Customer)
                .WithMany(c => c.Addresses)
                .HasForeignKey(a => a.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
