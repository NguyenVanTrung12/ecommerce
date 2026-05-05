using Microsoft.AspNetCore.Mvc;
using Shop_Clothes.Models;
using X.PagedList.Extensions;

namespace Shop_Clothes.Controllers
{
    public class ConfigController : Controller
    {
        private Shop_clothesContext tr = new Shop_clothesContext();
        public IActionResult Index(int page = 1)
        {
            int pageSize = 10;
            var lstC = tr.Configs.OrderByDescending(c => c.Id).ToPagedList(page, pageSize);
            return View(lstC);
        }
        public IActionResult Add()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Save(Config obj)
        {
            tr.Configs.Add(obj);
            tr.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
        public IActionResult Edit(int id) {
            Config obj = tr.Configs.First(x => x.Id == 1);
            return View(obj);
        }
        [HttpPost]
        public IActionResult Edit(Config obj)
        {
            tr.Configs.Update(obj);
            tr.SaveChanges();
            return View();
        }
        public IActionResult Delete(int id)
        {
            Config obj = tr.Configs.FirstOrDefault(tr => tr.Id == id);
            tr.Remove(obj);
            tr.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
        public IActionResult DeleteAll()
        {
            var allPage = tr.Configs.ToList();
            tr.Configs.RemoveRange(allPage);
            tr.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}
