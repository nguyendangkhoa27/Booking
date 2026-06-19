using Microsoft.AspNetCore.Identity;
using NDK.ECommerce.Users.Models;
using System.Security.Claims;

namespace NDK.ECommerce.Users.Services
{
    public interface IAuthenticationService
    {
        Task<SignInResult> AuthenticateAsync(string username, string password);
        Task<ClaimsPrincipal> CreatePrincipalAsync(User user);
    }
}
