using Farmaceutica.Core.Interfaces;
using Farmaceutica.Web.Controllers.Mantenimentos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Farmaceutica.Web.Controllers.Ventas
{
    public class VentaController : Controller
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<CategoriaController> _logger;

        public VentaController(ILogger<CategoriaController> logger, IConfiguration configuration)
        {
            _configuration = configuration;
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }
    }
}
