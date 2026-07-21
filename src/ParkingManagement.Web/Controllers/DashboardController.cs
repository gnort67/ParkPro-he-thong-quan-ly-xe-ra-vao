using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ParkingManagement.Web.Data;
using ParkingManagement.Web.Models;
using ParkingManagement.Web.Models.ViewModels;

namespace ParkingManagement.Web.Controllers;

[Authorize]
public class DashboardController : Controller
{
    private readonly ApplicationDbContext _context;

    public DashboardController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var today = DateTime.Today;
        var monthStart = new DateTime(today.Year, today.Month, 1);

        var vm = new DashboardVm
        {
            TotalVehiclesInParking = await _context.ParkingSessions.CountAsync(s => s.Status == ParkingSessionStatus.InParking),
            TotalZones = await _context.ParkingZones.CountAsync(z => z.IsActive),
            TotalCapacity = await _context.ParkingZones.Where(z => z.IsActive).SumAsync(z => z.Capacity),
            TotalCustomers = await _context.Customers.CountAsync(c => c.IsActive),
            TotalVehicles = await _context.Vehicles.CountAsync(),
            SessionsToday = await _context.ParkingSessions.CountAsync(s => s.EntryTime >= today),
            RevenueToday = await _context.Invoices.Where(i => i.Status == PaymentStatus.Paid && i.IssuedDate >= today).SumAsync(i => (decimal?)i.TotalAmount) ?? 0,
            RevenueThisMonth = await _context.Invoices.Where(i => i.Status == PaymentStatus.Paid && i.IssuedDate >= monthStart).SumAsync(i => (decimal?)i.TotalAmount) ?? 0,
        };

        vm.TotalOccupied = vm.TotalVehiclesInParking;

        vm.RecentSessions = await _context.ParkingSessions
            .Include(s => s.Vehicle).ThenInclude(v => v!.VehicleType)
            .Include(s => s.Zone)
            .OrderByDescending(s => s.EntryTime)
            .Take(8)
            .ToListAsync();

        vm.RecentInvoices = await _context.Invoices
            .Include(i => i.Customer)
            .Include(i => i.ParkingSession).ThenInclude(s => s!.Vehicle)
            .OrderByDescending(i => i.IssuedDate)
            .Take(8)
            .ToListAsync();

        // Lưu lượng 7 ngày gần nhất
        for (int i = 6; i >= 0; i--)
        {
            var day = today.AddDays(-i);
            var count = await _context.ParkingSessions.CountAsync(s => s.EntryTime >= day && s.EntryTime < day.AddDays(1));
            vm.WeeklyTraffic.Add((day.ToString("dd/MM"), count));
        }

        // Tình trạng lấp đầy theo khu vực
        var zones = await _context.ParkingZones.Where(z => z.IsActive).ToListAsync();
        foreach (var z in zones)
        {
            var occupied = await _context.ParkingSessions.CountAsync(s => s.ZoneId == z.Id && s.Status == ParkingSessionStatus.InParking);
            vm.ZoneOccupancy.Add((z.Name, occupied, z.Capacity));
        }

        // Phân bổ theo loại xe (đang trong bãi)
        var typeDist = await _context.ParkingSessions
            .Where(s => s.Status == ParkingSessionStatus.InParking)
            .Include(s => s.Vehicle).ThenInclude(v => v!.VehicleType)
            .GroupBy(s => s.Vehicle!.VehicleType!.Name)
            .Select(g => new { Name = g.Key, Count = g.Count() })
            .ToListAsync();
        vm.VehicleTypeDistribution = typeDist.Select(t => (t.Name, t.Count)).ToList();

        return View(vm);
    }
}
