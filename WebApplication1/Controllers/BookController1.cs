using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    public class BookController1 : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
   