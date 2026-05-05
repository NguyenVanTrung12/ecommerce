using System.Collections.Generic;

namespace Shop_Clothes.Models
{
    public class CheckoutViewModel
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }

        public List<CartItem> CartItems { get; set; } = new List<CartItem>();

        public int PaymentMethod { get; set; } // 1=COD, 2=VNPay, ...
    }
}
