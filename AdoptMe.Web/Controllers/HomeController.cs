using Microsoft.AspNetCore.Mvc;

namespace AdoptMe.Web.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
