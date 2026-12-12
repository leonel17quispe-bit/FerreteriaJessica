using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace pe.com.ciberelectrik.mvc.Models
{
    [Table("movimiento_inventario")]
    public class MovimientoInventario
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Display(Name = "Código")]
        [Column("id_movimiento")]
        public int codigo { get; set; }

        [Display(Name = "Producto")]
        [Column("id_producto")]
        [Required(ErrorMessage = "Seleccione un producto.")]
        public int codproducto { get; set; }

        [ForeignKey(nameof(codproducto))]
        public virtual Producto? producto { get; set; }

        [Display(Name = "Usuario")]
        [Column("id_usuario")]
        [Required(ErrorMessage = "Seleccione un usuario.")]
        public int codusuario { get; set; }

        [ForeignKey(nameof(codusuario))]
        public virtual Usuario? usuario { get; set; }

        [Display(Name = "Tipo de movimiento")]
        [Column("tipo_movimiento")]
        [StringLength(20)]
        [Required(ErrorMessage = "Seleccione el tipo de movimiento.")]
        public string? tipomovimiento { get; set; }

        [Display(Name = "Cantidad")]
        [Column("cantidad")]
        [Required(ErrorMessage = "Ingrese la cantidad.")]
        [Range(1, 100000, ErrorMessage = "La cantidad debe ser mayor a 0.")]
        public int cantidad { get; set; }

        [Display(Name = "Fecha del movimiento")]
        [Column("fecha_movimiento")]
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public DateTime fechamovimiento { get; set; }

        [Display(Name = "Justificación")]
        [Column("justificacion")]
        [StringLength(255)]
        public string? justificacion { get; set; }
    }
}