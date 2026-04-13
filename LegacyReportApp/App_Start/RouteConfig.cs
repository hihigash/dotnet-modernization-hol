using System.Web.Mvc;
using System.Web.Routing;

namespace LegacyReportApp
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            routes.MapRoute(
                name: "EstimatePrint",
                url: "Estimate/Print/{id}",
                defaults: new { controller = "Estimate", action = "Print" }
            );

            routes.MapRoute(
                name: "InvoicePrint",
                url: "Invoice/Print/{id}",
                defaults: new { controller = "Invoice", action = "Print" }
            );

            routes.MapRoute(
                name: "InvoiceFromEstimate",
                url: "Invoice/CreateFromEstimate/{estimateId}",
                defaults: new { controller = "Invoice", action = "CreateFromEstimate" }
            );

            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "Home", action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}
