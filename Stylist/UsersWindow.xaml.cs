using BL.Interface;
using Common.Enums;
using MaterialDesignThemes.Wpf;
using Microsoft.Extensions.DependencyInjection;
using System.ComponentModel.DataAnnotations;
using System.Windows;
using System.Windows.Controls;

namespace Stylist
{
    /// <summary>
    /// Логика взаимодействия для UsersWindow.xaml
    /// </summary>
    public partial class UsersWindow : Window
    {
        private readonly IUserService _userService = App.ServiceProvider.GetService<IUserService>();

        public UsersWindow()
        {
            InitializeComponent();

            FetchData();
        }

        private async Task FetchData()
        {
            //<StackPanel Orientation="Horizontal" VerticalAlignment="Center">
            //        <TextBlock>Id</TextBlock>
            //        <TextBlock>FIO</TextBlock>
            //        <TextBlock>BDAY</TextBlock>
            //        <TextBlock>LOGIN</TextBlock>
            //        <TextBlock>Role</TextBlock>
            //        <Button>Изменить</Button>
            //        <Button>Удалить</Button>
            //    </StackPanel>

            var roles = Enum.GetValues(typeof(Role)).Cast<Role>().ToList();

            resultSet.Children.Clear();
            var u = await _userService.SearchUsersAsync(searchBar.Text, null);
            foreach (var user in u)
            {
                var okBtn = new Button { Content = "Ок", Margin = new Thickness(20, 0, 0, 0) };
                var cancelBtn = new Button { Content = "Сброс", Margin = new Thickness(20, 0, 0, 0) };
                var editBtn = new Button { Content = "Изменить", Margin = new Thickness(20, 0, 0, 0) };
                var delBtn = new Button { Content = "Удалить", Margin = new Thickness(20, 0, 0, 0) };

                var fio = new TextBox { IsEnabled = false, Text = string.Join(" ", user.Name, user.SecondName, user.ThirdName), Margin = new Thickness(20, 0, 0, 0), Width = this.Width * 0.3, VerticalAlignment = VerticalAlignment.Center };
                var bday = new DatePicker { IsEnabled = false, Text = user.DateOfBirthday.ToShortDateString(), Margin = new Thickness(20, 0, 0, 0), Width = this.Width * 0.1, VerticalAlignment = VerticalAlignment.Center };
                var login = new TextBox { IsEnabled = false, Text = user.Login, Margin = new Thickness(20, 0, 0, 0), Width = this.Width * 0.12, VerticalAlignment = VerticalAlignment.Center };
                var roleBox = new ComboBox { IsEnabled = false, Text = user.Role.ToString(), Margin = new Thickness(20, 0, 0, 0), Width = this.Width * 0.12, VerticalAlignment = VerticalAlignment.Center };


                var par = new StackPanel();
                par.Orientation = Orientation.Horizontal;
                par.VerticalAlignment = VerticalAlignment.Center;
                par.Margin = new Thickness(0, 0, 0, 10);
                par.Children.Add(new TextBlock { Text = user.Id.ToString(), Margin = new Thickness(20, 0, 0, 0), Width = this.Width * 0.02, VerticalAlignment = VerticalAlignment.Center });
                par.Children.Add(fio);
                par.Children.Add(bday);
                par.Children.Add(login);
                par.Children.Add(roleBox);
                par.Children.Add(editBtn);
                par.Children.Add(okBtn);
                par.Children.Add(cancelBtn);
                par.Children.Add(delBtn);
                resultSet.Children.Add(par);

                foreach (var role in roles)
                {
                    roleBox.Items.Add(role.ToString());
                    if (user.Role == role)
                        roleBox.SelectedIndex = roleBox.Items.Count - 1;
                }
                okBtn.Visibility = Visibility.Collapsed;
                cancelBtn.Visibility = Visibility.Collapsed;

                editBtn.Click += (s, ev) =>
                {
                    editBtn.Visibility = Visibility.Collapsed;
                    okBtn.Visibility = Visibility.Visible;
                    cancelBtn.Visibility = Visibility.Visible;

                    foreach (UIElement parChild in par.Children)
                    {
                        if (parChild is TextBox b)
                            b.IsEnabled = true;
                        else if (parChild is ComboBox c)
                            c.IsEnabled = true;
                        else if (parChild is DatePicker dp)
                            dp.IsEnabled = true;
                    }
                };

                okBtn.Click += async (s, e1) =>
                {
                    var names = fio.Text.Split(' ');
                    user.Name = names[0];
                    user.SecondName = names.DefaultIfEmpty().Skip(1).Take(1).FirstOrDefault();
                    user.ThirdName = names.DefaultIfEmpty().Skip(2).Take(1).FirstOrDefault();
                    user.DateOfBirthday = bday.SelectedDate ?? DateTime.Now;
                    user.Login = login.Text;
                    user.Role = roles[roleBox.SelectedIndex];

                    try
                    {
                        await _userService.UpdateUser(user);
                        FetchData();
                    }
                    catch (ValidationException e)
                    {
                        snackbarError.MessageQueue = new SnackbarMessageQueue();
                        snackbarError.MessageQueue.Enqueue(e.Message);
                    }
                };

                cancelBtn.Click += (s, e2) =>
                {
                    FetchData();
                };

                delBtn.Click += (s, ev) =>
                {
                    _userService.DeleteUser(user.Id).ContinueWith(i => FetchData());
                    FetchData();
                };
            }
        }

        private void searchBtn_Click(object sender, RoutedEventArgs e)
        {
            FetchData();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            new LoginWindow().Show();
            Close();
        }

        private void usersBtn_Click(object sender, RoutedEventArgs e)
        {

        }

        private void looksBtn_Click(object sender, RoutedEventArgs e)
        {
            new LooksWindow().Show();
            Close();
        }

        private void clothesBtn_Click(object sender, RoutedEventArgs e)
        {
            new MainClientWindow().Show();
            Close();
        }

        private void applicationsBtn_Click(object sender, RoutedEventArgs e)
        {
            new ApplicationRequestsWindow().Show();
            Close();
        }
    }
}
