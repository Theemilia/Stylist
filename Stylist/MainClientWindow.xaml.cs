using BL.Interface;
using Common.Entities;
using Common.Enums;
using DAL.Repositories;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;

namespace Stylist
{
    /// <summary>
    /// Interaction logic for MainClientWindow.xaml
    /// </summary>
    public partial class MainClientWindow : Window
    {
        private readonly IClothService _clothService = App.ServiceProvider.GetService<IClothService>();
        private readonly bool _isFilter;
        private readonly ClothFilterModel _filter = null;

        public Cloth SelectedCloth { get; set; }

        public MainClientWindow(ClothFilterModel clothFilter = null)
        {
            InitializeComponent();

            foreach (var c in Enum.GetValues(typeof(Category)))
            {
                categoryBox.Items.Add(c);
            }

            foreach (var c in Enum.GetValues(typeof(ClothSex)))
            {
                sexBox.Items.Add(c);
            }

            _isFilter = clothFilter != null;
            _filter = clothFilter;
            topBar.Visibility = _isFilter ? Visibility.Hidden : Visibility.Visible;

            if (_filter?.Category != null)
                categoryBox.Text = _filter.Category.ToString();
            if (_filter?.ClothSex != null)
                sexBox.Text = _filter.ClothSex.ToString();
            if (_filter?.Title != null)
                searchBar.Text = _filter.Title.ToString();

            if (App.User.Role != Role.Admin)
            {
                usersBtn.Visibility = Visibility.Collapsed;
            }

            FetchItems();
        }

        protected override void OnInitialized(EventArgs e)
        {
            base.OnInitialized(e);
        }

        private void Button_LoginClick(object sender, RoutedEventArgs e)
        {
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();

            Close();
        }

        private void searchBtn_Click(object sender, RoutedEventArgs e)
        {
            FetchItems();
        }

        async Task FetchItems()
        {
            var res = await _clothService.GetAllClothes(new DAL.Repositories.ClothFilterModel
            {
                Category = Enum.TryParse(categoryBox.SelectedItem?.ToString() ?? "", out Category catRes) ? catRes : null,
                ClothSex = Enum.TryParse(sexBox.SelectedItem?.ToString() ?? "", out ClothSex sexRes) ? sexRes : null,
                Title = !string.IsNullOrEmpty(searchBar.Text) ? searchBar.Text : null
            });

            resultsParent.Children.Clear();
            foreach (var r in res)
            {
                if (r.AccessLayer != AccessLayer.Public && r.UserId != App.User.Id)
                    continue;

                var imgs = r.Images?.Split(';');
                if (r.Images == null || imgs.Length == 0 || imgs[0].Length == 0) continue;

                var par = new StackPanel();
                par.Children.Add(new TextBlock
                {
                    Text = r.Title,
                    HorizontalAlignment = HorizontalAlignment.Center
                });
                var par1 = new Border
                {
                    BorderBrush = new SolidColorBrush(Colors.Black),
                    BorderThickness = new Thickness(1),
                    Height = 80,
                    Width = 100,
                };
                par.Children.Add(par1);
                var main = new UniformGrid();
                par1.Child = main;

                foreach (var img in r.Images?.Split(';').Where(i => !string.IsNullOrEmpty(i)) ?? Array.Empty<string>())
                {
                    main.Children.Add(new Image()
                    {
                        Source = new System.Windows.Media.Imaging.BitmapImage(new System.Uri(img, System.UriKind.RelativeOrAbsolute))
                    });
                }
                par.MouseLeftButtonDown += (sender, e) =>
                {
                    if (!_isFilter)
                    {
                        new ClothViewWindow(r).Show();
                    }
                    else
                    {
                        SelectedCloth = r;
                        Close();
                    }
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
                        await _clothService.DeleteCloth(r.Id);
                        FetchItems();
                    };
                    par.Children.Add(remBtn);
                }

                resultsParent.Children.Add(par);
            }
        }


        private void looksBtn_Click(object sender, RoutedEventArgs e)
        {
            new LooksWindow().Show();
            Close();
        }

        private void applicationsBtn_Click(object sender, RoutedEventArgs e)
        {
            new ApplicationRequestsWindow().Show();
            Close();
        }


        private void clearFilters_Click(object sender, RoutedEventArgs e)
        {
            sexBox.SelectedIndex = -1;
            categoryBox.SelectedIndex = -1;
            searchBar.Text = "";

            sexBox.Text = "-- Пол --";
            categoryBox.Text = "-- Категория --";
        }

        private void addClothBtn_Click(object sender, RoutedEventArgs e)
        {
            new ClothAddWindow().Show();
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