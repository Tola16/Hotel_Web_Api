using Microsoft.EntityFrameworkCore;
using SchoolMS.Models;
using SchoolMS.Repos.Interfaces;

namespace SchoolMS.Repos.Implementations
{
    public class GenericRepo<T> : IGenericRepo<T> where T : class
    {
        readonly dbContext _context;

        public GenericRepo(dbContext dbContext)
        {
            _context = dbContext;
        }
        public async Task AddAsync(T entity)
        {
            await _context.Set<T>().AddAsync(entity);
        }

        public void Delete(T id)
        {
            _context.Set<T>().Remove(id);
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _context.Set<T>().ToListAsync();
        }
        

        public async Task<T> GetByIdAsync(int id)
        {
           return await _context.Set<T>().FindAsync(id);
        }
    }
}
