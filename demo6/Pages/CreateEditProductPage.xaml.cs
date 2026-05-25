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
using System.IO;
using Microsoft.Win32;

namespace demo6.Pages
{
    /// <summary>
    /// Логика взаимодействия для CreateEditProductPage.xaml
    /// </summary>
    public partial class CreateEditProductPage : Page, IPagable
    {
        public Product? Product { get; set; }
        public string PageTitle => Product != null ? $"{Product.ProductNaming.Name}: редактирование" : "Добавление товара";

        private string? _fileName;
        private string? _filePath;

        public CreateEditProductPage(Product? product)
        {
            Product = product;
            InitializeComponent();

            SetData();
        }

        private void SetData()
        {
            ProductNamingList.ItemsSource = DbControl.GetProductNamingsList();
            MeasureUnitsList.ItemsSource = DbControl.GetMeasureUnitsList();
            ManufacturersList.ItemsSource = DbControl.GetManufacturersList();
            SuppliersList.ItemsSource = DbControl.GetSuppliersList();
            CategoriesList.ItemsSource = DbControl.GetCategoriesList();

            if (Product != null)
            {
                DestroyButton.Visibility = Visibility.Visible;

                ArticleBox.Text = Product.Article;
                ImagePreview.Source = Product.Image != null ? new BitmapImage(new Uri(Path.Combine(Directory.GetCurrentDirectory(), "Images", Product.Image))) : new BitmapImage(new Uri(Path.Combine(Directory.GetCurrentDirectory(), "Images", "picture.png")));
                ProductNamingList.SelectedItem = Product.ProductNaming;
                SuppliersList.SelectedItem = Product.Supplier;
                ManufacturersList.SelectedItem = Product.Manufacturer;
                CategoriesList.SelectedItem = Product.Category;
                MeasureUnitsList.SelectedItem = Product.MeasureUnit;
                PriceBox.Text = Product.Price.ToString();
                DescriptionBox.Text = Product.Description;
                QuantityBox.Text = Product.Quantity.ToString();
                DiscountBox.Text = Product.Discount.ToString();
            }
            else
            {
                ImagePreview.Source = new BitmapImage(new Uri(Path.Combine(Directory.GetCurrentDirectory(), "Images", "picture.png")));
            }
        }

        private List<string> ValidateFields()
        {
            List<string> errors = new List<string>();

            if (ArticleBox.Text == "")
                errors.Add("Поле Артикул не должно быть пустым");
            else if (DbControl.CheckArticle(ArticleBox.Text))
                errors.Add("Товар с данным артикулом уже существует");

            if (DescriptionBox.Text == "")
                errors.Add("Поле Описание не должно быть пустым");

            if (PriceBox.Text == "")
            {
                errors.Add("Поле Цена не должно быть пустым");
            }
            else
            {
                try
                {
                    if (Convert.ToDecimal(PriceBox.Text) < 0) errors.Add("Поле цена должно быть вещественным положительным числом");
                }
                catch
                {
                    errors.Add("Поле цена должно быть вещественным положительным числом");
                }
            }
            if (QuantityBox.Text == "")
            {
                errors.Add("Поле Количество не должно быть пустым");
            }
            else
            { 
                try
                {
                    if (Convert.ToInt32(QuantityBox.Text) < 0) errors.Add("Поле Количество должно быть натуральным числом больше нуля");
                }
                catch
                {
                    errors.Add("Поле Количество должно быть натуральным числом");
                }
            }
            
            if (DiscountBox.Text == "")
            {
                errors.Add("Поле Описание не должно быть пустым");
            }
            else
            {
                try
                {
                    if (Convert.ToInt32(DiscountBox.Text) < 0) errors.Add("Поле Скидка должно быть натуральным числом больше нуля");
                }
                catch
                {
                    errors.Add("Поле Скидка должно быть натуральным числом");
                }
            }

            return errors;
        }

        private void OnGoBack(object sender, RoutedEventArgs e)
        {
            FrameContext.SetPage(new ProductsPage());
        }

        private void OnDestroyProduct(object sender, RoutedEventArgs e)
        {
            if (Product.OrdersProducts.Count > 0)
            {
                MessageBox.Show("Товар находится в заказах", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else 
            {
                MessageBoxResult messageBox = MessageBox.Show("Товар будет удален", "Предупреждение", MessageBoxButton.OKCancel, MessageBoxImage.Warning);
                if (messageBox == MessageBoxResult.OK)
                {
                    DbControl.DestroyProduct(Product);
                    FrameContext.SetPage(new ProductsPage());
                    MessageBox.Show("Вы удалили товар", "Уведомление", MessageBoxButton.OK, MessageBoxImage.Information);

                }
            }
        }

        private void OnUpload(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            if (openFileDialog.ShowDialog() == true)
            {
                _fileName = openFileDialog.SafeFileName;
                _filePath = openFileDialog.FileName;
            }

            if (_fileName != null && _filePath != null)
            {
                ImagePreview.Source = new BitmapImage(new Uri(_filePath));
            }
        }

        private void OnSave(object sender, RoutedEventArgs e)
        {
            List<string> errors = ValidateFields();

            if (errors.Count == 0)
            {
                string? imageName = null;
                if (_fileName != null && _filePath != null)
                {
                    imageName = Guid.NewGuid().ToString() + Path.GetExtension(_fileName);
                    string destPath = Path.Combine(Directory.GetCurrentDirectory(), "Images", imageName);
                    File.Copy(_filePath, destPath, true);
                }

                Product newProduct = new Product(
                    ArticleBox.Text,
                    (ProductNamingList.SelectedItem as ProductNaming).Id,
                    (MeasureUnitsList.SelectedItem as MeasureUnit).Id,
                    Convert.ToDecimal(PriceBox.Text),
                    (SuppliersList.SelectedItem as Supplier).Id,
                    (ManufacturersList.SelectedItem as Manufacturer).Id,
                    (CategoriesList.SelectedItem as Category).Id,
                    Convert.ToInt32(DiscountBox.Text),
                    Convert.ToInt32(QuantityBox.Text),
                    DescriptionBox.Text,
                    imageName
                    );

                if (Product != null)
                {
                    DbControl.CreateEditProduct(Product, newProduct);
                    FrameContext.SetPage(new ProductsPage());

                    MessageBox.Show("Вы изменили данные товара", "Уведомление", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    DbControl.CreateEditProduct(newProduct);
                    FrameContext.SetPage(new ProductsPage());

                    MessageBox.Show("Вы добавили товар", "Уведомление", MessageBoxButton.OK, MessageBoxImage.Information);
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
