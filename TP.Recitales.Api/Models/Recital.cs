using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TP.Recitales.Api.Models
{
    public class Recital
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string Nombre { get; set; }

        [MaxLength(500)]
        public string? Descripcion { get; set; }

        [Required]
        [MaxLength(150)]
        public string Artista { get; set; }

        [Required]
        public DateTime Fecha { get; set; }

        [Required]
        [MaxLength(150)]
        public string Lugar { get; set; }

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal PrecioEntrada { get; set; }

        [Required]
        public int CantidadDisponible { get; set; }
    }
}