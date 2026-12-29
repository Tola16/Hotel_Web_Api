using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolMS.Models
{
    public class Room
    {
        [Key]
        public int id { get; set; }
        [MaxLength(50)]
        public string? RoomNumber { get; set; }

        [Required, MaxLength(50)]
        public string Type { get; set; } = string.Empty;

        public Guest Guest { get; set; }
        


    }
}
