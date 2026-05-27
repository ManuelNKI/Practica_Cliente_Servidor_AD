using Domain.Entities;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Application.Services
{
    public class ProductoService
    {
        private readonly IProducto _repo;
        public ProductoService(IProducto repo)
        {
            _repo = repo;
        }
        public Task<List<Productos>> GetAllAsync() => _repo.GetAllAsync();
        public Task<Productos?> GetByIdAsync(int id) => _repo.GetByIdAsync(id);
        public async Task<Productos> CreateAsync(Productos producto)
        {
            Validar(producto);
            producto.Id = 0;
            return await _repo.AddAsync(producto);
        }
        public async Task UpdateAsync(int id, Productos productos, byte[] versions)
        {
            if (id != productos.Id) throw new ArgumentException("Id no coincide");
            Validar(productos);
            try
            {
                await _repo.UpdateAsync(productos, versions);
            }
            catch (DbUpdateConcurrencyException ex) {
                throw new InvalidOperationException("Conflicto de concurrencia: otro usuario modificó el producto");
            }
        }
        private static void Validar(Productos productos) {
            if (string.IsNullOrWhiteSpace(productos.Nombre))
                throw new ArgumentException("Nombre es obligatorio");
            if (productos.Precio <= 0)
                throw new ArgumentException("Precio debe ser mayor a 0");
            if (productos.Stock < 0)
                throw new ArgumentException("El stock no pueder ser negativo");
            if (!string.IsNullOrEmpty(productos.UrlImagen) && productos.UrlImagen.Length > 2048)
                throw new ArgumentException("UrlImagen no puede exceder 2048 caracteres");
        }
        public Task DeleteAsync(int id) => _repo.DeleteAsync(id);
    }
}
