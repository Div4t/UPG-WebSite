using System.ComponentModel.DataAnnotations;

namespace UPG.Models
{
    public class Materia
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [MaxLength(20)]
        public string Clave { get; set; } = string.Empty;

        [MaxLength(100)]
        public string Area { get; set; } = string.Empty;

        public int Creditos { get; set; }

        public int HorasSemanales { get; set; }

        [MaxLength(50)]
        public string Semestre { get; set; } = string.Empty;

        [MaxLength(255)]
        public string Descripcion { get; set; } = string.Empty;
    }
}
