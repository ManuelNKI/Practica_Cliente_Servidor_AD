using Application.Services;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Practica_Cliente_Servidor_AD.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductoController : ControllerBase
    {
        private readonly ProductoService _service;

        public ProductoController(ProductoService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<DTOProductos>>> GetAll()
        {
            var productos = await _service.GetAllAsync();
            var result = productos.Select(p => new DTOProductos
            {
                Id = p.Id,
                Nombre = p.Nombre,
                Precio = p.Precio,
                Stock = p.Stock,
                Versions = Convert.ToBase64String(p.Versions)
            }).ToList();

            return Ok(result);
        }
        
        //[HttpGet("{id}")]
        //public async Task<ActionResult<Productos>> GetById(int id)
        //{
        //    var p = await _service.GetByIdAsync(id);
        //    return p == null ? NotFound() : Ok(p);
        //}

        [HttpGet("{id}")]
        public async Task<ActionResult<DTOProductos>> GetById(int id)
        {
            var producto = await _service.GetByIdAsync(id);
            var dto = new DTOProductos
            {
                Id = producto.Id,
                Nombre = producto.Nombre,
                Precio = producto.Precio,
                Stock = producto.Stock,
                Versions = Convert.ToBase64String(producto.Versions)
            };
            return producto == null ? NotFound() : Ok(dto);
        }

        [HttpPost]
        public async Task<ActionResult<Productos>> Create(Productos producto)
        {
            var created = await _service.CreateAsync(producto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        //[HttpPut("{id}")]
        //public async Task<IActionResult> Update(int id, Productos producto)
        //{
        //    await _service.UpdateAsync(id, producto);
        //    return NoContent();
        //}

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, DTOProductos dto)
        {
            try
            {
                byte[] versionBytes = Convert.FromBase64String(dto.Versions);

                var producto = new Productos
                {
                    Id = id,
                    Nombre = dto.Nombre,
                    Precio = dto.Precio,
                    Stock = dto.Stock,
                    Versions = versionBytes
                };
                await _service.UpdateAsync(id, producto, versionBytes);
                return Ok(new { mensaje = "Producto actualizado correctamente" });
            }
            catch (InvalidOperationException ex) {
                return Conflict(new
                {
                    error = "Conflicto de concurrencia",
                    msg = ex.Message
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
    }
}
