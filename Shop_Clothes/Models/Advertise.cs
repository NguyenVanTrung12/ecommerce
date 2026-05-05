using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Shop_Clothes.Models
{
    public partial class Advertise
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên quảng cáo không được để trống")]
        [StringLength(150, ErrorMessage = "Tên quảng cáo tối đa 150 ký tự")]
        public string? Name { get; set; }

        public int? PageId { get; set; }

        [StringLength(255, ErrorMessage = "Đường dẫn ảnh quá dài (tối đa 255 ký tự)")]
        public string? Image { get; set; }

        [Range(1, 2000, ErrorMessage = "Chiều rộng phải nằm trong khoảng 1 - 2000px")]
        public int? Wigth { get; set; }   // gõ sai chính tả -> Width (nếu sửa DB được thì đổi luôn)

        [Range(1, 2000, ErrorMessage = "Chiều cao phải nằm trong khoảng 1 - 2000px")]
        public int? Height { get; set; }

        [StringLength(50, ErrorMessage = "Target tối đa 50 ký tự")]
        public string? Target { get; set; }

        public string? Content { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Vị trí phải là số nguyên dương")]
        public int? Position { get; set; }

        public int? Active { get; set; } // 1: hiển thị, 0: ẩn

        public virtual Page? Page { get; set; }
    }
}
