using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ParkingManagement.Web.Models;

public enum ParkingSessionStatus
{
    [Display(Name = "Đang gửi xe")]
    InParking = 0,
    [Display(Name = "Đã ra khỏi bãi")]
    Completed = 1,
    [Display(Name = "Đã huỷ")]
    Cancelled = 2
}

public class ParkingSession
{
    public int Id { get; set; }

    [Required]
    [StringLength(30)]
    [Display(Name = "Mã vé")]
    public string TicketCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng chọn xe")]
    [Display(Name = "Xe")]
    public int VehicleId { get; set; }
    public Vehicle? Vehicle { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn khu vực")]
    [Display(Name = "Khu vực đỗ")]
    public int ZoneId { get; set; }
    public ParkingZone? Zone { get; set; }

    [Display(Name = "Thời gian vào")]
    public DateTime EntryTime { get; set; } = DateTime.Now;

    [Display(Name = "Thời gian ra")]
    public DateTime? ExitTime { get; set; }

    [Display(Name = "Trạng thái")]
    public ParkingSessionStatus Status { get; set; } = ParkingSessionStatus.InParking;

    [StringLength(150)]
    [Display(Name = "Nhân viên trực vào")]
    public string? EntryStaffName { get; set; }

    [StringLength(150)]
    [Display(Name = "Nhân viên trực ra")]
    public string? ExitStaffName { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    [Display(Name = "Phí gửi xe (VNĐ)")]
    public decimal Fee { get; set; }

    [StringLength(300)]
    [Display(Name = "Ghi chú")]
    public string? Note { get; set; }

    public Invoice? Invoice { get; set; }

    [NotMapped]
    public TimeSpan Duration => (ExitTime ?? DateTime.Now) - EntryTime;
}
