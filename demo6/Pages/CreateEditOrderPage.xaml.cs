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
    /// Логика взаимодействия для CreateEditOrderPage.xaml
    /// </summary>
    public partial class CreateEditOrderPage : Page, IPagable
    {
        public OrdersProduct? OrdersProduct { get; set; }
        public string PageTitle => OrdersProduct != null ? $"{OrdersProduct.Product.Article}: редактирование" : "Добавить заказ";
        public CreateEditOrderPage(OrdersProduct? ordersProduct)
        {
            OrdersProduct = ordersProduct;
            InitializeComponent();

            PrepareFields();

            if (MainWindow.User != null && MainWindow.User.RoleId == 1) DestroyButton.Visibility = Visibility.Visible;
        }

        private void OnGoBack(object sender, RoutedEventArgs e)
        {
            FrameContext.SetPage(new OrdersPage());
        }

        private void PrepareFields()
        {
            ProductsList.ItemsSource = DbControl.GetProductsList("", 0, 0);
            StatusesList.ItemsSource = DbControl.GetStatusesList();
            PickupPointsList.ItemsSource = DbControl.GetPickupPointsList();
            UsersList.ItemsSource = DbControl.GetUsersList();

            if (OrdersProduct != null)
            {
                ProductsList.SelectedItem = OrdersProduct.Order;
                StatusesList.SelectedItem = OrdersProduct.Order.Status;
                PickupPointsList.SelectedItem = OrdersProduct.Order.PickupPoint;
                UsersList.SelectedIndex = OrdersProduct.Order.UserId + 1;
                QuantityBox.Text = OrdersProduct.Quantity.ToString();
                CodeBox.Text = OrdersProduct.Order.Code;
                OrderDatePicker.SelectedDate = DateTime.Parse(OrdersProduct.Order.OrderDate.ToString());
                DeliveryDatePicker.SelectedDate = DateTime.Parse(OrdersProduct.Order.DeliveryDate.ToString());
            }
        }

        private List<string> ValidateFields()
        {
            List<string> errors = [];

            if (QuantityBox.Text == "")
                errors.Add("Поле Количество не может быть пустым");
            if (CodeBox.Text == "")
                errors.Add("Поле Код получения не может быть пустым");
            else
            {
                try
                {
                    if (Convert.ToInt32(QuantityBox.Text) < 0) errors.Add("Поле количество не может быть меньше нуля");
                }
                catch
                {
                    errors.Add("поле Количество должно быть натуральным положительным числом");
                }
            }
            if (OrderDatePicker.SelectedDate == null)
                errors.Add("Дата заказа не может быть пустой");
            if (DeliveryDatePicker.SelectedDate == null)
                errors.Add("Дата доставки не может быть пустой");

            if (OrderDatePicker.SelectedDate > DeliveryDatePicker.SelectedDate) errors.Add("Дата доставки не может быть больше даты заказа");

            return errors;
        }

        private void OnDestroy(object sender, RoutedEventArgs e)
        {
            if (MainWindow.User != null && MainWindow.User.RoleId == 1)
            {
                MessageBoxResult messageBoxResult = MessageBox.Show("Заказ будет удален", "Предупреждение", MessageBoxButton.OKCancel, MessageBoxImage.Warning);
                if (messageBoxResult == MessageBoxResult.OK)
                {
                    DbControl.DestroyOrder(OrdersProduct);
                    FrameContext.SetPage(new OrdersPage());
                    MessageBox.Show("Вы удалили заказ", "Уведомление", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                
            }
        }

        private void OnSave(object sender, RoutedEventArgs e)
        {
            if (MainWindow.User != null && MainWindow.User.RoleId == 1)
            {
                List<string> errors = ValidateFields();
                if (errors.Count == 0)
                {
                    Order newOrder = new Order(
                        DateOnly.FromDateTime(OrderDatePicker.SelectedDate.Value),
                        DateOnly.FromDateTime(DeliveryDatePicker.SelectedDate.Value),
                        (PickupPointsList.SelectedItem as PickupPoint).Id,
                        (UsersList.SelectedItem as User).Id,
                        CodeBox.Text,
                        (StatusesList.SelectedItem as Status).Id
                        );

                    if (OrdersProduct != null)
                    {
                        DbControl.UpdateOrCreateOrder(OrdersProduct, this);
                        FrameContext.SetPage(new OrdersPage());
                        MessageBox.Show("Вы изменили данные о заказе", "Уведомление", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        DbControl.UpdateOrCreateOrder(this);
                        FrameContext.SetPage(new OrdersPage());
                        MessageBox.Show("Вы добавили заказ", "Уведомление", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
                else
                {
                    string message = "";
                    foreach (string error in errors) message += error + "\n";
                    MessageBox.Show(message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}
