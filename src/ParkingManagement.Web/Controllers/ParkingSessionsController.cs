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
[Route("xe-ra-vao")]
public class ParkingSessionsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly CsvService _csvService;

    public ParkingSessionsController(ApplicationDbContext context, CsvService csvService)
    {
        _context = context;
        _csvService = csvService;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index(ListQuery query, ParkingSessionStatus? status, int? zoneId, DateTime? fromDate, DateTime? toDate)
    {
        var q = _context.ParkingSessions
            .Include(s => s.Vehicle).ThenInclude(v => v!.VehicleType)
            .Include(s => s.Zone)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var s = query.Search.Trim().ToLower();
            q = q.Where(x => x.TicketCode.ToLower().Contains(s) || x.Vehicle!.LicensePlate.ToLower().Contains(s));
        }

        if (status.HasValue) q = q.Where(x => x.Status == status);
        if (zoneId.HasValue) q = q.Where(x => x.ZoneId == zoneId);
        if (fromDate.HasValue) q = q.Where(x => x.EntryTime >= fromDate.Value.Date);
        if (toDate.HasValue) q = q.Where(x => x.EntryTime < toDate.Value.Date.AddDays(1));

        q = (query.SortBy, query.SortDir) switch
        {
            ("entry", "asc") => q.OrderBy(x => x.EntryTime),
            ("entry", _) => q.OrderByDescending(x => x.EntryTime),
            ("plate", "desc") => q.OrderByDescending(x => x.Vehicle!.LicensePlate),
            ("plate", _) => q.OrderBy(x => x.Vehicle!.LicensePlate),
            _ => q.OrderByDescending(x => x.EntryTime)
        };

        var vm = new ParkingSessionListVm
        {
            Query = query,
            Status = status,
            ZoneId = zoneId,
            FromDate = fromDate,
            ToDate = toDate,
            Zones = await _context.ParkingZones.OrderBy(z => z.Name).ToListAsync(),
            Result = await q.ToPagedResultAsync(query.Page, query.PageSize)
        };
        return View(vm);
    }

    [HttpGet("chi-tiet/{id:int}")]
    public async Task<IActionResult> Details(int id)
    {
        var session = await _context.ParkingSessions
            .Include(s => s.Vehicle).ThenInclude(v => v!.VehicleType)
            .Include(s => s.Vehicle).ThenInclude(v => v!.Customer)
            .Include(s => s.Zone)
            .Include(s => s.Invoice)
            .FirstOrDefaultAsync(s => s.Id == id);
        if (session == null) return NotFound();
        return View(session);
    }

    // Xe vào bãi
    [HttpGet("xe-vao")]
    public async Task<IActionResult> CheckIn()
    {
        ViewBag.Vehicles = await _context.Vehicles.Include(v => v.VehicleType).OrderBy(v => v.LicensePlate).ToListAsync();
        ViewBag.Zones = await _context.ParkingZones.Where(z => z.IsActive).OrderBy(z => z.Name).ToListAsync();
        return View();
    }

    [HttpPost("xe-vao")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CheckIn(int vehicleId, int zoneId, string? note)
    {
        var alreadyIn = await _context.ParkingSessions.AnyAsync(s => s.VehicleId == vehicleId && s.Status == ParkingSessionStatus.InParking);
        if (alreadyIn)
        {
            TempData["Error"] = "Xe này hiện đang trong bãi, chưa thể ghi nhận lượt vào mới.";
            return RedirectToAction(nameof(CheckIn));
        }

        var ticketCode = $"VE{DateTime.Now:yyMMddHHmmss}";
        var session = new ParkingSession
        {
            TicketCode = ticketCode,
            VehicleId = vehicleId,
            ZoneId = zoneId,
            EntryTime = DateTime.Now,
            Status = ParkingSessionStatus.InParking,
            EntryStaffName = User.Identity?.Name,
            Note = note
        };
        _context.ParkingSessions.Add(session);
        await _context.SaveChangesAsync();

        TempData["Success"] = $"Ghi nhận xe vào bãi thành công. Mã vé: {ticketCode}";
        return RedirectToAction(nameof(Details), new { id = session.Id });
    }

    // Xe ra khỏi bãi + tạo hóa đơn
    [HttpGet("xe-ra/{id:int}")]
    public async Task<IActionResult> CheckOut(int id)
    {
        var session = await _context.ParkingSessions
            .Include(s => s.Vehicle).ThenInclude(v => v!.VehicleType)
            .Include(s => s.Vehicle).ThenInclude(v => v!.Customer)
            .Include(s => s.Zone)
            .FirstOrDefaultAsync(s => s.Id == id);
        if (session == null) return NotFound();
        if (session.Status != ParkingSessionStatus.InParking)
        {
            TempData["Error"] = "Phiên gửi xe này đã kết thúc.";
            return RedirectToAction(nameof(Index));
        }

        var vt = session.Vehicle!.VehicleType!;
        var hours = Math.Max(1, Math.Ceiling((DateTime.Now - session.EntryTime).TotalHours));
        ViewBag.EstimatedFee = (decimal)hours * vt.HourlyRate;
        return View(session);
    }

    [HttpPost("xe-ra/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CheckOut(int id, decimal fee, decimal discount, PaymentMethod paymentMethod, string? note)
    {
        var session = await _context.ParkingSessions
            .Include(s => s.Vehicle)
            .FirstOrDefaultAsync(s => s.Id == id);
        if (session == null) return NotFound();
        if (session.Status != ParkingSessionStatus.InParking)
        {
            TempData["Error"] = "Phiên gửi xe này đã kết thúc.";
            return RedirectToAction(nameof(Index));
        }

        session.ExitTime = DateTime.Now;
        session.Status = ParkingSessionStatus.Completed;
        session.ExitStaffName = User.Identity?.Name;
        session.Fee = fee;
        if (!string.IsNullOrWhiteSpace(note)) session.Note = note;

        var invoiceCode = $"HD{DateTime.Now:yyyyMMddHHmmss}";
        var invoice = new Invoice
        {
            InvoiceCode = invoiceCode,
            ParkingSessionId = session.Id,
            CustomerId = session.Vehicle!.CustomerId,
            Amount = fee,
            Discount = discount,
            TotalAmount = Math.Max(0, fee - discount),
            PaymentMethod = paymentMethod,
            Status = PaymentStatus.Paid,
            IssuedDate = DateTime.Now,
            IssuedBy = User.Identity?.Name
        };
        _context.Invoices.Add(invoice);

        await _context.SaveChangesAsync();
        TempData["Success"] = $"Xe đã ra khỏi bãi. Hóa đơn {invoiceCode} đã được lập.";
        return RedirectToAction("Details", "Invoices", new { id = invoice.Id });
    }

    [HttpPost("huy/{id:int}")]
    [Authorize(Policy = "ManagerUp")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        var session = await _context.ParkingSessions.FindAsync(id);
        if (session == null) return NotFound();
        session.Status = ParkingSessionStatus.Cancelled;
        await _context.SaveChangesAsync();
        TempData["Success"] = "Đã huỷ phiên gửi xe.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet("xuat-csv")]
    public async Task<IActionResult> ExportCsv(ParkingSessionStatus? status, int? zoneId, DateTime? fromDate, DateTime? toDate)
    {
        var q = _context.ParkingSessions.Include(s => s.Vehicle).Include(s => s.Zone).AsQueryable();
        if (status.HasValue) q = q.Where(x => x.Status == status);
        if (zoneId.HasValue) q = q.Where(x => x.ZoneId == zoneId);
        if (fromDate.HasValue) q = q.Where(x => x.EntryTime >= fromDate.Value.Date);
        if (toDate.HasValue) q = q.Where(x => x.EntryTime < toDate.Value.Date.AddDays(1));

        var data = await q.OrderByDescending(x => x.EntryTime).Select(s => new ParkingSessionCsvDto
        {
            TicketCode = s.TicketCode,
            LicensePlate = s.Vehicle!.LicensePlate,
            Zone = s.Zone!.Name,
            EntryTime = s.EntryTime.ToString("dd/MM/yyyy HH:mm"),
            ExitTime = s.ExitTime != null ? s.ExitTime.Value.ToString("dd/MM/yyyy HH:mm") : "",
            Status = s.Status.ToString(),
            Fee = s.Fee
        }).ToListAsync();

        var bytes = _csvService.Export(data);
        return File(bytes, "text/csv", $"xe-ra-vao-{DateTime.Now:yyyyMMddHHmm}.csv");
    }
}
