using System.ComponentModel.DataAnnotations;

namespace RealEstate.Application.DTOs
{
    public class ChangePriceDto
    {
        [Required(ErrorMessage = "El nuevo precio es obligatorio.")]
        [Range(0, double.MaxValue, ErrorMessage = "El precio debe ser mayor o igual a 0.")]
        public decimal NewPrice { get; set; }
    }
}