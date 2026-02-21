using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SitioUsuarios.Models
{
    [Table("ACCESOS")]
    public class Acceso
    {
        [Key]
        [Column("ID_Acceso")]
        public int AccesoId { get; set; }

        [Required]
        [Column("Descripcion")]
        [StringLength(150)]
        public string AccesoDescripcion { get; set; }

        [Required]
        [Column("Col_Habilitado")]
        [StringLength(50)]
        public string ColumnaHabilitado { get; set; }

        [Required]
        [Column("Col_Grupo")]
        [StringLength(50)]
        public string ColumnaGrupo { get; set; }

        [Column("Habilitado")]
        public bool? EstaHabilitado { get; set; }

        [Column("Orden")]
        public int? OrdenVisualizacion { get; set; }
    }
}
