using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MimeKit;
using Shop_Clothes.Models;
using Shop_Clothes.Services;

namespace Shop_Clothes.Controllers
{
    public class CustomerController : Controller
    {
        private readonly Shop_clothesContext _context;
        private readonly EmailService _emailService;
        public CustomerController(Shop_clothesContext context, EmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        // GET: /Customer/Register
        public IActionResult Register()
        {
            return View("Login"); // dùng chung file Login.cshtml
        }

        // POST: /Customer/Register
        [HttpPost]
        public IActionResult Register(Customer data)
        {
            // Kiểm tra hợp lệ ModelState (các annotation nếu có)
            if (!ModelState.IsValid)
            {
                return View("Login");
            }

            // Kiểm tra username
            if (_context.Customers.Any(c => c.UserName == data.UserName))
            {
                ModelState.AddModelError("UserName", "Tên đăng nhập đã tồn tại.");
                return View("Login");
            }

            // Kiểm tra email
            if (!string.IsNullOrEmpty(data.Email) && _context.Customers.Any(c => c.Email == data.Email))
            {
                ModelState.AddModelError("Email", "Email đã tồn tại.");
                return View("Login");
            }

            // Kiểm tra mật khẩu
            if (string.IsNullOrWhiteSpace(data.Password))
            {
                ModelState.AddModelError("Password", "Mật khẩu không được để trống.");
                return View("Login");
            }

            // Hash mật khẩu
            data.Password = BCrypt.Net.BCrypt.HashPassword(data.Password);
            data.Active = 1;

            // Lưu DB
            _context.Customers.Add(data);
            _context.SaveChanges();

            TempData["SuccessMessage"] = "Đăng ký thành công! Vui lòng đăng nhập.";
            return RedirectToAction("Login", "Customer");
        }





        // GET: /Customer/Login
        public IActionResult Login()
        {
            if (HttpContext.Session.GetString("CustomerName") != null)
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        // POST: /Customer/Login
        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                ViewBag.ErrorMessage = "Tên đăng nhập và mật khẩu không được để trống.";
                return View("Login");
            }

            // 1. Kiểm tra trong cơ sở dữ liệu Customer
            var customer = _context.Customers.FirstOrDefault(c => c.UserName == username);
            if (customer != null && BCrypt.Net.BCrypt.Verify(password, customer.Password))
            {
                // Kiểm tra trạng thái Active
                if (customer.Active == 0)
                {
                    ViewBag.ErrorMessage = "Tài khoản của bạn chưa được kích hoạt.";
                    return View("Login");
                }

                // Lưu session
                HttpContext.Session.SetString("CustomerName", customer.Name ?? customer.UserName);
                HttpContext.Session.SetString("CustomerId", customer.Id.ToString());
                HttpContext.Session.SetString("role", "Customer");

                return RedirectToAction("Index", "Home");
            }

            // 2. Sai tài khoản hoặc mật khẩu
            ViewBag.ErrorMessage = "Tên đăng nhập hoặc mật khẩu không đúng.";
            return View("Login");
        }



        // GET: /Customer/Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        // GET: /Customer/Profile (ví dụ trang dành riêng cho customer)
        public IActionResult Profile()
        {
            if (HttpContext.Session.GetString("role") != "Customer")
            {
                return RedirectToAction("Login");
            }

            var customerName = HttpContext.Session.GetString("CustomerName");
            var customer = _context.Customers.FirstOrDefault(c => c.Name == customerName);
            if (customer == null)
            {
                return RedirectToAction("Login");
            }

            return View(customer);
        }
        [HttpGet]
        public IActionResult ChangePasswords()
        {
            if (HttpContext.Session.GetString("CustomerName") == null)
            {
                return RedirectToAction("Login");
            }
            return View();
        }

        [HttpPost]
        public IActionResult ChangePasswords(string currentPassword, string newPassword, string confirmPassword)
        {
            var customerName = HttpContext.Session.GetString("CustomerName");
            if (string.IsNullOrEmpty(customerName))
            {
                return RedirectToAction("Login");
            }

            var user = _context.Customers.FirstOrDefault(u => u.Name == customerName || u.UserName == customerName);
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
        // [GET] /Customer/ForgotPassword
        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        // [POST] /Customer/ForgotPassword
        [HttpPost]
        public async Task<IActionResult> ForgotPassword(string email)
        {
            var customer = _context.Customers.FirstOrDefault(c => c.Email == email);
            if (customer == null)
            {
                ViewBag.ErrorMessage = "Email không tồn tại trong hệ thống.";
                return View();
            }

            // Tạo token ngẫu nhiên
            var token = Guid.NewGuid().ToString();
            customer.ResetToken = token;
            customer.ResetTokenExpiry = DateTime.Now.AddHours(1);
            _context.SaveChanges();

            // Tạo link reset có cả email và token
            var resetLink = Url.Action("ResetPassword", "Customer",
                new { email = customer.Email, token = token }, Request.Scheme);

            // Gửi email
            await _emailService.SendEmailAsync(customer.Email, "Đặt lại mật khẩu",
                $"<p>Nhấn vào link sau để đặt lại mật khẩu:</p><p><a href='{resetLink}'>Reset mật khẩu</a></p>");

            ViewBag.SuccessMessage = "Một email đặt lại mật khẩu đã được gửi. Vui lòng kiểm tra hộp thư.";
            return View();
        }

        // [GET] /Customer/ResetPassword
        [HttpGet]
        public IActionResult ResetPassword(string email, string token)
        {
            var customer = _context.Customers.FirstOrDefault(c => c.Email == email && c.ResetToken == token);

            if (customer == null || customer.ResetTokenExpiry < DateTime.Now)
            {
                TempData["ErrorMessage"] = "Link đặt lại mật khẩu không hợp lệ hoặc đã hết hạn.";
                return RedirectToAction("Login");
            }

            var model = new ResetPasswordViewModel
            {
                Email = email,
                Token = token
            };

            return View(model);
        }

        // [POST] /Customer/ResetPassword
        [HttpPost]
        public IActionResult ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var customer = _context.Customers.FirstOrDefault(c => c.Email == model.Email && c.ResetToken == model.Token);
            if (customer == null || customer.ResetTokenExpiry < DateTime.Now)
            {
                TempData["ErrorMessage"] = "Token không hợp lệ hoặc đã hết hạn.";
                return RedirectToAction("Login");
            }

            // Cập nhật mật khẩu mới
            customer.Password = BCrypt.Net.BCrypt.HashPassword(model.NewPassword);
            customer.ResetToken = null; // xoá token sau khi dùng
            customer.ResetTokenExpiry = null;
            _context.SaveChanges();

            TempData["SuccessMessage"] = "Đổi mật khẩu thành công, hãy đăng nhập lại!";
            return RedirectToAction("Login");
        }







    }
}
