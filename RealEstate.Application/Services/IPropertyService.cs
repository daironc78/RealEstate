using RealEstate.Application.DTOs;
using RealEstate.Domain.Entities;
using RealEstate.Domain.Filters;

namespace RealEstate.Application.Services
{
    public interface IPropertyService
    {
        Task<int> CreatePropertyAsync(CreatePropertyDto dto);
        Task<bool> AddImageAsync(int propertyId, AddImageDto dto);
        Task<bool> ChangePriceAsync(int propertyId, ChangePriceDto dto);
        Task<bool> UpdatePropertyAsync(int propertyId, CreatePropertyDto dto);
        Task<IEnumerable<Property>> ListPropertiesAsync(PropertyFilter filter);
        Task<PropertyDto?> GetPropertyByIdAsync(int id);
    }
}