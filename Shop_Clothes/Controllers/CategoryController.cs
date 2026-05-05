using Microsoft.AspNetCore.Mvc;
using Shop_Clothes.Models;
using System.Text.RegularExpressions;
using X.PagedList.Extensions;

namespace Shop_Clothes.Controllers
{
    public class CategoryController : Controller
    {
        private Shop_clothesContext ctx = new Shop_clothesContext();
        static string Level = "";
        public IActionResult Index(int page = 1)
        {
            int pageSize = 10;
            var posts = ctx.Categories.OrderBy(x => x.Level).ToPagedList(page, pageSize);
            return View(posts);
        }

        public IActionResult Add(string? strLevel)
        {
            if (strLevel != null)
                Level = strLevel;
            return View();
        }

        [HttpPost]
        public IActionResult Create(Category data)
        {
            if (data.Active == null)
            {
                data.Active = 0;
            }
            if (data.Index == null)
            {
                data.Index = 0;
            }

            var files = HttpContext.Request.Form.Files;
            if (files.Count() > 0 && files[0].Length > 0)
            {
                var file = files[0];
                var fileName = file.FileName;
                var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\images", fileName);
                using (var steam = new FileStream(path, FileMode.Create))
                {
                    file.CopyTo(steam);
                    data.Image = fileName;
                }
            }

            data.Level = Level + data.Level;
            data.Level = Level + "0000" + data.Ord;
            Level = "";
            data.Tag = NameToTag(data.Name);
            ctx.Categories.Add(data);
            ctx.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id, string? strLevel)
        {
            if (strLevel != null)
                Level = strLevel;
            Category obj = ctx.Categories.First(x => x.Id == id);
            Level = obj.Level.Substring(0, obj.Level.Length - 5);
            return View(obj);
        }

        [HttpPost]
        public IActionResult Update(Category data)
        {
            if (data.Active == null)
            {
                data.Active = 0;
            }
            if (data.Index == null)
            {
                data.Index = 0;
            }

            var files = HttpContext.Request.Form.Files;
            if (files.Count() > 0 && files[0].Length > 0)
            {
                var file = files[0];
                var fileName = file.FileName;
                var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\images", fileName);
                using (var steam = new FileStream(path, FileMode.Create))
                {
                    file.CopyTo(steam);
                    data.Image = fileName;
                }
            }

            data.Level = Level + data.Level;
            Level = "";
            data.Tag = NameToTag(data.Name);
            ctx.Categories.Update(data);
            ctx.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            Category obj = ctx.Categories.First(x => x.Id == id);
            ctx.Categories.Remove(obj);
            ctx.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult DeleteAll()
        {
            var allCategory = ctx.Categories.ToList();
            ctx.Categories.RemoveRange(allCategory);
            ctx.SaveChanges();
            return RedirectToAction("Index");
        }


        #region Name To Tag
        public static string NameToTag(string strName)
        {
            string strReturn = strName.Trim().ToLower();
            //strReturn = GetContent(strReturn, 150);
            Regex regex = new Regex("\\p{IsCombiningDiacriticalMarks}+");
            strReturn = Regex.Replace(strReturn, "[^\\w\\s]", string.Empty);
            string strFormD = strReturn.Normalize(System.Text.NormalizationForm.FormD);
            strReturn = regex.Replace(strFormD, string.Empty).Replace("đ", "d");
            strReturn = Regex.Replace(strReturn, "(-+)", " ");
            strReturn = Regex.Replace(strReturn.Trim(), "( +)", "-");
            strReturn = Regex.Replace(strReturn.Trim(), "(?+)", "");
            return strReturn;
        }
        #endregion
    }
}
