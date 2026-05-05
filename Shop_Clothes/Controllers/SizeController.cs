using Microsoft.AspNetCore.Mvc;
using Shop_Clothes.Models;
using X.PagedList.Extensions;

namespace Shop_Clothes.Controllers
{
    public class SizeController : Controller
    {
        private Shop_clothesContext tr = new Shop_clothesContext();

        public IActionResult Index(int page = 1)
        {
            int pageSize = 10;
            var lstS = tr.Sizes.OrderByDescending(x => x.Id).ToPagedList(page, pageSize);
            return View(lstS);
        }
        public IActionResult Add()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Save(Size obj) {
            tr.Sizes.Add(obj);  
            tr.SaveChanges();
            return RedirectToAction("Index");
        }
        public IActionResult Edit(int id) {
            Size obj = tr.Sizes.FirstOrDefault(x => x.Id == id);
            return View(obj);
        }
        [HttpPost]
        public IActionResult Edit(Size obj) {
            tr.Sizes.Update(obj);
            tr.SaveChanges();
            return RedirectToAction("Index");
        }
        public IActionResult Delete(int id) {
            Size obj = tr.Sizes.FirstOrDefault(tr => tr.Id == id);
            tr.Sizes.Remove(obj);
            tr.SaveChanges();
            return RedirectToAction("Index");
        }
        public IActionResult DeleleAll() {
            var allPage = tr.Sizes.ToList();
            tr.Sizes.RemoveRange(allPage);
            tr.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
