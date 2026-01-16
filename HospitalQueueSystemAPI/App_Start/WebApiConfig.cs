using System.Web.Http;
using Microsoft.Owin.Security.OAuth;

namespace HospitalQueueSystemAPI
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            // IMPORTANT: Enable OAuth Bearer token validation inside Web API
            config.SuppressDefaultHostAuthentication();
            config.Filters.Add(new HostAuthenticationFilter(OAuthDefaults.AuthenticationType));

            // Enable Attribute Routing
            config.MapHttpAttributeRoutes();

            // Default Web API Route
            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "api/{controller}/{id}",
                defaults: new { id = RouteParameter.Optional }
            );
        }
    }
}
