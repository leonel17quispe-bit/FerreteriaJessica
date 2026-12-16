using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace pe.com.ferreteriajessica.Models.simples
{
    [Table("clientes")]
    public class Cliente
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Display(Name = "Codigo")]
        [Column("id_cliente")]
        public int codigo { get; set; }

        [Display(Name = "Tipo de Documento")]
        [Column("tipo_documento")]
        [StringLength(10)]
        [Required]
        public string? tipoDocumento { get; set; }

        [Display(Name = "Numero de Documento")]
        [Column("numero_documento")]
        [StringLength(15)]
        [Required]
        public string? numeroDocumento { get; set; }

        [Display(Name = "Razon Social / Nombres")]
        [Column("razon_social_nombres")]
        [StringLength(150)]
        [Required]
        public string? razonSocialNombres { get; set; }

        [Display(Name = "Apellidos")]
        [Column("apellidos")]
        [StringLength(100)]
        public string? apellidos { get; set; }

        [Display(Name = "Telefono")]
        [Column("telefono")]
        [StringLength(20)]
        public string? telefono { get; set; }

        [Display(Name = "Correo Electronico")]
        [Column("correo_electronico")]
        [StringLength(100)]
        [Required]
        public string? correoElectronico { get; set; }

        [Display(Name = "Direccion Principal")]
        [Column("direccion_principal")]
        [StringLength(255)]
        public string? direccionPrincipal { get; set; }

        [Display(Name = "Estado")]
        [Column("estado")]
        [StringLength(15)]
        [Required]
        public string? estado { get; set; }
    }
}