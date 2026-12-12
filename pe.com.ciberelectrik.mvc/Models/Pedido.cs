using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace pe.com.ciberelectrik.mvc.Models
{
    [Table("pedidos")]
    public class Pedido
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Display(Name = "Código")]
        [Column("id_pedido")]
        public int codigo { get; set; }

        [Display(Name = "Cliente")]
        [Column("id_cliente")]
        [Required(ErrorMessage = "Seleccione un cliente.")]
        public int codcli { get; set; }

        [ForeignKey(nameof(codcli))]
        public virtual Cliente? cliente { get; set; }

        [Display(Name = "Usuario")]
        [Column("id_usuario")]
        [Required(ErrorMessage = "Seleccione un usuario.")]
        public int codusu { get; set; }

        [ForeignKey(nameof(codusu))]
        public virtual Usuario? usuario { get; set; }

        [Display(Name = "Método de pago")]
        [Column("id_metodo_pago")]
        public int? codmetodopago { get; set; }

        [ForeignKey(nameof(codmetodopago))]
        public virtual MetodoPago? metodopago { get; set; }

        [Display(Name = "Fecha del pedido")]
        [Column("fecha_pedido")]
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public DateTime fechapedido { get; set; }

        [Display(Name = "Modalidad de entrega")]
        [Column("modalidad_entrega")]
        [StringLength(25)]
        [Required(ErrorMessage = "Seleccione la modalidad de entrega.")]
        public string? modalidadentrega { get; set; }

        [Display(Name = "Dirección de entrega")]
        [Column("direccion_entrega")]
        [StringLength(255)]
        public string? direccionentrega { get; set; }

        [Display(Name = "Monto total")]
        [Column("monto_total", TypeName = "decimal(10,2)")]
        [Required(ErrorMessage = "Ingrese el monto total.")]
        [Range(0, 99999999.99, ErrorMessage = "El monto no es válido.")]
        public decimal montototal { get; set; }

        [Display(Name = "Estado del pedido")]
        [Column("estado_pedido")]
        [StringLength(20)]
        [Required(ErrorMessage = "El estado del pedido es obligatorio.")]
        public string? estadopedido { get; set; } = "Pendiente";

        [Display(Name = "Estado")]
        [Column("estado")]
        [StringLength(15)]
        [RegularExpression("^(Activo|Inactivo)$", ErrorMessage = "El estado debe ser Activo o Inactivo.")]
        [Required(ErrorMessage = "El estado es obligatorio.")]
        public string? estado { get; set; } = "Activo";
    }
}