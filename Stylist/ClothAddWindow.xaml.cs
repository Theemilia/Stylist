using BL.Interface;
using Common.Entities;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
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
using Common.Enums;
using MaterialDesignThemes.Wpf;

namespace Stylist
{
    /// <summary>
    /// Логика взаимодействия для ClothAddWindow.xaml
    /// </summary>
    public partial class ClothAddWindow : Window
    {
        private readonly List<string> images = new List<string>();
        private readonly IClothService _clothService = App.ServiceProvider.GetService<IClothService>();

        public ClothAddWindow()
        {
            InitializeComponent();
            snackBar.MessageQueue = new SnackbarMessageQueue();
            foreach (var c in Enum.GetValues(typeof(Category)))
            {
                txtCategory.Items.Add(c);
            }

            foreach (var c in Enum.GetValues(typeof(ClothSex)))
            {
                txtSex.Items.Add(c);
            }
        }

        private void btnAddFile_Click(object sender, RoutedEventArgs e)
        {
            var d = new OpenFileDialog();
            d.Multiselect = true;
            d.Filter = "Image Files (*.bmp;*.jpg;*.jpeg,*.png)|*.BMP;*.JPG;*.JPEG;*.PNG";
            if (d.ShowDialog() == true)
            {
                if (!Directory.Exists(System.IO.Path.Combine(Environment.CurrentDirectory, "Uploads")))
                {
                    Directory.CreateDirectory(System.IO.Path.Combine(Environment.CurrentDirectory, "Uploads"));
                }

                var c = 0;
                foreach (var i in d.FileNames)
                {
                    var j = System.IO.Path.Combine(Environment.CurrentDirectory, "Uploads", $"{DateTime.Now.Ticks}-{c}-{System.IO.Path.GetExtension(i)}");
                    File.Copy(i, j);

                    images.Add(j);
                    c++;
                }

                txtFiles.Text = images.Count.ToString();
            }
         }

        private async void btnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var cloth = new Cloth
                {
                    Title = txtName.Text,
                    Images = string.Join(";", images),
                    Category = Enum.TryParse(txtCategory.SelectedItem?.ToString() ?? "", out Category catRes)
                        ? catRes
                        : Category.Top,
                    ClothSex = Enum.TryParse(txtSex.SelectedItem?.ToString() ?? "", out ClothSex sexRes)
                        ? sexRes
                        : ClothSex.UniSex,
                    UserId = App.User.Id,
                    AccessLayer = publicAccess.IsChecked.GetValueOrDefault() ? AccessLayer.Public : AccessLayer.Private,
                    User = App.User
                };
                if (! await _clothService.AddCloth(cloth))
                {
                    snackBar.MessageQueue.Enqueue("Неизвестная ошибка");
                    return;
                }

                Close();
            }
            catch (ValidationException ex)
            {
                snackBar.MessageQueue.Enqueue(ex.Message);
            }
        }
    }
}
