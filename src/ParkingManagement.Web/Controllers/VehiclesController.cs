using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ParkingManagement.Web.Data;
using ParkingManagement.Web.Models;
using ParkingManagement.Web.Models.Dto;
using ParkingManagement.Web.Models.ViewModels;
using ParkingManagement.Web.Services;

namespace ParkingManagement.Web.Controllers;

[Authorize(Policy = "StaffUp")]
[Route("phuong-tien")]
public class VehiclesController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly CsvService _csvService;

    public VehiclesController(ApplicationDbContext context, CsvService csvService)
    {
        _context = context;
        _csvService = csvService;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index(ListQuery query, int? vehicleTypeId)
    {
        var q = _context.Vehicles.Include(v => v.VehicleType).Include(v => v.Customer).AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var s = query.Search.Trim().ToLower();
            q = q.Where(v => v.LicensePlate.ToLower().Contains(s) || (v.Brand ?? "").ToLower().Contains(s)
                || (v.Customer != null && v.Customer.FullName.ToLower().Contains(s)));
        }

        if (vehicleTypeId.HasValue)
        {
            q = q.Where(v => v.VehicleTypeId == vehicleTypeId);
        }

        q = (query.SortBy, query.SortDir) switch
        {
            ("plate", "desc") => q.OrderByDescending(v => v.LicensePlate),
            ("plate", _) => q.OrderBy(v => v.LicensePlate),
            ("date", "desc") => q.OrderByDescending(v => v.CreatedAt),
            ("date", _) => q.OrderBy(v => v.CreatedAt),
            _ => q.OrderByDescending(v => v.Id)
        };

        var vm = new VehicleListVm
        {
            Query = query,
            VehicleTypeId = vehicleTypeId,
            VehicleTypes = await _context.VehicleTypes.OrderBy(t => t.Name).ToListAsync(),
            Result = await q.ToPagedResultAsync(query.Page, query.PageSize)
        };
        return View(vm);
    }

    [HttpGet("chi-tiet/{id:int}")]
    public async Task<IActionResult> Details(int id)
    {
        var vehicle = await _context.Vehicles
            .Include(v => v.VehicleType)
            .Include(v => v.Customer)
            .Include(v => v.ParkingSessions).ThenInclude(s => s.Zone)
            .FirstOrDefaultAsync(v => v.Id == id);
        if (vehicle == null) return NotFound();
        return View(vehicle);
    }

    private async Task PopulateDropdowns()
    {
        ViewBag.VehicleTypes = await _context.VehicleTypes.Where(t => t.IsActive).OrderBy(t => t.Name).ToListAsync();
        ViewBag.Customers = await _context.Customers.Where(c => c.IsActive).OrderBy(c => c.FullName).ToListAsync();
    }

    [HttpGet("them-moi")]
    public async Task<IActionResult> Create()
    {
        await PopulateDropdowns();
        return View(new Vehicle());
    }

    [HttpPost("them-moi")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Vehicle model)
    {
        ModelState.Remove(nameof(Vehicle.VehicleType));
        ModelState.Remove(nameof(Vehicle.Customer));
        if (!ModelState.IsValid)
        {
            await PopulateDropdowns();
            return View(model);
        }

        var plateExists = await _context.Vehicles.AnyAsync(v => v.LicensePlate == model.LicensePlate);
        if (plateExists)
        {
            ModelState.AddModelError(nameof(Vehicle.LicensePlate), "Biển số xe đã tồn tại trong hệ thống.");
            await PopulateDropdowns();
            return View(model);
        }

        _context.Vehicles.Add(model);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Thêm phương tiện thành công.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet("sua/{id:int}")]
    public async Task<IActionResult> Edit(int id)
    {
        var item = await _context.Vehicles.FindAsync(id);
        if (item == null) return NotFound();
        await PopulateDropdowns();
        return View(item);
    }

    [HttpPost("sua/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Vehicle model)
    {
        if (id != model.Id) return NotFound();
        ModelState.Remove(nameof(Vehicle.VehicleType));
        ModelState.Remove(nameof(Vehicle.Customer));
        if (!ModelState.IsValid)
        {
            await PopulateDropdowns();
            return View(model);
        }

        _context.Update(model);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Cập nhật phương tiện thành công.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("xoa/{id:int}")]
    [Authorize(Policy = "ManagerUp")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _context.Vehicles.FindAsync(id);
        if (item == null) return NotFound();

        var inUse = await _context.ParkingSessions.AnyAsync(s => s.VehicleId == id);
        if (inUse)
        {
            TempData["Error"] = "Không thể xóa xe đã có lịch sử gửi xe.";
            return RedirectToAction(nameof(Index));
        }

        _context.Vehicles.Remove(item);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Đã xóa phương tiện.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet("xuat-csv")]
    public async Task<IActionResult> ExportCsv()
    {
        var data = await _context.Vehicles.Include(v => v.VehicleType).Include(v => v.Customer)
            .Select(v => new VehicleCsvDto
            {
                LicensePlate = v.LicensePlate,
                VehicleType = v.VehicleType!.Name,
                Brand = v.Brand,
                Color = v.Color,
                CustomerPhone = v.Customer != null ? v.Customer.Phone : null,
                Note = v.Note
            }).ToListAsync();

        var bytes = _csvService.Export(data);
        return File(bytes, "text/csv", $"phuong-tien-{DateTime.Now:yyyyMMddHHmm}.csv");
    }

    [HttpGet("mau-import-csv")]
    public IActionResult DownloadTemplate()
    {
        var sample = new List<VehicleCsvDto>
        {
            new() { LicensePlate = "51A-000.00", VehicleType = "Ô tô 4 chỗ", Brand = "Toyota", Color = "Trắng", CustomerPhone = "0900000000", Note = "" }
        };
        var bytes = _csvService.Export(sample);
        return File(bytes, "text/csv", "mau-import-phuong-tien.csv");
    }

    [HttpPost("nhap-csv")]
    [Authorize(Policy = "ManagerUp")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ImportCsv(IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            TempData["Error"] = "Vui lòng chọn tệp CSV hợp lệ.";
            return RedirectToAction(nameof(Index));
        }

        try
        {
            using var stream = file.OpenReadStream();
            var records = _csvService.Import<VehicleCsvDto>(stream);
            var vehicleTypes = await _context.VehicleTypes.ToListAsync();
            var customers = await _context.Customers.ToListAsync();
            int added = 0, skipped = 0;

            foreach (var r in records)
            {
                if (string.IsNullOrWhiteSpace(r.LicensePlate))
                {
                    skipped++;
                    continue;
                }

                var exists = await _context.Vehicles.AnyAsync(v => v.LicensePlate == r.LicensePlate);
                if (exists) { skipped++; continue; }

                var type = vehicleTypes.FirstOrDefault(t => t.Name.Equals(r.VehicleType, StringComparison.OrdinalIgnoreCase))
                    ?? vehicleTypes.First();
                var customer = customers.FirstOrDefault(c => c.Phone == r.CustomerPhone);

                _context.Vehicles.Add(new Vehicle
                {
                    LicensePlate = r.LicensePlate,
                    VehicleTypeId = type.Id,
                    Brand = r.Brand,
                    Color = r.Color,
                    CustomerId = customer?.Id,
                    Note = r.Note,
                    CreatedAt = DateTime.Now
                });
                added++;
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = $"Đã nhập {added} phương tiện mới. Bỏ qua {skipped} dòng trùng/thiếu dữ liệu.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = $"Lỗi khi đọc tệp CSV: {ex.Message}";
        }

        return RedirectToAction(nameof(Index));
    }
}
