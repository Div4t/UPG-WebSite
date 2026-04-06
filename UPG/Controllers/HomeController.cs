using Microsoft.AspNetCore.Mvc;

namespace UPG.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("UsuarioNombre") == null)
                return RedirectToAction("Login", "Account");

            return View();
        }

        public IActionResult Error()
        {
            return View();
        }
    }
}
