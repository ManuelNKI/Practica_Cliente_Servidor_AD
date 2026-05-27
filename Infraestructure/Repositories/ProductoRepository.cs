using Domain.Entities;
using Domain.Interfaces;
using Infraestructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infraestructure.Repositories
{
    public class ProductoRepository : IProducto
    {
        private readonly AppDbContext _context;
        public ProductoRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<List<Productos>> GetAllAsync()
            => await _context.Productos.AsNoTracking().ToListAsync();
        public async Task<Productos?> GetByIdAsync(int id)
            => await _context.Productos.FindAsync(id);
        public async Task<Productos> AddAsync(Productos producto)
        {
            _context.Productos.Add(producto);
            await _context.SaveChangesAsync();
            return producto;
        }
        //public async Task UpdateAsync(Productos producto)
        //{
        //    _context.Productos.Update(producto);
        //    await _context.SaveChangesAsync();
        //}
        public async Task DeleteAsync(int id)
        {
            var p = await _context.Productos.FindAsync(id);
            if (p == null) return;
            _context.Productos.Remove(p);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Productos producto, byte[] versions)
        {
            _context.Attach(producto);
            _context.Entry(producto).Property(p => p.Nombre).IsModified = true;
            _context.Entry(producto).Property(p => p.Precio).IsModified = true;
            _context.Entry(producto).Property(p => p.Stock).IsModified = true;
            _context.Entry(producto).Property(p => p.UrlImagen).IsModified = true;
            _context.Entry(producto).Property(p => p.Versions).OriginalValue = versions;
            await _context.SaveChangesAsync();
        }
    }

}
