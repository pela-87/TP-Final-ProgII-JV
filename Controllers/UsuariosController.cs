using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using SitioUsuarios.Helpers;
using SitioUsuarios.Models;
using SitioUsuarios.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SitioUsuarios.Controllers
{
    public class UsuariosController : Controller
    {
        private readonly IUsuarioService _usuarioService;
        private readonly IAccesoService _accesoService;
        private readonly IGrupoUsuarioService _grupoService;
        private readonly ILogger<UsuariosController> _logger;

        public UsuariosController(
            IUsuarioService usuarioService,
            IAccesoService accesoService,
            IGrupoUsuarioService grupoService,
            ILogger<UsuariosController> logger)
        {
            _usuarioService = usuarioService;
            _accesoService = accesoService;
            _grupoService = grupoService;
            _logger = logger;
        }

        private bool VerificarSesion()
        {
            return HttpContext.Session.GetString("Usuario") != null;
        }

        public async Task<IActionResult> Alta()
        {
            if (!VerificarSesion())
                return RedirectToAction("Index", "Login");

            try
            {
                var model = new UsuarioViewModel
                {
                    Usuario = new Usuario(),
                    Grupos = await _grupoService.ObtenerTodosAsync(),
                    AccesosDisponibles = await ObtenerAccesosViewModelAsync(null)
                };

                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al cargar vista de alta.");
                return RedirectToAction("Index", "Home");
            }
        }

        [HttpPost]
        public async Task<IActionResult> VerificarUsuario(string usuario)
        {
            if (!VerificarSesion())
                return Json(new { success = false });

            try
            {
                if (string.IsNullOrWhiteSpace(usuario))
                {
                    return Json(new { existe = false, mensaje = "Usuario no puede estar vacío." });
                }

                var existe = await _usuarioService.UsuarioExisteAsync(usuario);
                return Json(new { existe });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al verificar usuario: {Usuario}.", usuario);
                return Json(new { existe = false, error = true });
            }
        }

        [HttpPost]
        public async Task<IActionResult> CrearUsuario([FromBody] UsuarioCrearDto dto)
        {
            if (!VerificarSesion())
                return Json(new { success = false, mensaje = "Sesión expirada" });

            try
            {
                if (!ModelState.IsValid)
                {
                    var errores = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();

                    _logger.LogWarning("Hubo un problema al crear usuario: {Errores}.", string.Join(", ", errores));

                    return Json(new { success = false, errores });
                }

                var usuario = new Usuario
                {
                    UsuarioLogin = dto.UsuarioLogin,
                    UsuarioNombre = dto.UsuarioNombre,
                    UsuarioMail = dto.UsuarioMail,
                    EsUnica = dto.EsUnica
                };

                var resultado = await _usuarioService.CrearUsuarioAsync(usuario, dto.Accesos);
                return Json(new { success = resultado });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear usuario: {Usuario}.", dto?.UsuarioLogin);
                return Json(new { success = false, mensaje = "Error al crear usuario." });
            }
        }

        public async Task<IActionResult> Modificar()
        {
            if (!VerificarSesion())
                return RedirectToAction("Index", "Login");

            try
            {
                var (usuarios, _) = await _usuarioService.ListarConPaginacionAsync("", 1, 1000);

                var model = new UsuarioViewModel
                {
                    Usuarios = usuarios,
                    Grupos = await _grupoService.ObtenerTodosAsync()
                };

                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al cargar vista de modificar.");
                return RedirectToAction("Index", "Home");
            }
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerUsuario(string login)
        {
            if (!VerificarSesion())
                return Json(new { success = false });

            try
            {
                if (string.IsNullOrWhiteSpace(login))
                {
                    return Json(new { success = false, mensaje = "Login requerido." });
                }

                var usuario = await _usuarioService.ObtenerPorLoginAsync(login);
                if (usuario == null)
                    return Json(new { success = false, mensaje = "Usuario no encontrado." });

                var accesosViewModel = await ObtenerAccesosViewModelAsync(usuario);

                return Json(new 
                {
                    success = true,
                    usuario = new
                    {
                        usuarioLogin = usuario.UsuarioLogin,
                        usuarioNombre = usuario.UsuarioNombre,
                        usuarioMail = usuario.UsuarioMail ?? "",
                        esUnica = usuario.EsUnica.GetValueOrDefault(false)
                    },
                    accesos = accesosViewModel.Select(a => new
                    {
                        accesoId = a.AccesoId,
                        descripcion = a.Descripcion,
                        columnaHabilitado = a.ColumnaHabilitado,
                        columnaGrupo = a.ColumnaGrupo,
                        usuarioTieneAcceso = a.UsuarioTieneAcceso,
                        grupoAsignado = a.GrupoAsignado,
                        orden = a.Orden
                    })
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener usuario: {Login}.", login);
                return Json(new { success = false, mensaje = "Error al obtener usuario." });
            }
        }

        [HttpPost]
        public async Task<IActionResult> ActualizarUsuario([FromBody] UsuarioModificarDto dto)
        {
            if (!VerificarSesion())
                return Json(new { success = false, mensaje = "Sesión expirada." });

            try
            {
                if (!ModelState.IsValid)
                {
                    var errores = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();

                    return Json(new { success = false, errores });
                }

                var usuario = new Usuario
                {
                    UsuarioLogin = dto.UsuarioLogin,
                    UsuarioNombre = dto.UsuarioNombre,
                    UsuarioMail = dto.UsuarioMail,
                    EsUnica = dto.EsUnica
                };

                var resultado = await _usuarioService.ModificarUsuarioAsync(usuario, dto.Accesos);
                return Json(new { success = resultado });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar usuario: {Usuario}.", dto?.UsuarioLogin);
                return Json(new { success = false, mensaje = "Error al actualizar usuario." });
            }
        }

        public async Task<IActionResult> Baja()
        {
            if (!VerificarSesion())
                return RedirectToAction("Index", "Login");

            try
            {
                var usuarios = await _usuarioService.ObtenerListaNombresAsync();
                return View(usuarios);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al cargar vista de baja.");
                return RedirectToAction("Index", "Home");
            }
        }

        [HttpPost]
        public async Task<IActionResult> EliminarUsuario(string login)
        {
            if (!VerificarSesion())
                return Json(new { success = false });

            try
            {
                if (string.IsNullOrWhiteSpace(login))
                {
                    return Json(new { success = false, mensaje = "Login requerido" });
                }

                var resultado = await _usuarioService.DarDeBajaAsync(login);
                return Json(new { success = resultado });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar usuario: {Login}.", login);
                return Json(new { success = false, mensaje = "Error al eliminar usuario." });
            }
        }

        public async Task<IActionResult> BlanquearClave()
        {
            if (!VerificarSesion())
                return RedirectToAction("Index", "Login");

            try
            {
                var usuarios = await _usuarioService.ObtenerListaNombresAsync();
                return View(usuarios);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al cargar vista de blanquear clave.");
                return RedirectToAction("Index", "Home");
            }
        }

        [HttpPost]
        public async Task<IActionResult> ResetearClave(string login)
        {
            if (!VerificarSesion())
                return Json(new { success = false });

            try
            {
                if (string.IsNullOrWhiteSpace(login))
                {
                    return Json(new { success = false, mensaje = "Login requerido." });
                }

                var resultado = await _usuarioService.BlanquearClaveAsync(login);
                return Json(new { success = resultado });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al resetear clave de usuario: {Login}.", login);
                return Json(new { success = false, mensaje = "Error al blanquear clave." });
            }
        }

        public async Task<IActionResult> Listar(string busqueda = "", int pagina = 1)
        {
            if (!VerificarSesion())
                return RedirectToAction("Index", "Login");

            try
            {
                int registrosPorPagina = 10;
                var (usuarios, total) = await _usuarioService.ListarConPaginacionAsync(busqueda, pagina, registrosPorPagina);

                ViewBag.PaginaActual = pagina;
                ViewBag.TotalPaginas = (int)Math.Ceiling((double)total / registrosPorPagina);
                ViewBag.Busqueda = busqueda;
                ViewBag.AccesosDisponibles = await _accesoService.ObtenerHabilitadosAsync();

                return View(usuarios);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al listar usuarios - Página: {Pagina}.", pagina);
                return RedirectToAction("Index", "Home");
            }
        }

        private async Task<List<AccesoViewModel>> ObtenerAccesosViewModelAsync(Usuario usuario)
        {
            var accesos = await _accesoService.ObtenerHabilitadosAsync();
            var result = new List<AccesoViewModel>();

            foreach (var acceso in accesos)
            {
                var accesoVm = new AccesoViewModel
                {
                    AccesoId = acceso.AccesoId,
                    Descripcion = acceso.AccesoDescripcion,
                    ColumnaHabilitado = acceso.ColumnaHabilitado,
                    ColumnaGrupo = acceso.ColumnaGrupo,
                    Orden = acceso.OrdenVisualizacion ?? 0,
                    UsuarioTieneAcceso = false,
                    GrupoAsignado = 0
                };

                if (usuario != null)
                {
                    accesoVm.UsuarioTieneAcceso = ReflectionHelper.ObtenerBoolPorColumna(usuario, acceso.ColumnaHabilitado);
                    accesoVm.GrupoAsignado = ReflectionHelper.ObtenerIntPorColumna(usuario, acceso.ColumnaGrupo);
                }

                result.Add(accesoVm);
            }
            return result;
        }
    }
}
