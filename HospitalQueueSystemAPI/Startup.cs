using System;
using Microsoft.Owin;
using Owin;
using Microsoft.Owin.Cors;
using Microsoft.Owin.Security.OAuth;
using System.Web.Http;

[assembly: OwinStartup(typeof(HospitalQueueSystemAPI.Startup))]
namespace HospitalQueueSystemAPI
{
    public class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            HttpConfiguration config = new HttpConfiguration();

            // Required for Bearer authentication to work
            config.SuppressDefaultHostAuthentication();
            config.Filters.Add(new HostAuthenticationFilter(OAuthDefaults.AuthenticationType));

            // Enable CORS
            app.UseCors(CorsOptions.AllowAll);

            // Setup OAuth token server + token validation
            ConfigureOAuth(app);

            // Register API routes
            WebApiConfig.Register(config);

            // Attach Web API to OWIN pipeline
            app.UseWebApi(config);
            app.MapSignalR();   // Enable SignalR
        }

        public void ConfigureOAuth(IAppBuilder app)
        {
            var OAuthServerOptions = new OAuthAuthorizationServerOptions()
            {
                AllowInsecureHttp = true,            // For local testing
                TokenEndpointPath = new PathString("/token"),
                AccessTokenExpireTimeSpan = TimeSpan.FromHours(8),
                Provider = new ApplicationOAuthProvider()
            };

            // Token generation endpoint
            app.UseOAuthAuthorizationServer(OAuthServerOptions);

            // Enable Bearer token validation
            app.UseOAuthBearerAuthentication(new OAuthBearerAuthenticationOptions());
        }
    }
}
