using Common.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Stylist
{
    /// <summary>
    /// Логика взаимодействия для LookViewWindow.xaml
    /// </summary>
    public partial class ClothViewWindow : Window
    {
        Cloth _look;
        int _selectedImg;

        public ClothViewWindow(Cloth look)
        {
            InitializeComponent();

            _look =look ?? new Cloth
            {
                Title = "",
                Images = "",
                User = default
            };
            RenderImage();
        }

        private void prevImage_Click(object sender, RoutedEventArgs e)
        {
            _selectedImg--;
            if (_selectedImg < 0)
                _selectedImg = _look.Images.Split(';').Length - 1;

            RenderImage();
        }

        private void nextImage_Click(object sender, RoutedEventArgs e)
        {
            _selectedImg++;
            if (_selectedImg >= _look.Images.Split(';').Length)
                _selectedImg = 0;

            RenderImage();
        }


        private void RenderImage()
        {
            currClothImage.Source = new BitmapImage(new Uri(_look.Images.Split(';')[_selectedImg], UriKind.RelativeOrAbsolute));
            clothTitle.Text = _look.Title;
            clothName.Text = _look.ClothSex + " " + _look.Category;
        }
    }
}
