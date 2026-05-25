using System;
using System.Collections.Generic;
using System.IO;

namespace demo6.Models
{
    public partial class Product
    {
        public Product()
        {
            OrdersProducts = new HashSet<OrdersProduct>();
        }

        public Product(string article, int productNamingId, int measureUnitId, decimal price, int supplierId, int manufacturerId, int categoryId, int discount, int quantity, string description, string? image)
        {
            Article = article;
            ProductNamingId = productNamingId;
            MeasureUnitId = measureUnitId;
            Price = price;
            SupplierId = supplierId;
            ManufacturerId = manufacturerId;
            CategoryId = categoryId;
            Discount = discount;
            Quantity = quantity;
            Description = description;
            Image = image;
        }

        public int Id { get; set; }
        public string Article { get; set; } = null!;
        public int ProductNamingId { get; set; }
        public int MeasureUnitId { get; set; }
        public decimal Price { get; set; }
        public decimal PriceWithDiscount
        {
            get
            {
                if (Discount > 0)
                    return Math.Round(Price - (Price / 100 * Discount), 2);
                else
                    return Price;
            }
        }
        public int SupplierId { get; set; }
        public int ManufacturerId { get; set; }
        public int CategoryId { get; set; }
        public int Discount { get; set; }
        public bool IsDiscount => Discount > 0;
        public bool IsHighDiscount => Discount > 15;
        public int Quantity { get; set; }

        public bool IsInStock => Quantity > 0;

        public string Description { get; set; } = null!;
        public string? Image { get; set; }

        public string ImagePath => Image != null ? Path.Combine(Directory.GetCurrentDirectory(), "Images", Image) : "/Assets/picture.png";

        public virtual Category Category { get; set; } = null!;
        public virtual Manufacturer Manufacturer { get; set; } = null!;
        public virtual MeasureUnit MeasureUnit { get; set; } = null!;
        public virtual ProductNaming ProductNaming { get; set; } = null!;
        public virtual Supplier Supplier { get; set; } = null!;
        public virtual ICollection<OrdersProduct> OrdersProducts { get; set; }
    }
}
