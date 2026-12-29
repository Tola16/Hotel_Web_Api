using SchoolMS.Models;

namespace SchoolMS.Repos.Interfaces
{
    public interface IUnitOfWork
    {
        public IGenericRepo<Staff> staff { get; }
        public IGenericRepo<Departement> departement { get; }
        public IGenericRepo<Room> room{ get; }
        public IGuestRepo  guest { get; }

        Task SaveAsync();

    }
}
