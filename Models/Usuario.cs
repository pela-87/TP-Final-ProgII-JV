using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SitioUsuarios.Models
{
    [Table("USUARIOS")]
    public class Usuario
    {
        [Key]
        [Column("USUARIO_ID")]
        public int UsuarioId { get; set; }

        [Required(ErrorMessage = "El login es obligatorio")]
        [StringLength(20, MinimumLength = 3, ErrorMessage = "El login debe tener entre 3 y 20 caracteres")]
        [Column("Us_Login")]
        public string UsuarioLogin { get; set; }

        [Column("Us_Pass")]
        [StringLength(100)]
        public string UsuarioPass { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100, MinimumLength = 5, ErrorMessage = "El nombre debe tener entre 5 y 100 caracteres")]
        [Column("Us_Nombre")]
        public string UsuarioNombre { get; set; }

        [EmailAddress(ErrorMessage = "El formato del email no es válido")]
        [Column("mail")]
        [StringLength(100)]
        public string UsuarioMail { get; set; }

        [Column("habilitado_sitios")]
        public bool? HabilitadoSitios { get; set; }

        [Column("grupo_sitios")]
        public int? GrupoSitios { get; set; }

        [Column("Unica")]
        public bool? EsUnica { get; set; }

        [Column("GRUPO_USUARIOS_ID")]
        public int? GrupoUsuariosId { get; set; }

        [Column("habilitado")]
        public bool? Habilitado { get; set; }

        [Column("habilitadoBBPS")]
        public bool? HabilitadoBBPS { get; set; }

        [Column("GRUPO_USUARIOS_ID_REC")]
        public int? GrupoUsuariosIdRec { get; set; }

        [Column("habilitadoReclamos")]
        public bool? HabilitadoReclamos { get; set; }

        [Column("GRUPO_USUARIOS_ID_TROKIN")]
        public int? GrupoUsuariosIdTrokin { get; set; }

        [Column("habilitadoTrokin")]
        public bool? HabilitadoTrokin { get; set; }

        [Column("appMailingEnvioLote")]
        public bool? AppMailingEnvioLote { get; set; }

        [Column("appMailingEnvioIndividual")]
        public bool? AppMailingEnvioIndividual { get; set; }

        [Column("GRUPO_USUARIOS_ID_TROKINNC")]
        public int? GrupoUsuariosIdTrokinNC { get; set; }

        [Column("habilitadoTrokinNC")]
        public bool? HabilitadoTrokinNC { get; set; }

        [Column("habilitadoSPS")]
        public bool? HabilitadoSPS { get; set; }
    }
}
