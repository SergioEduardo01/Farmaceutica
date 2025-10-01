using Microsoft.AspNetCore.Mvc;

namespace Farmaceutica.Web.Controllers
{
    public class AccesoController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }


        public IActionResult Registro()
        {
            return View();
        }

        public IActionResult RestaurarConstrasenia()
        {
            return View();
        }
    }
}
