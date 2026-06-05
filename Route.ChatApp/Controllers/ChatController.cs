using Microsoft.AspNetCore.Mvc;

namespace Route.ChatApp.Controllers
{
    public class ChatController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
