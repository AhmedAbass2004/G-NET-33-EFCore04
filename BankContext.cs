using Microsoft.EntityFrameworkCore;

public class BankContext : DbContext
{
    public DbSet<Branch> Branches { get; set; }
    public DbSet<Manager> Managers { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Account> Accounts { get; set; }
    public DbSet<CustomerAccount> CustomerAccounts { get; set; }
    public DbSet<Transaction> Transactions { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder options) =>
        options.UseSqlServer(
            "Server=.;Database=BankDB;Trusted_Connection=True;TrustServerCertificate=True;"
        );

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CustomerAccount>().HasKey(ca => new { ca.CustomerId, ca.AccountId });

        modelBuilder
            .Entity<CustomerAccount>()
            .HasOne(ca => ca.Customer)
            .WithMany(c => c.CustomerAccounts)
            .HasForeignKey(ca => ca.CustomerId);

        modelBuilder
            .Entity<CustomerAccount>()
            .HasOne(ca => ca.Account)
            .WithMany(a => a.CustomerAccounts)
            .HasForeignKey(ca => ca.AccountId);

        modelBuilder
            .Entity<Branch>()
            .HasOne(b => b.Manager)
            .WithOne(m => m.Branch)
            .HasForeignKey<Manager>(m => m.BranchId);

        modelBuilder.Entity<Branch>().HasIndex(b => b.Code).IsUnique();

        modelBuilder.Entity<Account>().HasIndex(a => a.AccountNumber).IsUnique();

        modelBuilder.Entity<Customer>().Property(c => c.FullName).IsRequired();

        modelBuilder
            .Entity<Branch>()
            .HasData(
                new Branch
                {
                    Id = 1,
                    Name = "Main",
                    Code = "B001",
                    Address = "Cairo",
                    PhoneNumber = "0110000000",
                }
            );

        modelBuilder
            .Entity<Manager>()
            .HasData(
                new Manager
                {
                    Id = 1,
                    FullName = "Ahmed Mohamed",
                    Email = "ahmed@example.com",
                    PhoneNumber = "0110000001",
                    HireDate = DateTime.Now,
                    BranchId = 1,
                }
            );
    }
}
