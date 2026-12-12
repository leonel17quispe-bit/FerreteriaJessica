using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace pe.com.ciberelectrik.mvc.Models
{
    [Table("pagos")]
    public class Pago
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Display(Name = "Código")]
        [Column("id_pago")]
        public int codigo { get; set; }

        [Display(Name = "Pedido")]
        [Column("id_pedido")]
        [Required(ErrorMessage = "Seleccione un pedido.")]
        public int codpedido { get; set; }

        [ForeignKey(nameof(codpedido))]
        public virtual Pedido? pedido { get; set; }

        [Display(Name = "Fecha de pago")]
        [Column("fecha_pago")]
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public DateTime fechapago { get; set; }

        [Display(Name = "Monto pagado")]
        [Column("monto_pagado", TypeName = "decimal(10,2)")]
        [Required(ErrorMessage = "Ingrese el monto pagado.")]
        [Range(0.01, 99999999.99, ErrorMessage = "El monto debe ser mayor a 0.")]
        public decimal montopagado { get; set; }

        [Display(Name = "Estado del pago")]
        [Column("estado_pago")]
        [StringLength(20)]
        [Required(ErrorMessage = "El estado del pago es obligatorio.")]
        public string? estadopago { get; set; }

        [Display(Name = "Código de transacción")]
        [Column("codigo_transaccion")]
        [StringLength(100)]
        public string? codigotransaccion { get; set; }
    }
}