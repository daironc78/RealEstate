using System.ComponentModel.DataAnnotations;

namespace RealEstate.Application.Entities
{
    public class PropertyFilter
    {
        [MaxLength(100, ErrorMessage = "La ciudad no puede superar los 100 caracteres.")]
        public string? City { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "El precio mínimo debe ser mayor o igual a 0.")]
        public decimal? MinPrice { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "El precio máximo debe ser mayor o igual a 0.")]
        public decimal? MaxPrice { get; set; }

        [Range(1800, 2100, ErrorMessage = "El año debe estar entre 1800 y 2100.")]
        public int? Year { get; set; }
    }
}