using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace pe.com.ciberelectrik.mvc.Models
{
    [Table("comprobante_pago")]
    public class ComprobantePago
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Display(Name = "Código")]
        [Column("id_comprobante")]
        public int codigo { get; set; }

        [Display(Name = "Pedido")]
        [Column("id_pedido")]
        [Required(ErrorMessage = "Seleccione un pedido.")]
        public int codpedido { get; set; }

        [ForeignKey(nameof(codpedido))]
        public virtual Pedido? pedido { get; set; }

        [Display(Name = "Tipo de comprobante")]
        [Column("tipo_comprobante")]
        [StringLength(20)]
        [Required(ErrorMessage = "Seleccione el tipo de comprobante.")]
        public string? tipocomprobante { get; set; }

        [Display(Name = "Serie")]
        [Column("numero_serie")]
        [StringLength(10)]
        [Required(ErrorMessage = "Ingrese la serie.")]
        public string? serie { get; set; }

        [Display(Name = "Correlativo")]
        [Column("numero_correlativo")]
        [StringLength(20)]
        [Required(ErrorMessage = "Ingrese el correlativo.")]
        public string? correlativo { get; set; }

        [Display(Name = "Fecha de emisión")]
        [Column("fecha_emision")]
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public DateTime fechaemision { get; set; }

        [Display(Name = "IGV")]
        [Column("igv", TypeName = "decimal(10,2)")]
        [Required(ErrorMessage = "Ingrese el IGV.")]
        public decimal igv { get; set; }

        [Display(Name = "Total facturado")]
        [Column("total_facturado", TypeName = "decimal(10,2)")]
        [Required(ErrorMessage = "Ingrese el total facturado.")]
        public decimal totalfacturado { get; set; }
    }
}