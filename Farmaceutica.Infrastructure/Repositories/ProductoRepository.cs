using Farmaceutica.Core.DTOs;
using Farmaceutica.Core.Entities;
using Farmaceutica.Core.Interfaces;
using Farmaceutica.Infrastructure.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Farmaceutica.Infrastructure.Repositories
{
    public class ProductoRepository : IProductoRepository
    {
        private readonly AppFarmaceuticaContex _context;
        private readonly ILogger<ProductoRepository> _logger;

        public ProductoRepository(AppFarmaceuticaContex context, ILogger<ProductoRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<int> CreateAsync(Producto producto)
        {
            try
            {
                return await _context.Database.ExecuteSqlRawAsync(
                     "EXEC SP_PRODUCTO @Operacion={0}, @Nombre={1}, @Descripcion={2}, @Precio={3},@StockTotal={4},@StockLocal={5},@StockDelivery={6},@CategoriaId={7},@SubCategoriaId={8},@Codigo={9}",
                     "INSERT",
                     producto.Nombre,
                     producto.Descripcion,
                     producto.Precio,
                     producto.StockTotal,
                     producto.StockLocal,
                     producto.StockDelivery,
                     producto.CategoriaId,
                     producto.SubCategoriaId,
                     producto.Codigo

                 );

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error en CreateAsync: {ex.Message}");
                return 0;
            }
        }

        public async Task<int> DeleteAsync(int id)
        {
            try
            {
                return await _context.Database.ExecuteSqlRawAsync(
                    "EXEC SP_PRODUCTO @Operacion={0}, @Id={1}",
                    "DELETE", id);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error en DeleteAsync: {ex.Message}");
                return 0;
            }
        }

        public async Task<IEnumerable<ProductoDTO>> GetAllAsync()
        {
            try
            {
                // Parametro seguro para el SP
                var paramOperacion = new SqlParameter("@Operacion", "GET");

                // Ejecuta el stored procedure y mapea al DTO
                var productos = await _context.Database
                    .SqlQueryRaw<ProductoDTO>("EXEC SP_PRODUCTO @Operacion", paramOperacion)
                    .ToListAsync();

                return productos; // 👈 corregido
            }
            catch (SqlException sqlEx)
            {
                _logger.LogError(sqlEx, "Error ejecutando SP_PRODUCTO");
                return Enumerable.Empty<ProductoDTO>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener la lista de productos");
                return Enumerable.Empty<ProductoDTO>();
            }
        }


        public async Task<Producto?> GetByIdAsync(int id)
        {
            try
            {

                var producto = await _context.Productos
                    .FromSqlRaw("EXEC SP_PRODUCTO @Operacion={0}, @Id={1}", "GETBYID", id)
                    .ToListAsync();


                return producto.FirstOrDefault();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error en GetByIdAsync: {ex.Message}");
                return null;
            }
        }

        public async Task<int> UpdateAsync(Producto producto)
        {
            try
            {
                return await _context.Database.ExecuteSqlRawAsync(
                     "EXEC SP_PRODUCTO @Operacion={0},@Id={1}, @Nombre={2}, @Descripcion={3}, @Precio={4},@StockTotal={5},@StockLocal={6},@StockDelivery={7},@CategoriaId={8},@SubCategoriaId={8},@Codigo={10}",
                     "UPDATE",
                     producto.Id,
                     producto.Nombre,
                     producto.Descripcion,
                     producto.Precio,
                     producto.StockTotal,
                     producto.StockLocal,
                     producto.StockDelivery,
                     producto.CategoriaId,
                     producto.SubCategoriaId,
                     producto.Codigo
                 );

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error en UpdateAsync: {ex.Message}");
                return 0;
            }
        }

        
    }
}
