
using Microsoft.AspNetCore.Mvc;
using Shop_Clothes.Models;

namespace Shop_Clothes.Controllers.Components
{
    public class FooterViewComponent : ViewComponent
    {
        private Shop_clothesContext tr = new Shop_clothesContext();
        public async Task<IViewComponentResult> InvokeAsync()
        {
            List<Advertise> ad = tr.Advertises.Where(ad => ad.Active == 1 && ad.Position == 1 && ad.Name == "Minishop").ToList();
            ViewBag.ad = ad;
            List<Config> cf = tr.Configs.ToList();
            ViewBag.cf = cf;
            return View();
        }
    }
}
