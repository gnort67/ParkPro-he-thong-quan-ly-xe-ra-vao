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
[Route("khach-hang")]
public class CustomersController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly CsvService _csvService;

    public CustomersController(ApplicationDbContext context, CsvService csvService)
    {
        _context = context;
        _csvService = csvService;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index(ListQuery query, CustomerType? customerType)
    {
        var q = _context.Customers.AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var s = query.Search.Trim().ToLower();
            q = q.Where(c => c.FullName.ToLower().Contains(s) || c.Phone.Contains(s) || (c.Email ?? "").ToLower().Contains(s));
        }

        if (customerType.HasValue)
        {
            q = q.Where(c => c.CustomerType == customerType);
        }

        q = (query.SortBy, query.SortDir) switch
        {
            ("name", "desc") => q.OrderByDescending(c => c.FullName),
            ("name", _) => q.OrderBy(c => c.FullName),
            ("date", "desc") => q.OrderByDescending(c => c.RegisteredDate),
            ("date", _) => q.OrderBy(c => c.RegisteredDate),
            _ => q.OrderByDescending(c => c.Id)
        };

        var vm = new CustomerListVm
        {
            Query = query,
            CustomerType = customerType,
            Result = await q.ToPagedResultAsync(query.Page, query.PageSize)
        };
        return View(vm);
    }

    [HttpGet("chi-tiet/{id:int}")]
    public async Task<IActionResult> Details(int id)
    {
        var customer = await _context.Customers
            .Include(c => c.Vehicles).ThenInclude(v => v.VehicleType)
            .FirstOrDefaultAsync(c => c.Id == id);
        if (customer == null) return NotFound();
        return View(customer);
    }

    [HttpGet("them-moi")]
    public IActionResult Create() => View(new Customer());

    [HttpPost("them-moi")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Customer model)
    {
        if (!ModelState.IsValid) return View(model);
        _context.Customers.Add(model);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Thêm khách hàng thành công.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet("sua/{id:int}")]
    public async Task<IActionResult> Edit(int id)
    {
        var item = await _context.Customers.FindAsync(id);
        if (item == null) return NotFound();
        return View(item);
    }

    [HttpPost("sua/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Customer model)
    {
        if (id != model.Id) return NotFound();
        if (!ModelState.IsValid) return View(model);

        _context.Update(model);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Cập nhật khách hàng thành công.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("xoa/{id:int}")]
    [Authorize(Policy = "ManagerUp")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _context.Customers.FindAsync(id);
        if (item == null) return NotFound();

        var inUse = await _context.Vehicles.AnyAsync(v => v.CustomerId == id);
        if (inUse)
        {
            TempData["Error"] = "Không thể xóa khách hàng đang có xe liên kết.";
            return RedirectToAction(nameof(Index));
        }

        _context.Customers.Remove(item);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Đã xóa khách hàng.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet("xuat-csv")]
    public async Task<IActionResult> ExportCsv()
    {
        var data = await _context.Customers.Select(c => new CustomerCsvDto
        {
            FullName = c.FullName,
            Phone = c.Phone,
            Email = c.Email,
            Address = c.Address,
            CustomerType = c.CustomerType.ToString(),
            CardNumber = c.CardNumber
        }).ToListAsync();

        var bytes = _csvService.Export(data);
        return File(bytes, "text/csv", $"khach-hang-{DateTime.Now:yyyyMMddHHmm}.csv");
    }

    [HttpGet("mau-import-csv")]
    public IActionResult DownloadTemplate()
    {
        var sample = new List<CustomerCsvDto>
        {
            new() { FullName = "Nguyễn Văn Mẫu", Phone = "0900000001", Email = "mau@example.com", Address = "Địa chỉ mẫu", CustomerType = "Walkin", CardNumber = "" }
        };
        var bytes = _csvService.Export(sample);
        return File(bytes, "text/csv", "mau-import-khach-hang.csv");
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
            var records = _csvService.Import<CustomerCsvDto>(stream);
            int added = 0, skipped = 0;

            foreach (var r in records)
            {
                if (string.IsNullOrWhiteSpace(r.Phone) || string.IsNullOrWhiteSpace(r.FullName))
                {
                    skipped++;
                    continue;
                }

                var exists = await _context.Customers.AnyAsync(c => c.Phone == r.Phone);
                if (exists) { skipped++; continue; }

                Enum.TryParse<CustomerType>(r.CustomerType, true, out var type);

                _context.Customers.Add(new Customer
                {
                    FullName = r.FullName,
                    Phone = r.Phone,
                    Email = r.Email,
                    Address = r.Address,
                    CustomerType = type,
                    CardNumber = r.CardNumber,
                    RegisteredDate = DateTime.Now
                });
                added++;
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = $"Đã nhập {added} khách hàng mới. Bỏ qua {skipped} dòng trùng/thiếu dữ liệu.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = $"Lỗi khi đọc tệp CSV: {ex.Message}";
        }

        return RedirectToAction(nameof(Index));
    }
}
