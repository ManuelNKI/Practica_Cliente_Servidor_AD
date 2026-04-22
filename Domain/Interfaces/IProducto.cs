using Domain.Entities;

namespace Domain.Interfaces
{
    public interface IProducto
    {
        Task<List<Productos>> GetAllAsync();
        Task<Productos?> GetByIdAsync(int id);
        Task<Productos> AddAsync(Productos producto);
        Task UpdateAsync(Productos producto, byte[] versions);
        Task DeleteAsync(int id);
    }
}
