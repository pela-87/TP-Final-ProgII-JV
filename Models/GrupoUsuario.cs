using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SitioUsuarios.Models
{
    [Table("GRUPO_USUARIOS")]
    public class GrupoUsuario
    {
        [Key]
        [Column("GRUPO_USUARIOS_ID")]
        public int GrupoId { get; set; }

        [Required]
        [Column("DESCRIPCION")]
        [StringLength(25)]
        public string GrupoDescripcion { get; set; }

        [Column("PAGINA_DEFAULT")]
        [StringLength(25)]
        public string PaginaDefault { get; set; }
    }
}
