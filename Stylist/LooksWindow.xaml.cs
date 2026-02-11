using BL;
using BL.Interface;
using Common.Enums;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;

namespace Stylist
{
    /// <summary>
    /// Логика взаимодействия для LooksWindow.xaml
    /// </summary>
    public partial class LooksWindow : Window
    {
        private readonly ILookService _lookService = App.ServiceProvider.GetService<ILookService>();

        public LooksWindow()
        {
            InitializeComponent();
        }

        protected override void OnInitialized(EventArgs e)
        {
            base.OnInitialized(e);
            if (App.User.Role != Role.Admin)
            {
                usersBtn.Visibility = Visibility.Collapsed;
            }
            FetchData();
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

        private void randomLookBtn_Click(object sender, RoutedEventArgs e)
        {

            Close();
        }

        async Task FetchData()
        {
            resultSet.Children.Clear();
            var data = await _lookService.GetAllByFilterAsync(new DAL.Repositories.LookFilterModel { Title = searchBar.Text });
            foreach (var item in data)
            {
                var par = new StackPanel();
                par.Children.Add(new TextBlock
                {
                    Text = item.Title,
                    HorizontalAlignment = HorizontalAlignment.Center
                });
                var par1 = new Border
                {
                    BorderBrush = new SolidColorBrush(Colors.Black),
                    BorderThickness = new Thickness(1),
                    Height = 80            ,
                    Width = 100            ,
                };
                par.Children.Add(par1);

                var main = new UniformGrid();
                par1.Child = main;

                foreach (var img in item.LookToCloth?.SelectMany(i => i.Cloth?.Images?.Split(';')).Where(i => !string.IsNullOrEmpty(i)) ?? Array.Empty<string>())
                {
                    main.Children.Add(new Image()
                    {
                        Source = new System.Windows.Media.Imaging.BitmapImage(new System.Uri(img, System.UriKind.RelativeOrAbsolute))
                    });
                }
                par.MouseLeftButtonDown += (sender, e) =>
                {
                    new LookViewWindow(item).Show();
                };

                if (App.User.Role == Role.Admin)
                {
                    var remBtn = new Button()
                    {
                        Content = "×",
                        HorizontalAlignment = HorizontalAlignment.Center,
                        VerticalAlignment = VerticalAlignment.Center,
                        Margin = new Thickness(0, 5, 0, 0)
                    };
                    remBtn.Click += async (sender, e) =>
                    {
                        await _lookService.DeleteLook(item.Id);
                        FetchData();
                    };
                    par.Children.Add(remBtn);
                }

                resultSet.Children.Add(par);
            }
        }

        private void addClothBtn_Click(object sender, RoutedEventArgs e)
        {
            new AddLookWindow().Show();
        }

        private void searchBtn_Click(object sender, RoutedEventArgs e)
        {
            FetchData();
        }

        private void usersBtn_Click(object sender, RoutedEventArgs e)
        {
            new UsersWindow().Show();
            Close();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            new LoginWindow().Show();
            Close();
        }
    }
}
