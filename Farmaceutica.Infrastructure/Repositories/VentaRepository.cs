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
    }
}
