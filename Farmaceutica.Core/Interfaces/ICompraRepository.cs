using Farmaceutica.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Farmaceutica.Core.Interfaces
{
    public interface ICompraRepository
    {
        TotalesCompraDto CalcularTotalesConSP(int comprId);
        Task<int> RegistrarCompraAsync(int usuId);

        Task<DetalleCompraDto> RegistrarDetalleCompraAsync(DetalleCompraDto compra);

        IEnumerable<DetalleCompraListarDto> GetCompraDetalle(int compraId);
    }
}
