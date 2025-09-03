using RealEstate.Application.DTOs;
using RealEstate.Domain.Entities;
using RealEstate.Domain.Filters;
using RealEstate.Domain.Interfaces;

namespace RealEstate.Application.Services
{
    public class PropertyService : IPropertyService
    {
        private readonly IPropertyRepository _repository;

        public PropertyService(IPropertyRepository repository)
        {
            _repository = repository;
        }

        public async Task<int> CreatePropertyAsync(CreatePropertyDto dto)
        {
            var owner = await _repository.GetOwnerByIdAsync(dto.IdOwner);
            if (owner == null)
                throw new ArgumentException("El propietario especificado no existe.");

            var property = new Property
            {
                Name = dto.Name,
                Address = dto.Address,
                Price = dto.Price,
                CodeInternal = dto.CodeInternal,
                Year = dto.Year,
                IdOwner = dto.IdOwner
            };
            await _repository.AddAsync(property);
            return property.IdProperty;
        }

        public async Task<bool> AddImageAsync(int propertyId, AddImageDto dto)
        {
            var property = await _repository.GetByIdAsync(propertyId);
            if (property == null)
                return false;

            var image = new PropertyImage
            {
                File = dto.File,
                Enabled = dto.Enabled,
                IdProperty = propertyId
            };
            await _repository.AddImageAsync(propertyId, image);
            return true;
        }

        public async Task<bool> ChangePriceAsync(int propertyId, ChangePriceDto dto)
        {
            var property = await _repository.GetByIdAsync(propertyId);
            if (property == null)
                return false;

            await _repository.ChangePriceAsync(propertyId, dto.NewPrice);
            return true;
        }

        public async Task<bool> UpdatePropertyAsync(int propertyId, CreatePropertyDto dto)
        {
            var property = await _repository.GetByIdAsync(propertyId);
            if (property == null)
                return false;

            property.Name = dto.Name;
            property.Address = dto.Address;
            property.Price = dto.Price;
            property.CodeInternal = dto.CodeInternal;
            property.Year = dto.Year;
            property.IdOwner = dto.IdOwner;
            await _repository.UpdateAsync(property);
            return true;
        }

        public async Task<IEnumerable<Property>> ListPropertiesAsync(PropertyFilter filter)
        {
            return await _repository.GetFilteredAsync(filter);
        }

        public async Task<PropertyDto?> GetPropertyByIdAsync(int id)
        {
            var property = await _repository.GetByIdAsync(id);
            if (property == null) return null;

            return new PropertyDto
            {
                IdProperty = property.IdProperty,
                Name = property.Name,
                Address = property.Address,
                Price = property.Price,
                Owner = property.Owner == null ? null : new OwnerDto
                {
                    IdOwner = property.Owner.IdOwner,
                    Name = property.Owner.Name
                }
            };
        }
    }
}