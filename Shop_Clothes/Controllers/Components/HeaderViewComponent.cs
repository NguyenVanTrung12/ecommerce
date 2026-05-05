using Microsoft.AspNetCore.Mvc;
using Project_Shop.Helpers;
using Shop_Clothes.Models;

namespace Shop_Clothes.Controllers.Components
{
    public class HeaderViewComponent : ViewComponent
    {
        private Shop_clothesContext tr = new Shop_clothesContext();
        public IViewComponentResult Invoke()
        {
            List<Config> configs = tr.Configs.ToList();
            ViewBag.Configs = configs;
            List<Advertise> ad = tr.Advertises.Where(ad => ad.Position == 6 && ad.Active == 1)
                          .Take(1)
                          .ToList();
            ViewBag.ad = ad;
            // 👇 Lấy giỏ hàng từ Session
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart") ?? new List<CartItem>();
            int cartCount = cart.Sum(x => x.Quantity);
            ViewBag.CartCount = cartCount;
            return View();
        }
    }
}
