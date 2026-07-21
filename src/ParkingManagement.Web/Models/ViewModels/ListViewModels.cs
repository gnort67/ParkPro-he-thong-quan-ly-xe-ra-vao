namespace ParkingManagement.Web.Models.ViewModels;

public class VehicleListVm
{
    public PagedResult<Vehicle> Result { get; set; } = new();
    public ListQuery Query { get; set; } = new();
    public int? VehicleTypeId { get; set; }
    public List<VehicleType> VehicleTypes { get; set; } = new();
}

public class ZoneListVm
{
    public PagedResult<ParkingZone> Result { get; set; } = new();
    public ListQuery Query { get; set; } = new();
    public Dictionary<int, int> CurrentCounts { get; set; } = new();
}

public class VehicleTypeListVm
{
    public PagedResult<VehicleType> Result { get; set; } = new();
    public ListQuery Query { get; set; } = new();
}

public class CustomerListVm
{
    public PagedResult<Customer> Result { get; set; } = new();
    public ListQuery Query { get; set; } = new();
    public CustomerType? CustomerType { get; set; }
}

public class ParkingSessionListVm
{
    public PagedResult<ParkingSession> Result { get; set; } = new();
    public ListQuery Query { get; set; } = new();
    public ParkingSessionStatus? Status { get; set; }
    public int? ZoneId { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public List<ParkingZone> Zones { get; set; } = new();
}

public class InvoiceListVm
{
    public PagedResult<Invoice> Result { get; set; } = new();
    public ListQuery Query { get; set; } = new();
    public PaymentStatus? Status { get; set; }
    public PaymentMethod? Method { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
}

public class UserListVm
{
    public PagedResult<ApplicationUser> Result { get; set; } = new();
    public ListQuery Query { get; set; } = new();
    public Dictionary<string, IList<string>> UserRoles { get; set; } = new();
}

public class DashboardVm
{
    public int TotalVehiclesInParking { get; set; }
    public int TotalZones { get; set; }
    public int TotalCapacity { get; set; }
    public int TotalOccupied { get; set; }
    public decimal RevenueToday { get; set; }
    public decimal RevenueThisMonth { get; set; }
    public int SessionsToday { get; set; }
    public int TotalCustomers { get; set; }
    public int TotalVehicles { get; set; }
    public List<ParkingSession> RecentSessions { get; set; } = new();
    public List<Invoice> RecentInvoices { get; set; } = new();
    public List<(string Label, int Count)> WeeklyTraffic { get; set; } = new();
    public List<(string ZoneName, int Occupied, int Capacity)> ZoneOccupancy { get; set; } = new();
    public List<(string TypeName, int Count)> VehicleTypeDistribution { get; set; } = new();
}
