namespace NDK.ECommerce.Infrastructure
{
    public interface IModuleInitializer
    {
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env);
        public void ConfigureService(IServiceCollection serviceCollection);
    }
}
