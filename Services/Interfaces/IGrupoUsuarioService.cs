using SitioUsuarios.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SitioUsuarios.Services.Interfaces
{
    public interface IGrupoUsuarioService
    {
        Task<List<GrupoUsuario>> ObtenerTodosAsync();
        Task<GrupoUsuario> ObtenerPorIdAsync(int id);
    }
}
