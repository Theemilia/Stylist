using BL;
using BL.Interface;
using Common.Entities;
using Common.Enums;
using MaterialDesignThemes.Wpf;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace Stylist
{
    /// <summary>
    /// Логика взаимодействия для ApplicationRequests.xaml
    /// </summary>
    public partial class ApplicationRequestsWindow : Window
    {
        private readonly IApplicationRequestService _applicationRequestService = App.ServiceProvider.GetService<IApplicationRequestService>();
        private readonly IUserService _userService = App.ServiceProvider.GetService<IUserService>();
        private readonly ILookService _lookService = App.ServiceProvider.GetService<ILookService>();

        public ApplicationRequestsWindow()
        {
            InitializeComponent();
            if (App.User.Role != Role.Admin)
            {
                usersBtn.Visibility = Visibility.Collapsed;
            }
            FetchData();
        }

        private void applicationsBtn_Click(object sender, RoutedEventArgs e)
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

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            new LoginWindow().Show();
            Close();
        }

        private void searchBtn_Click(object sender, RoutedEventArgs e)
        {
            FetchData();
        }

        private void addAppBtn_Click(object sender, RoutedEventArgs e)
        {
            currReq = new ApplicationRequest
            {
                ClientId = App.User.Id,
                Status = Status.Created,
                CreatedAt = DateTime.Now,
                Title = "",
                Description = "",
                StylistId = null,
                Client = App.User
            };
            ShowRequest(currReq);
        }

        private async Task FetchData(int? selectReqId = null)
        {
            var d = await _applicationRequestService.GetAllApplicationRequests(new Common.Filters.ApplicationRequestFilterModel
            {
                Title = searchBar.Text,
                ClientId = App.User.Role == Common.Enums.Role.Client ? App.User.Id : null
            });

            resultSet.Children.Clear();
            foreach (var el in d)
            {
                var g = new StackPanel()
                {
                    Orientation = Orientation.Horizontal,
                    Margin = new Thickness(0, 0, 0, 10),
                    Cursor = Cursors.Hand,
                    Height = 40,
                    VerticalAlignment = VerticalAlignment.Center,
                    Background = new SolidColorBrush(Color.FromArgb(0xFF, 0xE8, 0xE8, 0xE8)), //new SolidColorBrush("#FFE8E8E8"),
                };
                g.Children.Add(new TextBlock { Text = el.Id.ToString(), Margin = new Thickness(0, 0, 25, 0), VerticalAlignment = VerticalAlignment.Center });
                g.Children.Add(new TextBlock { Text = el.Title, Margin = new Thickness(0, 0, 25, 0), VerticalAlignment = VerticalAlignment.Center });
                g.Children.Add(new TextBlock { Text = el.Status.ToString(), Margin = new Thickness(0, 0, 25, 0), VerticalAlignment = VerticalAlignment.Center });
                resultSet.Children.Add(g);

                g.MouseLeftButtonDown += (s, e) =>
                {
                    ShowRequest(el);
                };
            }

            if (App.User.Role != Common.Enums.Role.Client)
            {
                addAppBtn.Visibility = Visibility.Collapsed;
            }

            users = await _userService.SearchUsersAsync(null, Role.Stylist);
            await ShowRequest(d.FirstOrDefault(i => i.Id == selectReqId) ?? d.FirstOrDefault());
        }

        ApplicationRequest currReq;
        private IEnumerable<User> users;

        async Task ShowRequest(ApplicationRequest req)
        {
            requestDetails.Visibility = req != null ? Visibility.Visible : Visibility.Collapsed;
            currReq = req;

            if (req == null)
            {
                return;
            }

            txtTitle.Text = req.Title;
            txtDescription.Text = req.Description;
            txtStatus.Items.Clear();
            txtResponsible.Items.Clear();
            if (App.User.Role <= Common.Enums.Role.Stylist)
            {
                foreach (var s in Enum.GetValues(typeof(Status)))
                {
                    txtStatus.Items.Add(s);
                }
                txtStatus.IsEditable = true;
                txtStatus.SelectedIndex = txtStatus.Items.IndexOf(req.Status.ToString());
                txtStatus.Text = req.Status.ToString();
            }
            else
            {
                txtStatus.Items.Add(req.Status);
                txtStatus.IsEditable = true;
                txtStatus.SelectedIndex = 0;
                txtStatus.Text = req.Status.ToString();
                txtStatus.IsEnabled = false;
                txtResponsible.IsEnabled = false;

                if ((req.StylistId != null || req.Status != Status.Created))
                {
                    txtTitle.IsEnabled = false;
                    txtDescription.IsEnabled = false;
                }
                else
                {
                    txtTitle.IsEnabled = true;
                    txtDescription.IsEnabled = true;
                }
            }

            if (App.User.Role == Common.Enums.Role.Admin)
            {
                foreach (var user in users)
                {
                    txtResponsible.Items.Add(user.Name + " " + user.SecondName + " " + user.Id);
                    if (user.Id == req.StylistId)
                    {
                        txtResponsible.SelectedIndex = txtResponsible.Items.IndexOf(txtResponsible.Items.Count - 1);
                        txtResponsible.Text = user.Name + " " + user.SecondName + " " + user.Id;
                    }
                }
            }
            else
            {
                var it = req.Stylist != null ? (req.Stylist.Name + " " + req.Stylist.SecondName) : "Не назначен";
                txtResponsible.Items.Add(it);
                txtResponsible.Text = it;
                txtResponsible.SelectedIndex = 0;
                txtResponsible.IsEditable = false;
            }

            txtResponsible.Visibility = (App.User.Role == Role.Stylist && req.StylistId == null) ? Visibility.Collapsed : Visibility.Visible;
            btnBecomeResponsible.Visibility = (App.User.Role == Role.Stylist && req.StylistId == null) ? Visibility.Visible : Visibility.Collapsed;
            btnSave.Visibility = (App.User.Role <= Role.Stylist || (req.StylistId == null && req.Status == Status.Created)) ? Visibility.Visible : Visibility.Collapsed;



            looksList.Children.Clear();
            foreach (var item in req.LookToApplication?.Select(i => i.Look) ?? Array.Empty<Look>())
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
                    Height = 80,
                    Width = 100,
                };
                par.Children.Add(par1);

                var main = new UniformGrid();
                par1.Child = main;
                par.MouseLeftButtonDown += (sender, e) =>
                {
                    new LookViewWindow(item).Show();
                };

                looksList.Children.Add(par);

                var look = await _lookService.GetLookById(item.Id);
                var a = () =>
                {
                    foreach (var img in look.LookToCloth?.SelectMany(i => i.Cloth?.Images?.Split(';')).Where(i => !string.IsNullOrEmpty(i)) ?? Array.Empty<string>())
                    {
                        main.Children.Add(new Image()
                        {
                            Source = new System.Windows.Media.Imaging.BitmapImage(new System.Uri(img, System.UriKind.RelativeOrAbsolute))
                        });
                    }
                };
                if (App.Current.Dispatcher != null && !App.Current.Dispatcher.CheckAccess())
                {
                    App.Current.Dispatcher.Invoke(a, System.Windows.Threading.DispatcherPriority.DataBind);
                }
                else
                {
                    a();
                }

            }
        }

        private async void btnBecomeResponsible_Click(object sender, RoutedEventArgs e)
        {
            if (currReq != null)
            {
                currReq.StylistId = App.User.Id;
                await _applicationRequestService.UpdateApplicationRequest(currReq);
                await ShowRequest(currReq);
            }
        }

        private async void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (currReq != null)
            {
                currReq.Title = txtTitle.Text;
                currReq.Description = txtDescription.Text;
                if (App.User.Role != Role.Client)
                {
                    currReq.Status = (Status)Enum.Parse(typeof(Status), txtStatus.Text);
                }

                if (currReq.Id == 0)
                {
                    try
                    {
                        await _applicationRequestService.AddApplicationRequest(currReq);
                        await FetchData(currReq.Id);
                        return;
                    } 
                    catch (Exception ex)
                    {
                        snackBar.MessageQueue = new SnackbarMessageQueue();
                        snackBar.MessageQueue.Enqueue(ex.Message);
                    }
                }
                else
                {
                    await _applicationRequestService.UpdateApplicationRequest(currReq);
                }
                await ShowRequest(currReq);
            }
        }

        private void usersBtn_Click(object sender, RoutedEventArgs e)
        {
            new UsersWindow().Show();
            Close();
        }
    }
}
