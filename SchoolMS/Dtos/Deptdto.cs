using System.ComponentModel.DataAnnotations;

namespace SchoolMS.Dtos
{
    public class Deptdto
    {
        public string Name { get; set; } = string.Empty;

        [Required, EmailAddress]

        public string Email { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;
    }
}
