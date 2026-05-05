using System;
using System.Collections.Generic;

namespace Shop_Clothes.Models
{
    public partial class Color
    {
        public Color()
        {
            Products = new HashSet<Product>();
        }

        public int Id { get; set; }
        public string? Name { get; set; }
        public int? CodeColor { get; set; }
        public virtual ICollection<Product> Products { get; set; }
    }
}
