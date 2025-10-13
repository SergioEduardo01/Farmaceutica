using Farmaceutica.Core.DTOs;
using Farmaceutica.Core.Entities;
using Farmaceutica.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Farmaceutica.Application.Services
{
    public class VentaService
    {
        private readonly IventaRepository _ventaRepository;

        public VentaService(IventaRepository ventaRepository)
        {
            _ventaRepository = ventaRepository;
        }

        public async Task<int> GuardarDetalleAsync(int usuId)
        {
            return await _ventaRepository.RegistrarVentaAsync(usuId);
        }

        public async Task<DetalleVentaDto> GuardarDetalleVentaAsync(DetalleVentaDto dto)
        {
            var detalle = new DetalleVentaDto
            {
                VentId = dto.VentId,
                ProdId = dto.ProdId,
                ProdPVenta = dto.ProdPVenta,
                DetvCant = dto.DetvCant
            };

            return await _ventaRepository.RegistrarDetalleVentaAsync(detalle);
        }
    }
}
