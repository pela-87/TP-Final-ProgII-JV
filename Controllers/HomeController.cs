using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace SitioUsuarios.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("Usuario") == null)
            {
                return RedirectToAction("Index", "Login");
            }

            return View();
        }
    }
}
