using Farmaceutica.Application.Services;
using Farmaceutica.Core.DTOs;
using Farmaceutica.Core.Interfaces;
using Farmaceutica.Web.Controllers.Ventas;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Farmaceutica.Web.Controllers.Inventarios
{
    public class CompraController : Controller
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<CompraController> _logger; 
        private readonly ICompraRepository _compraRepository;
        private readonly CompraService _compraService;
        public CompraController(ILogger<CompraController> logger, IConfiguration configuration, ICompraRepository compraRepository, CompraService compraService)
        {
            _configuration = configuration;
            _logger = logger;
            _compraRepository = compraRepository;
            _compraService = compraService;
        }
        // GET: CompraController
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Registrar(int usu_id)
        {
            try
            {
                var idGenerado = await _compraRepository.RegistrarCompraAsync(usu_id);
                return Json(new { ok = true, message = "Venta registrada correctamente", id = idGenerado });
            }
            catch (Exception ex)
            {
                return Json(new { ok = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> GuardarDetalle([FromForm] DetalleCompraDto dto)
        {
            try
            {
                var detalleGuardado = await _compraService.GuardarDetalleCompraAsync(dto);
                return Json(new
                {
                    ok = true,
                    message = "Detalle guardado correctamente",
                    data = new
                    {
                        detalleGuardado.ComprId,
                        detalleGuardado.ProdId,
                        detalleGuardado.ProdPCompra,
                        detalleGuardado.DetcCant
                    }
                });
            }
            catch (Exception ex)
            {
                return Json(new { ok = false, message = ex.Message });
            }
        }

        [HttpPost]
        public IActionResult Calculo(int compr_id)
        {
            try
            {
                var totales = _compraService.CalcularTotales(compr_id);
                return Json(totales);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpPost]
        public IActionResult ListarDetalle(int compr_id)
        {
            var datos = _compraService.ObtenerDetalleCompra(compr_id);

            var data = datos.Select(row => new object[]
            {
            row.Categoria,
            row.Producto,
            row.Unidad.ToString(), // Enum como string para mostrar
            row.Precio,
            row.Cantidad,
            row.TotalCompra,
            $"<button type='button' onClick='eliminar({row.Id},{row.CompraId})' " +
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
    }
}
