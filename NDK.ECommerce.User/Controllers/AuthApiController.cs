using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using NDK.ECommerce.Infrastructure.Data;
using NDK.ECommerce.Users.Models;
using NDK.ECommerce.Users.Services;
using NDK.ECommerce.Users.ViewModels;
using OpenIddict.Abstractions;
using OpenIddict.Server.AspNetCore;

namespace NDK.ECommerce.Users.Controllers
{
    [Area("Users")]
    [Route("api/auth")]
    [Controller]
    public class AuthApiController : ControllerBase
    {
        private readonly IAuthenticationService _authService;
        private readonly UserManager<User> _userManager;
        public AuthApiController(IAuthenticationService authService, UserManager<User> userManager)
        {
            _authService = authService;
            _userManager = userManager;
        }
        [HttpPost]
        public async Task<IActionResult> Exchange()
        {
            var request = HttpContext.GetOpenIddictServerRequest();

            if (!request.IsPasswordGrantType())
                return BadRequest(new { error = "Unsupported grant type." });

            var result = await _authService.AuthenticateAsync(request.Username, request.Password);
            if (!result.Succeeded)
                return Forbid();

            var user = await _userManager.FindByNameAsync(request.Username);
            var principal = await _authService.CreatePrincipalAsync(user);

            return SignIn(principal, OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterFM form)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userExists = await _userManager.FindByNameAsync(form.Username);
            if (userExists != null)
                return BadRequest("Username already taken");

            var user = new User
            {
                UserName = form.Username,
                Email = form.Email
            };

            var result = await _userManager.CreateAsync(user, form.Password);

            if (!result.Succeeded)
                return BadRequest(result.Errors);

            return Ok("User registered successfully");
        }
    }
}
