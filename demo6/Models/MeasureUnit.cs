using System;
using System.Collections.Generic;

namespace demo6.Models
{
    public partial class MeasureUnit
    {
        public MeasureUnit()
        {
            Products = new HashSet<Product>();
        }

        public int Id { get; set; }
        public string Name { get; set; } = null!;

        public virtual ICollection<Product> Products { get; set; }
    }
}
