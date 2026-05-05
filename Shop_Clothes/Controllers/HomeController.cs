using Microsoft.AspNetCore.Mvc;
using Shop_Clothes.Models;
using System.Diagnostics;

namespace Shop_Clothes.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private Shop_clothesContext tr = new Shop_clothesContext();

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }
        public IActionResult Index()
        {
            List<Advertise> ad = tr.Advertises.Where(ad => ad.Position == 1 && ad.Active == 1).Take(2).ToList();
            ViewBag.ad = ad;
            List<Category> cate = tr.Categories.Where(c => c.Name == "Giày mới về" && c.Active == 1).Take(1).ToList();
            ViewBag.cate = cate;
            List<Product> pr = tr.Products.Where(pr => pr.CategoryId == 20 && pr.Active == 1 && pr.Position == 3 && pr.Index == 1).OrderByDescending(pr => pr.Id).ToList();
            ViewBag.pr = pr;
            List<Category> cates = tr.Categories.Where(c => c.Name == "Giày thịnh hành" && c.Active == 1).Take(1).ToList();
            ViewBag.cates = cates;
            List<Product> prs = tr.Products.Where(prs => prs.CategoryId == 21 && prs.Active == 1 && prs.Position == 2 && prs.Index == 1 || prs.CategoryId == 23).OrderByDescending(prs => prs.Id).Take(8).ToList();
            ViewBag.prs = prs;
            List<Product> sales = tr.Products
            .Where(p => p.Sale > 0 && p.Active == 1)
            .OrderByDescending(p => p.Sale)
            .Take(2) // lấy 2 sản phẩm sale nhiều nhất
            .ToList();
            ViewBag.sales = sales;
            List<Advertise> ig = tr.Advertises.Where(ig => ig.Position == 4 && ig.Active == 1).ToList();
            ViewBag.ig = ig;
            List<Advertise> igg = tr.Advertises.Where(igg => igg.Position == 4 && igg.Active == 1).Take(1).ToList();
            ViewBag.igg = igg;
            var comments = tr.Comments
       .Where(c => c.Rate != null && c.Rate > 3) // chỉ lấy đánh giá có Rate
       .OrderByDescending(c => c.Date)
       .Take(5)
       .ToList();

            ViewBag.Comments = comments;
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
