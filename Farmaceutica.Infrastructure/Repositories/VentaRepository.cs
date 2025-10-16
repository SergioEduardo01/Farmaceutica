using DocumentFormat.OpenXml.Office2010.Excel;
using Farmaceutica.Core.DTOs;
using Farmaceutica.Core.Entities;
using Farmaceutica.Core.Interfaces;
using Farmaceutica.Infrastructure.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Farmaceutica.Infrastructure.Repositories
{
    public class VentaRepository : IventaRepository
    {
        private readonly AppFarmaceuticaContex _context;

        public VentaRepository(AppFarmaceuticaContex context)
        {
            _context = context;
        }

        public async Task<DetalleVentaDto> RegistrarDetalleVentaAsync(DetalleVentaDto detalle)
        {
            var pVentaId = new SqlParameter("@COMPR_ID", detalle.VentId);
            var pProductoId = new SqlParameter("@PROD_ID", detalle.ProdId);
            var pPrecio = new SqlParameter("@PROD_PCOMPRA", detalle.ProdPVenta);
            var pCantidad = new SqlParameter("@DETC_CANT", detalle.DetvCant);

            // Ejecutamos el SP
            await _context.Database
                .ExecuteSqlRawAsync(
                    "EXEC SP_I_COMPRA_02 @COMPR_ID, @PROD_ID, @PROD_PCOMPRA, @DETC_CANT",
                    pVentaId, pProductoId, pPrecio, pCantidad);

            return detalle;
        }

        public async Task<int> RegistrarVentaAsync(int usuId)
        {
            var param = new SqlParameter("@USU_ID", usuId);

            // Ejecutamos el SP y obtenemos el ID insertado
            var result = await _context.Database
                .SqlQueryRaw<int>("EXEC SP_I_COMPRA_01 @USU_ID", param)
                .ToListAsync();

            return result.FirstOrDefault();
        }

        public TotalesVentaDto CalcularTotalesConSP(int comprId)
        {
            // Usando FromSqlRaw para ejecutar el SP y mapear al DTO
            var resultado = _context.Set<TotalesVentaDto>()
                .FromSqlRaw("EXEC SP_U_COMPRA_01 @COMPR_ID = {0}", comprId)
                .AsEnumerable()
                .FirstOrDefault();

            if (resultado == null)
                throw new Exception("Venta no encontrada");

            return resultado;
        }

        public IEnumerable<DetalleVentaListarDto> GetVentaDetalle(int ventId)
        {
            var param = new SqlParameter("@COMPR_ID", ventId);

            // Keyless entity mapping
            return _context.Set<DetalleVentaListarDto>()
                .FromSqlRaw("EXEC SP_L_COMPRA_01 @COMPR_ID", param)
                .AsNoTracking()
                .ToList();
        }

        public async Task GuardarVentaAsync(VentaGuardarDto dto)
        {
            var parameters = new[]
            {
            new SqlParameter("@COMPR_ID", dto.VentId),
            new SqlParameter("@PAG_ID", dto.PagId),
            new SqlParameter("@PROV_ID", dto.CliId),
            new SqlParameter("@PROV_RUC", dto.CliRuc ?? (object)DBNull.Value),
            new SqlParameter("@PROV_DIRECC", dto.CliDirecc ?? (object)DBNull.Value),
            new SqlParameter("@PROV_CORREO", dto.CliCorreo ?? (object)DBNull.Value),
            new SqlParameter("@COMPR_COMENT", dto.VentComent ?? (object)DBNull.Value),
            new SqlParameter("@MON_ID", dto.MonId)
        };

            await _context.Database.ExecuteSqlRawAsync(
                "EXEC [dbo].[SP_U_COMPRA_03] @COMPR_ID, @PAG_ID, @PROV_ID, @PROV_RUC, @PROV_DIRECC, @PROV_CORREO, @COMPR_COMENT, @MON_ID",
                parameters
            );
        }

        public async Task EliminarDetalleVentaAsync(int detv_id)
        {
            var param = new SqlParameter("@DETC_ID", detv_id);
            await _context.Database.ExecuteSqlRawAsync("EXEC SP_D_COMPRA_01 @DETC_ID", param);
            Console.WriteLine($"✅ SP_D_COMPRA_01 ejecutado para detv_id={detv_id}");
        }


        public Venta ObtenerVentaPorId(int id)
        {
            return _context.Ventas
                .FirstOrDefault(v => v.Id == id);
        }


        public List<DetalleVentaFacturaDto> ListarDetalleVenta(int ventaId)
        {
            return _context.DetalleVentas
                .Where(d => d.VentaId == ventaId && d.IsActive)
                .Select(d => new DetalleVentaFacturaDto
                {
                    Categoria = d.Producto.Categoria.Nombre,
                    ProductoNombre = d.Producto.Nombre,
                   
                    PrecioUnitario = d.Precio,
                    Cantidad = d.Cantidad,
                    TotalVenta = d.TotalVenta
                }).ToList();
        }

        

        public string? ObtenerNombrePorId(int EncargadoId)
        {
            var usuario = _context.Usuarios
                .FirstOrDefault(u => u.Id == EncargadoId);

            return usuario?.Nombre; // Retorna null si no existe
        }

        public string? ObtenerNombrePorId(int? clienteId)
        {
            var usuario = _context.Usuarios
               .FirstOrDefault(u => u.Id == clienteId);

            return usuario?.Nombre; // Retorna null si no existe
        }
    }
}
