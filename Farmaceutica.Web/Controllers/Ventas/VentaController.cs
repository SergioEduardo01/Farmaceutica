using Farmaceutica.Application.Services;
using Farmaceutica.Core.DTOs;
using Farmaceutica.Core.Interfaces;
using Farmaceutica.Web.Controllers.Mantenimentos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Farmaceutica.Web.Controllers.Ventas
{
    public class VentaController : Controller
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<VentaController> _logger; private readonly VentaService _ventaService;
        public VentaController(ILogger<VentaController> logger, IConfiguration configuration,VentaService ventaService)
        {
            _configuration = configuration;
            _logger = logger;
            _ventaService = ventaService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Registrar(int usu_id)
        {
            try
            {
                var idGenerado = await _ventaService.GuardarDetalleAsync(usu_id);
                return Json(new { ok = true, message = "Venta registrada correctamente", id = idGenerado });
            }
            catch (Exception ex)
            {
                return Json(new { ok = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> GuardarDetalle([FromForm] DetalleVentaDto dto)
        {
            try
            {
                var detalleGuardado = await _ventaService.GuardarDetalleVentaAsync(dto);
                return Json(new
                {
                    ok = true,
                    message = "Detalle guardado correctamente",
                    data = new
                    {
                        detalleGuardado.VentId,
                        detalleGuardado.ProdId,
                        detalleGuardado.ProdPVenta,
                        detalleGuardado.DetvCant
                    }
                });
            }
            catch (Exception ex)
            {
                return Json(new { ok = false, message = ex.Message });
            }
        }

    }
}
