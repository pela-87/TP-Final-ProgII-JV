using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SitioUsuarios.Models;
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;

namespace SitioUsuarios.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Acceso> Accesos { get; set; }
        public DbSet<GrupoUsuario> GrupoUsuarios { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Usuario>().HasIndex(e => e.UsuarioLogin).IsUnique();
            modelBuilder.Entity<Acceso>().HasIndex(e => e.AccesoDescripcion).IsUnique();
            modelBuilder.Entity<Acceso>().HasIndex(e => e.ColumnaHabilitado).IsUnique();
        }

        /* 
         ====================================================================
                         Manejo de la base de datos
         ====================================================================
        */

        public async Task<bool> InsertarUsuarioAsync(string login, string nombre, string mail, bool? esUnica, List<AccesoUsuarioDto> accesos)
        {
            try
            {
                var accesosJson = JsonSerializer.Serialize(accesos);
                var loginParam = new SqlParameter("@us_login", login);
                var nombreParam = new SqlParameter("@us_nombre", nombre);
                var mailParam = new SqlParameter("@mail", (object)mail ?? DBNull.Value);
                var unicaParam = new SqlParameter("@unica", (object)esUnica ?? DBNull.Value);
                var jsonParam = new SqlParameter("@accesosJson", accesosJson);

                await Database.ExecuteSqlRawAsync(
                    "EXEC sp_InsertarUsuario @us_login, @us_nombre, @mail, @unica, @accesosJson",
                    loginParam,
                    nombreParam,
                    mailParam,
                    unicaParam,
                    jsonParam
                );
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> ActualizarAccesosUsuarioAsync(string login, List<AccesoUsuarioDto> accesos)
        {
            try
            {
                var accesosJson = JsonSerializer.Serialize(accesos);
                var loginParam = new SqlParameter("@us_login", login);
                var jsonParam = new SqlParameter("@accesosJson", accesosJson);

                await Database.ExecuteSqlRawAsync(
                    "EXEC sp_ActualizarAccesosUsuario @us_login, @accesosJson",
                    loginParam,
                    jsonParam
                );
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> DarDeBajaUsuarioAsync(string login)
        {
            try
            {
                var loginParam = new SqlParameter("@us_login", login);
                await Database.ExecuteSqlRawAsync(
                    "EXEC sp_DarDeBajaUsuario @us_login",
                    loginParam
                );
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}