using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Shop_Clothes.Models
{
    public partial class User
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên không được để trống")]
        [StringLength(100, ErrorMessage = "Tên không quá 100 ký tự")]
        public string? Name { get; set; }

        [Required(ErrorMessage = "Tên đăng nhập không được để trống")]
        [StringLength(50, ErrorMessage = "Tên đăng nhập không quá 50 ký tự")]
        public string? UserName { get; set; }

        [Required(ErrorMessage = "Mật khẩu không được để trống")]
        [StringLength(255, ErrorMessage = "Mật khẩu không quá 255 ký tự")]
        public string? Password { get; set; }

        [Required(ErrorMessage = "Email không được để trống")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        public string? Mail { get; set; }

        public int? Active { get; set; }  // 1 = kích hoạt, 0 = chưa kích hoạt

        [Required(ErrorMessage = "Vai trò không được để trống")]
        [StringLength(50, ErrorMessage = "Vai trò không quá 50 ký tự")]
        public string? Role { get; set; }
    }
}
