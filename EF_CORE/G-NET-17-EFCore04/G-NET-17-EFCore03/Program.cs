namespace G_NET_17_EFCore03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
            Q1
            public enum CustomerType
            {
                Individual,
                Business
            }

            public enum AccountType
            {
                Savings,
                Current,
                Business
            }

            public enum OwnershipType
            {
                Primary,
                CoHolder
            }

            public enum AccountStatus
            {
                Active,
                Closed
            }

            public enum TransactionType
            {
                Deposit,
                Withdrawal,
                Transfer,
                Payment
            }

            ----------------

            Q2
            public class Branch
            {
                public int Id { get; set; }

                public string Code { get; set; }

                public string Name { get; set; }

                public string Address { get; set; }

                public string PhoneNumber { get; set; }

                public Manager Manager { get; set; }

                public ICollection<Account> Accounts { get; set; }
                    = new List<Account>();
            }

            ----------------

            Q3
            public class Manager
            {
                public int Id { get; set; }

                public string FullName { get; set; }

                public string Email { get; set; }

                public string PhoneNumber { get; set; }

                public DateTime HireDate { get; set; }

                public int BranchId { get; set; }

                public Branch Branch { get; set; }
            }

            ----------------

            Q4
            public class Customer
            {
                public int Id { get; set; }

                public string FullName { get; set; }

                public DateTime DateOfBirth { get; set; }

                public string NationalId { get; set; }

                public string Email { get; set; }

                public string PhoneNumber { get; set; }

                public string Address { get; set; }

                public CustomerType CustomerType { get; set; }

                public ICollection<CustomerAccount> CustomerAccounts { get; set; }
                    = new List<CustomerAccount>();
            }

            ----------------

            Q5
            public class Account
            {
                public string AccountNumber { get; set; }

                public AccountType AccountType { get; set; }

                public DateTime OpeningDate { get; set; }

                public decimal CurrentBalance { get; set; }

                public int BranchId { get; set; }

                public Branch Branch { get; set; }

                public ICollection<CustomerAccount> CustomerAccounts { get; set; }
                    = new List<CustomerAccount>();

                public ICollection<Transaction> Transactions { get; set; }
                    = new List<Transaction>();
            }

            ----------------

            Q6
            public class CustomerAccount
            {
                public int CustomerId { get; set; }

                public Customer Customer { get; set; }

                public string AccountNumber { get; set; }

                public Account Account { get; set; }

                public DateTime OwnershipStartDate { get; set; }

                public OwnershipType OwnershipType { get; set; }

                public AccountStatus AccountStatus { get; set; }
            }

            ----------------

            Q7
            public class Transaction
            {
                public int TransactionNumber { get; set; }

                public DateTime TransactionDate { get; set; }

                public decimal Amount { get; set; }

                public TransactionType TransactionType { get; set; }

                public string Note { get; set; }

                public string AccountNumber { get; set; }

                public Account Account { get; set; }
            }

            ----------------

            Q8
            public class BankDbContext : DbContext
            {
                public DbSet<Branch> Branches { get; set; }

                public DbSet<Manager> Managers { get; set; }

                public DbSet<Customer> Customers { get; set; }

                public DbSet<Account> Accounts { get; set; }

                public DbSet<CustomerAccount> CustomerAccounts { get; set; }

                public DbSet<Transaction> Transactions { get; set; }

                protected override void OnConfiguring(
                    DbContextOptionsBuilder optionsBuilder)
                {
                    optionsBuilder.UseSqlServer(
                        "Server=.;Database=BankDb;Trusted_Connection=True;TrustServerCertificate=True");
                }

                protected override void OnModelCreating(ModelBuilder modelBuilder)
                {
                    modelBuilder.Entity<Branch>()
                        .HasIndex(b => b.Code)
                        .IsUnique();

                    modelBuilder.Entity<Branch>()
                        .HasOne(b => b.Manager)
                        .WithOne(m => m.Branch)
                        .HasForeignKey<Manager>(m => m.BranchId);

                    modelBuilder.Entity<Branch>()
                        .HasMany(b => b.Accounts)
                        .WithOne(a => a.Branch)
                        .HasForeignKey(a => a.BranchId);

                    modelBuilder.Entity<CustomerAccount>()
                        .HasKey(ca => new
                        {
                            ca.CustomerId,
                            ca.AccountNumber
                        });

                    modelBuilder.Entity<CustomerAccount>()
                        .HasOne(ca => ca.Customer)
                        .WithMany(c => c.CustomerAccounts)
                        .HasForeignKey(ca => ca.CustomerId);

                    modelBuilder.Entity<CustomerAccount>()
                        .HasOne(ca => ca.Account)
                        .WithMany(a => a.CustomerAccounts)
                        .HasForeignKey(ca => ca.AccountNumber);

                    modelBuilder.Entity<Transaction>()
                        .HasOne(t => t.Account)
                        .WithMany(a => a.Transactions)
                        .HasForeignKey(t => t.AccountNumber);

                    modelBuilder.Entity<Branch>().HasData(
                        new Branch
                        {
                            Id = 1,
                            Code = "CAI-01",
                            Name = "Cairo Main Branch",
                            Address = "Cairo",
                            PhoneNumber = "01000000000"
                        },
                        new Branch
                        {
                            Id = 2,
                            Code = "ALX-01",
                            Name = "Alexandria Branch",
                            Address = "Alex",
                            PhoneNumber = "01111111111"
                        });

                    modelBuilder.Entity<Manager>().HasData(
                        new Manager
                        {
                            Id = 1,
                            FullName = "Ahmed Ali",
                            Email = "ahmed@bank.com",
                            PhoneNumber = "01012345678",
                            HireDate = new DateTime(2020,1,1),
                            BranchId = 1
                        },
                        new Manager
                        {
                            Id = 2,
                            FullName = "Mona Hassan",
                            Email = "mona@bank.com",
                            PhoneNumber = "01112345678",
                            HireDate = new DateTime(2021,1,1),
                            BranchId = 2
                        });
                }
            }

            ----------------

            Q9
            Add-Migration InitialCreate

            Update-Database

            ----------------

            Q10
            Install-Package Microsoft.EntityFrameworkCore

            Install-Package Microsoft.EntityFrameworkCore.SqlServer

            Install-Package Microsoft.EntityFrameworkCore.Tools

            */
        }
    }
}
