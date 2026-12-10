using Microsoft.EntityFrameworkCore;
using MovieStoreApi.Models;

namespace MovieStoreApi.Repositories
{
    public class SaleRepository : IRepository<Sale>
    {
        private readonly MovieStoreDbContext _context;

        public SaleRepository(MovieStoreDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Sale>> Get()
            => await _context.Sales
                .Include(s => s.Movie)
                .Include(s => s.Customer)
                .AsNoTracking()
                .ToListAsync();

        public async Task<Sale?> GetById(int id)
            => await _context.Sales
                .Include(s => s.Movie)
                .Include(s => s.Customer)
                .FirstOrDefaultAsync(s => s.SaleId == id);

        public async Task Add(Sale entity)
            => await _context.Sales.AddAsync(entity);

        public void Update(Sale entity)
        {
            _context.Sales.Attach(entity);
            _context.Entry(entity).State = EntityState.Modified;
        }

        public void Delete(Sale entity)
            => _context.Sales.Remove(entity);

        public async Task Save()
            => await _context.SaveChangesAsync();
    }
}
