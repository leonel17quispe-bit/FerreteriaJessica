using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace pe.com.ferreteriajessica.Models.Cruzadas
{
    [Table("pagos")]
    public class Pago
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Display(Name = "Codigo")]
        [Column("id_pago")]
        public int codigo { get; set; }

        [Display(Name = "Fecha Pago")]
        [Column("fecha_pago")]
        public DateTime fechaPago { get; set; }

        [Display(Name = "Monto Pagado")]
        [Column("monto_pagado", TypeName = "decimal(10,2)")]
        [Required]
        public decimal montoPagado { get; set; }

        [Display(Name = "Estado Pago")]
        [Column("estado_pago")]
        [StringLength(20)]
        [Required]
        public string? estadoPago { get; set; }

        [Display(Name = "Codigo Transaccion")]
        [Column("codigo_transaccion")]
        [StringLength(100)]
        public string? codigoTransaccion { get; set; }

        // Clave foranea: pedidos
        [Required]
        [Column("id_pedido")]
        public int id_pedido { get; set; }

        [ForeignKey("id_pedido")]
        [Display(Name = "Pedido")]
        public virtual Pedido? pedido { get; set; }
    }
}