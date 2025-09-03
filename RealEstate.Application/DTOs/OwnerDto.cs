using System.ComponentModel.DataAnnotations;

namespace RealEstate.Application.DTOs
{
    public class OwnerDto
    {
        public int IdOwner { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [MaxLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres.")]
        public string Name { get; set; }
    }
}
