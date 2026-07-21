using Microsoft.AspNetCore.Identity;
using ParkingManagement.Web.Models;

namespace ParkingManagement.Web.Data;

public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider services, bool seedDemoData)
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        // Không dùng migration - tự động tạo schema database trực tiếp từ model.
        await context.Database.EnsureCreatedAsync();

        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

        // 1. Roles
        foreach (var role in RoleNames.All)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        // 2. Users mẫu (admin / quản lý / nhân viên)
        await CreateUserIfNotExists(userManager, "admin@parking.vn", "Admin@123", "Nguyễn Văn Quản Trị", "Quản trị hệ thống", RoleNames.Admin);
        await CreateUserIfNotExists(userManager, "manager@parking.vn", "Manager@123", "Trần Thị Quản Lý", "Quản lý bãi xe", RoleNames.Manager);
        await CreateUserIfNotExists(userManager, "staff1@parking.vn", "Staff@123", "Lê Văn Nhân Viên", "Nhân viên trực cổng A", RoleNames.Staff);
        await CreateUserIfNotExists(userManager, "staff2@parking.vn", "Staff@123", "Phạm Thị Hoa", "Nhân viên trực cổng B", RoleNames.Staff);
        await CreateUserIfNotExists(userManager, "staff3@parking.vn", "Staff@123", "Hoàng Văn Nam", "Nhân viên thu ngân", RoleNames.Staff);

        if (!seedDemoData) return;
        if (context.VehicleTypes.Any()) return; // đã có dữ liệu, bỏ qua seed

        // 3. Loại xe (VehicleType) - 10 loại
        var vehicleTypes = new List<VehicleType>
        {
            new() { Name = "Xe đạp", HourlyRate = 2000, DailyRate = 10000, MonthlyRate = 100000, IconKey = "bike", Description = "Xe đạp thông thường" },
            new() { Name = "Xe máy số", HourlyRate = 4000, DailyRate = 20000, MonthlyRate = 200000, IconKey = "motorbike", Description = "Xe máy số các loại" },
            new() { Name = "Xe tay ga", HourlyRate = 5000, DailyRate = 25000, MonthlyRate = 250000, IconKey = "motorbike", Description = "Xe tay ga, xe côn tay" },
            new() { Name = "Xe điện", HourlyRate = 4000, DailyRate = 20000, MonthlyRate = 180000, IconKey = "bolt", Description = "Xe máy điện, xe đạp điện" },
            new() { Name = "Ô tô 4 chỗ", HourlyRate = 15000, DailyRate = 100000, MonthlyRate = 1200000, IconKey = "car", Description = "Ô tô con 4 - 5 chỗ" },
            new() { Name = "Ô tô 7 chỗ", HourlyRate = 20000, DailyRate = 130000, MonthlyRate = 1500000, IconKey = "car", Description = "Ô tô 7 chỗ, SUV lớn" },
            new() { Name = "Ô tô 16 chỗ", HourlyRate = 30000, DailyRate = 200000, MonthlyRate = 2200000, IconKey = "van", Description = "Xe khách 16 chỗ" },
            new() { Name = "Xe bán tải", HourlyRate = 20000, DailyRate = 130000, MonthlyRate = 1500000, IconKey = "truck", Description = "Xe bán tải, pickup" },
            new() { Name = "Xe tải nhỏ", HourlyRate = 25000, DailyRate = 150000, MonthlyRate = 1800000, IconKey = "truck", Description = "Xe tải dưới 2 tấn" },
            new() { Name = "Xe tải lớn", HourlyRate = 40000, DailyRate = 250000, MonthlyRate = 3000000, IconKey = "truck", Description = "Xe tải trên 2 tấn" },
        };
        context.VehicleTypes.AddRange(vehicleTypes);
        await context.SaveChangesAsync();

        // 4. Khu vực bãi đỗ (ParkingZone) - 10 khu
        var zones = new List<ParkingZone>
        {
            new() { Code = "A1", Name = "Khu A1 - Sân trước", Location = "Tầng trệt", Capacity = 60, Note = "Ưu tiên xe máy" },
            new() { Code = "A2", Name = "Khu A2 - Sân sau", Location = "Tầng trệt", Capacity = 50, Note = "Xe máy, xe đạp" },
            new() { Code = "B1", Name = "Khu B1 - Hầm 1", Location = "Tầng hầm B1", Capacity = 80, Note = "Ô tô 4-7 chỗ" },
            new() { Code = "B2", Name = "Khu B2 - Hầm 2", Location = "Tầng hầm B2", Capacity = 70, Note = "Ô tô các loại" },
            new() { Code = "C1", Name = "Khu C1 - Bãi ngoài trời", Location = "Ngoài trời", Capacity = 40, Note = "Xe tải, xe bán tải" },
            new() { Code = "C2", Name = "Khu C2 - Bãi VIP", Location = "Tầng trệt", Capacity = 20, Note = "Khách VIP, vé tháng" },
            new() { Code = "D1", Name = "Khu D1 - Tầng 1", Location = "Tầng 1", Capacity = 45, Note = "Ô tô con" },
            new() { Code = "D2", Name = "Khu D2 - Tầng 2", Location = "Tầng 2", Capacity = 45, Note = "Ô tô con" },
            new() { Code = "E1", Name = "Khu E1 - Xe điện", Location = "Tầng trệt", Capacity = 25, Note = "Có trạm sạc xe điện" },
            new() { Code = "F1", Name = "Khu F1 - Xe khách", Location = "Ngoài trời", Capacity = 15, Note = "Xe 16 chỗ, xe tải lớn" },
        };
        context.ParkingZones.AddRange(zones);
        await context.SaveChangesAsync();

        // 5. Khách hàng (Customer) - 12 khách
        var customers = new List<Customer>
        {
            new() { FullName = "Nguyễn Văn An", Phone = "0901234501", Email = "an.nguyen@gmail.com", Address = "12 Nguyễn Trãi, Q.1, TP.HCM", CustomerType = CustomerType.Member, CardNumber = "CARD0001", RegisteredDate = DateTime.Now.AddMonths(-10) },
            new() { FullName = "Trần Thị Bích", Phone = "0901234502", Email = "bich.tran@gmail.com", Address = "45 Lê Lợi, Q.1, TP.HCM", CustomerType = CustomerType.Monthly, CardNumber = "CARD0002", RegisteredDate = DateTime.Now.AddMonths(-8) },
            new() { FullName = "Lê Hoàng Cường", Phone = "0901234503", Email = "cuong.le@gmail.com", Address = "78 Cách Mạng Tháng 8, Q.3, TP.HCM", CustomerType = CustomerType.Walkin, RegisteredDate = DateTime.Now.AddMonths(-1) },
            new() { FullName = "Phạm Thị Dung", Phone = "0901234504", Email = "dung.pham@gmail.com", Address = "23 Điện Biên Phủ, Q.Bình Thạnh, TP.HCM", CustomerType = CustomerType.Monthly, CardNumber = "CARD0003", RegisteredDate = DateTime.Now.AddMonths(-6) },
            new() { FullName = "Hoàng Văn Em", Phone = "0901234505", Email = "em.hoang@gmail.com", Address = "56 Võ Văn Tần, Q.3, TP.HCM", CustomerType = CustomerType.Member, CardNumber = "CARD0004", RegisteredDate = DateTime.Now.AddMonths(-3) },
            new() { FullName = "Đỗ Thị Phượng", Phone = "0901234506", Email = "phuong.do@gmail.com", Address = "89 Hai Bà Trưng, Q.1, TP.HCM", CustomerType = CustomerType.Walkin, RegisteredDate = DateTime.Now.AddDays(-20) },
            new() { FullName = "Vũ Đình Giang", Phone = "0901234507", Email = "giang.vu@gmail.com", Address = "101 Nguyễn Huệ, Q.1, TP.HCM", CustomerType = CustomerType.Monthly, CardNumber = "CARD0005", RegisteredDate = DateTime.Now.AddMonths(-12) },
            new() { FullName = "Bùi Thị Hằng", Phone = "0901234508", Email = "hang.bui@gmail.com", Address = "34 Pasteur, Q.3, TP.HCM", CustomerType = CustomerType.Member, CardNumber = "CARD0006", RegisteredDate = DateTime.Now.AddMonths(-4) },
            new() { FullName = "Ngô Văn Inh", Phone = "0901234509", Email = "inh.ngo@gmail.com", Address = "67 Lý Tự Trọng, Q.1, TP.HCM", CustomerType = CustomerType.Walkin, RegisteredDate = DateTime.Now.AddDays(-5) },
            new() { FullName = "Dương Thị Kim", Phone = "0901234510", Email = "kim.duong@gmail.com", Address = "90 Trần Hưng Đạo, Q.5, TP.HCM", CustomerType = CustomerType.Monthly, CardNumber = "CARD0007", RegisteredDate = DateTime.Now.AddMonths(-7) },
            new() { FullName = "Lý Văn Long", Phone = "0901234511", Email = "long.ly@gmail.com", Address = "15 Nguyễn Thị Minh Khai, Q.1, TP.HCM", CustomerType = CustomerType.Member, CardNumber = "CARD0008", RegisteredDate = DateTime.Now.AddMonths(-2) },
            new() { FullName = "Mai Thị Ngọc", Phone = "0901234512", Email = "ngoc.mai@gmail.com", Address = "28 Cộng Hòa, Q.Tân Bình, TP.HCM", CustomerType = CustomerType.Walkin, RegisteredDate = DateTime.Now.AddDays(-2) },
        };
        context.Customers.AddRange(customers);
        await context.SaveChangesAsync();

        // 6. Xe (Vehicle) - 15 xe, gắn với loại xe & khách hàng
        var plates = new[] { "51A-123.45", "59B1-678.90", "51F-111.22", "60A-333.44", "51G-555.66",
            "51H-777.88", "51D-999.00", "51A-246.80", "59A1-135.79", "51K-456.78",
            "51X-321.65", "51C-654.32", "51E-159.26", "51N-753.15", "51Y-864.20" };
        var brands = new[] { "Honda", "Yamaha", "Toyota", "Kia", "Hyundai", "Vinfast", "Suzuki", "Mazda", "Ford", "Piaggio" };
        var colors = new[] { "Đen", "Trắng", "Đỏ", "Xanh dương", "Bạc", "Xám", "Vàng" };
        var random = new Random(42);
        var vehicles = new List<Vehicle>();
        for (int i = 0; i < plates.Length; i++)
        {
            vehicles.Add(new Vehicle
            {
                LicensePlate = plates[i],
                VehicleTypeId = vehicleTypes[i % vehicleTypes.Count].Id,
                Brand = brands[i % brands.Length],
                Color = colors[i % colors.Length],
                CustomerId = i < customers.Count ? customers[i].Id : null,
                CreatedAt = DateTime.Now.AddDays(-random.Next(5, 300))
            });
        }
        context.Vehicles.AddRange(vehicles);
        await context.SaveChangesAsync();

        // 7. Phiên gửi xe (ParkingSession) - 15 phiên, một số đang gửi, một số đã hoàn tất
        var staffNames = new[] { "Lê Văn Nhân Viên", "Phạm Thị Hoa", "Hoàng Văn Nam" };
        var sessions = new List<ParkingSession>();
        for (int i = 0; i < vehicles.Count; i++)
        {
            var vehicle = vehicles[i];
            var zone = zones[i % zones.Count];
            var entry = DateTime.Now.AddDays(-random.Next(0, 10)).AddHours(-random.Next(1, 20));
            bool isCompleted = i % 3 != 0; // 2/3 đã hoàn tất, 1/3 đang gửi
            DateTime? exit = isCompleted ? entry.AddHours(random.Next(1, 12)) : null;

            var vt = vehicleTypes.First(t => t.Id == vehicle.VehicleTypeId);
            decimal fee = 0;
            if (isCompleted && exit.HasValue)
            {
                var hours = Math.Max(1, Math.Ceiling((exit.Value - entry).TotalHours));
                fee = (decimal)hours * vt.HourlyRate;
            }

            sessions.Add(new ParkingSession
            {
                TicketCode = $"VE{(i + 1):D6}",
                VehicleId = vehicle.Id,
                ZoneId = zone.Id,
                EntryTime = entry,
                ExitTime = exit,
                Status = isCompleted ? ParkingSessionStatus.Completed : ParkingSessionStatus.InParking,
                EntryStaffName = staffNames[i % staffNames.Length],
                ExitStaffName = isCompleted ? staffNames[(i + 1) % staffNames.Length] : null,
                Fee = fee
            });
        }
        context.ParkingSessions.AddRange(sessions);
        await context.SaveChangesAsync();

        // 8. Hóa đơn (Invoice) - cho các phiên đã hoàn tất
        var paymentMethods = Enum.GetValues<PaymentMethod>();
        var completedSessions = sessions.Where(s => s.Status == ParkingSessionStatus.Completed).ToList();
        var invoices = new List<Invoice>();
        int invoiceIndex = 1;
        foreach (var s in completedSessions)
        {
            var vehicle = vehicles.First(v => v.Id == s.VehicleId);
            decimal discount = vehicle.CustomerId.HasValue && invoiceIndex % 3 == 0 ? s.Fee * 0.1m : 0;
            invoices.Add(new Invoice
            {
                InvoiceCode = $"HD{DateTime.Now:yyyy}{invoiceIndex:D5}",
                ParkingSessionId = s.Id,
                CustomerId = vehicle.CustomerId,
                Amount = s.Fee,
                Discount = discount,
                TotalAmount = s.Fee - discount,
                PaymentMethod = paymentMethods[invoiceIndex % paymentMethods.Length],
                Status = invoiceIndex % 5 == 0 ? PaymentStatus.Unpaid : PaymentStatus.Paid,
                IssuedDate = s.ExitTime ?? DateTime.Now,
                IssuedBy = staffNames[invoiceIndex % staffNames.Length]
            });
            invoiceIndex++;
        }
        context.Invoices.AddRange(invoices);
        await context.SaveChangesAsync();
    }

    private static async Task CreateUserIfNotExists(UserManager<ApplicationUser> userManager, string email,
        string password, string fullName, string position, string role)
    {
        var existing = await userManager.FindByEmailAsync(email);
        if (existing != null) return;

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            FullName = fullName,
            Position = position,
            IsActive = true,
            PhoneNumber = "0900000000"
        };

        var result = await userManager.CreateAsync(user, password);
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(user, role);
        }
    }
}
