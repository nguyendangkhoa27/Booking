using Microsoft.AspNetCore.Identity;
using NDK.ECommerce.Users.Models;
using OpenIddict.Abstractions;
using OpenIddict.Server.AspNetCore;
using System.Security.Claims;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace NDK.ECommerce.Users.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly SignInManager<User> _signInManager;
        private readonly UserManager<User> _userManager;
        public AuthenticationService(SignInManager<User> signInManager, UserManager<User> userManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }
        //phương thức đăng nhập
        public async Task<SignInResult> AuthenticateAsync(string username, string password)
        {
            var user = await _userManager.FindByNameAsync(username); //kiểm tra username 
            if (user == null)
                return SignInResult.Failed;

            return await _signInManager.CheckPasswordSignInAsync(user, password, false);
        }

        public async Task<ClaimsPrincipal> CreatePrincipalAsync(User user)
        {
            var identity = new ClaimsIdentity(
                OpenIddictServerAspNetCoreDefaults.AuthenticationScheme,
                Claims.Name,
                Claims.Role);

            identity.AddClaim(Claims.Subject, user.Id.ToString(), Destinations.AccessToken);
            identity.AddClaim(Claims.Name, user.UserName, Destinations.AccessToken); //thêm thông tin của user vào claims

            var roles = await _userManager.GetRolesAsync(user); // lấy role của user
            foreach (var role in roles)
            {
                identity.AddClaim(Claims.Role, role, Destinations.AccessToken); // thêm role vào claims
            }

            return new ClaimsPrincipal(identity);
        }
    }
}
