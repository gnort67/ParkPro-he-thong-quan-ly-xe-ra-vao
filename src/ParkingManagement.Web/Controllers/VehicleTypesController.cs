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
[Route("loai-xe")]
public class VehicleTypesController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly CsvService _csvService;

    public VehicleTypesController(ApplicationDbContext context, CsvService csvService)
    {
        _context = context;
        _csvService = csvService;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index(ListQuery query)
    {
        var q = _context.VehicleTypes.AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var s = query.Search.Trim().ToLower();
            q = q.Where(t => t.Name.ToLower().Contains(s) || (t.Description ?? "").ToLower().Contains(s));
        }

        q = (query.SortBy, query.SortDir) switch
        {
            ("name", "desc") => q.OrderByDescending(t => t.Name),
            ("name", _) => q.OrderBy(t => t.Name),
            ("hourly", "desc") => q.OrderByDescending(t => t.HourlyRate),
            ("hourly", _) => q.OrderBy(t => t.HourlyRate),
            _ => q.OrderBy(t => t.Id)
        };

        var vm = new VehicleTypeListVm
        {
            Query = query,
            Result = await q.ToPagedResultAsync(query.Page, query.PageSize)
        };
        return View(vm);
    }

    [HttpGet("them-moi")]
    [Authorize(Policy = "ManagerUp")]
    public IActionResult Create() => View(new VehicleType());

    [HttpPost("them-moi")]
    [Authorize(Policy = "ManagerUp")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(VehicleType model)
    {
        if (!ModelState.IsValid) return View(model);
        _context.VehicleTypes.Add(model);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Thêm loại xe thành công.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet("sua/{id:int}")]
    [Authorize(Policy = "ManagerUp")]
    public async Task<IActionResult> Edit(int id)
    {
        var item = await _context.VehicleTypes.FindAsync(id);
        if (item == null) return NotFound();
        return View(item);
    }

    [HttpPost("sua/{id:int}")]
    [Authorize(Policy = "ManagerUp")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, VehicleType model)
    {
        if (id != model.Id) return NotFound();
        if (!ModelState.IsValid) return View(model);

        _context.Update(model);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Cập nhật loại xe thành công.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("xoa/{id:int}")]
    [Authorize(Policy = "AdminOnly")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _context.VehicleTypes.FindAsync(id);
        if (item == null) return NotFound();

        var inUse = await _context.Vehicles.AnyAsync(v => v.VehicleTypeId == id);
        if (inUse)
        {
            TempData["Error"] = "Không thể xóa loại xe đang được sử dụng bởi phương tiện.";
            return RedirectToAction(nameof(Index));
        }

        _context.VehicleTypes.Remove(item);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Đã xóa loại xe.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet("xuat-csv")]
    public async Task<IActionResult> ExportCsv()
    {
        var data = await _context.VehicleTypes.Select(t => new VehicleTypeCsvDto
        {
            Name = t.Name,
            HourlyRate = t.HourlyRate,
            DailyRate = t.DailyRate,
            MonthlyRate = t.MonthlyRate,
            Description = t.Description
        }).ToListAsync();

        var bytes = _csvService.Export(data);
        return File(bytes, "text/csv", $"loai-xe-{DateTime.Now:yyyyMMddHHmm}.csv");
    }
}
