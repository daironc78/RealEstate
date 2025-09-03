using RealEstate.Domain.Entities;
using RealEstate.Domain.Filters;

namespace RealEstate.Domain.Interfaces
{
    /// <summary>
    /// Define las operaciones de acceso a datos para propiedades inmobiliarias.
    /// </summary>
    public interface IPropertyRepository
    {
        /// <summary>
        /// Obtiene una propiedad por su identificador único.
        /// </summary>
        /// <param name="id">Identificador de la propiedad.</param>
        /// <returns>La propiedad encontrada o <c>null</c> si no existe.</returns>
        Task<Property?> GetByIdAsync(int id);

        /// <summary>
        /// Obtiene una lista de propiedades filtradas según los criterios especificados.
        /// </summary>
        /// <param name="filter">Filtros de búsqueda de propiedades.</param>
        /// <returns>Lista de propiedades que cumplen con los filtros.</returns>
        Task<IEnumerable<Property>> GetFilteredAsync(PropertyFilter filter);

        /// <summary>
        /// Agrega una nueva propiedad a la base de datos.
        /// </summary>
        /// <param name="property">La propiedad a agregar.</param>
        Task AddAsync(Property property);

        /// <summary>
        /// Actualiza una propiedad existente en la base de datos.
        /// </summary>
        /// <param name="property">La propiedad con los datos actualizados.</param>
        Task UpdateAsync(Property property);

        /// <summary>
        /// Cambia el precio de una propiedad existente.
        /// </summary>
        /// <param name="id">Identificador de la propiedad.</param>
        /// <param name="newPrice">Nuevo precio a establecer.</param>
        Task ChangePriceAsync(int id, decimal newPrice);

        /// <summary>
        /// Agrega una imagen a una propiedad existente.
        /// </summary>
        /// <param name="propertyId">Identificador de la propiedad.</param>
        /// <param name="image">La imagen a agregar.</param>
        Task AddImageAsync(int propertyId, PropertyImage image);

        /// <summary>
        /// Obtiene el dueño de una propiedad por el identificador del dueño.
        /// </summary>
        /// <param name="idOwner">Identificador del dueño.</param>
        /// <returns>El dueño de la propiedad o <c>null</c> si no existe.</returns>
        Task<Owner?> GetOwnerByIdAsync(int idOwner);
    }
}