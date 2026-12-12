using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace pe.com.ciberelectrik.mvc.Models
{
    [Table("clientes")]
    public class Cliente
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Display(Name = "Código")]
        [Column("id_cliente")]
        public int codigo { get; set; }

        [Display(Name = "Tipo de Documento")]
        [Column("tipo_documento")]
        [StringLength(10, ErrorMessage = "El tipo de documento no puede exceder los 10 caracteres.")]
        [Required(ErrorMessage = "Seleccione un tipo de documento.")]
        public string? tipodocumento { get; set; }

        [Display(Name = "Número de Documento")]
        [Column("numero_documento")]
        [StringLength(15, ErrorMessage = "El número de documento no puede exceder los 15 caracteres.")]
        [Required(ErrorMessage = "El número de documento es obligatorio.")]
        public string? documento { get; set; }

        [Display(Name = "Razón Social / Nombres")]
        [Column("razon_social_nombres")]
        [StringLength(150, ErrorMessage = "La razón social o los nombres no pueden exceder los 150 caracteres.")]
        [Required(ErrorMessage = "La razón social o los nombres son obligatorios.")]
        public string? nombres { get; set; }

        [Display(Name = "Apellidos")]
        [Column("apellidos")]
        [StringLength(100, ErrorMessage = "Los apellidos no pueden exceder los 100 caracteres.")]
        public string? apellidos { get; set; }

        [Display(Name = "Teléfono")]
        [Column("telefono")]
        [StringLength(20, ErrorMessage = "El teléfono no puede exceder los 20 caracteres.")]
        public string? telefono { get; set; }

        [Display(Name = "Correo")]
        [Column("correo_electronico")]
        [StringLength(100, ErrorMessage = "El correo no puede exceder los 100 caracteres.")]
        [EmailAddress(ErrorMessage = "Ingrese un correo electrónico válido.")]
        [Required(ErrorMessage = "El correo electrónico es obligatorio.")]
        public string? correo { get; set; }

        [Display(Name = "Dirección")]
        [Column("direccion_principal")]
        [StringLength(255, ErrorMessage = "La dirección no puede exceder los 255 caracteres.")]
        public string? direccion { get; set; }

        [Display(Name = "Estado")]
        [Column("estado")]
        [StringLength(15)]
        [RegularExpression("^(Activo|Inactivo)$", ErrorMessage = "El estado debe ser Activo o Inactivo.")]
        [Required(ErrorMessage = "El estado es obligatorio.")]
        public string? estado { get; set; } = "Activo";
    }
}