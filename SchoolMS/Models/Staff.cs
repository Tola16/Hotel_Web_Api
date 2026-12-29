using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolMS.Models
{
    public class Staff
    {
        [Key]
        public int id { get; set; }
        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;
        [Phone]
        public string phone { get; set; } = string.Empty;
        
        public ICollection<Guest> guests { get; set; } = new List<Guest>();

        public Departement Departement { get; set; }
        [ForeignKey(nameof(Departement))]
        public int DepartementId { get; set; }
    }
}
