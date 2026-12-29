using System.ComponentModel.DataAnnotations;

namespace SchoolMS.Models
{
    public class Departement
    {

        [Key]
        public int id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required , EmailAddress ]

        public string Email { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public ICollection<Staff> staffs { get; set; } = new List<Staff>();
    }
}
