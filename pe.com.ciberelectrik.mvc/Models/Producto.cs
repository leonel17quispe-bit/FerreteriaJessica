using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace pe.com.ciberelectrik.mvc.Models
{
    [Table("productos")]
    public class Producto
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Display(Name = "Codigo")]
        [Column("id_producto")]
        public int codigo { get; set; }

        [Display(Name = "Nombre")]
        [Column("nombre_producto")]
        [StringLength(100, ErrorMessage = "Máximo 100 caracteres")]
        [Required(ErrorMessage = "Ingrese el nombre del producto")]
        public string? nombre { get; set; }

        [Display(Name = "Descripción técnica")]
        [Column("descripcion_tecnica")]
        [DataType(DataType.MultilineText)]
        public string? descripcion { get; set; }

        [Display(Name = "Precio de venta")]
        [Column("precio_venta", TypeName = "decimal(10,2)")]
        [Required(ErrorMessage = "Ingrese el precio")]
        [Range(0.01, 99999999.99, ErrorMessage = "El precio debe ser mayor a 0")]
        public decimal precio { get; set; }

        [Display(Name = "Stock actual")]
        [Column("stock_actual")]
        [Required(ErrorMessage = "Ingrese el stock actual")]
        [Range(0, 100000, ErrorMessage = "El stock debe ser 0 o mayor")]
        public int stockactual { get; set; }

        [Display(Name = "Stock mínimo")]
        [Column("stock_minimo")]
        [Required(ErrorMessage = "Ingrese el stock mínimo")]
        [Range(0, 100000, ErrorMessage = "El stock mínimo debe ser 0 o mayor")]
        public int stockminimo { get; set; }

        [Display(Name = "Estado")]
        [Column("estado")]
        [StringLength(20)]
        [RegularExpression("^(Activo|Inactivo)$", ErrorMessage = "El estado debe ser Activo o Inactivo.")]
        [Required(ErrorMessage = "El estado es obligatorio.")]
        public string? estado { get; set; } = "Activo";

        [Display(Name = "Categoria")]
        [Column("id_categoria")]
        [Required(ErrorMessage = "Seleccione una categoría")]
        public int codcat { get; set; }

        [ForeignKey(nameof(codcat))]
        public virtual Categoria? categoria { get; set; }
    }
}