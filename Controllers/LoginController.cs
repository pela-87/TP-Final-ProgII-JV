using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SitioUsuarios.Services.Interfaces;
using System.Threading.Tasks;

namespace SitioUsuarios.Controllers
{
    public class LoginController : Controller
    {
        private readonly IUsuarioService _usuarioService;

        public LoginController(IUsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("Usuario") != null)
            {
                return RedirectToAction("Index", "Home");
            }

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Ingresar(string usuario, string clave)
        {
            var usuarioValidado = await _usuarioService.ValidarLoginAsync(usuario, clave);

            if (usuarioValidado != null)
            {
                HttpContext.Session.SetString("Usuario", usuarioValidado.UsuarioLogin);
                HttpContext.Session.SetString("NombreCompleto", usuarioValidado.UsuarioNombre);
                return Json(new { success = true });
            }

            return Json(new { success = false });
        }

        public IActionResult CerrarSesion()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index");
        }
    }
}
