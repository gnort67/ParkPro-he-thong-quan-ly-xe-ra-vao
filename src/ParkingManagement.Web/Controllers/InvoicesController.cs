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
[Route("hoa-don")]
public class InvoicesController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly CsvService _csvService;
    private readonly PdfService _pdfService;

    public InvoicesController(ApplicationDbContext context, CsvService csvService, PdfService pdfService)
    {
        _context = context;
        _csvService = csvService;
        _pdfService = pdfService;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index(ListQuery query, PaymentStatus? status, PaymentMethod? method, DateTime? fromDate, DateTime? toDate)
    {
        var q = _context.Invoices
            .Include(i => i.Customer)
            .Include(i => i.ParkingSession).ThenInclude(s => s!.Vehicle)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var s = query.Search.Trim().ToLower();
            q = q.Where(x => x.InvoiceCode.ToLower().Contains(s)
                || (x.ParkingSession != null && x.ParkingSession.Vehicle != null && x.ParkingSession.Vehicle.LicensePlate.ToLower().Contains(s))
                || (x.Customer != null && x.Customer.FullName.ToLower().Contains(s)));
        }

        if (status.HasValue) q = q.Where(x => x.Status == status);
        if (method.HasValue) q = q.Where(x => x.PaymentMethod == method);
        if (fromDate.HasValue) q = q.Where(x => x.IssuedDate >= fromDate.Value.Date);
        if (toDate.HasValue) q = q.Where(x => x.IssuedDate < toDate.Value.Date.AddDays(1));

        q = (query.SortBy, query.SortDir) switch
        {
            ("date", "asc") => q.OrderBy(x => x.IssuedDate),
            ("date", _) => q.OrderByDescending(x => x.IssuedDate),
            ("amount", "desc") => q.OrderByDescending(x => x.TotalAmount),
            ("amount", _) => q.OrderBy(x => x.TotalAmount),
            _ => q.OrderByDescending(x => x.IssuedDate)
        };

        var vm = new InvoiceListVm
        {
            Query = query,
            Status = status,
            Method = method,
            FromDate = fromDate,
            ToDate = toDate,
            Result = await q.ToPagedResultAsync(query.Page, query.PageSize)
        };
        return View(vm);
    }

    [HttpGet("chi-tiet/{id:int}")]
    public async Task<IActionResult> Details(int id)
    {
        var invoice = await _context.Invoices
            .Include(i => i.Customer)
            .Include(i => i.ParkingSession).ThenInclude(s => s!.Vehicle).ThenInclude(v => v!.VehicleType)
            .Include(i => i.ParkingSession).ThenInclude(s => s!.Zone)
            .FirstOrDefaultAsync(i => i.Id == id);
        if (invoice == null) return NotFound();
        return View(invoice);
    }

    [HttpGet("chi-tiet/{id:int}/xuat-pdf")]
    public async Task<IActionResult> ExportPdf(int id)
    {
        var invoice = await _context.Invoices
            .Include(i => i.Customer)
            .Include(i => i.ParkingSession).ThenInclude(s => s!.Vehicle).ThenInclude(v => v!.VehicleType)
            .Include(i => i.ParkingSession).ThenInclude(s => s!.Zone)
            .FirstOrDefaultAsync(i => i.Id == id);
        if (invoice == null) return NotFound();

        var bytes = _pdfService.GenerateInvoicePdf(invoice);
        return File(bytes, "application/pdf", $"{invoice.InvoiceCode}.pdf");
    }

    [HttpPost("danh-dau-da-thanh-toan/{id:int}")]
    [Authorize(Policy = "ManagerUp")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkPaid(int id)
    {
        var invoice = await _context.Invoices.FindAsync(id);
        if (invoice == null) return NotFound();
        invoice.Status = PaymentStatus.Paid;
        await _context.SaveChangesAsync();
        TempData["Success"] = "Đã đánh dấu hóa đơn đã thanh toán.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost("huy/{id:int}")]
    [Authorize(Policy = "ManagerUp")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        var invoice = await _context.Invoices.FindAsync(id);
        if (invoice == null) return NotFound();
        invoice.Status = PaymentStatus.Cancelled;
        await _context.SaveChangesAsync();
        TempData["Success"] = "Đã huỷ hóa đơn.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpGet("xuat-csv")]
    public async Task<IActionResult> ExportCsv(PaymentStatus? status, PaymentMethod? method, DateTime? fromDate, DateTime? toDate)
    {
        var q = _context.Invoices.Include(i => i.Customer).Include(i => i.ParkingSession).ThenInclude(s => s!.Vehicle).AsQueryable();
        if (status.HasValue) q = q.Where(x => x.Status == status);
        if (method.HasValue) q = q.Where(x => x.PaymentMethod == method);
        if (fromDate.HasValue) q = q.Where(x => x.IssuedDate >= fromDate.Value.Date);
        if (toDate.HasValue) q = q.Where(x => x.IssuedDate < toDate.Value.Date.AddDays(1));

        var data = await q.OrderByDescending(x => x.IssuedDate).Select(i => new InvoiceCsvDto
        {
            InvoiceCode = i.InvoiceCode,
            TicketCode = i.ParkingSession!.TicketCode,
            CustomerName = i.Customer != null ? i.Customer.FullName : "Khách vãng lai",
            Amount = i.Amount,
            Discount = i.Discount,
            TotalAmount = i.TotalAmount,
            PaymentMethod = i.PaymentMethod.ToString(),
            Status = i.Status.ToString(),
            IssuedDate = i.IssuedDate.ToString("dd/MM/yyyy HH:mm")
        }).ToListAsync();

        var bytes = _csvService.Export(data);
        return File(bytes, "text/csv", $"hoa-don-{DateTime.Now:yyyyMMddHHmm}.csv");
    }
}
