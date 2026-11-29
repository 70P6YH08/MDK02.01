using System.Configuration;
using System.Data;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using PractLibrary.Contexts;
using PractLibrary.Services;
using Task2.ViewModels;
using Task2.Views;
using Views.Task2;

namespace Task2
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private readonly IServiceProvider _serviceProvider;

        public App()
        {
            var services = new ServiceCollection();

            services.AddSingleton<DataValidator>();
            services.AddSingleton<DataAvailabilityChecker>();
            services.AddSingleton<PasswordHasher>();

            services.AddSingleton<UserService>();
            services.AddSingleton<RoleService>();

            services.AddSingleton<PractWorkDbContext>();

            services.AddSingleton<MainViewModel>();
            services.AddSingleton<UserDetailsWindow>();

            services.AddSingleton<MainWindow>();
            services.AddSingleton<UserDetailsWindow>();

            _serviceProvider = services.BuildServiceProvider();
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
            mainWindow.Show();

            base.OnStartup(e);
        }
    }
}
