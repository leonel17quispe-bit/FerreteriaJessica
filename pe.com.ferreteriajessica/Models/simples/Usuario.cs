using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace pe.com.ferreteriajessica.Models.simples
{
    [Table("usuarios")]
    public class Usuario
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Display(Name = "Codigo")]
        [Column("id_usuario")]
        public int codigo { get; set; }

        [Display(Name = "Nombre Empleado")]
        [Column("nombre_empleado")]
        [StringLength(100)]
        [Required]
        public string? nombreEmpleado { get; set; }

        [Display(Name = "Usuario")]
        [Column("login_username")]
        [StringLength(50)]
        [Required]
        public string? loginUsername { get; set; }

        [Display(Name = "Contraseña")]
        [Column("password_hash")]
        [StringLength(255)]
        [Required]
        public string? passwordHash { get; set; }

        [Display(Name = "Rol")]
        [Column("rol")]
        [StringLength(30)]
        [Required]
        public string? rol { get; set; }

        [Display(Name = "Estado")]
        [Column("estado")]
        [StringLength(15)]
        [Required]
        public string? estado { get; set; }
    }
}