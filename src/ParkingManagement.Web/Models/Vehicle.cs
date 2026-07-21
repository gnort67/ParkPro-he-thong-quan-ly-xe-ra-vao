using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ParkingManagement.Web.Models;

public class Vehicle
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập biển số xe")]
    [StringLength(20)]
    [Display(Name = "Biển số xe")]
    public string LicensePlate { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng chọn loại xe")]
    [Display(Name = "Loại xe")]
    public int VehicleTypeId { get; set; }
    public VehicleType? VehicleType { get; set; }

    [StringLength(100)]
    [Display(Name = "Hãng xe")]
    public string? Brand { get; set; }

    [StringLength(50)]
    [Display(Name = "Màu sắc")]
    public string? Color { get; set; }

    [Display(Name = "Chủ xe")]
    public int? CustomerId { get; set; }
    public Customer? Customer { get; set; }

    [StringLength(300)]
    [Display(Name = "Ghi chú")]
    public string? Note { get; set; }

    [Display(Name = "Ngày tạo")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public ICollection<ParkingSession> ParkingSessions { get; set; } = new List<ParkingSession>();

    [NotMapped]
    public string DisplayName => $"{LicensePlate} - {Brand}".TrimEnd('-', ' ');
}
