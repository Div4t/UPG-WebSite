using Microsoft.AspNetCore.Mvc;
using UPG.Data;

namespace UPG.Controllers
{
    public class MateriasController : Controller
    {
        private readonly AppDbContext _db;

        public MateriasController(AppDbContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("UsuarioNombre") == null)
                return RedirectToAction("Login", "Account");

            var materias = _db.Materias.OrderBy(m => m.Semestre).ThenBy(m => m.Area).ToList();
            return View(materias);
        }
    }
}
