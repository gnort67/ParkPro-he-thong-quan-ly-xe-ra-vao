using System.ComponentModel.DataAnnotations;

namespace ParkingManagement.Web.Models;

public class ParkingZone
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập mã khu vực")]
    [StringLength(20)]
    [Display(Name = "Mã khu vực")]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập tên khu vực")]
    [StringLength(150)]
    [Display(Name = "Tên khu vực")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Vị trí / Tầng")]
    [StringLength(150)]
    public string? Location { get; set; }

    [Display(Name = "Sức chứa (số xe)")]
    [Range(1, 100000)]
    public int Capacity { get; set; }

    [Display(Name = "Đang hoạt động")]
    public bool IsActive { get; set; } = true;

    [Display(Name = "Ghi chú")]
    [StringLength(300)]
    public string? Note { get; set; }

    public ICollection<ParkingSession> ParkingSessions { get; set; } = new List<ParkingSession>();
}
