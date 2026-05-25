using demo6.Helpers;
using demo6.Interfaces;
using demo6.Models;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace demo6.Pages
{
    /// <summary>
    /// Логика взаимодействия для OrdersPage.xaml
    /// </summary>
    public partial class OrdersPage : Page, IPagable
    {
        public string PageTitle => "Список заказов";

        public OrdersPage()
        {
            InitializeComponent();

            SetData();
        }

        private void SetData()
        {
            OrdersList.ItemsSource = DbControl.GetOrdersList();

            if (MainWindow.User != null && MainWindow.User.RoleId == 1)
            {
                AddOrderButton.Visibility = Visibility.Visible;
            }
        }

        private void OnGoBack(object sender, RoutedEventArgs e)
        {
            FrameContext.SetPage(new ProductsPage());
        }

        private void OnAddOrder(object sender, RoutedEventArgs e)
        {
            if (MainWindow.User != null && MainWindow.User.RoleId == 1)
            {
                FrameContext.SetPage(new CreateEditOrderPage(null));
            }
        }

        private void OnEditOrder(object sender, MouseButtonEventArgs e)
        {
            if (MainWindow.User != null && MainWindow.User.RoleId == 1)
            {
                FrameContext.SetPage(new CreateEditOrderPage(OrdersList.SelectedItem as OrdersProduct));
            }
        }
    }
}
