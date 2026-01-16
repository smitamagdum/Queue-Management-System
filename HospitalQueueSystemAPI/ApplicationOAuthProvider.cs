using Microsoft.Owin.Security;
using Microsoft.Owin.Security.OAuth;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using HospitalQueueSystemDA;
using HospitalQueueSystemObjects;

namespace HospitalQueueSystemAPI
{
    public class ApplicationOAuthProvider : OAuthAuthorizationServerProvider
    {
        private string userIdForTokenResponse;

        // Accept all clients (you can add your logic later)
        public override async Task ValidateClientAuthentication(OAuthValidateClientAuthenticationContext context)
        {
            context.Validated();
        }

        // Validate username + password
        public override async Task GrantResourceOwnerCredentials(OAuthGrantResourceOwnerCredentialsContext context)
        {
            // Validate user from DB
            AuthUser user = GetUser(context.UserName, context.Password);

            if (user == null)
            {
                context.SetError("invalid_grant", "Invalid username or password.");
                return;
            }

            // OPTIONAL: If you want to enforce active/specific status
            if (user.CompState != 3)
            {
                context.SetError("invalid_grant", "User is not active.");
                return;
            }

            // Save ID for token response
            userIdForTokenResponse = user.Id;

            // Create identity with required claims
            var identity = new ClaimsIdentity(context.Options.AuthenticationType);

            identity.AddClaim(new Claim(ClaimTypes.NameIdentifier, user.Id));
            identity.AddClaim(new Claim(ClaimTypes.Name, user.Name));

            identity.AddClaim(new Claim("UserType", user.UserType.ToString()));
            identity.AddClaim(new Claim("CompState", user.CompState.ToString()));

            // Additional custom claim
            identity.AddClaim(new Claim("LoggedOn", DateTime.UtcNow.ToString()));

            // Additional properties returned to client
            var props = new AuthenticationProperties(new Dictionary<string, string>
            {
                { "Name", user.Name },
                { "UserType", user.UserType.ToString() },
                { "CompState", user.CompState.ToString() }
            });

            // Create authentication ticket
            var ticket = new AuthenticationTicket(identity, props);
            context.Validated(ticket);
        }

        // Add custom properties to response
        public override Task TokenEndpoint(OAuthTokenEndpointContext context)
        {
            foreach (var item in context.Properties.Dictionary)
            {
                context.AdditionalResponseParameters.Add(item.Key, item.Value);
            }

            return Task.FromResult<object>(null);
        }

        // Save session (your custom logic)
        public override Task TokenEndpointResponse(OAuthTokenEndpointResponseContext ctx)
        {
            var p = ctx.AdditionalResponseParameters;

            // Example: You save access token in database
            HelperDA.saveAPISession(
                ctx.AccessToken,
                string.Empty,
                userIdForTokenResponse,
                Convert.ToInt32(p["UserType"]),
                Convert.ToDateTime(p[".issued"]),
                Convert.ToDateTime(p[".expires"]),
                DateTime.Now,
                true
            );

            return base.TokenEndpointResponse(ctx);
        }

        // DB login
        private AuthUser GetUser(string username, string password)
        {
            User u = new User
            {
                UserId = username,
                Password = password
            };

            IAccountDA db = new AccountDA();
            return db.ValidateLogin(u);
        }
    }
}
