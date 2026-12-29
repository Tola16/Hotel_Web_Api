using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolMS.Models
{
    public class Guest
    {
        [Key]
        public int id { get; set; }

        [Required , MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        public ICollection<Staff> staff { get; set; } = new List<Staff>();

        public Room Room { get; set; }
        [ForeignKey(nameof(Room))]
        public int RoomId { get; set; }

    }
}
