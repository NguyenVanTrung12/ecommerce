using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shop_Clothes.Models;

namespace Shop_Clothes.Controllers
{
    public class OrderDetailController : Controller
    {
        private readonly Shop_clothesContext _context;

        public OrderDetailController(Shop_clothesContext context)
        {
            _context = context;
        }

        // GET: OrderDetail/Delete/5
        public IActionResult Delete(int id)
        {
            var detail = _context.OrderDetails
                                 .Include(d => d.Product)
                                 .Include(d => d.Order)
                                 .FirstOrDefault(d => d.Id == id);

            if (detail == null)
            {
                return NotFound();
            }

            return View(detail);
        }

        // POST: OrderDetail/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var detail = _context.OrderDetails.FirstOrDefault(d => d.Id == id);
            if (detail == null)
            {
                TempData["ErrorMessage"] = "❌ Không tìm thấy chi tiết đơn hàng.";
                return RedirectToAction("Index", "Order");
            }

            int orderId = detail.OrderId ?? 0;

            try
            {
                _context.OrderDetails.Remove(detail);
                int result = _context.SaveChanges();

                if (result > 0)
                    TempData["SuccessMessage"] = "✅ Đã xóa sản phẩm trong đơn hàng.";
                else
                    TempData["ErrorMessage"] = "❌ Không có dữ liệu nào bị xóa.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "❌ Lỗi khi xóa: " + ex.Message;
            }

            return RedirectToAction("Delete", "Order", new { id = orderId });
        }


    }
}
