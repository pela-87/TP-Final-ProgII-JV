using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SitioUsuarios.Data;
using SitioUsuarios.Models;
using SitioUsuarios.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SitioUsuarios.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<UsuarioService> _logger;
        private readonly AppSettings _settings;

        public UsuarioService(ApplicationDbContext context, ILogger<UsuarioService> logger, IOptions<AppSettings> settings)
        {
            _context = context;
            _logger = logger;
            _settings = settings.Value;
        }

        public async Task<Usuario> ValidarLoginAsync(string usuario, string clave)
        {
            try
            {
                var claveEncriptada = MD5Helper.Encriptar(clave);

                var usuarioValidado = await _context.Usuarios
                    .Where(u => u.UsuarioLogin == usuario
                             && u.UsuarioPass == claveEncriptada
                             && u.HabilitadoSitios == true
                             && u.GrupoSitios == _settings.GrupoSitiosDefault)
                    .FirstOrDefaultAsync();

                if (usuarioValidado != null)
                {
                    _logger.LogInformation("Login exitoso para el usuario: {Usuario}.", usuario);
                }
                else
                {
                    _logger.LogWarning("El login fallo en el usuario: {Usuario}.", usuario);
                }

                return usuarioValidado;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al validar login para el usuario: {Usuario}.", usuario);
                throw;
            }
        }

        public async Task<bool> UsuarioExisteAsync(string usuario)
        {
            try
            {
                return await _context.Usuarios.AnyAsync(u => u.UsuarioLogin == usuario);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al verificar la existencia del usuario: {Usuario}.", usuario);
                throw;
            }
        }

        public async Task<bool> CrearUsuarioAsync(Usuario usuario, List<AccesoUsuarioDto> accesos)
        {
            try
            {
                // Validaciones de negocio
                if (string.IsNullOrWhiteSpace(usuario.UsuarioLogin) || usuario.UsuarioLogin.Length < 3)
                {
                    _logger.LogWarning("Intento de crear usuario con nombre de usuario inválido: {Login}.", usuario.UsuarioLogin);
                    return false;
                }

                if (string.IsNullOrWhiteSpace(usuario.UsuarioNombre) || usuario.UsuarioNombre.Length < 5)
                {
                    _logger.LogWarning("Intento de crear usuario con nombre de usuario inválido: {Nombre}.", usuario.UsuarioNombre);
                    return false;
                }

                // Verificar que no exista el usuario
                var existe = await _context.Usuarios.AnyAsync(u => u.UsuarioLogin == usuario.UsuarioLogin);
                if (existe)
                {
                    _logger.LogWarning("Error. Ya existe el nombre de usuario: {Login}.", usuario.UsuarioLogin);
                    return false;
                }

                var resultado = await _context.InsertarUsuarioAsync(
                    usuario.UsuarioLogin,
                    usuario.UsuarioNombre,
                    usuario.UsuarioMail,
                    usuario.EsUnica,
                    accesos
                );

                if (resultado)
                {
                    _logger.LogInformation("Usuario creado exitosamente: {Usuario}.", usuario.UsuarioLogin);
                }
                else
                {
                    _logger.LogWarning("No se pudo crear el usuario: {Usuario}.", usuario.UsuarioLogin);
                }

                return resultado;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear usuario: {Usuario}.", usuario.UsuarioLogin);
                return false;
            }
        }

        public async Task<Usuario> ObtenerPorLoginAsync(string login)
        {
            try
            {
                return await _context.Usuarios.FirstOrDefaultAsync(u => u.UsuarioLogin == login);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener usuario: {Login}.", login);
                throw;
            }
        }

        public async Task<bool> ModificarUsuarioAsync(Usuario usuario, List<AccesoUsuarioDto> accesos)
        {
            try
            {

                var usuarioExistente = await _context.Usuarios
                    .FirstOrDefaultAsync(u => u.UsuarioLogin == usuario.UsuarioLogin);

                if (usuarioExistente == null)
                {
                    _logger.LogWarning("Usuario no encontrado para modificar: {Usuario}.", usuario.UsuarioLogin);
                    return false;
                }

                usuarioExistente.UsuarioNombre = usuario.UsuarioNombre;
                usuarioExistente.UsuarioMail = usuario.UsuarioMail;
                usuarioExistente.EsUnica = usuario.EsUnica;

                await _context.SaveChangesAsync();

                if (accesos != null && accesos.Any())
                {
                    await _context.ActualizarAccesosUsuarioAsync(usuario.UsuarioLogin, accesos);
                }

                _logger.LogInformation("Usuario modificado exitosamente: {Usuario}.", usuario.UsuarioLogin);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al modificar usuario: {Usuario}.", usuario.UsuarioLogin);
                return false;
            }
        }

        public async Task<bool> DarDeBajaAsync(string login)
        {
            try
            {

                var resultado = await _context.DarDeBajaUsuarioAsync(login);

                if (resultado)
                {
                    _logger.LogInformation("Usuario dado de baja exitosamente: {Login}.", login);
                }
                else
                {
                    _logger.LogWarning("No se pudo dar de baja el usuario: {Login}.", login);
                }

                return resultado;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al dar de baja usuario: {Login}.", login);
                return false;
            }
        }

        public async Task<bool> BlanquearClaveAsync(string login)
        {
            try
            {                
                var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.UsuarioLogin == login);

                if (usuario == null)
                {
                    _logger.LogWarning("Usuario no encontrado para blanquear clave: {Login}.", login);
                    return false;
                }

                usuario.UsuarioPass = null;
                var resultado = await _context.SaveChangesAsync();

                if (resultado > 0)
                {
                    _logger.LogInformation("Se blanqueo la clave exitosamente del usuario: {Login}.", login);
                }

                return resultado > 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al blanquear clave del usuario: {Login}.", login);
                return false;

            }
        }

        public async Task<(List<Usuario> usuarios, int total)> ListarConPaginacionAsync(string busqueda, int pagina, int porPagina)
        {
            try
            {
                var query = _context.Usuarios.AsQueryable();

                if (!string.IsNullOrEmpty(busqueda))
                {
                    query = query.Where(u => u.UsuarioLogin.Contains(busqueda)
                                          || u.UsuarioNombre.Contains(busqueda)
                                          || u.UsuarioMail.Contains(busqueda));
                }

                var total = await query.CountAsync();
                var usuarios = await query
                    .OrderBy(u => u.UsuarioLogin)
                    .Skip((pagina - 1) * porPagina)
                    .Take(porPagina)
                    .ToListAsync();

                return (usuarios, total);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al listar usuarios - Página: {Pagina}.", pagina);
                throw;
            }
        }

        public async Task<List<string>> ObtenerListaNombresAsync()
        {
            try
            {
                return await _context.Usuarios
                    .OrderBy(u => u.UsuarioLogin)
                    .Select(u => u.UsuarioLogin)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener lista de nombres de usuarios.");
                throw;
            }
        }
    }
}