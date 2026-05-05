using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shop_Clothes.Models;

namespace Shop_Clothes.Controllers
{
    public class LogonController : Controller
    {
        private readonly Shop_clothesContext _context;

        public LogonController(Shop_clothesContext context)
        {
            _context = context;
        }

        // Danh sách tài khoản tĩnh (dùng để test nếu cần)
        private static readonly List<User> StaticUsers = new List<User>
        {
            new User { UserName = "trung", Password = "12345678", Name = "Nguyễn Văn Trung", Role = "Admin", Active = 1 }
        };

        // GET: /Logon
        public IActionResult Index()
        {
            return View();
        }

        // POST: /Logon
        [HttpPost]
        public IActionResult Index(string username, string pass)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(pass))
            {
                ViewBag.ErrorMessage = "Tên đăng nhập và mật khẩu không được để trống.";
                return View("Index");
            }

            // 1. Kiểm tra trong danh sách tĩnh (nếu dùng test)
            var staticUser = StaticUsers.FirstOrDefault(u => u.UserName == username && u.Password == pass);
            if (staticUser != null)
            {
                // Kiểm tra kích hoạt
                if (staticUser.Active == 0)
                {
                    ViewBag.ErrorMessage = "Tài khoản của bạn chưa được kích hoạt.";
                    return View("Index");
                }

                HttpContext.Session.SetString("username", staticUser.UserName);
                HttpContext.Session.SetString("hoten", staticUser.Name);
                HttpContext.Session.SetString("role", staticUser.Role ?? "Customer");

                return staticUser.Role == "Admin" ? Redirect("/Admin") : Redirect("/");
            }

            // 2. Kiểm tra trong cơ sở dữ liệu
            var user = _context.Users.FirstOrDefault(u => u.UserName == username);
            if (user != null && BCrypt.Net.BCrypt.Verify(pass, user.Password))
            {
                // Kiểm tra kích hoạt
                if (user.Active == 0)
                {
                    ViewBag.ErrorMessage = "Tài khoản của bạn chưa được kích hoạt. Vui lòng liên hệ quản trị viên.";
                    return View("Index");
                }

                HttpContext.Session.SetString("username", user.UserName);
                HttpContext.Session.SetString("hoten", user.Name);
                HttpContext.Session.SetString("role", user.Role ?? "Customer");

                return user.Role == "Admin" ? Redirect("/Admin") : Redirect("/");
            }

            // 3. Sai tài khoản hoặc mật khẩu
            ViewBag.ErrorMessage = "Tên đăng nhập hoặc mật khẩu không đúng.";
            return View("Index");
        }

        // GET: /Logon/Logout
        [HttpGet]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Logon");
        }
        // GET: /Logon/ChangePassword
        [HttpGet]
        public IActionResult ChangePassword()
        {
            if (HttpContext.Session.GetString("username") == null)
            {
                return RedirectToAction("Index");
            }
            return View();
        }

        // POST: /Logon/ChangePassword
        [HttpPost]
        public IActionResult ChangePassword(string currentPassword, string newPassword, string confirmPassword)
        {
            var username = HttpContext.Session.GetString("username");
            if (string.IsNullOrEmpty(username))
            {
                return RedirectToAction("Index");
            }

            var user = _context.Users.FirstOrDefault(u => u.UserName == username);
            if (user == null)
            {
                ViewBag.ErrorMessage = "Không tìm thấy người dùng.";
                return View();
            }

            if (!BCrypt.Net.BCrypt.Verify(currentPassword, user.Password))
            {
                ViewBag.ErrorMessage = "Mật khẩu hiện tại không đúng.";
                return View();
            }

            if (newPassword != confirmPassword)
            {
                ViewBag.ErrorMessage = "Mật khẩu mới và xác nhận không khớp.";
                return View();
            }

            if (string.IsNullOrWhiteSpace(newPassword) || newPassword.Length < 6)
            {
                ViewBag.ErrorMessage = "Mật khẩu mới phải có ít nhất 6 ký tự.";
                return View();
            }

            user.Password = BCrypt.Net.BCrypt.HashPassword(newPassword);
            _context.SaveChanges();

            ViewBag.SuccessMessage = "Đổi mật khẩu thành công.";
            return View();
        }

    }
}
