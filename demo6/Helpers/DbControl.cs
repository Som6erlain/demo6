using demo6.Models;
using demo6.Pages;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace demo6.Helpers
{
    public static class DbControl
    {
        public static User? AuthorizeUser(string login, string password)
        {
            using (demo6Context ctx = new demo6Context())
            {
                return ctx.Users.Where(q => q.Login == login).Where(q => q.Password == password).Include(q => q.Role).FirstOrDefault();
            }
        }

        public static List<Product> GetProductsList(string searchText, int? sortIndex, int? filterId)
        {
            using (demo6Context ctx = new demo6Context())
            {
                var query = ctx.Products
                    .Include(q => q.ProductNaming)
                    .Include(q => q.MeasureUnit)
                    .Include(q => q.Manufacturer)
                    .Include(q => q.Supplier)
                    .Include(q => q.Category)
                    .Include(q => q.OrdersProducts)
                    .AsQueryable();

                if (searchText != "")
                {
                    foreach (var word in searchText.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                    {
                        query = query.Where(q =>
                            q.Description.ToLower().Contains(word) ||
                            q.ProductNaming.Name.ToLower().Contains(word) ||
                            q.Manufacturer.Name.ToLower().Contains(word) ||
                            q.Supplier.Name.ToLower().Contains(word) ||
                            q.Category.Name.ToLower().Contains(word)
                            );
                    }
                }

                if (sortIndex != null)
                {
                    if (sortIndex == 0)
                        query = query.OrderBy(q => q.Quantity);
                    else if (sortIndex == 1)
                        query = query.OrderByDescending(q => q.Quantity);
                }

                if (filterId != 0)
                {
                    query = query.Where(q => q.SupplierId ==  filterId);
                }

                return query.ToList();
            }
        }

        public static List<Supplier> GetSuppliersList()
        {
            using (demo6Context ctx = new demo6Context())
            {
                return ctx.Suppliers.OrderBy(q => q.Id).ToList();
            }
        }

        public static List<ProductNaming> GetProductNamingsList()
        {
            using (demo6Context ctx = new demo6Context())
            {
                return ctx.ProductNamings.OrderBy(q => q.Id).ToList();
            }
        }

        public static List<Manufacturer> GetManufacturersList()
        {
            using (demo6Context ctx = new demo6Context())
            {
                return ctx.Manufacturers.OrderBy(q => q.Id).ToList();
            }
        }

        public static List<Category> GetCategoriesList()
        {
            using (demo6Context ctx = new demo6Context())
            {
                return ctx.Categories.OrderBy(q => q.Id).ToList();
            }
        }

        public static List<Status> GetStatusesList()
        {
            using (demo6Context ctx = new demo6Context())
            {
                return ctx.Statuses.OrderBy(q => q.Id).ToList();
            }
        }

        public static List<PickupPoint> GetPickupPointsList()
        {
            using (demo6Context ctx = new demo6Context())
            {
                return ctx.PickupPoints.OrderBy(q => q.Id).ToList();
            }
        }

        public static List<MeasureUnit> GetMeasureUnitsList()
        {
            using (demo6Context ctx = new demo6Context())
            {
                return ctx.MeasureUnits.OrderBy(q => q.Id).ToList();
            }
        }

        public static List<User> GetUsersList()
        {
            using (demo6Context ctx = new demo6Context())
            {
                return ctx.Users.OrderBy(q => q.Id).ToList();
            }
        }

        public static bool CheckArticle(string article)
        {
            using (demo6Context ctx = new demo6Context())
            {
                return ctx.Products.Where(q => q.Article == article) == null;
            }
        }

        public static void CreateEditProduct(Product product, Product newData)
        {
            using (demo6Context ctx = new demo6Context())
            {
                product = ctx.Products.Find(product.Id);

                product.Article = newData.Article;
                product.ProductNamingId = newData.ProductNamingId;
                product.SupplierId = newData.SupplierId;
                product.CategoryId = newData.CategoryId;
                product.ManufacturerId = newData.ManufacturerId;
                product.Description = newData.Description;
                product.MeasureUnitId = newData.MeasureUnitId;
                product.Price = newData.Price;
                product.Discount = newData.Discount;
                product.Quantity = newData.Quantity;
                product.Image = newData.Image;

                ctx.SaveChanges();
            }
        }

        public static void CreateEditProduct(Product newProduct)
        {
            using (demo6Context ctx = new demo6Context())
            {
                ctx.Products.Add(newProduct);
                ctx.SaveChanges();
            }
        }

        public static void DestroyProduct(Product newProduct)
        {
            using (demo6Context ctx = new demo6Context())
            {
                ctx.Products.Remove(newProduct);
                ctx.SaveChanges();
            }
        }

        public static List<OrdersProduct> GetOrdersList()
        {
            using (demo6Context ctx = new demo6Context())
            {
                return ctx.OrdersProducts
                    .Include(q => q.Order)
                    .Include(q => q.Product)
                    .Include(q => q.Order.Status)
                    .Include(q => q.Order.PickupPoint)
                    .OrderByDescending(q => q.Order.OrderDate)
                    .ToList();
            }
        }

        public static void UpdateOrCreateOrder(OrdersProduct ordersProduct, CreateEditOrderPage page)
        {
            using (demo6Context ctx = new demo6Context())
            {
                ordersProduct = ctx.OrdersProducts.Find(ordersProduct.Id);
                Order order = ctx.Orders.Find(ordersProduct.OrderId);

                ordersProduct.ProductId = (page.ProductsList.SelectedItem as Product).Id;
                ordersProduct.Quantity = Convert.ToInt32(page.QuantityBox.Text);
                ctx.SaveChanges();

                order.OrderDate = DateOnly.FromDateTime(page.OrderDatePicker.SelectedDate.Value);
                order.DeliveryDate = DateOnly.FromDateTime(page.DeliveryDatePicker.SelectedDate.Value);
                order.StatusId = (page.StatusesList.SelectedItem as Status).Id;
                order.UserId = (page.UsersList.SelectedItem as User).Id;
                order.PickupPointId = (page.PickupPointsList.SelectedItem as PickupPoint).Id;
                order.Code = page.CodeBox.Text;

                ctx.SaveChanges();
            }
        }

        public static void UpdateOrCreateOrder(CreateEditOrderPage page)
        {
            using (demo6Context ctx = new demo6Context())
            {
                var newOrder = ctx.Orders.Add(new Order(
                        DateOnly.FromDateTime(page.OrderDatePicker.SelectedDate.Value),
                        DateOnly.FromDateTime(page.DeliveryDatePicker.SelectedDate.Value),
                        (page.PickupPointsList.SelectedItem as PickupPoint).Id,
                        (page.UsersList.SelectedItem as User).Id,
                        page.CodeBox.Text,
                        (page.StatusesList.SelectedItem as Status).Id
                    ));

                ctx.SaveChanges();
                Order createdOrder = newOrder.Entity;

                ctx.OrdersProducts.Add(new OrdersProduct(
                    createdOrder.Id,
                    (page.ProductsList.SelectedItem as Product).Id,
                    Convert.ToInt32(page.QuantityBox.Text)
                    ));

                ctx.SaveChanges();
            }
        }

        public static void DestroyOrder(OrdersProduct ordersProduct)
        {
            using (demo6Context ctx = new demo6Context())
            {
                ctx.OrdersProducts.Remove(ordersProduct);
                ctx.SaveChanges();
            }
        }
    }
}
