using System;
using System.Collections.Generic;

namespace Shop_Clothes.Models
{
    public partial class WishList
    {
        public int Id { get; set; }
        public int? ProductId { get; set; }
        public DateTime? Date { get; set; }
        public string? Name { get; set; }

        public virtual Product? Product { get; set; }
    }
}
