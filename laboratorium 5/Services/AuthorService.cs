using Data;
using laboratorium_5.Mappers;
using laboratorium_5.Models;

namespace laboratorium_5.Services
{
    public class AuthorService : IAuthorService
    {
        private readonly AppDbContext _context;

        public AuthorService(AppDbContext context)
        {
            _context = context;
        }

        public void Add(Author author)
        {
            var entity = AuthorMapper.ToEntity(author);
            _context.Authors.Add(entity);
            _context.SaveChanges();
        }

        public List<Author> FindAll()
        {
            return _context.Authors
                .Select(a => AuthorMapper.FromEntity(a))
                .ToList();
        }
    }
}
