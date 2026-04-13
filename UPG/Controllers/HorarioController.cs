using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UPG.Data;
using UPG.Models;

namespace UPG.Controllers
{
    public class HorarioController : Controller
    {
        private readonly AppDbContext _db;
        public HorarioController(AppDbContext db) { _db = db; }

        private string? Rol => HttpContext.Session.GetString("UsuarioRol");

        public IActionResult Index(string? aula, string? area, int? materiaId)
        {
            if (HttpContext.Session.GetString("UsuarioNombre") == null)
                return RedirectToAction("Login", "Account");

            if (Rol == "Admin")
                return RedirectToAction("Admin");

            var nombre = HttpContext.Session.GetString("UsuarioNombre")!;

            var query = _db.Horarios
                .Include(h => h.Materia)
                .AsEnumerable();

            // Docentes solo ven sus propias clases
            if (Rol == "Docente")
                query = query.Where(h => h.Docente == nombre);

            // Filtros opcionales
            if (!string.IsNullOrEmpty(aula))
                query = query.Where(h => h.Aula == aula);

            if (!string.IsNullOrEmpty(area))
                query = query.Where(h => h.Materia?.Area == area);

            if (materiaId.HasValue)
                query = query.Where(h => h.MateriaId == materiaId.Value);

            var horario = query.OrderBy(h => h.HoraInicio).ToList();

            // Datos para los filtros (del conjunto sin filtrar del docente)
            var base_ = _db.Horarios.Include(h => h.Materia).AsEnumerable();
            if (Rol == "Docente")
                base_ = base_.Where(h => h.Docente == nombre);

            ViewBag.Aulas    = base_.Select(h => h.Aula).Distinct().OrderBy(a => a).ToList();
            ViewBag.Areas    = base_.Select(h => h.Materia?.Area ?? "").Distinct().OrderBy(a => a).ToList();
            ViewBag.Materias = base_.Select(h => h.Materia).DistinctBy(m => m?.Id).OrderBy(m => m?.Nombre).ToList();
            ViewBag.FiltroAula     = aula;
            ViewBag.FiltroArea     = area;
            ViewBag.FiltroMateriaId = materiaId;
            ViewBag.EsDocente = Rol == "Docente";

            return View(horario);
        }

        // GET /Horario/Admin
        public IActionResult Admin(string? docente, int? alumnoId, string? area)
        {
            if (HttpContext.Session.GetString("UsuarioNombre") == null)
                return RedirectToAction("Login", "Account");
            if (Rol != "Admin") return RedirectToAction("Index");

            var todosHorarios = _db.Horarios
                .Include(h => h.Materia)
                .OrderBy(h => h.Dia).ThenBy(h => h.HoraInicio)
                .ToList();

            // Aplicar filtros
            var horariosFiltrados = todosHorarios.AsEnumerable();

            if (!string.IsNullOrEmpty(area))
                horariosFiltrados = horariosFiltrados
                    .Where(h => h.Materia?.Area == area);

            if (!string.IsNullOrEmpty(docente))
                horariosFiltrados = horariosFiltrados
                    .Where(h => h.Docente == docente);

            if (alumnoId.HasValue)
            {
                var materiasAlumno = _db.Inscripciones
                    .Where(i => i.UsuarioId == alumnoId.Value)
                    .Select(i => i.MateriaId)
                    .ToHashSet();
                horariosFiltrados = horariosFiltrados
                    .Where(h => materiasAlumno.Contains(h.MateriaId));
            }

            var vm = new HorarioAdminViewModel
            {
                Horarios      = horariosFiltrados.ToList(),
                Alumnos       = _db.Usuarios.Where(u => u.Rol == "Alumno").OrderBy(u => u.Nombre).ToList(),
                Docentes      = todosHorarios.Select(h => h.Docente).Distinct().OrderBy(d => d).ToList(),
                Areas         = _db.Materias.Select(m => m.Area).Distinct().OrderBy(a => a).ToList(),
                Materias      = _db.Materias.OrderBy(m => m.Nombre).ToList(),
                FiltroDocente = docente,
                FiltroAlumnoId = alumnoId,
                FiltroArea    = area,
            };

            return View(vm);
        }

        // POST /Horario/Crear
        [HttpPost]
        public IActionResult Crear(HorarioClase h)
        {
            if (HttpContext.Session.GetString("UsuarioNombre") == null)
                return RedirectToAction("Login", "Account");
            if (Rol != "Admin") return Forbid();

            _db.Horarios.Add(h);
            _db.SaveChanges();
            TempData["Exito"] = "Clase agregada correctamente.";
            return RedirectToAction("Admin");
        }

        // POST /Horario/Editar
        [HttpPost]
        public IActionResult Editar(HorarioClase h)
        {
            if (HttpContext.Session.GetString("UsuarioNombre") == null)
                return RedirectToAction("Login", "Account");
            if (Rol != "Admin") return Forbid();

            var existente = _db.Horarios.Find(h.Id);
            if (existente == null) return NotFound();

            existente.Dia        = h.Dia;
            existente.HoraInicio = h.HoraInicio;
            existente.HoraFin    = h.HoraFin;
            existente.MateriaId  = h.MateriaId;
            existente.Aula       = h.Aula;
            existente.Docente    = h.Docente;

            _db.SaveChanges();
            TempData["Exito"] = "Clase actualizada correctamente.";
            return RedirectToAction("Admin");
        }

        // POST /Horario/Eliminar
        [HttpPost]
        public IActionResult Eliminar(int id)
        {
            if (HttpContext.Session.GetString("UsuarioNombre") == null)
                return RedirectToAction("Login", "Account");
            if (Rol != "Admin") return Forbid();

            var h = _db.Horarios.Find(id);
            if (h == null) return NotFound();

            _db.Horarios.Remove(h);
            _db.SaveChanges();
            TempData["Exito"] = "Clase eliminada correctamente.";
            return RedirectToAction("Admin");
        }
    }
}
