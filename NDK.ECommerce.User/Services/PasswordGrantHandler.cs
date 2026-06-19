using Microsoft.AspNetCore.Identity;
using OpenIddict.Server.AspNetCore;
using OpenIddict.Server;
using static OpenIddict.Abstractions.OpenIddictConstants;
using System.Security.Claims;
using NDK.ECommerce.Users.Models;
using OpenIddict.Abstractions;

namespace NDK.ECommerce.Users.Services
{
    public class PasswordGrantHandler : IOpenIddictServerHandler<OpenIddictServerEvents.HandleTokenRequestContext>
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;

        public PasswordGrantHandler(UserManager<User> userManager, SignInManager<User> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public async ValueTask HandleAsync(OpenIddictServerEvents.HandleTokenRequestContext context)
        {
            if (!context.Request.IsPasswordGrantType())
                return;

            var user = await _userManager.FindByNameAsync(context.Request.Username);
            if (user == null || !await _userManager.CheckPasswordAsync(user, context.Request.Password))
            {
                context.Reject(
                    error: Errors.InvalidGrant,
                    description: "The username/password is invalid.");
                return;
            }

            var identity = new ClaimsIdentity(
                OpenIddictServerAspNetCoreDefaults.AuthenticationScheme,
                Claims.Name, Claims.Role);
            identity.AddClaim(OpenIddictConstants.Claims.Subject, user.Id.ToString());
            identity.AddClaim(Claims.Name, user.UserName);

            var principal = new ClaimsPrincipal(identity);
            principal.SetScopes(new[] { Scopes.OpenId, Scopes.OfflineAccess });
            principal.SetResources("resource_server");

            context.Principal = principal;
        }
    }
}
