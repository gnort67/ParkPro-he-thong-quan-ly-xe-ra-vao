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
[Route("khu-vuc")]
public class ZonesController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly CsvService _csvService;

    public ZonesController(ApplicationDbContext context, CsvService csvService)
    {
        _context = context;
        _csvService = csvService;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index(ListQuery query)
    {
        var q = _context.ParkingZones.AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var s = query.Search.Trim().ToLower();
            q = q.Where(z => z.Name.ToLower().Contains(s) || z.Code.ToLower().Contains(s));
        }

        q = (query.SortBy, query.SortDir) switch
        {
            ("name", "desc") => q.OrderByDescending(z => z.Name),
            ("name", _) => q.OrderBy(z => z.Name),
            ("capacity", "desc") => q.OrderByDescending(z => z.Capacity),
            ("capacity", _) => q.OrderBy(z => z.Capacity),
            _ => q.OrderBy(z => z.Code)
        };

        var vm = new ZoneListVm
        {
            Query = query,
            Result = await q.ToPagedResultAsync(query.Page, query.PageSize)
        };

        foreach (var z in vm.Result.Items)
        {
            vm.CurrentCounts[z.Id] = await _context.ParkingSessions.CountAsync(s => s.ZoneId == z.Id && s.Status == ParkingSessionStatus.InParking);
        }

        return View(vm);
    }

    [HttpGet("them-moi")]
    [Authorize(Policy = "ManagerUp")]
    public IActionResult Create() => View(new ParkingZone());

    [HttpPost("them-moi")]
    [Authorize(Policy = "ManagerUp")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ParkingZone model)
    {
        if (!ModelState.IsValid) return View(model);
        _context.ParkingZones.Add(model);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Thêm khu vực thành công.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet("sua/{id:int}")]
    [Authorize(Policy = "ManagerUp")]
    public async Task<IActionResult> Edit(int id)
    {
        var item = await _context.ParkingZones.FindAsync(id);
        if (item == null) return NotFound();
        return View(item);
    }

    [HttpPost("sua/{id:int}")]
    [Authorize(Policy = "ManagerUp")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ParkingZone model)
    {
        if (id != model.Id) return NotFound();
        if (!ModelState.IsValid) return View(model);

        _context.Update(model);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Cập nhật khu vực thành công.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("xoa/{id:int}")]
    [Authorize(Policy = "AdminOnly")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _context.ParkingZones.FindAsync(id);
        if (item == null) return NotFound();

        var inUse = await _context.ParkingSessions.AnyAsync(s => s.ZoneId == id);
        if (inUse)
        {
            TempData["Error"] = "Không thể xóa khu vực đã có lịch sử gửi xe.";
            return RedirectToAction(nameof(Index));
        }

        _context.ParkingZones.Remove(item);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Đã xóa khu vực.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet("xuat-csv")]
    public async Task<IActionResult> ExportCsv()
    {
        var data = await _context.ParkingZones.Select(z => new ZoneCsvDto
        {
            Code = z.Code,
            Name = z.Name,
            Location = z.Location,
            Capacity = z.Capacity,
            IsActive = z.IsActive
        }).ToListAsync();

        var bytes = _csvService.Export(data);
        return File(bytes, "text/csv", $"khu-vuc-{DateTime.Now:yyyyMMddHHmm}.csv");
    }
}
