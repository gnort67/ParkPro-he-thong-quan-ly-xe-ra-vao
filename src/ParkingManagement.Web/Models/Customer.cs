using System.ComponentModel.DataAnnotations;

namespace ParkingManagement.Web.Models;

public enum CustomerType
{
    [Display(Name = "Vãng lai")]
    Walkin = 0,
    [Display(Name = "Thành viên")]
    Member = 1,
    [Display(Name = "Vé tháng")]
    Monthly = 2
}

public class Customer
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập họ tên")]
    [StringLength(150)]
    [Display(Name = "Họ và tên")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
    [StringLength(20)]
    [Display(Name = "Số điện thoại")]
    public string Phone { get; set; } = string.Empty;

    [StringLength(150)]
    [EmailAddress(ErrorMessage = "Email không hợp lệ")]
    [Display(Name = "Email")]
    public string? Email { get; set; }

    [StringLength(250)]
    [Display(Name = "Địa chỉ")]
    public string? Address { get; set; }

    [Display(Name = "Loại khách hàng")]
    public CustomerType CustomerType { get; set; } = CustomerType.Walkin;

    [StringLength(30)]
    [Display(Name = "Mã thẻ")]
    public string? CardNumber { get; set; }

    [Display(Name = "Ngày đăng ký")]
    public DateTime RegisteredDate { get; set; } = DateTime.Now;

    [Display(Name = "Đang hoạt động")]
    public bool IsActive { get; set; } = true;

    [StringLength(300)]
    [Display(Name = "Ghi chú")]
    public string? Note { get; set; }

    public ICollection<Vehicle> Vehicles { get; set; } = new List<Vehicle>();
}
