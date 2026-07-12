using System.ComponentModel.DataAnnotations;

namespace TP.Recitales.Api.DTOs
{
    public class RegisterUserDto
    {
        [Required]
        [MaxLength(50)]
        public string UserName { get; set; }

        [Required]
        [MinLength(6)]
        public string Password { get; set; }
    }
}