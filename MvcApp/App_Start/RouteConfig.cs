using System.Web.Mvc;
using System.Web.Routing;

namespace MvcApp.App_Start
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            // Rota 1: rota personalizada para a loja (ex: /store)
            routes.MapRoute(
                name: "Store",
                url: "store",
                defaults: new { controller = "Products", action = "Index" }
            );

            // Rota 2: rota personalizada para contato (ex: /contato)
            routes.MapRoute(
                name: "Contato",
                url: "contato",
                defaults: new { controller = "Contact", action = "Index" }
            );

            // Rota 3: rota padrão (ex: /, /Home/Index, /Home/About)
            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new
                {
                    controller = "Home",
                    action = "Index",
                    id = UrlParameter.Optional
                }
            );
        }
    }
}
