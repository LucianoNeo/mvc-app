using System.Web.Mvc;

namespace MvcApp.Controllers
{
    public class ContactController : Controller
    {
        public ActionResult Index()
        {
            ViewBag.Message = "Página de contato - exemplo.";
            return View();
        }
    }
}