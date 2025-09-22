using Microsoft.EntityFrameworkCore;

namespace codefirstapproachday2.Models
{
    public class BookAuthorContext:DbContext
    {
        public DbSet<Book> Books { get; set; }
        public DbSet<Author> Authors { get; set; }

        public BookAuthorContext(DbContextOptions<BookAuthorContext> op) : base(op)
        {

        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //Connection String
            optionsBuilder.UseSqlServer("data source=DESKTOP-NN4CMB5;initial catalog=Ado;integrated security=true;trustservercertificate=true;");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //Model Setup
            modelBuilder.Entity<Author>().HasData(
                new Author() { AuthorId = 11, AuthorName = "Janardhan" },
                new Author() { AuthorId = 12, AuthorName = "Manohar" });
            modelBuilder.Entity<Book>().HasData(
                new Book() { BookId = 1,Title="Java",price=4000,publicationyear=new DateOnly(2020,04,01),AuthorId=11 },
                new Book() { BookId = 2, Title = "Python", price = 5000, publicationyear = new DateOnly(2025, 04, 01), AuthorId = 12}
                );
        }
    }
}
