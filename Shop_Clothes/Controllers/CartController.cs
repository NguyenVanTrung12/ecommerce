using Microsoft.AspNetCore.Mvc;
using Project_Shop.Helpers;
using Shop_Clothes.Models;

namespace Shop_Clothes.Controllers
{
    public class CartController : Controller
    {
        private readonly Shop_clothesContext _context;

        public CartController(Shop_clothesContext context)
        {
            _context = context;
        }

        [Route("cart.html")]
        public IActionResult Cart()
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart") ?? new List<CartItem>();
            return View(cart);
        }

        [Route("cart/add/{id:int}")]
        public IActionResult Add(int id, int quantity = 1)
        {
            var product = _context.Products.Find(id);
            if (product == null)
                return NotFound();

            // ✅ Nếu có Sale > 0 thì dùng Sale (giá khuyến mãi), ngược lại dùng Price
            double finalPrice = (product.Sale.HasValue && product.Sale.Value > 0)
                                ? product.Sale.Value
                                : (product.Price ?? 0);

            // ✅ Lấy giỏ hàng từ session
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart") ?? new List<CartItem>();

            var item = cart.FirstOrDefault(c => c.ProductId == id);
            if (item != null)
            {
                item.Quantity += quantity;
            }
            else
            {
                cart.Add(new CartItem
                {
                    ProductId = product.Id,
                    ProductName = product.Name ?? "",
                    Image = product.Image ?? "",
                    Price = finalPrice,
                    Quantity = quantity
                });
            }

            // ✅ Lưu giỏ hàng vào session
            HttpContext.Session.SetObjectAsJson("Cart", cart);

            return RedirectToAction("Cart");
        }
        // ✅ Xóa sản phẩm khỏi giỏ
        [Route("cart/remove/{id:int}")]
        public IActionResult Remove(int id)
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart") ?? new List<CartItem>();

            var item = cart.FirstOrDefault(c => c.ProductId == id);
            if (item != null)
            {
                cart.Remove(item);
                HttpContext.Session.SetObjectAsJson("Cart", cart);
            }

            return RedirectToAction("Cart");
        }

        // ✅ Cập nhật số lượng sản phẩm
        [HttpPost]
        [Route("cart/update")]
        public IActionResult Update(int id, int quantity)
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart") ?? new List<CartItem>();

            var item = cart.FirstOrDefault(c => c.ProductId == id);
            if (item != null)
            {
                if (quantity > 0)
                {
                    item.Quantity = quantity;
                }
                else
                {
                    // nếu số lượng <= 0 thì xóa luôn
                    cart.Remove(item);
                }

                HttpContext.Session.SetObjectAsJson("Cart", cart);
            }

            return RedirectToAction("Cart");
        }

        [Route("cart/checkout")]
        public IActionResult Checkout()
        {
            // Chuyển sang OrderController.Checkout
            return RedirectToAction("Checkout", "Order");
        }

        // ✅ Đặt hàng
        [HttpPost]
        [Route("cart/placeorder")]
        public IActionResult PlaceOrder(string fullname, string address, string phone, string email, int paymentMethod)
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart");
            if (cart == null || !cart.Any())
                return RedirectToAction("Cart");

            var customerIdStr = HttpContext.Session.GetString("CustomerId");
            if (string.IsNullOrEmpty(customerIdStr))
            {
                TempData["ErrorMessage"] = "Bạn cần đăng nhập để đặt hàng.";
                return RedirectToAction("Login", "Customer");
            }
            int customerId = int.Parse(customerIdStr);

            var order = new Order
            {
                CustomerId = customerId,
                Name = fullname,
                Address = address,
                Phone = phone,
                Mail = email,
                Date = DateTime.Now,
                Status = 0,
                PaymentMethod = paymentMethod,
                PaymentStatus = 0,
                TotalPrice = cart.Sum(x => x.Price * x.Quantity)
            };

            _context.Orders.Add(order);
            _context.SaveChanges();

            foreach (var item in cart)
            {
                _context.OrderDetails.Add(new OrderDetail
                {
                    OrderId = order.Id,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    Price = item.Price
                });
            }
            _context.SaveChanges();

            if (paymentMethod == 2) // VNPay
            {
                // 👉 Đi thẳng sang PaymentController
                return RedirectToAction("CreatePayment", "Payment", new { orderId = order.Id });
            }

            // Nếu COD thì xóa giỏ hàng
            HttpContext.Session.Remove("Cart");
            return RedirectToAction("Success", "Order", new { id = order.Id });
        }








        [Route("cart/success")]
        public IActionResult Success()
        {
            return View();
        }

    }
}
