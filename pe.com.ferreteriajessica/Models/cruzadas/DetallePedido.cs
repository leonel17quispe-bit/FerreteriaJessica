using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace pe.com.ferreteriajessica.Models.Cruzadas
{
    [Table("detalle_pedido")]
    public class DetallePedido
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Display(Name = "Codigo")]
        [Column("id_detalle")]
        public int codigo { get; set; }

        [Display(Name = "Cantidad")]
        [Column("cantidad")]
        [Required]
        public int cantidad { get; set; }

        [Display(Name = "Precio Unitario Historico")]
        [Column("precio_unitario_historico", TypeName = "decimal(10,2)")]
        [Required]
        public decimal precioUnitarioHistorico { get; set; }

        [Display(Name = "Subtotal")]
        [Column("subtotal", TypeName = "decimal(10,2)")]
        [Required]
        public decimal subtotal { get; set; }

        // Clave foranea: pedidos
        [Required]
        [Column("id_pedido")]
        public int id_pedido { get; set; }

        [ForeignKey("id_pedido")]
        [Display(Name = "Pedido")]
        public virtual Pedido? pedido { get; set; }

        // Clave foranea: productos
        [Required]
        [Column("id_producto")]
        public int id_producto { get; set; }

        [ForeignKey("id_producto")]
        [Display(Name = "Producto")]
        public virtual Producto? producto { get; set; }
    }
}