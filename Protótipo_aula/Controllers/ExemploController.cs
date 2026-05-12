using Microsoft.AspNetCore.Mvc;

namespace Protótipo_aula.Controllers
{
    public class ExemploController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
