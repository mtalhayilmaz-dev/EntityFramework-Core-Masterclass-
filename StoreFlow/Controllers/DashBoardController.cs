using Microsoft.AspNetCore.Mvc;

namespace StoreFlow.Controllers
{
    public class DashBoardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
