using Microsoft.AspNetCore.Mvc;
using Shop_Clothes.Models;
using X.PagedList.Extensions;

namespace Shop_Clothes.Controllers
{
    public class BrandController : Controller
    {
        private Shop_clothesContext tr = new Shop_clothesContext();
        public IActionResult Index(int page = 1)
        {
            int pageSize = 10;
            var lstB = tr.Brands.OrderByDescending(a => a.Id).ToPagedList(page,pageSize);
            return View(lstB);
        }
        public IActionResult Add()
        {
            return View(); 
        }
        [HttpPost]
        public IActionResult Save(Brand obj) {
            tr.Brands.Add(obj);
            tr.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
        public IActionResult Edit(int id)
        {
            Brand obj = tr.Brands.FirstOrDefault(a => a.Id == id);
            return View(obj);
        }
        [HttpPost]
        public IActionResult Edit(Brand obj)
        {
            tr.Brands.Update(obj);
            tr.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
        public IActionResult Delete(int id) {
            Brand obj = tr.Brands.FirstOrDefault(a => a.Id == id);
            tr.Brands.Remove(obj);
            tr.SaveChanges() ; 
            return RedirectToAction(nameof(Index));
        }   
        public IActionResult DeleteAll() {
            var allPage = tr.Brands.ToList();
            tr.Brands.RemoveRange(allPage);
            tr.SaveChanges() ;
            return RedirectToAction(nameof(Index));
        }
    }
}
