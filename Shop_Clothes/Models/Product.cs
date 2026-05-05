using System;
using System.Collections.Generic;

namespace Shop_Clothes.Models
{
    public partial class Product
    {
        public Product()
        {
            Comments = new HashSet<Comment>();
            ImageDetails = new HashSet<ImageDetail>();
            OrderDetails = new HashSet<OrderDetail>();
            WishLists = new HashSet<WishList>();
        }

        public int Id { get; set; }
        public string? Masp { get; set; }
        public string? Name { get; set; }
        public int? CategoryId { get; set; }
        public int? BrandId { get; set; }
        public int? SupplierId { get; set; }
        public int? ColorId { get; set; }
        public int? SizeId { get; set; }
        public double? Price { get; set; }
        public double? Sale { get; set; } = 0;
        public string? Detail { get; set; }
        public string? Image { get; set; }
        public string? Description { get; set; }
        public int? Index { get; set; }
        public int? Active { get; set; }
        public int? Position { get; set; }

        public virtual Brand? Brand { get; set; }
        public virtual Category? Category { get; set; }
        public virtual Color? Color { get; set; }
        public virtual Size? Size { get; set; }
        public virtual Supplier? Supplier { get; set; }
        public virtual ICollection<Comment> Comments { get; set; }
        public virtual ICollection<ImageDetail> ImageDetails { get; set; }
        public virtual ICollection<OrderDetail> OrderDetails { get; set; }
        public virtual ICollection<WishList> WishLists { get; set; }
    }
}
