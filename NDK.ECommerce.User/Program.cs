using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NDK.ECommerce.Infrastructure;
using NDK.ECommerce.Infrastructure.Data;
using NDK.ECommerce.Users;
using NDK.ECommerce.Users.Data;
using NDK.ECommerce.Users.Models;
using NDK.ECommerce.Users.Services;
using OpenIddict.Server;
using OpenIddict.Validation.AspNetCore;
using System.IdentityModel.Tokens.Jwt;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<UserDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
    options.UseOpenIddict();
});
builder.Services.AddScoped<DbContext>(provider => provider.GetRequiredService<UserDbContext>());
builder.Services.AddTransient(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddTransient(typeof(IRepositoryWithTypedId<,>), typeof(RepositoryWithTypedId<,>));
ModuleInitializer.ConfigureService(builder.Services);
builder.Services.AddIdentity<User, Role>(options =>
{
    options.Password.RequireDigit = false;
    options.Password.RequiredLength = 4;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
    options.Password.RequiredUniqueChars = 0;
    options.ClaimsIdentity.UserNameClaimType = JwtRegisteredClaimNames.Sub;
})
  .AddEntityFrameworkStores<UserDbContext>()
  .AddSignInManager<SignInManager<User>>()
  .AddDefaultTokenProviders();
builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = OpenIddictValidationAspNetCoreDefaults.AuthenticationScheme;
});

builder.Services.AddOpenIddict()
    .AddCore(options =>
    {
        options.UseEntityFrameworkCore()
               .UseDbContext<UserDbContext>();
    })
    .AddServer(options =>
    {
        options
            .SetTokenEndpointUris("/connect/token");

        options
            .AllowPasswordFlow()         // BẮT BUỘC nếu dùng password
            .AllowRefreshTokenFlow()    // nếu muốn cấp refresh_token
            .AcceptAnonymousClients() // nếu không yêu cầu xác thực client
            .AddDevelopmentEncryptionCertificate()
            .AddDevelopmentSigningCertificate()
            .UseAspNetCore()
            .EnableAuthorizationEndpointPassthrough();
        options.AddEventHandler<OpenIddictServerEvents.HandleTokenRequestContext>(builder =>
        {
            builder.UseScopedHandler<PasswordGrantHandler>();
            builder.SetOrder(int.MinValue); // chạy sớm nhất
        });
    }).AddValidation(options =>
{
    options.UseLocalServer();
    options.UseAspNetCore();
});


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

using (var scope = app.Services.CreateScope())
{
    await ModuleInitializer.SeedOpenIddictClients(scope.ServiceProvider);
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();

app.UseAuthorization();


app.MapControllers();

app.Run();
