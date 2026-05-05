using Microsoft.AspNetCore.Mvc;
using Shop_Clothes.Models;
using X.PagedList;
using BCrypt.Net;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using X.PagedList.Extensions;

namespace Shop_Clothes.Controllers
{
    public class UserController : Controller
    {
        private readonly Shop_clothesContext _context;

        public UserController(Shop_clothesContext context)
        {
            _context = context;
        }

        // Kiểm tra đăng nhập và quyền Admin
        private bool IsAdmin()
        {
            var role = HttpContext.Session.GetString("role");
            return HttpContext.Session.GetString("username") != null && role == "Admin";
        }

        // Trang danh sách người dùng
        public IActionResult Index(int page = 1)
        {
            if (!IsAdmin())
                return RedirectToAction("Index", "Logon");

            int pageSize = 10;
            var users = _context.Users
                                .OrderByDescending(u => u.Id)
                                .ToPagedList(page, pageSize);
            return View(users);
        }

        // Form thêm người dùng
        public IActionResult Add()
        {
            if (!IsAdmin())
                return RedirectToAction("Index", "Logon");

            return View();
        }

        // Lưu người dùng mới
        [HttpPost]
        public IActionResult Save(User obj)
        {
            if (!IsAdmin())
                return RedirectToAction("Index", "Logon");

            // Kiểm tra tên đăng nhập đã tồn tại
            if (_context.Users.Any(u => u.UserName == obj.UserName))
            {
                ModelState.AddModelError("UserName", "Tên đăng nhập đã tồn tại.");
                return View("Add", obj);
            }

            // Kiểm tra email đã tồn tại
            if (_context.Users.Any(u => u.Mail == obj.Mail))
            {
                ModelState.AddModelError("Mail", "Email đã tồn tại.");
                return View("Add", obj);
            }

            // Kiểm tra mật khẩu rỗng
            if (string.IsNullOrWhiteSpace(obj.Password))
            {
                ModelState.AddModelError("Password", "Mật khẩu không được để trống.");
                return View("Add", obj);
            }

            obj.Password = BCrypt.Net.BCrypt.HashPassword(obj.Password);
            obj.Active ??= 0;

            // Người dùng đầu tiên là Admin
            obj.Role = !_context.Users.Any() ? "Admin" : "User";

            _context.Users.Add(obj);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        // Form chỉnh sửa người dùng
        public IActionResult Edit(int id)
        {
            if (!IsAdmin())
                return RedirectToAction("Index", "Logon");

            var user = _context.Users.FirstOrDefault(u => u.Id == id);
            if (user == null)
                return NotFound();

            return View(user);
        }

        // Cập nhật người dùng
        [HttpPost]
        public IActionResult Edit(User updatedUser)
        {
            if (!IsAdmin())
                return RedirectToAction("Index", "Logon");

            var user = _context.Users.FirstOrDefault(u => u.Id == updatedUser.Id);
            if (user == null)
                return NotFound();

            // Kiểm tra tên đăng nhập đã dùng bởi người khác
            if (_context.Users.Any(u => u.UserName == updatedUser.UserName && u.Id != updatedUser.Id))
            {
                ModelState.AddModelError("UserName", "Tên đăng nhập đã được sử dụng.");
                return View(updatedUser);
            }

            // Kiểm tra email đã dùng bởi người khác
            if (_context.Users.Any(u => u.Mail == updatedUser.Mail && u.Id != updatedUser.Id))
            {
                ModelState.AddModelError("Mail", "Email đã được sử dụng.");
                return View(updatedUser);
            }

            // Nếu không thay đổi mật khẩu, giữ nguyên
            if (string.IsNullOrWhiteSpace(updatedUser.Password))
                updatedUser.Password = user.Password;
            else
                updatedUser.Password = BCrypt.Net.BCrypt.HashPassword(updatedUser.Password);

            updatedUser.Active ??= 0;
            updatedUser.Role ??= user.Role;

            _context.Entry(user).CurrentValues.SetValues(updatedUser);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        // Xóa 1 người dùng
        public IActionResult Delete(int id)
        {
            if (!IsAdmin())
                return RedirectToAction("Index", "Logon");

            var user = _context.Users.FirstOrDefault(u => u.Id == id);
            if (user == null)
                return NotFound();

            _context.Users.Remove(user);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        // Xóa toàn bộ người dùng
        public IActionResult DeleteAll()
        {
            if (!IsAdmin())
                return RedirectToAction("Index", "Logon");

            var allUsers = _context.Users.ToList();
            _context.Users.RemoveRange(allUsers);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
