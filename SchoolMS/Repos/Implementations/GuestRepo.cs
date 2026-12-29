using Microsoft.EntityFrameworkCore;
using SchoolMS.Models;
using SchoolMS.Repos.Interfaces;

namespace SchoolMS.Repos.Implementations
{
    public class GuestRepo : GenericRepo<Guest>, IGuestRepo
    {
        private readonly dbContext _context;

        public GuestRepo(dbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<List<Guest>> GetAllWithStaffAsync()
        {
            return await _context.guests
                .Include(g => g.staff)
                .Include(g => g.Room)
                .ToListAsync();
        }
        public async Task<Guest?> GetByIdWithStaffAsync(int id)
        {
            return await _context.guests
                .Include(g => g.staff)
                .Include(g => g.Room)
                .FirstOrDefaultAsync(g => g.id == id);
        }

    }
}
