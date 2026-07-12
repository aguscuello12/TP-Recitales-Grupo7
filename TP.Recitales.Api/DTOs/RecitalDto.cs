using System.ComponentModel.DataAnnotations;

namespace TP.Recitales.Api.DTOs
{
    public class RecitalDto
    {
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
        public decimal PrecioEntrada { get; set; }

        [Required]
        public int CantidadDisponible { get; set; }
    }
}