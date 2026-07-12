using System.ComponentModel.DataAnnotations;

namespace TP.Recitales.Api.Models
{
    public class Privilege
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Description { get; set; }

        // Navegación: un privilegio puede estar asignado a muchos usuarios
        public ICollection<UserPrivilege> UserPrivileges { get; set; }
    }
}