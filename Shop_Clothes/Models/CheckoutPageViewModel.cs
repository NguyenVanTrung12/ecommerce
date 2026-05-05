namespace Shop_Clothes.Models
{
    public class CheckoutPageViewModel
    {
        public List<CartItem> CartItems { get; set; }
        public CheckoutViewModel CheckoutInfo { get; set; }
    }
}
