using NDK.ECommerce.Infrastructure;
using NDK.ECommerce.Users.Services;
using OpenIddict.Abstractions;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace NDK.ECommerce.Users
{
    public class ModuleInitializer 
    {
        public static void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
           
        }

        public static void ConfigureService(IServiceCollection serviceCollection)
        {
            serviceCollection.AddScoped<IAuthenticationService, AuthenticationService>();
            serviceCollection.AddScoped<PasswordGrantHandler>();
        }
        public static async Task SeedOpenIddictClients(IServiceProvider services)
        {
            var manager = services.GetRequiredService<IOpenIddictApplicationManager>();

            if (await manager.FindByClientIdAsync("my-client") == null)
            {
                await manager.CreateAsync(new OpenIddictApplicationDescriptor
                {
                    ClientId = "my-client",
                    ClientSecret = "my-secret",
                    DisplayName = "Test Client",
                    Permissions =
            {
                Permissions.Endpoints.Token,
                Permissions.GrantTypes.Password,
                Permissions.GrantTypes.RefreshToken
            }
                });
            }
        }

    }
}
