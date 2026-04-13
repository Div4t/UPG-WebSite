using Microsoft.AspNetCore.Mvc;
using UPG.Data;
using UPG.Models;

namespace UPG.Controllers
{
    public class MateriasController : Controller
    {
        private readonly AppDbContext _db;

        public MateriasController(AppDbContext db)
        {
            _db = db;
        }

        private bool EsAdmin() => HttpContext.Session.GetString("UsuarioRol") == "Admin";

        private IActionResult VerificarSesion()
        {
            if (HttpContext.Session.GetString("UsuarioNombre") == null)
                return RedirectToAction("Login", "Account");
            return null!;
        }

        public IActionResult Index()
        {
            var redir = VerificarSesion();
            if (redir != null) return redir;

            var materias = _db.Materias.OrderBy(m => m.Semestre).ThenBy(m => m.Area).ToList();
            return View(materias);
        }

        [HttpPost]
        public IActionResult Crear(Materia materia)
        {
            var redir = VerificarSesion();
            if (redir != null) return redir;
            if (!EsAdmin()) return Forbid();

            if (ModelState.IsValid)
            {
                _db.Materias.Add(materia);
                _db.SaveChanges();
                TempData["Exito"] = "Materia agregada correctamente.";
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Editar(Materia materia)
        {
            var redir = VerificarSesion();
            if (redir != null) return redir;
            if (!EsAdmin()) return Forbid();

            var existente = _db.Materias.Find(materia.Id);
            if (existente == null) return NotFound();

            existente.Nombre = materia.Nombre;
            existente.Clave = materia.Clave;
            existente.Area = materia.Area;
            existente.Creditos = materia.Creditos;
            existente.HorasSemanales = materia.HorasSemanales;
            existente.Semestre = materia.Semestre;
            existente.Descripcion = materia.Descripcion;

            _db.SaveChanges();
            TempData["Exito"] = "Materia actualizada correctamente.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Eliminar(int id)
        {
            var redir = VerificarSesion();
            if (redir != null) return redir;
            if (!EsAdmin()) return Forbid();

            var materia = _db.Materias.Find(id);
            if (materia == null) return NotFound();

            _db.Materias.Remove(materia);
            _db.SaveChanges();
            TempData["Exito"] = "Materia eliminada correctamente.";
            return RedirectToAction("Index");
        }
    }
}
