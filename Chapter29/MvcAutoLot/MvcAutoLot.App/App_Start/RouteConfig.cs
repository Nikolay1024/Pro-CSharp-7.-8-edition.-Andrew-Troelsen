using System.Web.Mvc;
using System.Web.Routing;

namespace MvcAutoLot.App
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            // Создает сокращенный вариант маршрута, который может содержать любое кол-во
            // дополнительных параметров URL благодаря заполнителю {*pathInfo}.
            // http://localhost/Contact, http://localhost/Contact/Foo/Bar
            routes.MapRoute(
                name: "Contact",
                url: "Contact/{*pathInfo}",
                defaults: new { controller = "Home", action = "Contact" });
            routes.MapRoute(name: "About",
                url: "About/{*pathInfo}",
                defaults: new { controller = "Home", action = "About" });

            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "Inventory", action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}
