using BL.Interface;
using MaterialDesignThemes.Wpf;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Microsoft.Extensions.DependencyInjection;
using static MaterialDesignThemes.Wpf.Theme;

namespace Stylist
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        private readonly IUserService _userService;

        public LoginWindow()
        {
            InitializeComponent();
            _userService = App.ServiceProvider.GetService<IUserService>();
        }

        private void Button_RegisterClick(object sender, RoutedEventArgs e)
        {
            RegisterWindow registerWindow = new RegisterWindow();
            registerWindow.Show();

            Close();
        }

        private async void Button_LoginClick(object sender, RoutedEventArgs e)
        {
            try
            {
                var isSuccess = await _userService.Login(txtLogin.Text, txtPassword.Password);
                if (isSuccess != null)
                {
                    App.User = isSuccess;
                    //TODO: стилист
                    MainClientWindow mainClientWindow = new MainClientWindow();
                    mainClientWindow.Show();
                    Close();
                }
            }
            catch (ValidationException ex)
            {
                snackbarError.MessageQueue = new SnackbarMessageQueue();
                snackbarError.MessageQueue.Enqueue(ex.Message);
            }
        }
    }
}