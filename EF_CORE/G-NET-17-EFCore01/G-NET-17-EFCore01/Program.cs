namespace G_NET_17_EFCore01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
Q1
public class Author
{
    public int Id { get; set; }

    public string FirstName { get; set; }

    public string LastName { get; set; }

    public string Email { get; set; }

    public string Biography { get; set; }

    public DateTime DateOfBirth { get; set; }

    public ICollection<Book> Books { get; set; } = new List<Book>();
}

----------------

Q2
public class Category
{
    public int Id { get; set; }

    public string Name { get; set; }

    public string Description { get; set; }

    public bool IsActive { get; set; }

    public ICollection<Book> Books { get; set; } = new List<Book>();
}

----------------

Q3
public class Book
{
    public int Id { get; set; }

    public string Title { get; set; }

    public string ISBN { get; set; }

    public decimal Price { get; set; }

    public int Pages { get; set; }

    public int PublishedYear { get; set; }

    public bool InStock { get; set; }

    public int AuthorId { get; set; }

    public Author Author { get; set; }

    public int CategoryId { get; set; }

    public Category Category { get; set; }
}

----------------

Q4
public class BookStoreContext : DbContext
{
    public DbSet<Book> Books { get; set; }

    public DbSet<Author> Authors { get; set; }

    public DbSet<Category> Categories { get; set; }

    protected override void OnConfiguring(
        DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(
            "Server=.;Database=BookStoreDb;Trusted_Connection=True;TrustServerCertificate=True");
    }
}

----------------

Q5
class Program
{
    static void Main()
    {
        using BookStoreContext context = new();

        context.Database.EnsureCreated();

        Console.WriteLine("Database Created Successfully");
    }
}

----------------

Q6
Install-Package Microsoft.EntityFrameworkCore

Install-Package Microsoft.EntityFrameworkCore.SqlServer

Install-Package Microsoft.EntityFrameworkCore.Tools

*/
        }
    }
}
