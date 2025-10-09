using Farmaceutica.Core.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace Farmaceutica.Infrastructure.Data
{
    public class AppFarmaceuticaContex : DbContext
    {
        public AppFarmaceuticaContex(DbContextOptions<AppFarmaceuticaContex> options)
            : base(options)
        {
        }

        // 🔹 DbSets: cada entidad representará una tabla
        public DbSet<Usuario> Usuarios { get; set; }

        public DbSet<Categoria> Categorias { get; set; }

        public DbSet<SubCategoria> SubCategorias { get; set; }

        public DbSet<Producto> Productos { get; set; }

        // public DbSet<SubCategoriaDTO> SubCategoriaDTOs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 🔸 Mapea automáticamente las configuraciones si usas FluentAPI en el futuro
            // modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppfarmaceuticaContex).Assembly);

            // 🔸 Configuración básica de la entidad Usuario
            modelBuilder.Entity<Usuario>(entity =>
            {
                entity.ToTable("Usuarios");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Nombre)
                      .IsRequired()
                      .HasMaxLength(100);

                entity.Property(e => e.Email)
                      .IsRequired()
                      .HasMaxLength(150);

                entity.Property(e => e.UsuarioNombre)
                .IsRequired()
                .HasMaxLength(150);

                // Crear índice único en UsuarioNombre
                entity.HasIndex(e => e.UsuarioNombre)
                    .IsUnique();

                entity.Property(e => e.Password)
                      .IsRequired();

                entity.Property(e => e.Rol)
                      .IsRequired();

                entity.Property(e => e.FechaCreacion)
                      .HasDefaultValueSql("GETDATE()");


            });

            modelBuilder.Entity<SubCategoria>()
            .HasOne(sc => sc.Categoria)
            .WithMany(c => c.SubCategorias)
            .HasForeignKey(sc => sc.CategoriaId)
            .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Producto>()
                .HasOne(p => p.Categoria)
                .WithMany()
                .HasForeignKey(p => p.CategoriaId)
                .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
