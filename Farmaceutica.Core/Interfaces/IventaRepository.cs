using Farmaceutica.Core.DTOs;
using Farmaceutica.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Farmaceutica.Core.Interfaces
{
    public interface IventaRepository
    {
        
        Task<int> RegistrarVentaAsync(int usuId);

        Task<DetalleVentaDto> RegistrarDetalleVentaAsync(DetalleVentaDto venta);

        TotalesVentaDto CalcularTotalesConSP(int comprId);
        IEnumerable<DetalleVentaListarDto> GetVentaDetalle(int ventaId);
    }
}
