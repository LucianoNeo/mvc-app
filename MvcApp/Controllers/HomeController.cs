using System.Web.Mvc;

namespace MvcApp.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            ViewBag.Message = "Bem-vindo à página inicial (Home/Index).";
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Sobre esta aplicação MVC de exemplo.";
            return View();
        }
    }
}
