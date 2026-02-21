namespace SitioUsuarios.Models
{
    public class AppSettings
    {
        public int GrupoSitiosDefault { get; set; }
        public int SessionTimeoutMinutes { get; set; }
        public int PasswordHashIterations { get; set; }
    }
}