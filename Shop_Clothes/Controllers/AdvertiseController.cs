using Microsoft.AspNetCore.Mvc;
using Shop_Clothes.Models;
using X.PagedList.Extensions;

namespace Shop_Clothes.Controllers
{
    public class AdvertiseController : Controller
    {
        private Shop_clothesContext tr = new Shop_clothesContext();
        public IActionResult Index(int page = 1, int? position = null)
        {
            int pageSize = 5;
            // Lọc theo vị trí (nếu có)
            var lstAdvertise = tr.Advertises.AsQueryable();

            if (position.HasValue)
            {
                lstAdvertise = lstAdvertise.Where(x => x.Position == position.Value);
            }

            // Thực hiện phân trang sau khi lọc
            var lstAd = lstAdvertise.OrderByDescending(a => a.Id).ToPagedList(page, pageSize);

            return View(lstAd);
        }
        public IActionResult Add()
        {
            List<Page> pages = tr.Pages.ToList();
            ViewBag.Page = pages;
            return View();
        }
        [HttpPost]
        public IActionResult Save(Advertise obj)
        {
            tr.Advertises.Add(obj);
            tr.SaveChanges();
            return RedirectToAction("Index");
        }
        public IActionResult Edit(int id)
        {
            List<Page> pages = tr.Pages.ToList();
            ViewBag.Page = pages;
            Advertise obj = tr.Advertises.FirstOrDefault(c => c.Id == id);
            return View(obj);
        }
        [HttpPost] 
        public IActionResult Edit(Advertise obj)
        {
            tr.Advertises.Update(obj);  
            tr.SaveChanges();
            return RedirectToAction("Index");
        }
        public IActionResult Delete(int id) {
            Advertise obj = tr.Advertises.FirstOrDefault(x => x.Id ==id);
            tr.Advertises.Remove(obj);
            tr.SaveChanges();
            return RedirectToAction("Index");
        }
        public IActionResult DeleteAll()
        {
            var allPage = tr.Advertises.ToList();
            tr.Advertises.RemoveRange(allPage);
            tr.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}
