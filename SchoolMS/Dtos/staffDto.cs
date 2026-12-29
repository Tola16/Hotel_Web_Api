using SchoolMS.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolMS.Dtos
{
    public class staffDto
    {
        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;
        [Phone]
        public string phone { get; set; } = string.Empty;
        [Range(1, int.MaxValue)]
        public int DepartementId { get; set; }
    }
}
