using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace pe.com.ferreteriajessica.Models.simples
{
    [Table("categorias")]
    public class Categoria
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Display(Name = "Codigo")]
        [Column("id_categoria")]
        public int codigo { get; set; }

        [Display(Name = "Nombre")]
        [Column("nombre_categoria")]
        [StringLength(50)]
        [Required]
        public string? nombre { get; set; }

        [Display(Name = "Descripcion")]
        [Column("descripcion")]
        [StringLength(255)]
        public string? descripcion { get; set; }

        [Display(Name = "Estado")]
        [Column("estado")]
        [StringLength(15)]
        [Required]
        public string? estado { get; set; }
    }
}