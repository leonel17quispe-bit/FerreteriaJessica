using pe.com.ferreteriajessica.Models.simples;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace pe.com.ferreteriajessica.Models.Cruzadas
{
    [Table("movimiento_inventario")]
    public class MovimientoInventario
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Display(Name = "Codigo")]
        [Column("id_movimiento")]
        public int codigo { get; set; }

        [Display(Name = "Tipo Movimiento")]
        [Column("tipo_movimiento")]
        [StringLength(20)]
        [Required]
        public string? tipoMovimiento { get; set; }

        [Display(Name = "Cantidad")]
        [Column("cantidad")]
        [Required]
        public int cantidad { get; set; }

        [Display(Name = "Fecha Movimiento")]
        [Column("fecha_movimiento")]
        public DateTime fechaMovimiento { get; set; }

        [Display(Name = "Justificacion")]
        [Column("justificacion")]
        [StringLength(255)]
        public string? justificacion { get; set; }

        // Clave foranea: productos
        [Required]
        [Column("id_producto")]
        public int id_producto { get; set; }

        [ForeignKey("id_producto")]
        [Display(Name = "Producto")]
        public virtual Producto? producto { get; set; }

        // Clave foranea: usuarios
        [Required]
        [Column("id_usuario")]
        public int id_usuario { get; set; }

        [ForeignKey("id_usuario")]
        [Display(Name = "Usuario")]
        public virtual Usuario? usuario { get; set; }
    }
}