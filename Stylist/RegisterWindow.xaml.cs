using BL.Interface;
using Common.Enums;
using MaterialDesignThemes.Wpf;
using Microsoft.Extensions.DependencyInjection;
using System.ComponentModel.DataAnnotations;
using System.Windows;

namespace Stylist
{
    /// <summary>
    /// Interaction logic for RegisterWindow.xaml
    /// </summary>
    public partial class RegisterWindow : Window
    {
        private readonly IUserService _userService = App.ServiceProvider.GetService<IUserService>();
        public RegisterWindow()
        {
            InitializeComponent();
        }

        private void Button_LoginClick(object sender, RoutedEventArgs e)
        {
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();

            Close();
        }

        private async void Button_RegisterClick(object sender, RoutedEventArgs e)
        {
            try
            {
                var isSuccess = await _userService.Registration(new User
                {
                    Id = 0,
                    Name = txtName.Text,
                    SecondName = txtSurname.Text,
                    ThirdName = txtPatronymic.Text,
                    Login = txtLogin.Text,
                    DateOfBirthday = dpbirthDate.DisplayDate,
                    Password = txtPassword.Password,
                    Role = isStylist.IsChecked == true ? Role.Stylist : Role.Client,
                    Clothes = null,
                    Looks = null,
                    ApplicationRequestsStylist = null,
                    ApplicationRequestsClients = null,
                });
                if (isSuccess)
                {
                    new LoginWindow().Show();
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