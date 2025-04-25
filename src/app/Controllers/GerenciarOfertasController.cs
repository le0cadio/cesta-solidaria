using Microsoft.AspNetCore.Mvc;

namespace app.Controllers
{
    public class GerenciarOfertasController : Controller
    {
        public IActionResult GerenciarOfertas()
        {
            return View();
        }
    }
}
