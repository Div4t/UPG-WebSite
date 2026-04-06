using System.ComponentModel.DataAnnotations;

namespace UPG.Models
{
    public class Usuario
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MaxLength(255)]
        public string Password { get; set; } = string.Empty;

        [MaxLength(50)]
        public string Rol { get; set; } = "Alumno"; // Admin, Docente, Alumno
    }
}
