using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Shop_Clothes.Helpers;
using Shop_Clothes.Models;

namespace Shop_Clothes.Controllers
{
    public class PaymentController : Controller
    {
        private readonly VnpayConfig _cfg;
        private readonly Shop_clothesContext _db;

        public PaymentController(IOptions<VnpayConfig> cfg, Shop_clothesContext db)
        {
            _cfg = cfg.Value;
            _db = db;
        }

        [HttpGet]
        public IActionResult CreatePayment(int orderId)
        {
            var order = _db.Orders.Find(orderId);
            if (order == null) return NotFound();

            var totalVnd = Convert.ToInt64(Math.Round(order.TotalPrice ?? 0, 0,
                MidpointRounding.AwayFromZero));

            var tz = TimeZoneInfo.FindSystemTimeZoneById(
                OperatingSystem.IsWindows() ? "SE Asia Standard Time" : "Asia/Ho_Chi_Minh");
            var now = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, tz);

            var req = new Dictionary<string, string?>
            {
                ["vnp_Version"] = "2.1.0",
                ["vnp_Command"] = "pay",
                ["vnp_TmnCode"] = _cfg.TmnCode,
                ["vnp_Amount"] = VnPayHelper.AmountToVnp(totalVnd),
                ["vnp_CreateDate"] = now.ToString("yyyyMMddHHmmss"),
                ["vnp_CurrCode"] = "VND",
                ["vnp_IpAddr"] = HttpContext.Connection.RemoteIpAddress?.MapToIPv4().ToString(),
                ["vnp_Locale"] = "vn",
                ["vnp_OrderInfo"] = $"Thanh toan don hang {order.Id}",
                ["vnp_OrderType"] = "other",
                ["vnp_ReturnUrl"] = _cfg.ReturnUrl,
                ["vnp_TxnRef"] = order.Id.ToString(CultureInfo.InvariantCulture),
                ["vnp_SecureHashType"] = "HMACSHA512"
            };

            var payUrl = VnPayHelper.BuildPaymentUrl(_cfg.Url, _cfg.HashSecret, req);
            // Lưu PaymentMethod + PaymentUrl để đối soát/support
            order.PaymentMethod = 2;
            order.PaymentUrl = payUrl;
            _db.SaveChanges();
            // 👉 Không còn preview, luôn redirect sang VNPAY
            return Redirect(payUrl);
        }

        [HttpGet("Order/PaymentReturn")]
        public IActionResult PaymentReturn()
        {
            var ok = VnPayHelper.ValidateFromRequest(Request, _cfg.HashSecret,
                out var signData, out var calcHash, out var provided);

            if (!ok)
            {
                return Content($@"❌ Sai chữ ký (Return)
Provided: {provided}
Calc(SHA512): {calcHash}

RawData:
{signData}", "text/plain; charset=utf-8");
            }

            // Lấy tham số VNPAY
            var rspCode = Request.Query["vnp_ResponseCode"].ToString();
            var txnRefStr = Request.Query["vnp_TxnRef"].ToString();
            var transNo = Request.Query["vnp_TransactionNo"].ToString(); // Mã GD VNPAY
            var payDateStr = Request.Query["vnp_PayDate"].ToString();        // yyyyMMddHHmmss
            var amountStr = Request.Query["vnp_Amount"].ToString();         // VND x 100
            var rawQuery = Request.QueryString.Value ?? string.Empty;      // lưu PaymentResponse

            if (!int.TryParse(txnRefStr, out var orderId)) return Content("Mã đơn không hợp lệ.");

            var order = _db.Orders.Find(orderId);
            if (order == null) return NotFound();

            // Parse PayDate
            DateTime? payDt = null;
            if (!string.IsNullOrEmpty(payDateStr) && payDateStr.Length == 14 &&
                DateTime.TryParseExact(payDateStr, "yyyyMMddHHmmss",
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None, out var parsed))
            {
                // payDate là giờ VN; có thể set trực tiếp (DB thường lưu Local/UTC tuỳ config)
                payDt = parsed;
            }

            // So khớp số tiền (optional nhưng nên làm)
            long.TryParse(amountStr, out var amountVnp);
            var amountFromVnp = amountVnp / 100.0; // VND
            var amountOk = Math.Round(amountFromVnp, 0) == Math.Round(order.TotalPrice ?? 0, 0);

            // Ghi DB tối thiểu
            order.TransactionId = transNo;
            order.PaymentDate = payDt;
            order.PaymentResponse = rawQuery;

            if (rspCode == "00" && amountOk)
            {
                order.PaymentStatus = 1; // Paid
                                         // (tuỳ) order.Status = 1; // Chuyển “đang xử lý” nếu nghiệp vụ cần
                HttpContext.Session.Remove("Cart");
            }
            else
            {
                order.PaymentStatus = -1; // Failed/Cancelled
            }

            _db.SaveChanges();

            // Chuyển về trang kết quả cho KH
            if (order.PaymentStatus == 1)
                return RedirectToAction("Receipt", "Order", new { id = order.Id }); // trang khách
            else
                return RedirectToAction("Receipt", "Order", new { id = order.Id }); // vẫn đưa về receipt, hiển thị “chưa/không thanh toán”
        }


    }
}
