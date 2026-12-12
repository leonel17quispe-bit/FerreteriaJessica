using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace pe.com.ciberelectrik.mvc.Models
{
    [Table("detalle_pedido")]
    public class DetallePedido
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Display(Name = "Código")]
        [Column("id_detalle")]
        public int codigo { get; set; }

        [Display(Name = "Pedido")]
        [Column("id_pedido")]
        [Required(ErrorMessage = "Seleccione un pedido.")]
        public int codpedido { get; set; }

        [ForeignKey(nameof(codpedido))]
        public virtual Pedido? pedido { get; set; }

        [Display(Name = "Producto")]
        [Column("id_producto")]
        [Required(ErrorMessage = "Seleccione un producto.")]
        public int codproducto { get; set; }

        [ForeignKey(nameof(codproducto))]
        public virtual Producto? producto { get; set; }

        [Display(Name = "Cantidad")]
        [Column("cantidad")]
        [Required(ErrorMessage = "Ingrese la cantidad.")]
        [Range(1, 100000, ErrorMessage = "La cantidad debe ser mayor a 0.")]
        public int cantidad { get; set; }

        [Display(Name = "Precio unitario")]
        [Column("precio_unitario_historico", TypeName = "decimal(10,2)")]
        [Required(ErrorMessage = "Ingrese el precio unitario.")]
        [Range(0.01, 99999999.99, ErrorMessage = "El precio debe ser mayor a 0.")]
        public decimal preciounitario { get; set; }

        [Display(Name = "Subtotal")]
        [Column("subtotal", TypeName = "decimal(10,2)")]
        [Required]
        public decimal subtotal { get; set; }
    }
}