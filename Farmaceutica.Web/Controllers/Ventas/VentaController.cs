using Farmaceutica.Application.Services;
using Farmaceutica.Core.DTOs;
using Farmaceutica.Core.Interfaces;
using Farmaceutica.Infrastructure.Repositories;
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

        [HttpPost]
        public IActionResult Calculo(int vent_id)
        {
            try
            {
                var totales = _ventaService.CalcularTotales(vent_id);
                return Json(totales);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> EliminarDetalle(int detv_id)
        {
            await _ventaService.EliminarDetalleVentaAsync(detv_id);
            return Json(new { ok = true, message = "Detalle eliminado correctamente" });
        }


        [HttpPost]
        public IActionResult ListarDetalle(int vent_id)
        {
            var datos = _ventaService.ObtenerDetalleVenta(vent_id);

            var data = datos.Select(row => new object[]
            {
            row.Categoria,
            row.Producto,
            row.Unidad.ToString(), // Enum como string para mostrar
            row.Precio,
            row.Cantidad,
            row.TotalVenta,
            $"<button type='button' onClick='eliminar({row.Id},{row.VentaId})' " +
            $"id='{row.Id}' class='btn btn-danger btn-icon waves-effect waves-light'>" +
            "<i class='ri-delete-bin-5-line'></i></button>"
            }).ToArray();

            var results = new
            {
                sEcho = 1,
                iTotalRecords = data.Length,
                iTotalDisplayRecords = data.Length,
                aaData = data
            };

            return Json(results);
        }


        [HttpPost]
        public async Task<IActionResult> GuardarVenta([FromForm] VentaGuardarDto dto)
        {
            try
            {
                await _ventaService.GuardarVentaAsync(dto);

                return Json(new
                {
                    ok = true,
                    message = $"Venta registrada correctamente con Nro: V-{dto.VentId}"
                });
            }
            catch (Exception ex)
            {
                return Json(new { ok = false, message = ex.Message });
            }
        }


        public IActionResult Ver(int v)
        {
            var model = _ventaService.ObtenerVentaParaVista(v);
            if (model == null) return NotFound("Venta no encontrada");
            return View(model);
        }


    }
}
