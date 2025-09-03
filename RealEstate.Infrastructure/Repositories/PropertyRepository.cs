using RealEstate.Domain.Entities;
using RealEstate.Domain.Interfaces;
using RealEstate.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using RealEstate.Domain.Filters;

namespace RealEstate.Infrastructure.Repositories
{
    /// <summary>
    /// Repositorio para la gestión de propiedades inmobiliarias.
    /// Implementa operaciones CRUD y consultas con filtros usando Entity Framework Core.
    /// </summary>
    public class PropertyRepository : IPropertyRepository
    {
        private readonly RealEstateDbContext _context;

        /// <summary>
        /// Inicializa una nueva instancia de <see cref="PropertyRepository"/>.
        /// </summary>
        /// <param name="context">El contexto de base de datos de la aplicación.</param>
        public PropertyRepository(RealEstateDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Obtiene una propiedad por su identificador.
        /// </summary>
        /// <param name="id">Identificador de la propiedad.</param>
        /// <returns>La propiedad encontrada o <c>null</c> si no existe.</returns>
        public async Task<Property?> GetByIdAsync(int id)
        {
            return await _context.Properties
                .Include(p => p.Images)
                .Include(p => p.Owner)
                .FirstOrDefaultAsync(p => p.IdProperty == id);
        }

        /// <summary>
        /// Obtiene una lista de propiedades filtradas según los criterios especificados.
        /// </summary>
        /// <param name="filter">Filtros de búsqueda de propiedades.</param>
        /// <returns>Lista de propiedades que cumplen con los filtros.</returns>
        public async Task<IEnumerable<Property>> GetFilteredAsync(PropertyFilter filter)
        {
            var query = _context.Properties
                .Include(p => p.Images)
                .Include(p => p.Owner)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.City))
                query = query.Where(p => p.Address.Contains(filter.City));
            if (filter.MinPrice.HasValue)
                query = query.Where(p => p.Price >= filter.MinPrice.Value);
            if (filter.MaxPrice.HasValue)
                query = query.Where(p => p.Price <= filter.MaxPrice.Value);
            if (filter.Year.HasValue)
                query = query.Where(p => p.Year == filter.Year.Value);

            return await query.ToListAsync();
        }

        /// <summary>
        /// Agrega una nueva propiedad a la base de datos.
        /// </summary>
        /// <param name="property">La propiedad a agregar.</param>
        public async Task AddAsync(Property property)
        {
            _context.Properties.Add(property);
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Actualiza una propiedad existente en la base de datos.
        /// </summary>
        /// <param name="property">La propiedad con los datos actualizados.</param>
        public async Task UpdateAsync(Property property)
        {
            _context.Properties.Update(property);
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Cambia el precio de una propiedad existente.
        /// </summary>
        /// <param name="id">Identificador de la propiedad.</param>
        /// <param name="newPrice">Nuevo precio a establecer.</param>
        public async Task ChangePriceAsync(int id, decimal newPrice)
        {
            var property = await _context.Properties.FindAsync(id);
            if (property != null)
            {
                property.Price = newPrice;
                await _context.SaveChangesAsync();
            }
        }

        /// <summary>
        /// Agrega una imagen a una propiedad existente.
        /// </summary>
        /// <param name="propertyId">Identificador de la propiedad.</param>
        /// <param name="image">Objeto con los detalles de la imagen a agregar.</param>
        public async Task AddImageAsync(int propertyId, PropertyImage image)
        {
            var property = await _context.Properties.FindAsync(propertyId);
            if (property == null)
                throw new Exception("La propiedad no existe.");

            image.IdProperty = propertyId;
            _context.PropertyImages.Add(image);
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Obtiene un propietario por su identificador.
        /// </summary>
        /// <param name="idOwner">Identificador del propietario.</param>
        /// <returns>El propietario encontrado o <c>null</c> si no existe.</returns>
        public async Task<Owner?> GetOwnerByIdAsync(int idOwner)
        {
            return await _context.Owners.FindAsync(idOwner);
        }
    }
}