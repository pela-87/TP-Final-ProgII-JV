using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SitioUsuarios.Models
{
    public class UsuarioViewModel
    {
        public Usuario Usuario { get; set; }
        public List<GrupoUsuario> Grupos { get; set; }
        public List<Usuario> Usuarios { get; set; }
        public List<AccesoViewModel> AccesosDisponibles { get; set; }
    }

    public class AccesoViewModel
    {
        public int AccesoId { get; set; }
        public string Descripcion { get; set; }
        public string ColumnaHabilitado { get; set; }
        public string ColumnaGrupo { get; set; }
        public bool UsuarioTieneAcceso { get; set; }
        public int GrupoAsignado { get; set; }
        public int Orden { get; set; }
    }

    public class AccesoUsuarioDto
    {
        [Required(ErrorMessage = "La columna habilitado es requerida")]
        public string ColumnaHabilitado { get; set; }

        [Required(ErrorMessage = "La columna grupo es requerida")]
        public string ColumnaGrupo { get; set; }
        public bool Valor { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "El grupo debe ser un n˙mero v·lido")]
        public int Grupo { get; set; }
    }

    public class UsuarioCrearDto
    {
        [Required(ErrorMessage = "El nombre de usuario es obligatorio")]
        [StringLength(20, MinimumLength = 3, ErrorMessage = "El usuario debe tener entre 3 y 20 caracteres")]
        [RegularExpression(@"^[a-zA-Z0-9_]+$", ErrorMessage = "El usuario solo puede contener letras, n˙meros y guiones bajos")]
        public string UsuarioLogin { get; set; }

        [Required(ErrorMessage = "El nombre completo es obligatorio")]
        [StringLength(100, MinimumLength = 5, ErrorMessage = "El nombre debe tener entre 5 y 100 caracteres")]
        [RegularExpression(@"^[a-zA-Z·ÈÌÛ˙¡…Õ”⁄Ò—\s]+$", ErrorMessage = "El nombre solo puede contener letras y espacios")]
        public string UsuarioNombre { get; set; }

        [EmailAddress(ErrorMessage = "Debe ingresar un email v·lido")]
        [StringLength(100, ErrorMessage = "El email no puede superar los 100 caracteres")]
        public string UsuarioMail { get; set; }
        public bool EsUnica { get; set; }

        [Required(ErrorMessage = "Debe configurar al menos un acceso")]
        [MinLength(1, ErrorMessage = "Debe seleccionar al menos un acceso")]
        public List<AccesoUsuarioDto> Accesos { get; set; }
    }

    public class UsuarioModificarDto
    {
        [Required]
        public string UsuarioLogin { get; set; }

        [Required(ErrorMessage = "El nombre completo es obligatorio")]
        [StringLength(100, MinimumLength = 5, ErrorMessage = "El nombre debe tener entre 5 y 100 caracteres")]
        [RegularExpression(@"^[a-zA-Z·ÈÌÛ˙¡…Õ”⁄Ò—\s]+$", ErrorMessage = "El nombre solo puede contener letras y espacios")]
        public string UsuarioNombre { get; set; }

        [EmailAddress(ErrorMessage = "Debe ingresar un email v·lido")]
        [StringLength(100, ErrorMessage = "El email no puede superar los 100 caracteres")]
        public string UsuarioMail { get; set; }
        public bool EsUnica { get; set; }

        [Required(ErrorMessage = "Debe configurar al menos un acceso")]
        public List<AccesoUsuarioDto> Accesos { get; set; }
    }
}
