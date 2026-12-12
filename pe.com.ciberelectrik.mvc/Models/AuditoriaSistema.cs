using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace pe.com.ciberelectrik.mvc.Models
{
    [Table("auditoria_sistema")]
    public class AuditoriaSistema
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Display(Name = "Código")]
        [Column("id_auditoria")]
        public int codigo { get; set; }

        [Display(Name = "Usuario")]
        [Column("id_usuario")]
        public int? codusuario { get; set; }

        [ForeignKey(nameof(codusuario))]
        public virtual Usuario? usuario { get; set; }

        [Display(Name = "Tabla modificada")]
        [Column("tabla_modificada")]
        [StringLength(50)]
        [Required(ErrorMessage = "Ingrese la tabla modificada.")]
        public string? tabla { get; set; }

        [Display(Name = "Operación")]
        [Column("operacion")]
        [StringLength(20)]
        [Required(ErrorMessage = "Ingrese la operación.")]
        public string? operacion { get; set; }

        [Display(Name = "Descripción del cambio")]
        [Column("descripcion_cambio")]
        [Required(ErrorMessage = "Ingrese la descripción del cambio.")]
        public string? descripcion { get; set; }

        [Display(Name = "Fecha de registro")]
        [Column("fecha_registro")]
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public DateTime fecharegistro { get; set; }
    }
}