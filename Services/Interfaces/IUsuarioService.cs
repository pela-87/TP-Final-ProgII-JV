using SitioUsuarios.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SitioUsuarios.Services.Interfaces
{
    public interface IUsuarioService
    {
        Task<Usuario> ValidarLoginAsync(string usuario, string clave);
        Task<bool> UsuarioExisteAsync(string usuario);
        Task<bool> CrearUsuarioAsync(Usuario usuario, List<AccesoUsuarioDto> accesos);
        Task<Usuario> ObtenerPorLoginAsync(string login);
        Task<bool> ModificarUsuarioAsync(Usuario usuario, List<AccesoUsuarioDto> accesos);
        Task<bool> DarDeBajaAsync(string login);
        Task<bool> BlanquearClaveAsync(string login);
        Task<(List<Usuario> usuarios, int total)> ListarConPaginacionAsync(string busqueda, int pagina, int porPagina);
        Task<List<string>> ObtenerListaNombresAsync();
    }
}
