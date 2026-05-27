using Domain.Entities;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infraestructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) :
        base(options)
        { }
        public DbSet<Productos> Productos => Set<Productos>();
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<TokenUsuario> Tokens { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Productos>(e =>
            {
                e.ToTable("Productos");
                e.HasKey(x => x.Id);
                e.Property(x => x.Nombre).HasMaxLength(100).IsRequired();
                e.Property(x => x.Precio).HasColumnType("decimal(10,2)");
                e.Property(x => x.UrlImagen).HasColumnType("varchar(2048)").HasMaxLength(2048);
            });
            modelBuilder.Entity<Usuario>().ToTable("Usuarios");
            modelBuilder.Entity<Usuario>().Property(u => u.UsuarioNombre).HasColumnName("Usuario");
            modelBuilder.Entity<TokenUsuario>().ToTable("Tokens");
        }
    }
}
