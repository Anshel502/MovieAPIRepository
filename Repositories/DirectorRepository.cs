using Microsoft.EntityFrameworkCore;
using MovieStoreApi.Models;

namespace MovieStoreApi.Repositories
{
    public class DirectorRepository : IRepository<Director>
    {
        private readonly MovieStoreDbContext _context;

        public DirectorRepository(MovieStoreDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Director>> Get()
            => await _context.Directors.AsNoTracking().ToListAsync();

        public async Task<Director?> GetById(int id)
            => await _context.Directors.FindAsync(id);

        public async Task Add(Director entity)
            => await _context.Directors.AddAsync(entity);

        public void Update(Director entity)
        {
            _context.Directors.Attach(entity);
            _context.Entry(entity).State = EntityState.Modified;
        }

        public void Delete(Director entity)
            => _context.Directors.Remove(entity);

        public async Task Save()
            => await _context.SaveChangesAsync();
    }
}
