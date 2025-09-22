using codefirstapproachday2.Interfaces;
using codefirstapproachday2.Models;
using Microsoft.EntityFrameworkCore;

namespace codefirstapproachday2.Repository
{
    public class BookRepository:IBookAuthor<Book>
    {
        private readonly BookAuthorContext context;
        public BookRepository(BookAuthorContext _context) {
            this.context = _context;
        }
        public async Task<IEnumerable<Book>> GetAll()
        {
            IEnumerable<Book> books = await context.Books.ToListAsync();
            return books;
        }
        public async Task<Book> GetById(int id)
        {
            Book book= await context.Books.FirstOrDefaultAsync(p=>p.BookId==id)?? throw new KeyNotFoundException("Key Not Found");
            return book;
        }
        public async Task Edit(int id,Book book)
        {
            Book book1 = await context.Books.FirstOrDefaultAsync(p => p.BookId == id) ?? throw new KeyNotFoundException("Key Not Found");
            book1.Title = book.Title;
            book1.price = book.price;
            book1.AuthorId=book.AuthorId;
            book1.BookId = book.BookId;
            book1.publicationyear = book.publicationyear;
            await context.SaveChangesAsync();
        }
        public async Task Create(Book book)
        {
            await context.Books.AddAsync(book);
            await context.SaveChangesAsync();
        }
        public async Task Delete(Book book)
        {
            context.Books.Remove(book);
            await context.SaveChangesAsync();
        }
    }
}
