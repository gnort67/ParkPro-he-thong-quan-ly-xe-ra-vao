using System.ComponentModel.DataAnnotations;

namespace ParkingManagement.Web.Models;

public class VehicleType
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tên loại xe")]
    [StringLength(100)]
    [Display(Name = "Tên loại xe")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Giá theo giờ (VNĐ)")]
    [Range(0, 100000000)]
    public decimal HourlyRate { get; set; }

    [Display(Name = "Giá theo ngày (VNĐ)")]
    [Range(0, 100000000)]
    public decimal DailyRate { get; set; }

    [Display(Name = "Giá theo tháng (VNĐ)")]
    [Range(0, 500000000)]
    public decimal MonthlyRate { get; set; }

    [Display(Name = "Biểu tượng")]
    [StringLength(50)]
    public string IconKey { get; set; } = "car";

    [Display(Name = "Mô tả")]
    [StringLength(300)]
    public string? Description { get; set; }

    [Display(Name = "Đang áp dụng")]
    public bool IsActive { get; set; } = true;

    public ICollection<Vehicle> Vehicles { get; set; } = new List<Vehicle>();
}
