using Microsoft.EntityFrameworkCore;
using SitioUsuarios.Data;
using SitioUsuarios.Models;
using SitioUsuarios.Services.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SitioUsuarios.Services
{
    public class AccesoService : IAccesoService
    {
        private readonly ApplicationDbContext _context;

        public AccesoService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Acceso>> ObtenerHabilitadosAsync()
        {
            return await _context.Accesos
                .Where(a => a.EstaHabilitado == true)
                .OrderBy(a => a.OrdenVisualizacion)
                .ToListAsync();
        }

        public async Task<List<Acceso>> ObtenerTodosAsync()
        {
            return await _context.Accesos
                .OrderBy(a => a.OrdenVisualizacion)
                .ToListAsync();
        }

        public async Task<Acceso> ObtenerPorIdAsync(int id)
        {
            return await _context.Accesos.FirstOrDefaultAsync(a => a.AccesoId == id);
        }
    }
}