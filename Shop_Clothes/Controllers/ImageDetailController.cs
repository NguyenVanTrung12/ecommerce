using Microsoft.AspNetCore.Mvc;
using Shop_Clothes.Models;
using X.PagedList.Extensions;

namespace Shop_Clothes.Controllers
{
    public class ImageDetailController : Controller
    {
        private readonly Shop_clothesContext bkap = new Shop_clothesContext();
        // GET: ImageDetailController
        public ActionResult Index(int page = 1)
        {
            var pageSize = 15;
            var pageNumber = bkap.ImageDetails
                .OrderByDescending(p => p.Id)
                .ToPagedList(page, pageSize);
            return View(pageNumber);
        }




        // GET: ImageDetailController/Create
        public ActionResult Create()
        {
            List<Product> productList = bkap.Products.ToList();
            ViewBag.Products = productList;
            return View();
        }

        // POST: ImageDetailController/Create
        [HttpPost]

        public ActionResult Create(ImageDetail data)
        {
            if (data.Active == null)
            {
                data.Active = 0;
            }
            bkap.ImageDetails.Add(data);
            bkap.SaveChanges();
            return RedirectToAction("Index");
        }

        // GET: ImageDetailController/Edit/5
        public ActionResult Edit(int id)
        {

            // Fetch ImageDetail by Id
            ImageDetail obj = bkap.ImageDetails.FirstOrDefault(p => p.Id == id);
            // Fetch the list of products
            List<Product> productList = bkap.Products.ToList();
            ViewBag.Products = productList;

            return View(obj);
        }


        // POST: ImageDetailController/Edit/5
        [HttpPost]

        public ActionResult Edit(ImageDetail data)
        {
            if (data.Active == null)
            {
                data.Active = 0;
            }
            bkap.ImageDetails.Update(data);
            bkap.SaveChanges();
            return RedirectToAction("Index");
        }

        // GET: ImageDetailController/Delete/5
        public ActionResult Delete(int id)
        {
            ImageDetail imgDetail = bkap.ImageDetails.First(p => p.Id == id);
            bkap.ImageDetails.Remove(imgDetail);
            bkap.SaveChanges();
            return RedirectToAction("Index");
        }
        public IActionResult DeleteAll()
        {
            var allProducts = bkap.ImageDetails.ToList();
            bkap.ImageDetails.RemoveRange(allProducts);
            bkap.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
