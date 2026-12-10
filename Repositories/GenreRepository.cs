using Microsoft.EntityFrameworkCore;
using MovieStoreApi.Models;

namespace MovieStoreApi.Repositories
{
    public class GenreRepository : IRepository<Genre>
    {
        private readonly MovieStoreDbContext _context;

        public GenreRepository(MovieStoreDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Genre>> Get()
            => await _context.Genres.AsNoTracking().ToListAsync();

        public async Task<Genre?> GetById(int id)
            => await _context.Genres.FindAsync(id);

        public async Task Add(Genre entity)
            => await _context.Genres.AddAsync(entity);

        public void Update(Genre entity)
        {
            _context.Genres.Attach(entity);
            _context.Entry(entity).State = EntityState.Modified;
        }

        public void Delete(Genre entity)
            => _context.Genres.Remove(entity);

        public async Task Save()
            => await _context.SaveChangesAsync();
    }
}
