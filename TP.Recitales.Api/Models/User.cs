using System.ComponentModel.DataAnnotations;

namespace TP.Recitales.Api.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string UserName { get; set; }

        [Required]
        public string Salt { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        // Navegación: un usuario puede tener muchos privilegios asignados
        public ICollection<UserPrivilege> UserPrivileges { get; set; }

        // Navegación: un usuario puede tener muchos refresh tokens (histórico)
        public ICollection<RefreshToken> RefreshTokens { get; set; }
    }
}