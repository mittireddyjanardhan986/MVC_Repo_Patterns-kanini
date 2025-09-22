using codefirstapproachday2.Interfaces;
using codefirstapproachday2.Models;
using Microsoft.EntityFrameworkCore;

namespace codefirstapproachday2.Repository
{
    public class AuthorRepository:IBookAuthor<Author>
    {
        private readonly BookAuthorContext _context;
        public AuthorRepository(BookAuthorContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Author>> GetAll()
        {
            IEnumerable<Author> lsauthors =await _context.Authors.ToListAsync();
            return lsauthors;
        }
        public async Task<Author> GetById(int id)
        {
            Author author=await _context.Authors.FirstOrDefaultAsync(p=>p.AuthorId==id)??throw new KeyNotFoundException("Key Not Found");
            return author;
        }
        public async Task Edit(int id,Author author)
        {
            Author author1 = await _context.Authors.FirstOrDefaultAsync(p => p.AuthorId == id) ?? throw new KeyNotFoundException("Key Not Found");
            author1.AuthorId = author.AuthorId;
            author1.AuthorName = author.AuthorName;
            _context.SaveChangesAsync();
        }
        public async Task Create(Author author)
        {
           await  _context.AddAsync(author);
           await _context.SaveChangesAsync();
        }
        public async Task Delete(Author auth)
        {
            _context.Remove(auth);
            await _context.SaveChangesAsync();
        }
    }
}
