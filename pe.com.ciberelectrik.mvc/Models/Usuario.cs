using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace pe.com.ciberelectrik.mvc.Models
{
    [Table("usuarios")]
    public class Usuario
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Display(Name = "Código")]
        [Column("id_usuario")]
        public int codigo { get; set; }

        [Display(Name = "Empleado")]
        [Column("nombre_empleado")]
        [StringLength(100, ErrorMessage = "El nombre no puede exceder los 100 caracteres.")]
        [Required(ErrorMessage = "El nombre del empleado es obligatorio.")]
        public string? nombre { get; set; }

        [Display(Name = "Usuario")]
        [Column("login_username")]
        [StringLength(50, ErrorMessage = "El usuario no puede exceder los 50 caracteres.")]
        [Required(ErrorMessage = "El usuario es obligatorio.")]
        public string? usuario { get; set; }

        // Aquí se guarda el HASH de la contraseña, nunca la clave en texto plano.
        [Display(Name = "Clave")]
        [Column("password_hash")]
        [StringLength(255)]
        [Required(ErrorMessage = "La clave es obligatoria.")]
        public string? clave { get; set; }

        [Display(Name = "Rol")]
        [Column("rol")]
        [StringLength(30, ErrorMessage = "El rol no puede exceder los 30 caracteres.")]
        [Required(ErrorMessage = "El rol es obligatorio.")]
        public string? rol { get; set; }

        [Display(Name = "Estado")]
        [Column("estado")]
        [StringLength(15)]
        [RegularExpression("^(Activo|Inactivo)$", ErrorMessage = "El estado debe ser Activo o Inactivo.")]
        [Required(ErrorMessage = "El estado es obligatorio.")]
        public string? estado { get; set; } = "Activo";
    }
}