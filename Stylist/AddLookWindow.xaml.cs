using Common.Entities;
using Common.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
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
using BL;
using BL.Interface;
using DAL.Repositories;
using MaterialDesignThemes.Wpf;
using Microsoft.Extensions.DependencyInjection;

namespace Stylist
{
    /// <summary>
    /// Логика взаимодействия для AddLookWindow.xaml
    /// </summary>
    public partial class AddLookWindow : Window
    {
        private Cloth _top, _bottom, _accessory1, _accessory2, _shoes;
        private IClothService _clothService = App.ServiceProvider.GetService<IClothService>();
        private ILookService _lookService = App.ServiceProvider.GetService<ILookService>();
        private ILookToApplicationService _lookToAppService = App.ServiceProvider.GetService<ILookToApplicationService>();
        private IApplicationRequestService _appService = App.ServiceProvider.GetService<IApplicationRequestService>();
        private IEnumerable<ApplicationRequest> _appRequests;

        public AddLookWindow()
        {
            InitializeComponent();
            snackbarError.MessageQueue = new SnackbarMessageQueue();

            if (App.User.Role == Role.Stylist)
            {
                applicationId.Visibility = Visibility.Visible;
                applicationIdLabel.Visibility = Visibility.Visible;
                LoadAppRequest();
            }
        }

        public async Task LoadAppRequest()
        {
            _appRequests = await _appService.GetAllApplicationRequests(new Common.Filters.ApplicationRequestFilterModel
            {
                StylistId = App.User.Id,
                Status = Status.InProcess
            });

            foreach (var item in _appRequests)
            {
                applicationId.Items.Add(item.Title + " - " + item.Id);
            };
        }

        private void btnTop_Click(object sender, RoutedEventArgs e)
        {
            var window = new MainClientWindow(new DAL.Repositories.ClothFilterModel
            {
                Category = Category.Top,
                //TODO:
                //ClothSex = App.User.Sex
            });
            window.ShowDialog();

            if (window.SelectedCloth == null) return;
            _top = window.SelectedCloth;
            SetTopCloth();
        }

        private void btnAccessory1_Click(object sender, RoutedEventArgs e)
        {
            var window = new MainClientWindow(new DAL.Repositories.ClothFilterModel
            {
                Category = Category.Accessories,
                //TODO:
                //ClothSex = App.User.Sex
            });
            window.ShowDialog();

            if (window.SelectedCloth == null) return;
            _accessory1 = window.SelectedCloth;
            SetAcc1Cloth();
        }

        private void btnAccessory2_Click(object sender, RoutedEventArgs e)
        {
            var window = new MainClientWindow(new DAL.Repositories.ClothFilterModel
            {
                Category = Category.Accessories,
                //TODO:
                //ClothSex = App.User.Sex
            });
            window.ShowDialog();

            if (window.SelectedCloth == null) return;
            _accessory2 = window.SelectedCloth;
            SetAcc2Cloth();
        }

        private void btnBottom_Click(object sender, RoutedEventArgs e)
        {
            var window = new MainClientWindow(new DAL.Repositories.ClothFilterModel
            {
                Category = Category.Bottom,
                //TODO:
                //ClothSex = App.User.Sex
            });
            window.ShowDialog();

            if (window.SelectedCloth == null) return;
            _bottom = window.SelectedCloth;
            SetBottomCloth();
        }

        private void btnShoes_Click(object sender, RoutedEventArgs e)
        {
            var window = new MainClientWindow(new DAL.Repositories.ClothFilterModel
            {
                Category = Category.Shoes,
                //TODO:
                //ClothSex = App.User.Sex
            });
            window.ShowDialog();

            if (window.SelectedCloth == null) return;
            _shoes = window.SelectedCloth;
            SetShoesCloth();
        }

        private async void btnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int? appId = null;
                if (applicationId.SelectedIndex != -1)
                {
                    appId = _appRequests.ElementAt(applicationId.SelectedIndex).Id;
                }

                var entity = new Look
                {
                    Id = 0,
                    CreatorId = App.User.Id,
                    Title = txtTitle.Text,
                    Description = txtDescr.Text,
                    CreatedAt = DateTime.Now,
                    Creator = App.User,
                    LookToCloth = new [] {
                        new LookToCloth()
                        {
                            ClothId = _top?.Id ?? 0,
                            Cloth = _top,
                            Look = default,
                        },
                        new LookToCloth()
                        {
                            ClothId = _bottom?.Id ?? 0,
                            Cloth = _bottom,
                            Look = default,
                        },
                        new LookToCloth()
                        {
                            ClothId = _accessory1?.Id ?? 0,
                            Cloth = _accessory1,
                            Look = default,
                        },
                        new LookToCloth()
                        {
                            ClothId = _accessory2?.Id ?? 0,
                            Cloth = _accessory2,
                            Look = default,
                        },
                        new LookToCloth
                        {
                            ClothId = _shoes?.Id ?? 0,
                            Cloth = _shoes,
                            Look = default,
                        }

                    }.Where(i => i.Cloth != null).ToArray()
                };
                await _lookService.AddLook(entity);

                if (appId.HasValue)
                {
                    await _lookToAppService.AddLookToApplication(new LookToApplication
                    {
                        LookId = entity.Id,
                        ApplicationId = appId.Value,
                        Look = default,
                        Application = default
                    });
                }

                Close();
            }
            catch (ValidationException ex)
            {
                snackbarError.MessageQueue.Enqueue(ex.Message);
            }
        }

        private async void btnRandom_Click(object sender, RoutedEventArgs e)
        {
            var lst =await _clothService.GetAllClothes(new ClothFilterModel());
            var random = new Random();
            var top = lst.Where(c => c.Category == Category.Top || c.Category == Category.Dress || c.Category == Category.Outerwear).DefaultIfEmpty().ToArray();
            var bottom = lst.Where(c => c.Category == Category.Bottom).DefaultIfEmpty().ToArray();
            var accessory1 =lst.Where(c => c.Category == Category.Accessories || c.Category == Category.Headdress).DefaultIfEmpty().ToArray();
            var accessory2 = lst.Where(c => c.Category == Category.Accessories || c.Category == Category.Headdress).DefaultIfEmpty().ToArray();
            var shoe = lst.Where(c => c.Category == Category.Shoes).DefaultIfEmpty().ToArray();

            _top = top.ElementAt(random.Next(top.Length));
            _bottom = bottom.ElementAt(random.Next(bottom.Length));
            _accessory1 = accessory1.ElementAt(random.Next(accessory1.Length));
            _accessory2 = accessory2.ElementAt(random.Next(accessory2.Length));
            _shoes = shoe.ElementAt(random.Next(shoe.Length));
            
            SetTopCloth();
            SetAcc1Cloth();
            SetAcc2Cloth();
            SetBottomCloth();
            SetShoesCloth();
        }

        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            _top = null;
            _bottom = null;
            _accessory1 = null;
            _accessory2 = null;
            _shoes = null;

            SetTopCloth();
            SetAcc1Cloth();
            SetAcc2Cloth();
            SetBottomCloth();
            SetShoesCloth();
        }

        private void SetTopCloth()
        {
            if (_top == null)
            {
                btnTop.Visibility = Visibility.Visible;
                imgTop.Visibility = Visibility.Collapsed;
                return;
            }
            btnTop.Visibility = Visibility.Collapsed;
            imgTop.Visibility = Visibility.Visible;
            imgTop.Source = new BitmapImage(new Uri(_top.Images.Split(';')[0], UriKind.RelativeOrAbsolute));
        }

        private void SetAcc1Cloth()
        {
            if (_accessory1 == null)
            {
                btnAccessory1.Visibility = Visibility.Visible;
                imgAccessory1.Visibility = Visibility.Collapsed;
                return;
            }
            btnAccessory1.Visibility = Visibility.Collapsed;
            imgAccessory1.Visibility = Visibility.Visible;
            imgAccessory1.Source = new BitmapImage(new Uri(_accessory1.Images.Split(';')[0], UriKind.RelativeOrAbsolute));
        }

        private void SetAcc2Cloth()
        {
            if (_accessory2 == null)
            {
                btnAccessory2.Visibility = Visibility.Visible;
                imgAccessory2.Visibility = Visibility.Collapsed;
                return;
            }
            btnAccessory2.Visibility = Visibility.Collapsed;
            imgAccessory2.Visibility = Visibility.Visible;
            imgAccessory2.Source = new BitmapImage(new Uri(_accessory2.Images.Split(';')[0], UriKind.RelativeOrAbsolute));
        }

        private void SetBottomCloth()
        {
            if (_bottom == null)
            {
                btnBottom.Visibility = Visibility.Visible;
                imgBottom.Visibility = Visibility.Collapsed;
                return;
            }
            btnBottom.Visibility = Visibility.Collapsed;
            imgBottom.Visibility = Visibility.Visible;
            imgBottom.Source = new BitmapImage(new Uri(_bottom.Images.Split(';')[0], UriKind.RelativeOrAbsolute));
        }

        private void SetShoesCloth()
        {
            if (_shoes == null)
            {
                btnShoes.Visibility = Visibility.Visible;
                imgShoes.Visibility = Visibility.Collapsed;
                return;
            }
            btnShoes.Visibility = Visibility.Collapsed;
            imgShoes.Visibility = Visibility.Visible;
            imgShoes.Source = new BitmapImage(new Uri(_shoes.Images.Split(';')[0], UriKind.RelativeOrAbsolute));
        }
    }
}