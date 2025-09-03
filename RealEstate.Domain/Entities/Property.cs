using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RealEstate.Domain.Entities
{
    public class Property
    {
        [Key]
        public int IdProperty { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public decimal Price { get; set; }
        public string CodeInternal { get; set; }
        public int Year { get; set; }
        public int IdOwner { get; set; }
        [ForeignKey("IdOwner")]
        public Owner Owner { get; set; }
        public ICollection<PropertyImage> Images { get; set; }
        public ICollection<PropertyTrace> Traces { get; set; }
    }
}