using pe.com.ferreteriajessica.Models.simples;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace pe.com.ferreteriajessica.Models.Cruzadas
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
        [StringLength(100)]
        [Required]
        public string? nombre { get; set; }

        [Display(Name = "Descripcion Tecnica")]
        [Column("descripcion_tecnica")]
        public string? descripcionTecnica { get; set; }

        [Display(Name = "Precio Venta")]
        [Column("precio_venta", TypeName = "decimal(10,2)")]
        [Required]
        public decimal precioVenta { get; set; }

        [Display(Name = "Stock Actual")]
        [Column("stock_actual")]
        [Required]
        public int stockActual { get; set; }

        [Display(Name = "Stock Minimo")]
        [Column("stock_minimo")]
        [Required]
        public int stockMinimo { get; set; }

        [Display(Name = "Estado")]
        [Column("estado")]
        [StringLength(20)]
        [Required]
        public string? estado { get; set; }

        // Clave foranea: categorias
        [Required]
        [Column("id_categoria")]
        public int id_categoria { get; set; }

        [ForeignKey("id_categoria")]
        [Display(Name = "Categoria")]
        public virtual Categoria? categoria { get; set; }
    }
}