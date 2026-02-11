using Common.Entities;
using System.Windows;
using System.Windows.Media.Imaging;

namespace Stylist
{
    /// <summary>
    /// Логика взаимодействия для LookViewWindow.xaml
    /// </summary>
    public partial class LookViewWindow : Window
    {
        Look _look;
        int _selectedImg;
        int _selectedCloth;

        public LookViewWindow(Look look)
        {
            InitializeComponent();

            _look = look ?? new Look
            {
                Title = "",
                Description = "",
                Creator = default,
                LookToCloth = Array.Empty<LookToCloth>()
            };
            RenderImage();
        }

        private void prevImage_Click(object sender, RoutedEventArgs e)
        {
            var cloth = _look.LookToCloth?.DefaultIfEmpty().Skip(_selectedCloth).FirstOrDefault().Cloth;

            if (cloth == null)
                return;

            _selectedImg--;
            if (_selectedImg < 0)
            {
                _selectedImg = 0;
                prevCloth_Click(sender, e);
            }

            RenderImage();
        }

        private void nextImage_Click(object sender, RoutedEventArgs e)
        {
            var cloth = _look.LookToCloth?.DefaultIfEmpty().Skip(_selectedCloth).FirstOrDefault().Cloth;

            if (cloth == null)
                return;

            _selectedImg++;
            if (_selectedImg >= cloth.Images.Split(';').Length)
            {
                _selectedImg = 0;
                nextCloth_Click(sender, e);
            }

            RenderImage();
        }

        private void prevCloth_Click(object sender, RoutedEventArgs e)
        {
            _selectedCloth--;
            if (_selectedCloth < 0)
                _selectedCloth = (_look.LookToCloth?.Count() ?? 1) - 1;

            var cloth = _look.LookToCloth?.DefaultIfEmpty().Skip(_selectedCloth).FirstOrDefault().Cloth;
            if (cloth == null)
            {
                _selectedImg = cloth.Images.Split(';').Length - 1;
            }

            RenderImage();
        }

        private void nextCloth_Click(object sender, RoutedEventArgs e)
        {
            _selectedCloth++;
            if (_selectedCloth >= _look.LookToCloth?.Count())
                _selectedCloth = 0;


            RenderImage();
        }

        private void RenderImage()
        {
            var cloth = _look.LookToCloth?.DefaultIfEmpty().Skip(_selectedCloth).FirstOrDefault().Cloth;

            if (cloth == null)
                return;

            currClothImage.Source = new BitmapImage(new Uri(cloth.Images.Split(';')[_selectedImg], UriKind.RelativeOrAbsolute));
            clothName.Text = cloth.Title + " " + cloth.ClothSex + " " + cloth.Category;
            lookDescription.Text = _look.Title + "\n" + _look.Description;
        }
    }
}
