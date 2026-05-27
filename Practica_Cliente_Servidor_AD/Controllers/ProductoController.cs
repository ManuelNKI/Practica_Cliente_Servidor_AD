using Application.Services;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Infraestructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Practica_Cliente_Servidor_AD.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductoController : ControllerBase
    {
        private readonly ProductoService _service;
        private readonly AppDbContext _context;

        public ProductoController(ProductoService service, AppDbContext context)
        {
            _service = service;
            _context = context;
        }

        private async Task<bool> IsValidToken()
        {
            var authHeader = Request.Headers["Authorization"].ToString();
            if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Bearer "))
                return false;

            var tokenRecibido = authHeader.Replace("Bearer ", "");

            // Validamos contra la tabla de Tokens que usaste en el AuthController
            var tokenValido = await _context.Tokens
                .AnyAsync(t => t.Token == tokenRecibido &&
                               t.Activo == true &&
                               t.FechaExpiracion > DateTime.Now);

            return tokenValido;
        }


        [HttpGet]
        public async Task<ActionResult<List<DTOProductos>>> GetAll()
        {
            if (!await IsValidToken())
                return Unauthorized(new { error = "Token inválido, expirado o no enviado" });

            var productos = await _service.GetAllAsync();
            var result = productos.Select(p => new DTOProductos
            {
                Id = p.Id,
                Nombre = p.Nombre,
                Precio = p.Precio,
                Stock = p.Stock,
                UrlImagen = p.UrlImagen,
                Versions = p.Versions == null ? "" : Convert.ToBase64String(p.Versions)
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
            if (!await IsValidToken()) return Unauthorized();
            var producto = await _service.GetByIdAsync(id);
            if (producto == null) return NotFound();

            var dto = new DTOProductos
            {
                Id = producto.Id,
                Nombre = producto.Nombre,
                Precio = producto.Precio,
                Stock = producto.Stock,
                UrlImagen = producto.UrlImagen,
                Versions = producto.Versions == null
                    ? ""
                    : Convert.ToBase64String(producto.Versions)
            };
            return Ok(dto);
        }

        [HttpPost]
        public async Task<ActionResult<Productos>> Create(Productos producto)
        {
            if (!await IsValidToken()) return Unauthorized();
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
            if (!await IsValidToken()) return Unauthorized();
            try
            {
                byte[] versionBytes = Convert.FromBase64String(dto.Versions);

                var producto = new Productos
                {
                    Id = id,
                    Nombre = dto.Nombre,
                    Precio = dto.Precio,
                    Stock = dto.Stock,
                    UrlImagen = dto.UrlImagen,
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
            if (!await IsValidToken()) return Unauthorized();
            await _service.DeleteAsync(id);
            return NoContent();
        }
    }
}
