namespace UPG.Models
{
    public class HorarioClase
    {
        public int Id { get; set; }
        public string Dia { get; set; } = string.Empty;       // Lunes, Martes...
        public TimeOnly HoraInicio { get; set; }
        public TimeOnly HoraFin { get; set; }
        public int MateriaId { get; set; }
        public string Aula { get; set; } = string.Empty;
        public string Docente { get; set; } = string.Empty;

        public Materia? Materia { get; set; }
    }
}
