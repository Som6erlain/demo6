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
    /// Логика взаимодействия для ProductsPage.xaml
    /// </summary>
    public partial class ProductsPage : Page, IPagable
    {
        public string PageTitle => "Каталог товаров";
        public string SearchText { get; set; } = "";
        public int SortIndex { get; set; } = 0;
        public int FilterId { get; set; } = 0;

        public ProductsPage()
        {
            InitializeComponent();

            ProductsList.ItemsSource = null;
            ProductsList.ItemsSource = DbControl.GetProductsList(SearchText, SortIndex, FilterId);

            if (MainWindow.User != null && MainWindow.User.RoleId != 3)
            {
                FiltersBlock.Visibility = Visibility.Visible;

                List<Supplier> suppliers = DbControl.GetSuppliersList();
                suppliers.Insert(0, new Supplier(0, "Все поставщики"));
                SuppliersList.ItemsSource = suppliers;

                if (MainWindow.User.RoleId == 1)
                {
                    AddProductButton.Visibility = Visibility.Visible;
                }

                if (MainWindow.User.RoleId != 3)
                {
                    OrdersButton.Visibility = Visibility.Visible;
                }
            }
        }

        private void OnSearch(object sender, TextChangedEventArgs e)
        {
            SearchText = SearchInput.Text.Trim().ToLower();

            if (ProductsList != null)
            {
                ProductsList.ItemsSource = null;
                ProductsList.ItemsSource = DbControl.GetProductsList(SearchText, SortIndex, FilterId);
            }
        }

        private void OnFilter(object sender, SelectionChangedEventArgs e)
        {
            FilterId = (SuppliersList.SelectedItem as Supplier).Id;

            if (ProductsList != null)
            {
                ProductsList.ItemsSource = null;
                ProductsList.ItemsSource = DbControl.GetProductsList(SearchText, SortIndex, FilterId);
            }
        }

        private void OnSort(object sender, SelectionChangedEventArgs e)
        {
            SortIndex = SortBox.SelectedIndex;

            if (ProductsList != null)
            {
                ProductsList.ItemsSource = null;
                ProductsList.ItemsSource = DbControl.GetProductsList(SearchText, SortIndex, FilterId);
            }
        }

        private void OnEditProduct(object sender, MouseButtonEventArgs e)
        {
            if (MainWindow.User != null && MainWindow.User.RoleId == 1)
                FrameContext.SetPage(new CreateEditProductPage(ProductsList.SelectedItem as Product));
        }

        private void OnAddProduct(object sender, RoutedEventArgs e)
        {
            if (MainWindow.User != null && MainWindow.User.RoleId == 1)
                FrameContext.SetPage(new CreateEditProductPage(null));
        }

        private void OnGoOrders(object sender, RoutedEventArgs e)
        {
            if (MainWindow.User != null && MainWindow.User.RoleId != 3)
                FrameContext.SetPage(new OrdersPage());
        }
    }
}
