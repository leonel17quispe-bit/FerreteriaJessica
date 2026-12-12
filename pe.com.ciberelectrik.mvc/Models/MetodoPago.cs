using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace pe.com.ciberelectrik.mvc.Models
{
    [Table("metodo_pago")]
    public class MetodoPago
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Display(Name = "Código")]
        [Column("id_metodo_pago")]
        public int codigo { get; set; }

        [Display(Name = "Método de pago")]
        [Column("nombre_metodo")]
        [StringLength(50, ErrorMessage = "El nombre no puede exceder los 50 caracteres.")]
        [Required(ErrorMessage = "El nombre del método de pago es obligatorio.")]
        public string? nombre { get; set; }

        [Display(Name = "Estado")]
        [Column("estado")]
        [StringLength(15)]
        [RegularExpression("^(Activo|Inactivo)$", ErrorMessage = "El estado debe ser Activo o Inactivo.")]
        [Required(ErrorMessage = "El estado es obligatorio.")]
        public string? estado { get; set; } = "Activo";
    }
}