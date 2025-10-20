using Farmaceutica.Core.DTOs;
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
    public class CompraRepository : ICompraRepository
    {
        private readonly AppFarmaceuticaContex _context;
        private readonly ILogger<CompraRepository> _logger;

        public CompraRepository(AppFarmaceuticaContex context, ILogger<CompraRepository> logger)
        {
            _context = context;
            _logger = logger;
        }
        public async Task<int> RegistrarCompraAsync(int usuId)
        {
            var param = new SqlParameter("@USU_ID", usuId);
            var paramOperacion = new SqlParameter("@Operacion", "REGISTRAR_COMPRA");
            // Ejecutamos el SP y obtenemos el ID insertado
            var result = await _context.Database
                .SqlQueryRaw<int>("EXEC SP_I_COMPRA_PROCESO_01 @USU_ID, @Operacion", param, paramOperacion)
                .ToListAsync();

            return result.FirstOrDefault();
        }

        public async Task<DetalleCompraDto> RegistrarDetalleCompraAsync(DetalleCompraDto detalle)
        {
            // @USU_ID no se usa en esta operación
            var pUsuId = new SqlParameter("@USU_ID", DBNull.Value);

            // Operación debe coincidir con tu SP
            var paramOperacion = new SqlParameter("@Operacion", "REGISTRAR");

            var pCompraId = new SqlParameter("@COMPR_ID", detalle.ComprId);
            var pProductoId = new SqlParameter("@PROD_ID", detalle.ProdId);
            var pPrecio = new SqlParameter("@PROD_PCOMPRA", detalle.ProdPCompra);
            var pCantidad = new SqlParameter("@DETC_CANT", detalle.DetcCant);

            await _context.Database.ExecuteSqlRawAsync(
                "EXEC SP_I_COMPRA_PROCESO_01 @USU_ID, @Operacion, @COMPR_ID, @PROD_ID, @PROD_PCOMPRA, @DETC_CANT",
                pUsuId, paramOperacion, pCompraId, pProductoId, pPrecio, pCantidad
            );

            return detalle;
        }


        public TotalesCompraDto CalcularTotalesConSP(int comprId)
        {
            var pUsuId = new SqlParameter("@USU_ID", DBNull.Value);
            var paramOperacion = new SqlParameter("@Operacion", "CALCULO");
            var pCompraId = new SqlParameter("@COMPR_ID", comprId);

            var resultado = _context.Set<TotalesCompraDto>()
                .FromSqlRaw(
                    "EXEC SP_I_COMPRA_PROCESO_01 @USU_ID, @Operacion, @COMPR_ID",
                    pUsuId, paramOperacion, pCompraId
                )
                .AsEnumerable()
                .FirstOrDefault();

            if (resultado == null)
                throw new Exception("Compra no encontrada");

            return resultado;
        }


        public IEnumerable<DetalleCompraListarDto> GetCompraDetalle(int comprId)
        {
            // @USU_ID no se usa, se pasa NULL
            var pUsuId = new SqlParameter("@USU_ID", DBNull.Value);

            // Operación que coincide con tu SP
            var paramOperacion = new SqlParameter("@Operacion", "LISTAR");

            // ID de la compra que quieres consultar
            var pCompraId = new SqlParameter("@COMPR_ID", comprId);

            return _context.Set<DetalleCompraListarDto>()
                .FromSqlRaw(
                    "EXEC SP_I_COMPRA_PROCESO_01 @USU_ID, @Operacion, @COMPR_ID",
                    pUsuId, paramOperacion, pCompraId
                )
                .AsNoTracking()
                .ToList();
        }

    }
}
