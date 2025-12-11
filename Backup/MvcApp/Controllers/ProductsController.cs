using System.Web.Mvc;

namespace MvcApp.Controllers
{
    public class ProductsController : Controller
    {
        public ActionResult Index()
        {
            ViewBag.Message = "Lista de produtos de exemplo.";
            return View();
        }
    }
}