using pe.com.ferreteriajessica.Models.simples;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace pe.com.ferreteriajessica.Models.Cruzadas
{
    [Table("auditoria_sistema")]
    public class AuditoriaSistema
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Display(Name = "Codigo")]
        [Column("id_auditoria")]
        public int codigo { get; set; }

        [Display(Name = "Tabla Modificada")]
        [Column("tabla_modificada")]
        [StringLength(50)]
        [Required]
        public string? tablaModificada { get; set; }

        [Display(Name = "Operacion")]
        [Column("operacion")]
        [StringLength(20)]
        [Required]
        public string? operacion { get; set; }

        [Display(Name = "Descripcion Cambio")]
        [Column("descripcion_cambio")]
        [Required]
        public string? descripcionCambio { get; set; }

        [Display(Name = "Fecha Registro")]
        [Column("fecha_registro")]
        public DateTime fechaRegistro { get; set; }

        // Clave foranea: usuarios (nullable en BD)
        [Column("id_usuario")]
        public int? id_usuario { get; set; }

        [ForeignKey("id_usuario")]
        [Display(Name = "Usuario")]
        public virtual Usuario? usuario { get; set; }
    }
}