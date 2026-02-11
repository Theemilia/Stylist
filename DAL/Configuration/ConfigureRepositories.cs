using DAL.Interface;
using DAL.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace DAL.Configuration
{
    public static class ConfigureRepositories
    {
        public static IServiceCollection AddRepositories(this IServiceCollection services)
        {
            services.AddSingleton<IUserRepository, UserRepository>();
            services.AddSingleton<IClothRepository, ClothRepository>();
            services.AddSingleton<IApplicationRequestRepository, ApplicationRequestRepository>();
            services.AddSingleton<ILookRepository, LookRepository>();
            services.AddSingleton<ILookToApplicationRepository, LookToApplicationRepository>();
            services.AddSingleton<ILookToClothRepository, LookToClothRepository>();

            return services;
        }
    }
}
