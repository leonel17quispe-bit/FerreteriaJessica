using Microsoft.AspNetCore.Mvc;

namespace pe.com.ferreteriajessica.Controllers
{
    public class MenuController : Controller
    {
        public IActionResult Index()
        {
            
            return View();
        }
    }
}
