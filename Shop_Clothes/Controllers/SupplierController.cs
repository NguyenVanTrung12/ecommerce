using Microsoft.AspNetCore.Mvc;
using Shop_Clothes.Models;
using X.PagedList.Extensions;

namespace Shop_Clothes.Controllers
{
    public class SupplierController : Controller
    {
        private Shop_clothesContext tr = new Shop_clothesContext();
        public IActionResult Index(int page = 1)
        {
            int pageSize = 10;
            var lstS = tr.Suppliers.OrderByDescending(x => x.Id).ToPagedList(page, pageSize);
            return View(lstS);
        }
        public IActionResult Add() {
            return View();
        }
        [HttpPost]
        public IActionResult Save(Supplier obj) {
            tr.Suppliers.Add(obj);
            tr.SaveChanges();
            return RedirectToAction("Index");
        }
        public IActionResult Edit(int id) {
            Supplier obj = tr.Suppliers.FirstOrDefault(x => x.Id == id);
            return View(obj);
        }
        [HttpPost]
        public IActionResult Edit(Supplier obj) {
            tr.Suppliers.Update(obj);
            tr.SaveChanges();
            return RedirectToAction("Index");
        }
        public IActionResult Delete(int id) {
            Supplier obj = tr.Suppliers.FirstOrDefault(s => s.Id == id);
            tr.Suppliers.Remove(obj);
            tr.SaveChanges();
            return RedirectToAction("Index");
        }
        public IActionResult DeleleAll()
        {
            var allPage = tr.Suppliers.ToList();
            tr.Suppliers.RemoveRange(allPage);
            tr.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
