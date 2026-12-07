using Microsoft.AspNetCore.Mvc;

namespace RentSaned.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Index()
        {
            ViewBag.sessionId = HttpContext.Session.GetString("id");
            ViewBag.sessionUserName = HttpContext.Session.GetString("username");
            ViewBag.sessionEmail = HttpContext.Session.GetString("email");
            return View();
        }
    }
}
