using Microsoft.AspNetCore.Identity;

namespace Shop_Clothes.Models
{
    public class AppUser : IdentityUser
    {
        // Bạn có thể thêm các thuộc tính mở rộng tại đây
        public string? FullName { get; set; }

        // Nếu bạn có bảng Customer hoặc Admin liên kết
        public virtual Customer? CustomerInfo { get; set; }
        public virtual User? AdminInfo { get; set; }
    }
}
