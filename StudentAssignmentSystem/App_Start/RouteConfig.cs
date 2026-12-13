using System.Web.Mvc;
using System.Web.Routing;

namespace OgrenciOdevSistemi
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            // SEO / Turkish Routes
            routes.MapRoute(
                name: "Login",
                url: "giris",
                defaults: new { controller = "Account", action = "Login" }
            );

            routes.MapRoute(
                name: "Register",
                url: "kayit",
                defaults: new { controller = "Account", action = "Register" }
            );

            routes.MapRoute(
                name: "Logout",
                url: "cikis",
                defaults: new { controller = "Account", action = "Logout" }
            );

            routes.MapRoute(
                name: "StudentPanel",
                url: "ogrenci-paneli",
                defaults: new { controller = "Student", action = "Index" }
            );

            routes.MapRoute(
                name: "AdminPanel",
                url: "yonetim",
                defaults: new { controller = "Admin", action = "Index" }
            );

            routes.MapRoute(
                name: "AdminAssignments",
                url: "yonetim/odevler",
                defaults: new { controller = "Admin", action = "Assignments" }
            );

            routes.MapRoute(
                name: "AdminEditAssignment",
                url: "yonetim/odev-duzenle/{id}",
                defaults: new { controller = "Admin", action = "EditAssignment" }
            );

            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "Account", action = "Login", id = UrlParameter.Optional }
            );
        }
    }
}
