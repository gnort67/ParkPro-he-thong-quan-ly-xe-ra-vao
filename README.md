# ParkPro — Hệ thống quản lý bãi xe ra vào

Ứng dụng web dạng dashboard quản lý bãi xe: xe ra/vào, phương tiện, khách hàng,
khu vực đỗ xe, loại xe & bảng giá, hóa đơn và phân quyền người dùng.

## 1. Công nghệ sử dụng

| Thành phần            | Công nghệ                                                                          |
| --------------------- | ---------------------------------------------------------------------------------- |
| Backend               | ASP.NET Core 8.0 MVC                                                               |
| Cơ sở dữ liệu         | PostgreSQL + Entity Framework Core (Npgsql)                                        |
| Xác thực & phân quyền | ASP.NET Core Identity (Admin / Manager / Staff)                                    |
| Giao diện             | Tailwind CSS (build tĩnh qua Tailwind CLI) + Bootstrap Icons + font Be Vietnam Pro |
| Biểu đồ               | Chart.js                                                                           |
| Xuất PDF hóa đơn      | QuestPDF                                                                           |
| Import/Export CSV     | CsvHelper                                                                          |

## 2. Cấu trúc thư mục

```
ParkingManagement/
├── ParkingManagement.sln
├── src/
│   └── ParkingManagement.Web/
│       ├── Controllers/          # Dashboard, Vehicles, Zones, Customers,
│       │                         # ParkingSessions, Invoices, Users, Account...
│       ├── Data/                 # ApplicationDbContext + SeedData (dữ liệu mẫu)
│       ├── Models/                # Entity models + ViewModels + Dto (CSV)
│       ├── Services/              # CsvService, PdfService, QueryHelper
│       ├── Styles/                # tailwind.input.css (nguồn build Tailwind)
│       ├── Views/                 # Giao diện Razor (Tailwind CSS)
│       ├── wwwroot/               # css/tailwind.css (đã build), css/site.css, js/site.js, favicon...
│       ├── package.json           # Tailwind CLI build script
│       ├── tailwind.config.js
│       ├── Program.cs
│       └── appsettings.json
└── README.md
```

## 3. Yêu cầu môi trường

- .NET SDK 8.0 trở lên — https://dotnet.microsoft.com/download
- PostgreSQL 14+ đã cài đặt và đang chạy sẵn trên máy (không cần Docker)

## 4. Hướng dẫn cài đặt & chạy dự án

### Bước 1 — Tạo database trống

Không cần tạo bảng, không cần chạy migration. Chỉ cần tạo sẵn 1 database trống,
ứng dụng sẽ tự động tạo toàn bộ schema khi khởi động lần đầu.

Mở `psql` (hoặc pgAdmin/DBeaver...) và chạy:

```sql
CREATE DATABASE parking_management;
```

### Bước 2 — Cấu hình chuỗi kết nối

Mở `src/ParkingManagement.Web/appsettings.json` (hoặc `appsettings.Development.json`)
và chỉnh sửa `ConnectionStrings:DefaultConnection` cho khớp với PostgreSQL trên máy bạn:

```json
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Port=5432;Database=parking_management;Username=postgres;Password=postgres"
}
```

### Bước 3 — Khôi phục package & chạy ứng dụng

```bash
cd src/ParkingManagement.Web
dotnet restore
dotnet run
```

1. Tạo toàn bộ schema database trực tiếp từ model (`Database.EnsureCreated()`).
2. Tạo 3 vai trò: `Admin`, `Manager`, `Staff`.
3. Tạo các tài khoản mẫu (xem mục 5).
4. Chạy script Seed để chèn dữ liệu mẫu (≥10 bản ghi mỗi mục quản lý) nếu
   database đang trống.

Truy cập: `http://localhost:5210` (hoặc cổng hiển thị trong terminal).

Để tắt việc chèn dữ liệu mẫu ở các lần chạy sau, đặt `"SeedDemoData": false`
trong `appsettings.json`.

> Muốn seed lại từ đầu? Xóa toàn bộ dữ liệu trong database (hoặc `DROP DATABASE`
> rồi `CREATE DATABASE` lại) và chạy `dotnet run` lại — script Seed sẽ tự chèn
> lại dữ liệu mẫu vì bảng đang trống.

## 5. Tài khoản đăng nhập mẫu

| Vai trò       | Email              | Mật khẩu    |
| ------------- | ------------------ | ----------- |
| Quản trị viên | admin@parking.vn   | Admin@123   |
| Quản lý       | manager@parking.vn | Manager@123 |
| Nhân viên     | staff1@parking.vn  | Staff@123   |
| Nhân viên     | staff2@parking.vn  | Staff@123   |
| Nhân viên     | staff3@parking.vn  | Staff@123   |

## 6. Phân quyền chức năng

| Chức năng                          | Admin | Quản lý |  Nhân viên  |
| ---------------------------------- | :---: | :-----: | :---------: |
| Xem tổng quan / báo cáo            |   ✔   |    ✔    |      ✔      |
| Ghi nhận xe vào / ra, lập hóa đơn  |   ✔   |    ✔    |      ✔      |
| Thêm / sửa khách hàng, phương tiện |   ✔   |    ✔    |      ✔      |
| Xóa khách hàng, phương tiện        |   ✔   |    ✔    |      ✘      |
| Thêm / sửa khu vực, loại xe & giá  |   ✔   |    ✔    | ✘ (chỉ xem) |
| Xóa khu vực, loại xe               |   ✔   |    ✘    |      ✘      |
| Nhập dữ liệu CSV                   |   ✔   |    ✔    |      ✘      |
| Quản lý người dùng & phân quyền    |   ✔   |    ✘    |      ✘      |

## 7. Tính năng chính

- **Dashboard tổng quan**: số xe đang trong bãi, doanh thu ngày/tháng, biểu đồ
  lưu lượng 7 ngày, tỉ lệ lấp đầy theo khu vực, phân bổ theo loại xe.
- **Xe ra / vào**: ghi nhận xe vào (sinh mã vé tự động), xe ra (tính phí, lập
  hóa đơn tự động), huỷ phiên gửi xe.
- **Danh sách** (mọi mục quản lý) đều có: tìm kiếm, lọc theo nhiều tiêu chí,
  sắp xếp theo cột, phân trang, ghi nhớ số dòng/trang qua localStorage.
- **Import / Export CSV**: xuất CSV cho tất cả danh mục; nhập CSV cho khách
  hàng và phương tiện (có tải file mẫu, tự động bỏ qua dòng trùng/lỗi).
- **Xuất PDF hóa đơn**: mỗi hóa đơn có thể xuất file PDF chi tiết để in/lưu.
- **Phân quyền 3 cấp**: Admin / Quản lý / Nhân viên, thao tác được kiểm soát
  theo từng vai trò ở cả giao diện lẫn tầng controller (policy-based).
- **Ghi nhớ tùy chỉnh người dùng**: trạng thái thu gọn sidebar, số dòng/trang,
  mật độ hiển thị bảng được lưu trong `localStorage` của trình duyệt.
- **Responsive**: sidebar chuyển thành menu trượt trên thiết bị di động, bảng
  dữ liệu cuộn ngang, biểu mẫu co giãn theo màn hình.

## 8. Dữ liệu mẫu (script Seed tự động)

Script `Data/SeedData.cs` tự động chạy mỗi khi ứng dụng khởi động (được gọi
trong `Program.cs` ngay sau khi tạo schema). Nếu bảng `VehicleTypes` đang
trống, script sẽ chèn:

- 10 loại xe & bảng giá
- 10 khu vực đỗ xe
- 12 khách hàng
- 15 phương tiện
- 15 phiên gửi xe (bao gồm cả đang gửi và đã hoàn tất)
- Hóa đơn tương ứng cho các phiên đã hoàn tất
- 5 tài khoản người dùng (1 Admin, 1 Quản lý, 3 Nhân viên) — luôn được kiểm
  tra/tạo lại nếu chưa tồn tại, kể cả khi dữ liệu nghiệp vụ đã có sẵn.

## 9. Một số lệnh hữu ích

```bash
# Build production
dotnet publish -c Release -o ./publish

# Nếu sau này muốn chuyển sang dùng migration (tùy chọn, không bắt buộc):
dotnet tool install --global dotnet-ef
dotnet ef migrations add InitialCreate
dotnet ef database update
```

## 10. Ghi chú triển khai

- Ứng dụng dùng `Database.EnsureCreated()` thay vì migration để đơn giản hoá
  việc chạy demo/nội bộ — không cần cài `dotnet-ef`, không cần Docker. Khi
  triển khai production lâu dài hoặc cần thay đổi schema nhiều lần, nên
  chuyển sang cơ chế Migration chuẩn của EF Core (xem mục 9).
- **Tailwind CSS đã được build sẵn thành file tĩnh** tại
  `wwwroot/css/tailwind.css` (không dùng `cdn.tailwindcss.com` — CDN chỉ phù
  hợp để demo nhanh và bị chính Tailwind cảnh báo là không nên dùng trong
  production). File này đã được build sẵn và commit kèm mã nguồn nên **chạy
  `dotnet run` là dùng được ngay, không bắt buộc phải cài Node.js**.

  Nếu bạn thêm/sửa class Tailwind trong các file `.cshtml` và muốn build lại:

  ```bash
  cd src/ParkingManagement.Web
  npm install          # cài Tailwind CLI (chỉ cần 1 lần)
  npm run build:css    # build lại wwwroot/css/tailwind.css
  # hoặc trong lúc phát triển, tự build lại khi có thay đổi:
  npm run watch:css
  ```

  Cấu hình quét class nằm ở `tailwind.config.js` (đường dẫn `Views/**/*.cshtml`
  và `wwwroot/js/**/*.js`). Nếu thêm thư mục View mới hoặc dùng class Tailwind
  ở nơi khác, hãy bổ sung đường dẫn tương ứng vào mục `content` rồi build lại,
  nếu không class mới sẽ không có trong file CSS cuối cùng.

- Icon toàn bộ hệ thống dùng Bootstrap Icons (không dùng emoji).
- Toàn bộ chuỗi kết nối, secret nên được cấu hình qua biến môi trường hoặc
  `dotnet user-secrets` khi triển khai thật, không commit mật khẩu thật lên
  kho mã nguồn.
