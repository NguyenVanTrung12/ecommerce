using Microsoft.AspNetCore.Mvc;
using Shop_Clothes.Models;
using System;
using System.Linq;
using System.Text.Json;
using System.Collections.Generic;

namespace Shop_Clothes.Controllers
{
    public class ReportController : Controller
    {
        private readonly Shop_clothesContext _context;

        public ReportController(Shop_clothesContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Chuẩn hóa URL để gom nhóm khi thống kê
        /// </summary>
        private string NormalizeUrl(string url)
        {
            if (string.IsNullOrEmpty(url)) return "/";
            url = url.ToLower();

            // Bỏ query string nếu có
            if (url.Contains("?"))
                url = url.Split('?')[0];

            // Gom nhóm một số module chính
            if (url.StartsWith("/logon/logon") || url.StartsWith("/logon"))
                return "/logon";

            if (url.StartsWith("/product/detail"))
                return "/product/detail";

            if (url.StartsWith("/product"))
                return "/product";

            if (url.StartsWith("/cart"))
                return "/cart";

            if (url.StartsWith("/checkout"))
                return "/checkout";

            if (url.StartsWith("/order"))
                return "/order";

            if (url.StartsWith("/account"))
                return "/account";

            if (url.StartsWith("/comment"))
                return "/comment";

            if (url.StartsWith("/admin"))
                return "/admin";

            if (url.StartsWith("/report"))
                return "/report";

            return url;
        }

        /// <summary>
        /// Map friendly name cho các nhóm trang chính
        /// </summary>
        private readonly Dictionary<string, string> pageNames = new Dictionary<string, string>
        {
            {"/", "Trang chủ"},
            {"/logon", "Đăng nhập"},
            {"/product", "Danh sách sản phẩm"},
            {"/product/detail", "Chi tiết sản phẩm"},
            {"/cart", "Giỏ hàng"},
            {"/checkout", "Thanh toán"},
            {"/order", "Đơn hàng"},
            {"/account", "Tài khoản"},
            {"/comment", "Bình luận"},
            {"/admin", "Trang quản trị"},
            {"/report", "Báo cáo"}
        };

        public IActionResult Index()
        {
            DateTime today = DateTime.Today;
            DateTime startDate = today.AddDays(-6); // 7 ngày gần nhất (start)
            DateTime endDate = startDate.AddDays(7); // exclusive end

            // Lấy dữ liệu 7 ngày gần nhất
            var visits = _context.VisitLogs
                .Where(v => v.VisitTime >= startDate && v.VisitTime < endDate)
                .ToList();

            var visitsByDay = visits
                .GroupBy(v => v.VisitTime.Date)
                .Select(g => new { Date = g.Key, Count = g.Count() })
                .ToDictionary(x => x.Date, x => x.Count);

            // Tạo danh sách đầy đủ 7 ngày (mặc định 0 nếu không có)
            var last7Days = Enumerable.Range(0, 7)
                .Select(i => startDate.AddDays(i))
                .Select(d => new
                {
                    Date = d,
                    Count = visitsByDay.ContainsKey(d) ? visitsByDay[d] : 0
                })
                .ToList();

            // Top 5 trang (gom nhóm bằng NormalizeUrl)
            var topPages = _context.VisitLogs
                .Select(v => v.PageUrl ?? string.Empty)
                .AsEnumerable() // chuyển sang memory để xử lý NormalizeUrl
                .Select(p => NormalizeUrl(p))
                .GroupBy(p => p)
                .Select(g => new { Page = g.Key, Count = g.Count() })
                .OrderByDescending(g => g.Count)
                .Take(5)
                .ToList();

            // Map tên hiển thị
            var mappedTopPages = topPages.Select(p => new
            {
                Name = pageNames.ContainsKey(p.Page) ? pageNames[p.Page] : p.Page,
                Count = p.Count
            }).ToList();

            ViewBag.TopPages = mappedTopPages;

            ViewBag.Labels = JsonSerializer.Serialize(last7Days.Select(v => v.Date.ToString("dd/MM")));
            ViewBag.Counts = JsonSerializer.Serialize(last7Days.Select(v => v.Count));

            return View();
        }
    }
}
