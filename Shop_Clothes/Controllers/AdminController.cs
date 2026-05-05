using Microsoft.AspNetCore.Mvc;

namespace Shop_Clothes.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
