using pe.com.ferreteriajessica.Models.simples;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace pe.com.ferreteriajessica.Models.Cruzadas
{
    [Table("pedidos")]
    public class Pedido
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Display(Name = "Codigo")]
        [Column("id_pedido")]
        public int codigo { get; set; }

        [Display(Name = "Fecha Pedido")]
        [Column("fecha_pedido")]
        public DateTime fechaPedido { get; set; }

        [Display(Name = "Modalidad Entrega")]
        [Column("modalidad_entrega")]
        [StringLength(25)]
        [Required]
        public string? modalidadEntrega { get; set; }

        [Display(Name = "Direccion Entrega")]
        [Column("direccion_entrega")]
        [StringLength(255)]
        public string? direccionEntrega { get; set; }

        [Display(Name = "Monto Total")]
        [Column("monto_total", TypeName = "decimal(10,2)")]
        [Required]
        public decimal montoTotal { get; set; }

        [Display(Name = "Estado Pedido")]
        [Column("estado_pedido")]
        [StringLength(20)]
        [Required]
        public string? estadoPedido { get; set; }

        [Display(Name = "Estado")]
        [Column("estado")]
        [StringLength(15)]
        [Required]
        public string? estado { get; set; }

        // Clave foranea: clientes
        [Required]
        [Column("id_cliente")]
        public int id_cliente { get; set; }

        [ForeignKey("id_cliente")]
        [Display(Name = "Cliente")]
        public virtual Cliente? cliente { get; set; }

        // Clave foranea: usuarios
        [Required]
        [Column("id_usuario")]
        public int id_usuario { get; set; }

        [ForeignKey("id_usuario")]
        [Display(Name = "Usuario")]
        public virtual Usuario? usuario { get; set; }

        // Clave foranea: metodo_pago (nullable en BD)
        [Column("id_metodo_pago")]
        public int? id_metodo_pago { get; set; }

        [ForeignKey("id_metodo_pago")]
        [Display(Name = "Metodo de Pago")]
        public virtual MetodoPago? metodopago { get; set; }
    }
}