namespace UPG.Models
{
    public class Inscripcion
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public int MateriaId { get; set; }
        public decimal Calificacion1 { get; set; }  // Parcial 1
        public decimal Calificacion2 { get; set; }  // Parcial 2
        public decimal CalificacionFinal { get; set; }

        public Usuario? Usuario { get; set; }
        public Materia? Materia { get; set; }
    }
}
