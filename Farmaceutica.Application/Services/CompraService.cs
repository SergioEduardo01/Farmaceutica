using Farmaceutica.Core.DTOs;
using Farmaceutica.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Farmaceutica.Application.Services
{
    public class CompraService
    {
        private readonly ICompraRepository _compraRepository;

        public CompraService(ICompraRepository compraRepository)
        {
            _compraRepository = compraRepository;
        }

        public async Task<DetalleCompraDto> GuardarDetalleCompraAsync(DetalleCompraDto dto)
        {
            var detalle = new DetalleCompraDto
            {
                ComprId = dto.ComprId,
                ProdId = dto.ProdId,
                ProdPCompra = dto.ProdPCompra,
                DetcCant = dto.DetcCant
            };

            return await _compraRepository.RegistrarDetalleCompraAsync(detalle);
        }

        public TotalesCompraDto CalcularTotales(int comprId)
        {
            return _compraRepository.CalcularTotalesConSP(comprId);
        }

        public IEnumerable<DetalleCompraListarDto> ObtenerDetalleCompra(int compraId)
        {
            var detalles = _compraRepository.GetCompraDetalle(compraId);

            // Convertir Unidad int a enum (si es necesario)
            foreach (var det in detalles)
            {
                det.Unidad = Enum.TryParse<UnidadEnum>(det.Unidad.ToString(), out var u) ? u : UnidadEnum.Unidad;
            }

            return detalles;
        }
    }
}
