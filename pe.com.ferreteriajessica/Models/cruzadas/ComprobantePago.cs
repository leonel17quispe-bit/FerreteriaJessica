using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace pe.com.ferreteriajessica.Models.Cruzadas
{
    [Table("comprobante_pago")]
    public class ComprobantePago
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Display(Name = "Codigo")]
        [Column("id_comprobante")]
        public int codigo { get; set; }

        [Display(Name = "Tipo Comprobante")]
        [Column("tipo_comprobante")]
        [StringLength(20)]
        [Required]
        public string? tipoComprobante { get; set; }

        [Display(Name = "Numero Serie")]
        [Column("numero_serie")]
        [StringLength(10)]
        [Required]
        public string? numeroSerie { get; set; }

        [Display(Name = "Numero Correlativo")]
        [Column("numero_correlativo")]
        [StringLength(20)]
        [Required]
        public string? numeroCorrelativo { get; set; }

        [Display(Name = "Fecha Emision")]
        [Column("fecha_emision")]
        public DateTime fechaEmision { get; set; }

        [Display(Name = "IGV")]
        [Column("igv", TypeName = "decimal(10,2)")]
        [Required]
        public decimal igv { get; set; }

        [Display(Name = "Total Facturado")]
        [Column("total_facturado", TypeName = "decimal(10,2)")]
        [Required]
        public decimal totalFacturado { get; set; }

        // Clave foranea: pedidos (relacion 1 a 1)
        [Required]
        [Column("id_pedido")]
        public int id_pedido { get; set; }

        [ForeignKey("id_pedido")]
        [Display(Name = "Pedido")]
        public virtual Pedido? pedido { get; set; }
    }
}