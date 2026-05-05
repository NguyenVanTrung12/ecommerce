using Microsoft.AspNetCore.Mvc;
using Shop_Clothes.Models;
using System.Text.RegularExpressions;
using X.PagedList.Extensions;

namespace Shop_Clothes.Controllers
{
    public class PageController : Controller
    {
        private Shop_clothesContext tr = new Shop_clothesContext();
        static string Level = "";
        public IActionResult Index(int page = 1)
        {
            int pageSize = 10;
            var lstP = tr.Pages.OrderBy(p => p.Id).ToPagedList(page, pageSize);
            return View(lstP);
        }
        public IActionResult Add(string? strLevel)
        {
            if (strLevel != null)
            {
                Level = strLevel;
            }
            List<Category> cate = tr.Categories.ToList();
            ViewBag.Cate = cate;
            return View();
        }
        [HttpPost]
        public IActionResult Save(Page obj)
        {
            if (obj.Active == null)
            {
                obj.Active = 0;
            } 
            if (obj.Index == null)
            {
                obj.Index = 0;
            }
            obj.Level = Level + obj.Level;
            obj.Level = Level + "0000" + obj.Ord;
            Level = "";
            obj.Tag = NameToTag(obj.Name);
            tr.Pages.Add(obj);
            tr.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
        public IActionResult Edit(int id,string? strLevel)
        {
            if(strLevel != null)
            {
                Level = strLevel;
            }
            List<Category> cate = tr.Categories.ToList();
            ViewBag.Cate = cate;
            Page obj = tr.Pages.FirstOrDefault(p => p.Id == id);
            return View(obj);
        }
        [HttpPost]
        public IActionResult Edit(Page obj)
        {
            if (obj.Active == null) 
            {
                obj.Active= 0;
            }
            if (obj.Index == null)
            {
                obj.Index = 0;
            }
            obj.Level = Level + obj.Level;
            Level = "";
            obj.Tag = NameToTag(obj.Name);
            tr.Pages.Update(obj);
            tr.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
        public IActionResult Delete(int id) {
            Page obj = tr.Pages.FirstOrDefault(p => p.Id == id);
            tr.Pages.Remove(obj);
            tr.SaveChanges();
            return View(obj);
        }
        public IActionResult DeleteAll() {
            var allPage = tr.Pages.ToList();
            tr.Pages.RemoveRange(allPage);
            tr.SaveChanges();
            return RedirectToAction(nameof(Index));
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
