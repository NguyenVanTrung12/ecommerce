using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Shop_Clothes.Helpers;
namespace Shop_Clothes.Models
{
    public partial class Category
    {
   
        public Category()
        {
            Products = new HashSet<Product>();
        }

        public int Id { get; set; }
        [Required(ErrorMessage = "Tên danh mục không được để trống")]
        [StringLength(100, ErrorMessage = "Tên danh mục tối đa 100 ký tự")]
        public string? Name { get; set; }
        public string? Level { get; set; }
        public string? Tag { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        //public int? Ord { get; set; }
        public int Ord
        {
            get => _ord;
            set
            {
                _ord = value;
                Level = CodeGenerator.GenerateCode(_ord); // Tự động cập nhật Level
            }
        }
        private int _ord;
        public int? Active { get; set; }
        public string? Image { get; set; }
        public int? Position { get; set; }
        public int? Index { get; set; }

        public virtual ICollection<Product> Products { get; set; }
    }
}
