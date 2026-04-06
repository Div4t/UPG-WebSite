using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UPG.Data;

namespace UPG.Controllers
{
    public class HorarioController : Controller
    {
        private readonly AppDbContext _db;
        public HorarioController(AppDbContext db) { _db = db; }

        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("UsuarioNombre") == null)
                return RedirectToAction("Login", "Account");

            var horario = _db.Horarios
                .Include(h => h.Materia)
                .OrderBy(h => h.HoraInicio)
                .ToList();

            return View(horario);
        }
    }
}
