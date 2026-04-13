namespace UPG.Models
{
    public class HorarioAdminViewModel
    {
        public List<HorarioClase> Horarios { get; set; } = new();
        public List<Usuario>      Alumnos  { get; set; } = new();
        public List<string>       Docentes { get; set; } = new();
        public List<string>       Areas    { get; set; } = new();
        public List<Materia>      Materias { get; set; } = new();

        // Filtros activos
        public string? FiltroDocente { get; set; }
        public int?    FiltroAlumnoId { get; set; }
        public string? FiltroArea    { get; set; }
    }
}
