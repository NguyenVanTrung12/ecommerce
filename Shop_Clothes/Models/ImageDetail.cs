using System;
using System.Collections.Generic;

namespace Shop_Clothes.Models
{
    public partial class ImageDetail
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public int? ProductId { get; set; }
        public string? Image { get; set; }
        public int? Active { get; set; }

        public virtual Product? Product { get; set; }
    }
}
