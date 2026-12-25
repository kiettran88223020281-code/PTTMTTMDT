# KietCinema – Website Bán Phim Trực Tuyến (ASP.NET Core MVC .NET 10)

## 1. Thông tin sinh viên & dự án
- **Họ và tên:** Trần Anh Kiệt
- **MSSV:** 88223020281
- **Môn học:** Phát triển ứng dụng Thương mại điện tử / Phát triển ứng dụng Web
- **Tên bài thực hành:** Phát triển ứng dụng Web – ASP.NET Core MVC (.NET 10) với VS Code (`BaiTap_CaNhan_ASP_CORE_LMS.pdf`)
- **Tên thư mục dự án / Namespace:** `88223020281_TranAnhKiet` (`RootNamespace: _88223020281_TranAnhKiet`)
- **Chủ đề website:** **KietCinema – MvcMovie Store** (Cửa hàng phim trực tuyến gồm 4 thể loại phim và 6 bộ phim kèm poster, thông tin chi tiết, giỏ hàng Session và thanh toán lưu SQL Server)
- **Repository GitHub (Public):** https://github.com/kiettran88223020281-code/PTTMTTMDT
- **Thư mục bài tập:** `ASP-CORE/`
- **URL Website Public (Somee Hosting):** http://anhkiet.somee.com *(duy trì hoạt động công khai liên tục đến khi giảng viên công bố điểm chính thức)*

---

## 2. Mục tiêu website
Xây dựng hoàn chỉnh ứng dụng Web bán phim trực tuyến bằng **ASP.NET Core MVC trên nền tảng .NET 10 (LTS)** với **Visual Studio Code**, tuân thủ đầy đủ khung bài thực hành chuẩn:
- Quản trị danh mục thể loại phim (`Genre`) và kho phim (`Movie`) với các luật kiểm tra dữ liệu tùy biến (`[CheckDateGreaterThanTodayAttribute]`, `[GenreAttribute]` dùng `int.TryParse`).
- Upload poster phim vào `wwwroot/images` bằng `IWebHostEnvironment.WebRootPath` + `Guid`; tự gán ảnh dự phòng `/images/no-image.jpg` khi tạo mới không chọn ảnh và giữ nguyên poster cũ khi chỉnh sửa (`Edit`) không tải ảnh mới.
- Hiển thị danh sách phim dạng lưới `col-md-4` (poster, Tiêu đề, Xếp hạng, Giá, Tóm tắt, Ngày phát hành, Thể loại, nút **Mua**) kèm tìm kiếm, lọc theo thể loại và sắp xếp.
- Xây dựng giỏ hàng lưu bằng **Session** (`IdleTimeout = 100 phút`), hỗ trợ thêm phim (`AddToCart`), tăng/giảm số lượng (`UpdateCartQuantity`), xóa phim (`RemoveFromCart`), tính tổng tiền kiểu `decimal(18,2)` và hiển thị `Summary.cshtml` trên thanh menu ở mọi trạng thái đăng nhập (đặt ngay sau thẻ `</ul>` của `_LoginPartial.cshtml`).
- Thanh toán đơn hàng (**Checkout**): kiểm tra thông tin giao hàng (`ShippingDetail`), lưu `HoaDon`, `ChiTietHoaDon`, `ShippingDetail` vào **SQL Server Somee**, gửi email xác nhận qua **SMTP Gmail (App Password)** bằng `EmailServiceNew` (đọc cấu hình từ `IConfiguration`), xóa Session `"HoaDon"` và trả về `CheckoutCompleted`.

---

## 3. Công nghệ sử dụng & Điểm mới trên .NET 10
- **Nền tảng:** `.NET 10.0 (LTS)` (`<TargetFramework>net10.0</TargetFramework>`, `<Nullable>disable</Nullable>`).
- **Kiến trúc Web:** ASP.NET Core MVC (`Program.cs` hợp nhất, `MapStaticAssets()` / `WithStaticAssets()`, route mặc định `{controller=Movies}/{action=Index}/{id?}`).
- **ORM & Cơ sở dữ liệu:** Entity Framework Core `10.0.*` (`Microsoft.EntityFrameworkCore.SqlServer`, `Microsoft.EntityFrameworkCore.Design`, `Microsoft.EntityFrameworkCore.Tools`), đã gỡ `Microsoft.EntityFrameworkCore.Sqlite`. Kết nối **Microsoft SQL Server 2025 Express** trên Somee (`PTUDW_88223020281.mssql.somee.com`, có `;TrustServerCertificate=True`).
- **Xác thực:** ASP.NET Core Identity (`--auth Individual`).
- **Session & JSON:** `AddSession` (100 phút), `UseSession`, `Microsoft.AspNetCore.Mvc.NewtonsoftJson` (`10.0.*`) với `ReferenceLoopHandling.Ignore`.
- **Giao diện:** Razor Views, Tag Helpers, **Bootstrap 5** (`data-bs-theme="dark"`) tông rạp chiếu hiện đại Đen/Charcoal – Xanh Electric/Cyan Blue, responsive tốt trên desktop và mobile.
- **Email SMTP:** `EmailServiceNew` gửi qua `smtp.gmail.com:587` (`EnableSsl = true`), xác thực bằng **Google App Password** đọc từ `Email:Address`, `Email:AppPassword` trong `appsettings.json` và mã hóa HTML bằng `WebUtility.HtmlEncode`.

---

## 4. Bộ dữ liệu mẫu Web Phim (SeedData)
Dự án đi kèm lớp `Data/SeedData.cs` (tự động nạp khi bảng trống sau `dotnet ef database update`, đồng thời loại bỏ sạch dữ liệu cũ không thuộc chủ đề phim) và 6 poster phim 2:3 đặt trong `wwwroot/images/`:

| STT | Thể loại (`Genre`) | Tên phim (`Movie.Title`) | Giá (VNĐ) | Xếp hạng | Poster trong `wwwroot/images/` |
|---:|---|---|---:|---:|---|
| 1 | Khoa học viễn tưởng | Hành Tinh Băng Giá: Khởi Nguyên | 145.000 | 4.9 | `poster-ice-planet.jpg` |
| 2 | Hành động – Phiêu lưu | Mật Danh Bóng Đêm | 125.000 | 4.8 | `poster-shadow-code.jpg` |
| 3 | Hoạt hình – Gia đình | Xưởng Chế Tạo Ước Mơ | 95.000 | 5.0 | `poster-dream-workshop.jpg` |
| 4 | Tâm lý – Trinh thám | Ký Ức Trong Mưa Sài Gòn | 110.000 | 4.7 | `poster-saigon-rain.jpg` |
| 5 | Khoa học viễn tưởng | Chiến Binh Cơ Khí 2099 | 155.000 | 4.9 | `poster-cyber-2099.jpg` |
| 6 | Hành động – Phiêu lưu | Hải Trình Đảo Sương Mù | 130.000 | 4.8 | `poster-mist-island.jpg` |

Ảnh dự phòng mặc định: `wwwroot/images/no-image.jpg` (và `noimage.jpg`).

---

## 5. Cấu trúc thư mục `ASP-CORE/`

```text
ASP-CORE/
├── README.md
├── SourceCode/
│   └── 88223020281_TranAnhKiet/
│       ├── 88223020281_TranAnhKiet.csproj
│       ├── Program.cs
│       ├── appsettings.example.json       # File mẫu (đưa lên GitHub, đã ẩn mật khẩu)
│       ├── appsettings.json               # Cấu hình thật cục bộ (đã chặn bởi .gitignore)
│       ├── Controllers/
│       │   ├── GenresController.cs
│       │   ├── HomeController.cs
│       │   └── MoviesController.cs
│       ├── Data/
│       │   ├── ApplicationDbContext.cs
│       │   ├── SeedData.cs
│       │   └── Migrations/
│       ├── Extension/
│       │   ├── EmailServiceNew.cs
│       │   └── SessionExtensions.cs
│       ├── Models/
│       │   ├── ChiTietHoaDon.cs
│       │   ├── ErrorViewModel.cs
│       │   ├── Genre.cs
│       │   ├── HoaDon.cs
│       │   ├── Movie.cs
│       │   └── ShippingDetail.cs
│       ├── Validation/
│       │   ├── CheckDateGreaterThanTodayAttribute.cs
│       │   └── GenreAttribute.cs
│       ├── Views/
│       │   ├── Genres/                    # Index, Create, Edit, Details, Delete
│       │   ├── Movies/                    # Index, Create, Edit, Details, Delete,
│       │   │                              # AddToCart, Summary, Checkout, CheckoutCompleted
│       │   └── Shared/                    # _Layout.cshtml, _LoginPartial.cshtml, ...
│       └── wwwroot/
│           ├── css/site.css
│           ├── js/site.js
│           └── images/                    # 6 poster phim + no-image.jpg + noimage.jpg
└── Report/
    ├── BaiTap_CaNhan_ASP_CORE_LMS.docx    # Báo cáo Word nộp LMS
    ├── Checklist_HinhMinhChung.md         # Danh mục đối chiếu [Hình x.y]
    ├── HuongDan_ChupAnh_ChiTiet.md        # Hướng dẫn chi tiết chụp từng ảnh
    └── images/                            # Thư mục ảnh minh chứng thực tế
```

---

## 6. Cấu hình CSDL & Gmail App Password (Bảo mật)

> **Không commit mật khẩu thật lên GitHub:** Tệp `appsettings.json` đã được chặn bởi `.gitignore`. Trên GitHub chỉ lưu `appsettings.example.json`.

1. Sao chép file cấu hình mẫu:
   ```powershell
   cd ASP-CORE/SourceCode/88223020281_TranAnhKiet
   Copy-Item appsettings.example.json appsettings.json
   ```
2. Điền chuỗi kết nối **SQL Server Somee** (giữ `;TrustServerCertificate=True`) và **Google App Password** (16 ký tự) vào `appsettings.json`:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "workstation id=<TEN_DB>.mssql.somee.com;packet size=4096;user id=<LOGIN_SOMEE>;pwd=<MAT_KHAU_SOMEE>;data source=<TEN_DB>.mssql.somee.com;persist security info=False;initial catalog=<TEN_DB>;TrustServerCertificate=True"
     },
     "Email": {
       "Address": "your-email@gmail.com",
       "AppPassword": "your-16-char-google-app-password"
     }
   }
   ```

---

## 7. Trình tự lệnh Terminal (Restore, Migration, Run & Publish)

### 7.1. Chạy từ mã nguồn dự án
```powershell
# 1. Kiểm tra .NET 10 SDK
dotnet --version
dotnet --list-sdks

# 2. Cài global tools .NET 10 (nếu máy chưa có)
dotnet tool install --global dotnet-ef --version 10.0.*
dotnet tool install --global dotnet-aspnet-codegenerator --version 10.0.*

# 3. Khôi phục NuGet packages & tin cậy HTTPS localhost
cd ASP-CORE/SourceCode/88223020281_TranAnhKiet
dotnet restore
dotnet dev-certs https --trust

# 4. Áp dụng Migration lên SQL Server Somee (hoặc nếu tạo lại từ đầu: xóa Data/Migrations rồi chạy migrations add InitialCreate)
dotnet ef database update

# 5. Chạy thử trên máy cá nhân
dotnet run --launch-profile https
```

### 7.2. Đóng gói Publish & Triển khai lên Somee (`http://anhkiet.somee.com`)
```powershell
cd ASP-CORE/SourceCode/88223020281_TranAnhKiet
dotnet publish -c Release -o ./publish
```
- Vào bên trong thư mục `publish`, chọn **toàn bộ file & thư mục con** (đảm bảo `web.config` ở thư mục gốc) rồi nén thành `publish.zip`.
- Trên **Somee → Managed products → Websites → `anhkiet.somee.com` → File manager**: xóa file cũ (`default.asp`), upload và giải nén `publish.zip`.
- Website công khai: **http://anhkiet.somee.com** (duy trì liên tục đến khi giảng viên công bố điểm chính thức).
