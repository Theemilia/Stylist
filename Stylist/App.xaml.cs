using DAL;
using BL.Configuration;
using DAL.Configuration;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using Common.Enums;

namespace Stylist
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static IServiceProvider ServiceProvider { get; private set; }
        public static User User { get; set; }

        public App()
        {
            var services = new ServiceCollection();
            services.AddDbContext<DbContext, StylistDbContext>();
            services.AddServices();
            services.AddRepositories();
            var serviceProvider = services.BuildServiceProvider();
            ServiceProvider = serviceProvider;
            var context = serviceProvider.GetRequiredService<StylistDbContext>();
            context.Database.Migrate();
            context.Database.EnsureCreated();
            this.InitializeComponent();
        }
    }
}
