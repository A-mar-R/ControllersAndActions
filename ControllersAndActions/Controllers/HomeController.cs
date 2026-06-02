using Microsoft.AspNetCore.Mvc;

namespace ControllersAndActions.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public string Display()
        {
            return "Hello from Display action!";
        }
        public int  Id(int id)
        {
            return id;
        }
    }
}
