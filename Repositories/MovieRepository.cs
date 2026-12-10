using Microsoft.EntityFrameworkCore;
using MovieStoreApi.Models;

namespace MovieStoreApi.Repositories
{
    public class MovieRepository : IRepository<Movie>
    {
        private readonly MovieStoreDbContext _context;

        public MovieRepository(MovieStoreDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Movie>> Get()
            => await _context.Movies
                .Include(m => m.Genre)
                .Include(m => m.Director)
                .AsNoTracking()
                .ToListAsync();

        public async Task<Movie?> GetById(int id)
            => await _context.Movies
                .Include(m => m.Genre)
                .Include(m => m.Director)
                .FirstOrDefaultAsync(m => m.MovieId == id);

        public async Task Add(Movie entity)
            => await _context.Movies.AddAsync(entity);

        public void Update(Movie entity)
        {
            _context.Movies.Attach(entity);
            _context.Entry(entity).State = EntityState.Modified;
        }

        public void Delete(Movie entity)
            => _context.Movies.Remove(entity);

        public async Task Save()
            => await _context.SaveChangesAsync();
    }
}
