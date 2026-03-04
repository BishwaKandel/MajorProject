using Microsoft.AspNetCore.Mvc;

namespace ChatBasedCRS.Controllers
{
    public class BaseController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
