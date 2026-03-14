using System.ComponentModel.DataAnnotations;

namespace api.dto
{
    public class AppUserDto
    {
        public int Id { get; set; } = 0;

        [Required]
        [MaxLength(50)]
        [MinLength(3)]
        public string UserName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
    }
}