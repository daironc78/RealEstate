using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealEstate.Application.DTOs;
using RealEstate.Application.Services;
using RealEstate.Domain.Filters;

namespace RealEstate.API.Controllers
{
    /// <summary>
    /// Controlador para la gestión de propiedades inmobiliarias.
    /// Proporciona endpoints para crear, actualizar, listar, cambiar precio y agregar imágenes.
    /// </summary>
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class PropertyController : ControllerBase
    {
        private readonly IPropertyService _service;

        /// <summary>
        /// Inicializa una nueva instancia de <see cref="PropertyController"/>.
        /// </summary>
        /// <param name="service">Servicio de propiedades.</param>
        public PropertyController(IPropertyService service)
        {
            _service = service;
        }

        /// <summary>
        /// Crea una nueva propiedad.
        /// </summary>
        /// <param name="dto">Datos de la propiedad a crear.</param>
        /// <returns>Resultado de la acción.</returns>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreatePropertyDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new ErrorResponseDto { Error = "Datos inválidos" });

            try
            {
                var idProperty = await _service.CreatePropertyAsync(dto);
                var response = new CreatePropertyResponseDto
                {
                    Id = idProperty,
                    Message = "Propiedad creada correctamente"
                };
                return Ok(response);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new ErrorResponseDto { Error = ex.Message });
            }
        }

        /// <summary>
        /// Agrega una imagen a una propiedad existente.
        /// </summary>
        /// <param name="id">Identificador de la propiedad.</param>
        /// <param name="dto">Datos de la imagen.</param>
        /// <returns>Resultado de la acción.</returns>
        [HttpPost("{id}/images")]
        public async Task<IActionResult> AddImage(int id, [FromBody] AddImageDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _service.AddImageAsync(id, dto);
            if (!result)
                return NotFound(new { success = false, error = "Propiedad no encontrada" });

            return Ok(new { success = true, message = "Imagen agregada correctamente" });
        }

        /// <summary>
        /// Cambia el precio de una propiedad.
        /// </summary>
        /// <param name="id">Identificador de la propiedad.</param>
        /// <param name="dto">Nuevo precio.</param>
        /// <returns>Resultado de la acción.</returns>
        [HttpPatch("{id}/price")]
        public async Task<IActionResult> ChangePrice(int id, [FromBody] ChangePriceDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _service.ChangePriceAsync(id, dto);
            if (!result)
                return NotFound(new { success = false, error = "Propiedad no encontrada" });

            return Ok(new { success = true, message = "Precio actualizado correctamente" });
        }

        /// <summary>
        /// Actualiza los datos de una propiedad existente.
        /// </summary>
        /// <param name="id">Identificador de la propiedad.</param>
        /// <param name="dto">Datos actualizados.</param>
        /// <returns>Resultado de la acción.</returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] CreatePropertyDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new ErrorResponseDto { Error = "Datos inválidos" });

            var result = await _service.UpdatePropertyAsync(id, dto);
            if (!result)
                return NotFound(new ErrorResponseDto { Error = "Propiedad no encontrada" });

            return Ok(new OperationResultDto { Message = "Propiedad actualizada correctamente" });
        }

        /// <summary>
        /// Lista propiedades con filtros.
        /// </summary>
        /// <param name="filter">Filtros de búsqueda.</param>
        /// <returns>Lista de propiedades.</returns>
        [HttpGet]
        public async Task<IActionResult> List([FromQuery] PropertyFilter filter)
        {
            var properties = await _service.ListPropertiesAsync(filter);
            return Ok(properties);
        }

        /// <summary>
        /// Obtiene una propiedad por su identificador.
        /// </summary>
        /// <param name="id">Identificador de la propiedad.</param>
        /// <returns>Propiedad encontrada o NotFound.</returns>
        [HttpGet("{id}", Name = "GetPropertyById")]
        public async Task<IActionResult> GetById(int id)
        {
            var propertyDto = await _service.GetPropertyByIdAsync(id);
            if (propertyDto == null)
                return NotFound(new { success = false, error = "Propiedad no encontrada" });

            return Ok(propertyDto);
        }
    }
}