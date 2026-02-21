using SitioUsuarios.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SitioUsuarios.Services.Interfaces
{
    public interface IAccesoService
    {
        Task<List<Acceso>> ObtenerHabilitadosAsync();
        Task<List<Acceso>> ObtenerTodosAsync();
        Task<Acceso> ObtenerPorIdAsync(int id);
    }
}
