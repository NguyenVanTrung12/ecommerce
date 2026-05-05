using System;
using System.Collections.Generic;

namespace Shop_Clothes.Models
{
    public partial class Order
    {
        public Order()
        {
            OrderDetails = new HashSet<OrderDetail>();
        }

        public int Id { get; set; }
        public string? Name { get; set; }
        public int? CustomerId { get; set; }
        public string? Mail { get; set; }
        public DateTime? Date { get; set; }
        public int? Status { get; set; }
        public double? TotalPrice { get; set; }
        public string? Address { get; set; }
        public string? Phone { get; set; }
        public int PaymentMethod { get; set; } = 0;    // 0=None, 1=BankTransfer, 2=VnPay, 3=Momo...
        public int PaymentStatus { get; set; } = 0;    // 0=Pending, 1=Paid, 2=Failed
        public string? TransactionId { get; set; }     // Mã giao dịch từ cổng thanh toán
        public DateTime? PaymentDate { get; set; }     // Ngày thanh toán thành công
        public string? PaymentUrl { get; set; }
        public string? PaymentResponse { get; set; }
        public virtual Customer? Customer { get; set; }
        public virtual ICollection<OrderDetail> OrderDetails { get; set; }
    }
}
