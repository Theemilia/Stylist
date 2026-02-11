using BL.Interface;
using Microsoft.Extensions.DependencyInjection;

namespace BL.Configuration
{
    public static class ConfigureServices
    {
        public static IServiceCollection AddServices(this IServiceCollection services)
        {
            services.AddSingleton<IUserService, UserService>();
            services.AddSingleton<IClothService, ClothService>();
            services.AddSingleton<IApplicationRequestService, ApplicationRequestService>();
            services.AddSingleton<ILookService, LookService>();
            services.AddSingleton<ILookToApplicationService, LookToApplicationService>();
            services.AddSingleton<ILookToClothService, LookToClothService>();

            return services;
        }
    }
}
