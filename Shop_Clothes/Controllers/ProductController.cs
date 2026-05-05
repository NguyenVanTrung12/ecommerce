using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project_Shop.Helpers;
using Shop_Clothes.Models;
using System.Drawing.Printing;
using X.PagedList.Extensions;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Shop_Clothes.Controllers
{
    public class ProductController : Controller
    {
        private Shop_clothesContext tr = new Shop_clothesContext();
		public IActionResult Index(string searchName, double? minPrice, double? maxPrice, int page = 1)
		{
			int pageSize = 5;

			var products = tr.Products.AsQueryable();

			// --- Lọc theo tên ---
			if (!string.IsNullOrEmpty(searchName))
			{
				string keyword = searchName.Trim().ToLower();
				products = products.Where(p => p.Name.ToLower().Contains(keyword));
			}

			// --- Lọc theo giá từ ---
			if (minPrice.HasValue)
			{
				products = products.Where(p => p.Price >= minPrice.Value);
			}

			// --- Lọc theo giá đến ---
			if (maxPrice.HasValue)
			{
				products = products.Where(p => p.Price <= maxPrice.Value);
			}

			// --- Sắp xếp mới nhất ---
			products = products.OrderByDescending(p => p.Id);

			// --- Phân trang ---
			var pagedProducts = products.ToPagedList(page, pageSize);

			// Truyền lại filter để view còn hiển thị đúng
			ViewBag.SearchName = searchName;
			ViewBag.MinPrice = minPrice;
			ViewBag.MaxPrice = maxPrice;

			return View(pagedProducts);
		}




		public IActionResult Add()
        {
            List<Size> sizes = tr.Sizes.ToList();
            ViewBag.Size = sizes;
            List<Category> categories = tr.Categories.ToList();
            ViewBag.cate = categories;
            List<Brand> brands = tr.Brands.ToList();
            ViewBag.Bran = brands;
            List<Supplier> suppliers = tr.Suppliers.ToList();
            ViewBag.Supp = suppliers;
            List<Color> colors = tr.Colors.ToList();
            ViewBag.Colo = colors;
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(Product data, IFormFile[] Images)
        {
            if (data == null)
            {
                return BadRequest("Invalid product data.");
            }
            data.Active ??= 0;
            data.Index ??= 0;

            foreach (var file in Images)
            {
                if (file != null && file.Length > 0)
                {
                    try
                    {
                        var fileName = Path.GetFileName(file.FileName);
                        var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", fileName);
                        using (var stream = new FileStream(uploadPath, FileMode.Create))
                        {
                            await file.CopyToAsync(stream);
                            ;
                        }
                        data.ImageDetails.Add(new ImageDetail
                        {
                            Image = fileName,
                            Name = fileName,
                            Active = 1
                        });
                    }
                    catch (Exception ex)
                    {
                        ModelState.AddModelError("", $"File upload failed: {ex.Message}");
                        return View(data);
                    }
                }
            }
            tr.Products.Add(data);
            tr.SaveChanges();
            return RedirectToAction("Index");
        }
        public IActionResult Edit(int id)
        {
            List<Size> sizes = tr.Sizes.ToList();
            ViewBag.Size = sizes;
            List<Category> categories = tr.Categories.ToList();
            ViewBag.cate = categories;
            List<Brand> brands = tr.Brands.ToList();
            ViewBag.Bran = brands;
            List<Supplier> suppliers = tr.Suppliers.ToList();
            ViewBag.Supp = suppliers;
            List<Color> colors = tr.Colors.ToList();
            ViewBag.Colo = colors;
            Product obj = tr.Products.First(x => x.Id == id);
            return View(obj);
        }
        [HttpPost]
        public async Task<IActionResult> Update(Product data, IFormFile[] Images)
        {
            if (data == null)
            {
                return BadRequest("Dữ liệu sản phẩm không hợp lệ.");
            }

            data.Active ??= 0;
            data.Index ??= 0;

            // Nếu có ảnh mới thì mới xóa ảnh cũ
            if (Images != null && Images.Length > 0)
            {
                var existingDetails = tr.ImageDetails.Where(d => d.ProductId == data.Id).ToList();
                tr.ImageDetails.RemoveRange(existingDetails);
            }

            var imageDetails = new List<ImageDetail>();

            if (Images != null && Images.Length > 0) // Chỉ thêm ảnh mới nếu có ảnh upload
            {
                foreach (var file in Images)
                {
                    if (file != null && file.Length > 0)
                    {
                        try
                        {
                            var fileName = Path.GetFileName(file.FileName);
                            var uniqueFileName = $"{Guid.NewGuid()}_{fileName}";
                            var uploadPath = Path.Combine("wwwroot", "images", uniqueFileName);

                            using var stream = new FileStream(uploadPath, FileMode.Create);
                            await file.CopyToAsync(stream);

                            // Thêm chi tiết ảnh mới
                            var newImageDetail = new ImageDetail
                            {
                                ProductId = data.Id,
                                Image = uniqueFileName,
                                Name = fileName,
                                Active = 1
                            };
                            imageDetails.Add(newImageDetail);
                        }
                        catch (Exception ex)
                        {
                            ModelState.AddModelError(string.Empty, $"Không thể tải lên tập tin: {ex.Message}");
                            return View(data);
                        }
                    }
                }
            }
            else
            {
                // Nếu không có ảnh mới, giữ nguyên ảnh cũ
                imageDetails = tr.ImageDetails.Where(d => d.ProductId == data.Id).ToList();
            }

            data.ImageDetails = imageDetails; // Cập nhật danh sách hình ảnh chi tiết
            tr.Products.Update(data);
            await tr.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            Product obj = tr.Products.First(x => x.Id == id);
            tr.Products.Remove(obj);
            tr.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult DeleteAll()
        {
            var allProducts = tr.Products.ToList();
            tr.Products.RemoveRange(allProducts);
            tr.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> UploadFile()
        {




            return RedirectToAction("Index");

        }
        [Route("shop.html")]
        public IActionResult Shop(string? level, double? minPrice, double? maxPrice, int page = 1, int pageSize = 6)
        {
            var query = tr.Products
                .Include(p => p.Category)
                .Where(p => p.Active == 1)
                .AsQueryable();

            if (!string.IsNullOrEmpty(level))
            {
                query = query.Where(p => p.Category != null
                                       && !string.IsNullOrEmpty(p.Category.Level)
                                       && p.Category.Level.StartsWith(level));
            }

            if (minPrice.HasValue)
            {
                query = query.Where(p => ((p.Sale.HasValue && p.Sale.Value > 0) ? p.Sale.Value : (p.Price ?? 0)) >= minPrice.Value);
            }
            if (maxPrice.HasValue)
            {
                query = query.Where(p => ((p.Sale.HasValue && p.Sale.Value > 0) ? p.Sale.Value : (p.Price ?? 0)) <= maxPrice.Value);
            }

            int totalProducts = query.Count();

            var products = query
                .OrderBy(p => p.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.Categories = tr.Categories.OrderBy(c => c.Level).ToList();
            ViewBag.MinPrices = new List<double> { 0, 2_000_000, 3_000_000, 4_000_000, 10_000_000 };
            ViewBag.MaxPrices = new List<double> { 100_000_000, 120_000_000, 130_000_000 };

            ViewBag.SelectedMinPrice = minPrice;
            ViewBag.SelectedMaxPrice = maxPrice;
            ViewBag.SelectedLevel = level;

            ViewBag.Page = page;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalProducts / pageSize);
			List<Advertise> ig = tr.Advertises.Where(ig => ig.Position == 4 && ig.Active == 1).ToList();
			ViewBag.ig = ig;
			List<Advertise> igg = tr.Advertises.Where(igg => igg.Position == 4 && igg.Active == 1).Take(1).ToList();
			ViewBag.igg = igg;
			return View(products);
        }

		[Route("chi_tiet/{id}")]
		public IActionResult ProductSingle(int id, int page = 1, int pageSize = 3)
		{
			var product = tr.Products
				.Include(p => p.Category)
				.FirstOrDefault(p => p.Id == id);

			if (product == null)
			{
				return NotFound();
			}

		

			// --- SESSION: QUẢN LÝ SẢN PHẨM ĐÃ XEM ---
			// Lấy danh sách Id đã xem từ Session
			var viewedProducts = HttpContext.Session.GetObjectFromJson<List<int>>("ViewedProducts") ?? new List<int>();

			// Nếu đã tồn tại thì xóa đi, rồi thêm lại để đảm bảo thứ tự mới nhất nằm cuối
			viewedProducts.Remove(id);
			viewedProducts.Add(id);

			// Giữ tối đa 10 sản phẩm gần nhất
			if (viewedProducts.Count > 10)
			{
				viewedProducts = viewedProducts.Skip(viewedProducts.Count - 10).ToList();
			}

			// Cập nhật lại Session
			HttpContext.Session.SetObjectAsJson("ViewedProducts", viewedProducts);

			// --- LẤY DANH SÁCH SẢN PHẨM ĐÃ XEM ---
			var productIds = viewedProducts.Where(pid => pid != id).ToList();
			var viewedProductList = new List<Product>();

			foreach (var pid in productIds)
			{
				var p = tr.Products.AsNoTracking().FirstOrDefault(x => x.Id == pid);
				if (p != null) viewedProductList.Add(p);
			}

			// Gửi sang View
			ViewBag.ViewedProducts = viewedProductList;

            // Lấy category hiện tại
            var currentCategory = tr.Categories.FirstOrDefault(c => c.Id == product.CategoryId);
            var relatedProducts = new List<Product>();

            if (currentCategory != null && !string.IsNullOrEmpty(currentCategory.Level))
            {
                // 1) Tìm các category con
                var childCategories = tr.Categories
                    .Where(c => c.Level.StartsWith(currentCategory.Level)
                             && c.Level.Length > currentCategory.Level.Length)
                    .Select(c => c.Id)
                    .ToList();

                if (childCategories.Any())
                {
                    // JOIN thay vì Contains
                    relatedProducts = (from p in tr.Products
                                       join c in tr.Categories on p.CategoryId equals c.Id
                                       where childCategories.Contains(c.Id)
                                             && p.Id != product.Id
                                             && p.Active == 1
                                       select p)
                                      .OrderBy(x => Guid.NewGuid())
                                      .Take(4)
                                      .ToList();
                }
                else
                {
                    // 2) Không có con → tìm cha
                    var lastDot = currentCategory.Level.LastIndexOf('.');
                    if (lastDot > 0)
                    {
                        string parentPrefix = currentCategory.Level.Substring(0, lastDot);

                        var siblingCategories = tr.Categories
                            .Where(c => c.Level.StartsWith(parentPrefix)
                                     && c.Level.Count(ch => ch == '.') == currentCategory.Level.Count(ch => ch == '.'))
                            .Select(c => c.Id)
                            .ToList();

                        relatedProducts = (from p in tr.Products
                                           join c in tr.Categories on p.CategoryId equals c.Id
                                           where siblingCategories.Contains(c.Id)
                                                 && p.Id != product.Id
                                                 && p.Active == 1
                                           select p)
                                          .OrderBy(x => Guid.NewGuid())
                                          .Take(4)
                                          .ToList();
                    }
                }
            }

            // 3) Fallback nếu không có sản phẩm nào
            if (!relatedProducts.Any())
            {
                relatedProducts = tr.Products
                    .Where(p => p.Id != product.Id && p.Active == 1)
                    .OrderBy(x => Guid.NewGuid())
                    .Take(4)
                    .ToList();
            }

            ViewBag.RelatedProducts = relatedProducts;


            // 🔹 Bình luận (phân trang)
            int totalComments = tr.Comments.Count(c => c.ProductId == id);
			int totalPages = (int)Math.Ceiling(totalComments / (double)pageSize);

			var comments = tr.Comments
				.Where(c => c.ProductId == id)
				.OrderByDescending(c => c.Date)
				.Skip((page - 1) * pageSize)
				.Take(pageSize)
				.ToList();

			ViewBag.Comments = comments;
			ViewBag.CurrentPage = page;
			ViewBag.TotalPages = totalPages;
			ViewBag.ProductId = id;

			return View(product);
		}

        [HttpPost]
        public IActionResult AddComment(Comment comment, IFormFile? Image)
        {
            // 1️⃣ Kiểm tra đăng nhập qua session
            var customerIdStr = HttpContext.Session.GetString("CustomerId");
            if (string.IsNullOrEmpty(customerIdStr))
                return RedirectToAction("Login", "Customer");

            int customerId = int.Parse(customerIdStr);
            var customer = tr.Customers.FirstOrDefault(c => c.Id == customerId);
            if (customer == null)
                return RedirectToAction("Login", "Customer");

            // 2️⃣ Gán thông tin Customer
            comment.CustomerId = customer.Id;
            comment.Name = customer.Name ?? customer.UserName;
            comment.Email = customer.Email;

            if (comment.ProductId == null)
                return Content("ProductId null, không thể lưu comment");

            string imagePath;
            if (Image != null && Image.Length > 0)
            {
                var fileName = Guid.NewGuid() + Path.GetExtension(Image.FileName);
                var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", fileName);
                using var stream = new FileStream(path, FileMode.Create);
                Image.CopyTo(stream);
                imagePath = "/images/" + fileName;
            }
            else
            {
                imagePath = "/images/user.png";
            }
            comment.ImageUrl = imagePath;

            var vnTimeZone = TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time");
            comment.Date = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, vnTimeZone);

            comment.Rate = comment.Rate ?? 0; // tránh null khi render sao

            try
            {
                tr.Comments.Add(comment);
                tr.SaveChanges();
            }
            catch (Exception ex)
            {
                return Content("Lỗi khi lưu comment: " + ex.Message);
            }

            return RedirectToAction("ProductSingle", new { id = comment.ProductId, page = 1 });
        }
        [HttpGet]
        public IActionResult Search(string keyword)
        {
            if (string.IsNullOrEmpty(keyword))
            {
                return PartialView("_SearchResults", new List<Product>());
            }

            var products = tr.Products
                .Where(p => p.Name.Contains(keyword))
                .Select(p => new Product
                {
                    Id = p.Id,
                    Name = p.Name,
                    Image = p.Image,
                    Price = p.Price
                })
                .Take(5) // chỉ lấy 5 sản phẩm gợi ý
                .ToList();

            return PartialView("_SearchResults", products);
        }

        [Route("about.html")]
        public IActionResult About()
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
        [Route("blog.html")]
        public IActionResult Blog() {
            return View();
        }
        [Route("blog-single.html")]
        public IActionResult BlogSingle()
        {
            return View();
        }
        
	}
}
