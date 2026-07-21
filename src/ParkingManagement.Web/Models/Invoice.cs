using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ParkingManagement.Web.Models;

public enum PaymentMethod
{
    [Display(Name = "Tiền mặt")]
    Cash = 0,
    [Display(Name = "Chuyển khoản")]
    BankTransfer = 1,
    [Display(Name = "Thẻ / QR")]
    Card = 2
}

public enum PaymentStatus
{
    [Display(Name = "Chưa thanh toán")]
    Unpaid = 0,
    [Display(Name = "Đã thanh toán")]
    Paid = 1,
    [Display(Name = "Đã huỷ")]
    Cancelled = 2
}

public class Invoice
{
    public int Id { get; set; }

    [Required]
    [StringLength(30)]
    [Display(Name = "Số hóa đơn")]
    public string InvoiceCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng chọn phiên gửi xe")]
    [Display(Name = "Phiên gửi xe")]
    public int ParkingSessionId { get; set; }
    public ParkingSession? ParkingSession { get; set; }

    [Display(Name = "Khách hàng")]
    public int? CustomerId { get; set; }
    public Customer? Customer { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    [Display(Name = "Tiền gửi xe (VNĐ)")]
    public decimal Amount { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    [Display(Name = "Giảm giá (VNĐ)")]
    public decimal Discount { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    [Display(Name = "Tổng thanh toán (VNĐ)")]
    public decimal TotalAmount { get; set; }

    [Display(Name = "Phương thức thanh toán")]
    public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.Cash;

    [Display(Name = "Trạng thái")]
    public PaymentStatus Status { get; set; } = PaymentStatus.Unpaid;

    [Display(Name = "Ngày lập hóa đơn")]
    public DateTime IssuedDate { get; set; } = DateTime.Now;

    [StringLength(150)]
    [Display(Name = "Người lập hóa đơn")]
    public string? IssuedBy { get; set; }

    [StringLength(300)]
    [Display(Name = "Ghi chú")]
    public string? Note { get; set; }
}
