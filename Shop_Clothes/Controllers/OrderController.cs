using System.Globalization;
using System.Net; // WebUtility
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Project_Shop.Helpers;
using Shop_Clothes.Helpers;
using Shop_Clothes.Models;
using X.PagedList.Extensions;

namespace Shop_Clothes.Controllers
{
    public class OrderController : Controller
    {
        private readonly Shop_clothesContext _context;
        private readonly VnpayConfig _vnp;

        public OrderController(Shop_clothesContext context, IOptions<VnpayConfig> vnp)
        {
            _context = context;
            _vnp = vnp.Value;
        }

        // =================== DANH SÁCH ĐƠN HÀNG ===================
        public IActionResult Index(int? page)
        {
            var pageSize = 10;
            var pageNumber = page ?? 1;
            var orders = _context.Orders.OrderByDescending(o => o.Date).ToPagedList(pageNumber, pageSize);
            return View(orders);
        }

        // =================== CHI TIẾT ===================
        public IActionResult Details(int id)
        {
            var order = _context.Orders
                .Include(o => o.OrderDetails).ThenInclude(d => d.Product)
                .FirstOrDefault(o => o.Id == id);
            if (order == null) return NotFound();
            return View(order);
        }

        // =================== CHECKOUT (GET) ===================
        [HttpGet]
        public IActionResult Checkout()
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart") ?? new();
            return View(new CheckoutViewModel { CartItems = cart });
        }

        // =================== CHECKOUT (POST) -> Redirect sang VNPAY ===================
        [HttpPost]
        public IActionResult Checkout(CheckoutViewModel model)
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart") ?? new();
            if (!cart.Any())
            {
                TempData["ErrorMessage"] = "❌ Giỏ hàng trống!";
                return RedirectToAction("Index", "Cart");
            }

            // Tổng tiền VND (làm tròn và cast an toàn)
            var totalVnd = Convert.ToInt64(Math.Round(cart.Sum(x => x.Price * x.Quantity), 0,
                MidpointRounding.AwayFromZero));

            // Tạo order nháp
            var order = new Order
            {
                Name = model.FullName,
                Mail = model.Email,
                Phone = model.Phone,
                Address = model.Address,
                Date = DateTime.Now,
                Status = 0,
                PaymentMethod = 2,
                PaymentStatus = 0,
                TotalPrice = totalVnd
            };
            _context.Orders.Add(order);
            _context.SaveChanges();

            // Tạo request sang VNPAY
            var tz = TimeZoneInfo.FindSystemTimeZoneById(
                OperatingSystem.IsWindows() ? "SE Asia Standard Time" : "Asia/Ho_Chi_Minh");
            var now = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, tz);

            var req = new Dictionary<string, string?>
            {
                ["vnp_Version"] = "2.1.0",
                ["vnp_Command"] = "pay",
                ["vnp_TmnCode"] = _vnp.TmnCode,
                ["vnp_Amount"] = VnPayHelper.AmountToVnp(totalVnd),
                ["vnp_CreateDate"] = now.ToString("yyyyMMddHHmmss"),
                ["vnp_CurrCode"] = "VND",
                ["vnp_IpAddr"] = HttpContext.Connection.RemoteIpAddress?.ToString(),
                ["vnp_Locale"] = "vn",
                ["vnp_OrderInfo"] = $"Thanh toan don hang {order.Id}",
                ["vnp_OrderType"] = "other",
                ["vnp_ReturnUrl"] = _vnp.ReturnUrl,
                ["vnp_TxnRef"] = order.Id.ToString(CultureInfo.InvariantCulture),
                // Optional:
                // ["vnp_ExpireDate"] = now.AddMinutes(15).ToString("yyyyMMddHHmmss"),
                // ["vnp_BankCode"]   = "NCB",
            };

            var payUrl = VnPayHelper.BuildPaymentUrl(_vnp.Url, _vnp.HashSecret, req);

            // Preview chuỗi ký & URL nếu thêm ?preview=1 (giúp debug request)
            if (Request.Query.TryGetValue("preview", out var pv) && pv == "1")
            {
                var q = payUrl[(payUrl.IndexOf('?') + 1)..];
                return Content($@"
<h3>Preview URL gửi sang VNPAY</h3>
<p><a href=""{payUrl}"">{WebUtility.HtmlEncode(payUrl)}</a></p>
<p><b>Query (đã ký):</b></p>
<pre style=""white-space:pre-wrap;word-break:break-all;border:1px solid #ddd;padding:8px"">{WebUtility.HtmlEncode(q)}</pre>", "text/html; charset=utf-8");
            }

            return Redirect(payUrl);
        }

        // =================== RETURN URL từ VNPAY ===================
        [HttpGet]
        public IActionResult PaymentReturn()
        {
            var ok = VnPayHelper.ValidateFromRequest(Request, _vnp.HashSecret,
                out var signDataRfc, out var calcRfc, out var provided);

            if (!ok)
            {
                // Tính thêm bản form-encode để so sánh khi cần
                var (signForm, hashForm) = BuildDebugFormEncode(Request, _vnp.HashSecret);
                var html = $@"
<h3>❌ Sai chữ ký VNPAY (Return)</h3>
<p><b>Provided</b>: {provided}</p>

<h4>① RFC3986</h4>
<p><b>Calc (SHA512)</b>: {calcRfc}</p>
<pre style=""white-space:pre-wrap;word-break:break-all;border:1px solid #ddd;padding:8px"">{WebUtility.HtmlEncode(signDataRfc)}</pre>

<h4>② FORM-ENCODE (space = +)</h4>
<p><b>Calc (SHA512)</b>: {hashForm}</p>
<pre style=""white-space:pre-wrap;word-break:break-all;border:1px solid #ddd;padding:8px"">{WebUtility.HtmlEncode(signForm)}</pre>";
                return Content(html, "text/html; charset=utf-8");
            }

            var rspCode = Request.Query["vnp_ResponseCode"].ToString();
            var txnRef = Request.Query["vnp_TxnRef"].ToString();
            var amount = Request.Query["vnp_Amount"].ToString();

            if (!int.TryParse(txnRef, out var orderId)) return Content("Mã đơn không hợp lệ.");

            var order = _context.Orders.Include(o => o.OrderDetails).FirstOrDefault(o => o.Id == orderId);
            if (order == null) return NotFound();

            if (rspCode == "00")
            {
                // (khuyến nghị) so khớp tiền: amount == order.TotalPrice * 100
                order.PaymentStatus = 1;
                _context.SaveChanges();

                // (tuỳ flow) dọn session giỏ
                HttpContext.Session.Remove("Cart");
                return View("Success", order);
            }

            order.PaymentStatus = -1;
            _context.SaveChanges();
            return View("Fail", order);
        }
        public IActionResult Edit(int id) { var order = _context.Orders.Find(id); if (order == null) return NotFound(); return View(order); }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Order order)
        {
            var dbOrder = _context.Orders.Find(order.Id);
            if (dbOrder != null)
            {
                dbOrder.Status = order.Status;   // chỉ update trạng thái
                                                 // Không đụng vào PaymentStatus nữa
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
        // Trang kết quả thành công
        [HttpGet("Order/Success/{id:int}")]
        public IActionResult Success(int id)
        {
            var customerIdStr = HttpContext.Session.GetString("CustomerId");
            if (string.IsNullOrEmpty(customerIdStr))
                return RedirectToAction("Login", "Customer");

            int customerId = int.Parse(customerIdStr);
            var order = _context.Orders
                .Include(o => o.OrderDetails)
                .ThenInclude(d => d.Product)
                .FirstOrDefault(o => o.Id == id);

            if (order == null) return NotFound($"Không tìm thấy đơn #{id}");
            return View(order); // Views/Order/Success.cshtml
        }
        // URL: /Order/MyOrders
        [HttpGet("Order/MyOrders")]
        public IActionResult MyOrders()
        {
            var customerIdStr = HttpContext.Session.GetString("CustomerId");
            if (string.IsNullOrEmpty(customerIdStr))
                return RedirectToAction("Login", "Customer");

            int customerId = int.Parse(customerIdStr);

            // Lấy đơn của chính khách, mới nhất trước
            var orders = _context.Orders
                .Where(o => o.CustomerId == customerId)
                .OrderByDescending(o => o.Date)
                .Select(o => new
                {
                    o.Id,
                    o.Date,
                    o.TotalPrice,
                    o.Status,
                    o.PaymentMethod,
                    o.PaymentStatus
                })
                .ToList();

            // Có thể truyền model động/DTO — ở đây dùng ViewBag cho gọn
            ViewBag.MyOrders = orders;
            return View(); // -> Views/Order/MyOrders.cshtml
        }

        [HttpGet("Order/Receipt/{id:int}")]
        public IActionResult Receipt(int id)
        {
            // 1) Bắt buộc đăng nhập khách hàng
            var customerIdStr = HttpContext.Session.GetString("CustomerId");
            if (string.IsNullOrEmpty(customerIdStr))
            {
                TempData["ErrorMessage"] = "Vui lòng đăng nhập để xem đơn hàng.";
                return RedirectToAction("Login", "Customer");
            }
            var customerId = int.Parse(customerIdStr);

            // 2) Chỉ cho xem đơn của chính mình
            var order = _context.Orders
                .Include(o => o.OrderDetails)
                    .ThenInclude(d => d.Product)
                .FirstOrDefault(o => o.Id == id && o.CustomerId == customerId);

            if (order == null)
            {
                // Không tiết lộ thông tin đơn của người khác
                return NotFound("Không tìm thấy đơn hàng.");
            }

            return View(order); // -> Views/Order/Receipt.cshtml
        }
        // Trang kết quả thất bại / huỷ
        [HttpGet("Order/Fail/{id:int}")]
        public IActionResult Fail(int id)
        {
            var order = _context.Orders
                .Include(o => o.OrderDetails)
                .ThenInclude(d => d.Product)
                .FirstOrDefault(o => o.Id == id);

            if (order == null) return NotFound($"Không tìm thấy đơn #{id}");
            return View(order); // Views/Order/Fail.cshtml
        }
        public IActionResult Delete(int id)
        {
            var order = _context.Orders
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.Product) // 👉 thêm Include Product
                .FirstOrDefault(o => o.Id == id);

            if (order == null)
                return NotFound();

            return View(order);
        }
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var order = _context.Orders
                .Include(o => o.OrderDetails)
                .FirstOrDefault(o => o.Id == id);

            if (order == null)
                return NotFound();

            // Nếu còn chi tiết thì chặn xoá
            if (order.OrderDetails.Any())
            {
                TempData["ErrorMessage"] = "❌ Không thể xóa đơn hàng vì vẫn còn chi tiết sản phẩm.";
                return RedirectToAction(nameof(Delete), new { id });
            }

            _context.Orders.Remove(order);
            _context.SaveChanges();

            TempData["SuccessMessage"] = "✅ Đã xóa đơn hàng thành công.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteDetail(int id, int orderId)
        {
            var detail = _context.OrderDetails
                .FirstOrDefault(d => d.Id == id && d.OrderId == orderId);

            if (detail == null)
            {
                TempData["ErrorMessage"] = "❌ Không tìm thấy chi tiết đơn hàng.";
                return RedirectToAction("Delete", "Order", new { id = orderId });
            }

            try
            {
                _context.OrderDetails.Remove(detail);
                var result = _context.SaveChanges();

                if (result > 0)
                    TempData["SuccessMessage"] = "✅ Đã xóa chi tiết sản phẩm thành công.";
                else
                    TempData["ErrorMessage"] = "❌ Không có gì bị xóa.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"❌ Lỗi khi xóa chi tiết: {ex.Message}";
            }

            return RedirectToAction("Delete", "Order", new { id = orderId });
        }


        // ======= Helper debug form-encode cho return =======
        private static (string signData, string calcHash) BuildDebugFormEncode(HttpRequest request, string hashSecret)
        {
            var kvs = request.Query
                .Where(kv => kv.Key.StartsWith("vnp_", StringComparison.Ordinal))
                .Where(kv => !kv.Key.Equals("vnp_SecureHash", StringComparison.OrdinalIgnoreCase) &&
                             !kv.Key.Equals("vnp_SecureHashType", StringComparison.OrdinalIgnoreCase))
                .Where(kv => !string.IsNullOrEmpty(kv.Value))
                .ToDictionary(kv => kv.Key, kv => kv.Value.ToString());

            static string EncodeForm(string v) =>
                string.IsNullOrEmpty(v) ? "" : WebUtility.UrlEncode(v).Replace("%20", "+");

            var sign = string.Join("&", kvs.OrderBy(k => k.Key, StringComparer.Ordinal)
                                           .Select(kv => $"{kv.Key}={EncodeForm(kv.Value)}"));

            using var h = new System.Security.Cryptography.HMACSHA512(System.Text.Encoding.UTF8.GetBytes(hashSecret.Trim()));
            var bytes = h.ComputeHash(System.Text.Encoding.UTF8.GetBytes(sign));
            var calc = string.Concat(bytes.Select(b => b.ToString("x2"))).ToUpperInvariant();
            return (sign, calc);
        }
    }
}
