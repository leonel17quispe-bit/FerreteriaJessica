using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace pe.com.ciberelectrik.mvc.Models
{
    [Table("categorias")]
    public class Categoria
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Display(Name = "Código")]
        [Column("id_categoria")]
        public int codigo { get; set; }

        [Display(Name = "Nombre")]
        [Column("nombre_categoria")]
        [StringLength(50, ErrorMessage = "El nombre no puede exceder los 50 caracteres.")]
        [Required(ErrorMessage = "El nombre de la categoría es obligatorio.")]
        public string? nombre { get; set; }

        [Display(Name = "Descripción")]
        [Column("descripcion")]
        [StringLength(255, ErrorMessage = "La descripción no puede exceder los 255 caracteres.")]
        public string? descripcion { get; set; }

        [Display(Name = "Estado")]
        [Column("estado")]
        [StringLength(15)]
        [RegularExpression("^(Activo|Inactivo)$", ErrorMessage = "El estado debe ser Activo o Inactivo.")]
        [Required(ErrorMessage = "El estado es obligatorio.")]
        public string? estado { get; set; } = "Activo";
    }
}