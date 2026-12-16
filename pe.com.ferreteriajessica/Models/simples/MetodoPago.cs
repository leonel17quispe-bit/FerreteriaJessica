using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace pe.com.ferreteriajessica.Models.simples
{
    [Table("metodo_pago")]
    public class MetodoPago
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Display(Name = "Codigo")]
        [Column("id_metodo_pago")]
        public int codigo { get; set; }

        [Display(Name = "Nombre")]
        [Column("nombre_metodo")]
        [StringLength(50)]
        [Required]
        public string? nombre { get; set; }

        [Display(Name = "Estado")]
        [Column("estado")]
        [StringLength(15)]
        [Required]
        public string? estado { get; set; }
    }
}