using Microsoft.AspNetCore.Mvc;
using Shop_Clothes.Models;
using X.PagedList.Extensions;

namespace Shop_Clothes.Controllers
{
    public class ColorController : Controller
    {
        private Shop_clothesContext tr = new Shop_clothesContext();
        public IActionResult Index(int page = 1)
        {
            int pageSize = 10;
            var lstC = tr.Colors.OrderByDescending(x => x.Id).ToPagedList(page, pageSize);
            return View(lstC);
        }
        public IActionResult Add()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Save(Color obj)
        {
            tr.Colors.Add(obj);
            tr.SaveChanges();
            return RedirectToAction("Index");
        }
        public IActionResult Edit(int id)
        {
            Color obj = tr.Colors.FirstOrDefault(x => x.Id == id);
            return View(obj);
        }
        [HttpPost]
        public IActionResult Edit(Color obj)
        {
            tr.Colors.Update(obj);
            tr.SaveChanges();
            return RedirectToAction("Index");
        }
        public IActionResult Delete(int id) {
            Color obj = tr.Colors.FirstOrDefault(y => y.Id == id);
            tr.Colors.Remove(obj);
            tr.SaveChanges();
            return RedirectToAction("Index");
        }
        public IActionResult DeleteAll() {
            var allPage = tr.Colors.ToList();
            tr.Colors.RemoveRange(allPage);
            tr.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
