using SchoolMS.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolMS.Dtos
{
    public class GuestDto
    {
        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;
    
        public string Roomname { get; set; }
        public int? RoomNumber { get; set; }
        public List<int> StaffIds { get; set; } = new List<int>();

    }
}
