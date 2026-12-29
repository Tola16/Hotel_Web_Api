using SchoolMS.Models;

namespace SchoolMS.Repos.Interfaces
{
    public interface IGuestRepo : IGenericRepo<Guest>
    {
        Task<List<Guest>> GetAllWithStaffAsync();
        Task<Guest?> GetByIdWithStaffAsync(int id);
    }
}
