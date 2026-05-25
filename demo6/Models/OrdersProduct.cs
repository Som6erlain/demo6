using System;
using System.Collections.Generic;

namespace demo6.Models
{
    public partial class OrdersProduct
    {
        public OrdersProduct()
        {
        }

        public OrdersProduct(int orderId, int productId, int quantity)
        {
            OrderId = orderId;
            ProductId = productId;
            Quantity = quantity;
        }

        public int Id { get; set; }
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }

        public virtual Order Order { get; set; } = null!;
        public virtual Product Product { get; set; } = null!;
    }
}
