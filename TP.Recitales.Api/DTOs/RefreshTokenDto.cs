using System.ComponentModel.DataAnnotations;

namespace TP.Recitales.Api.DTOs
{
    public class RefreshTokenDto
    {
        [Required]
        public string RefreshToken { get; set; }
    }
}