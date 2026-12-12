using Microsoft.AspNetCore.Mvc;

namespace pe.com.ciberelectrik.mvc.Controllers
{
    public class ProductoController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
