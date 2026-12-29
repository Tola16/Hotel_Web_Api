using SchoolMS.Models;
using SchoolMS.Repos.Interfaces;

namespace SchoolMS.Repos.Implementations
{
    public class UnitOfWork: IUnitOfWork
    {
        readonly dbContext _context;

        public IGenericRepo<Staff> staff { get; }
        public IGenericRepo<Departement> departement { get; }
        public IGenericRepo<Room> room { get; }
        public IGuestRepo guest { get; }


        public UnitOfWork(dbContext context,IGenericRepo<Staff> staff, IGenericRepo<Departement> departement, IGenericRepo<Room> room, IGuestRepo guest)
        {
            _context = context;
            this.staff = staff;
            this.departement = departement;
            this.room = room;
            this.guest = guest;
            
        }

        public async Task SaveAsync()
        {
           await _context.SaveChangesAsync();
        }
    }
}
