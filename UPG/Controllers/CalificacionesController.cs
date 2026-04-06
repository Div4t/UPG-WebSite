using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UPG.Data;
using UPG.Models;

namespace UPG.Controllers
{
    public class CalificacionesController : Controller
    {
        private readonly AppDbContext _db;
        public CalificacionesController(AppDbContext db) { _db = db; }

        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("UsuarioNombre") == null)
                return RedirectToAction("Login", "Account");

            var email = HttpContext.Session.GetString("UsuarioEmail");
            var rol   = HttpContext.Session.GetString("UsuarioRol");

            var query = _db.Inscripciones
                .Include(i => i.Materia)
                .Include(i => i.Usuario)
                .AsQueryable();

            if (rol == "Admin")
            {
                // Admin solo ve alumnos, no sus propias calificaciones
                query = query.Where(i => i.Usuario!.Rol == "Alumno");
            }
            else if (rol == "Alumno")
            {
                var usuario = _db.Usuarios.FirstOrDefault(u => u.Email == email);
                if (usuario != null)
                    query = query.Where(i => i.UsuarioId == usuario.Id);
            }

            var lista = query.OrderBy(i => i.Usuario!.Nombre).ThenBy(i => i.Materia!.Nombre).ToList();
            return View(lista);
        }

        // GET: editar calificación (solo Admin)
        public IActionResult Editar(int id)
        {
            if (HttpContext.Session.GetString("UsuarioRol") != "Admin")
                return RedirectToAction("Index");

            var ins = _db.Inscripciones.Include(i => i.Materia).Include(i => i.Usuario).FirstOrDefault(i => i.Id == id);
            if (ins == null) return NotFound();

            return View(ins);
        }

        // POST: guardar calificación editada (solo Admin)
        [HttpPost]
        public IActionResult Editar(int id, decimal cal1, decimal cal2)
        {
            if (HttpContext.Session.GetString("UsuarioRol") != "Admin")
                return RedirectToAction("Index");

            var ins = _db.Inscripciones.Find(id);
            if (ins == null) return NotFound();

            ins.Calificacion1 = Math.Clamp(cal1, 0, 10);
            ins.Calificacion2 = Math.Clamp(cal2, 0, 10);
            ins.CalificacionFinal = Math.Round((ins.Calificacion1 + ins.Calificacion2) / 2, 1);

            _db.SaveChanges();
            TempData["Exito"] = "Calificación actualizada correctamente.";
            return RedirectToAction("Index");
        }
    }
}
