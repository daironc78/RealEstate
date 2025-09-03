using System.ComponentModel.DataAnnotations;

namespace RealEstate.Application.DTOs
{
    /// <summary>
    /// DTO para la creación de una nueva propiedad inmobiliaria.
    /// </summary>
    public class CreatePropertyDto
    {
        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [MaxLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "La dirección es obligatoria.")]
        [MaxLength(200, ErrorMessage = "La dirección no puede superar los 200 caracteres.")]
        public string Address { get; set; } = string.Empty;

        [Required(ErrorMessage = "El precio es obligatorio.")]
        [Range(0, double.MaxValue, ErrorMessage = "El precio debe ser mayor o igual a 0.")]
        public decimal Price { get; set; }

        [MaxLength(50, ErrorMessage = "El código interno no puede superar los 50 caracteres.")]
        public string CodeInternal { get; set; } = string.Empty;

        [Range(1800, 2100, ErrorMessage = "El año debe estar entre 1800 y 2100.")]
        public int Year { get; set; }

        [Required(ErrorMessage = "El propietario es obligatorio.")]
        public int IdOwner { get; set; }
    }
}