using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TP.Recitales.Api.Models
{
    public class UserPrivilege
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        [ForeignKey("UserId")]
        public User User { get; set; }

        [Required]
        public int PrivilegeId { get; set; }

        [ForeignKey("PrivilegeId")]
        public Privilege Privilege { get; set; }
    }
}