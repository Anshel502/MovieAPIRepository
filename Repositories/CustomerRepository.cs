using Microsoft.EntityFrameworkCore;
using MovieStoreApi.Models;

namespace MovieStoreApi.Repositories
{
    public class CustomerRepository : IRepository<Customer>
    {
        private readonly MovieStoreDbContext _context;

        public CustomerRepository(MovieStoreDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Customer>> Get()
            => await _context.Customers.AsNoTracking().ToListAsync();

        public async Task<Customer?> GetById(int id)
            => await _context.Customers.FindAsync(id);

        public async Task Add(Customer entity)
            => await _context.Customers.AddAsync(entity);

        public void Update(Customer entity)
        {
            _context.Customers.Attach(entity);
            _context.Entry(entity).State = EntityState.Modified;
        }

        public void Delete(Customer entity)
            => _context.Customers.Remove(entity);

        public async Task Save()
            => await _context.SaveChangesAsync();
    }
}
