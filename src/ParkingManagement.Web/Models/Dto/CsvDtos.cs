namespace ParkingManagement.Web.Models.Dto;

public class VehicleCsvDto
{
    public string LicensePlate { get; set; } = string.Empty;
    public string VehicleType { get; set; } = string.Empty;
    public string? Brand { get; set; }
    public string? Color { get; set; }
    public string? CustomerPhone { get; set; }
    public string? Note { get; set; }
}

public class CustomerCsvDto
{
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Address { get; set; }
    public string CustomerType { get; set; } = "Walkin";
    public string? CardNumber { get; set; }
}

public class ParkingSessionCsvDto
{
    public string TicketCode { get; set; } = string.Empty;
    public string LicensePlate { get; set; } = string.Empty;
    public string Zone { get; set; } = string.Empty;
    public string EntryTime { get; set; } = string.Empty;
    public string? ExitTime { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal Fee { get; set; }
}

public class InvoiceCsvDto
{
    public string InvoiceCode { get; set; } = string.Empty;
    public string TicketCode { get; set; } = string.Empty;
    public string? CustomerName { get; set; }
    public decimal Amount { get; set; }
    public decimal Discount { get; set; }
    public decimal TotalAmount { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string IssuedDate { get; set; } = string.Empty;
}

public class ZoneCsvDto
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Location { get; set; }
    public int Capacity { get; set; }
    public bool IsActive { get; set; }
}

public class VehicleTypeCsvDto
{
    public string Name { get; set; } = string.Empty;
    public decimal HourlyRate { get; set; }
    public decimal DailyRate { get; set; }
    public decimal MonthlyRate { get; set; }
    public string? Description { get; set; }
}
