using Microsoft.EntityFrameworkCore;
using SitioUsuarios.Data;
using SitioUsuarios.Models;
using SitioUsuarios.Services.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SitioUsuarios.Services
{
    public class GrupoUsuarioService : IGrupoUsuarioService
    {
        private readonly ApplicationDbContext _context;

        public GrupoUsuarioService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<GrupoUsuario>> ObtenerTodosAsync()
        {
            return await _context.GrupoUsuarios
                .OrderBy(g => g.GrupoDescripcion)
                .ToListAsync();
        }

        public async Task<GrupoUsuario> ObtenerPorIdAsync(int id)
        {
            return await _context.GrupoUsuarios.FirstOrDefaultAsync(g => g.GrupoId == id);
        }
    }
}