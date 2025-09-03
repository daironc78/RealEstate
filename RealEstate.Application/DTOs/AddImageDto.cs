using System.ComponentModel.DataAnnotations;

namespace RealEstate.Application.DTOs
{
    public class AddImageDto
    {
        [Required(ErrorMessage = "El archivo de imagen es obligatorio.")]
        [MinLength(1, ErrorMessage = "El archivo de imagen no puede estar vacío.")]

        public byte[] File { get; set; }

        public bool Enabled { get; set; }
    }
}