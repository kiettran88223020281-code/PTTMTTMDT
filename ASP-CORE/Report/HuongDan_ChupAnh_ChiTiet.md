# Hướng Dẫn Chi Tiết Chụp Ảnh Minh Chứng Web Phim (`BaiTap_CaNhan_ASP_CORE_LMS.docx`)

> **Sinh viên:** Trần Anh Kiệt – **MSSV:** 88223020281  
> **Dự án:** `D:\Kiệt\Học\PTTMDT-Kiet\ASP_CORE_LMS\ASP-CORE\SourceCode\88223020281_TranAnhKiet`  
> **Website Public:** `http://anhkiet.somee.com` (**KietCinema – MvcMovie Store**)  
> **Thư mục lưu ảnh:** `D:\Kiệt\Học\PTTMDT-Kiet\ASP_CORE_LMS\ASP-CORE\Report\images\`  

---

## PHẦN A — 18 ẢNH THỰC TẾ ĐÃ CHỤP & NHÚNG SẴN VÀO FILE WORD (KHÔNG CẦN CHỤP LẠI)

Toàn bộ 18 ảnh dưới đây đã được chụp trực tiếp trên **Web Phim `http://anhkiet.somee.com`** & **Somee Dashboard**, lưu tại `ASP-CORE/Report/images/` và **nhúng sẵn vào báo cáo Word**:

- **Somee Dashboard (5 ảnh):** `Hinh_3_1.png`, `Hinh_3_2.png`, `Hinh_3_4.png` (ẩn mật khẩu), `Hinh_10_3.png`, `Hinh_10_6.png` (`88223020281_TranAnhKiet.dll`, `web.config`, `wwwroot`).
- **Web Phim `http://anhkiet.somee.com` (13 ảnh):** `Hinh_4_4.png` (Register), `Hinh_4_5.png` (Confirm), `Hinh_6_2.png` (4 thể loại phim `/Genres`), `Hinh_7_3.png` (Create phim), `Hinh_7_4.png` (Edit phim giữ poster cũ), `Hinh_7_5.png` (Details phim), `Hinh_7_6.png` (Trang chủ `88223020281 – Trần Anh Kiệt`), `Hinh_8_4.png` (Giỏ hàng 2 phim – `Total: 240,000 đ`), `Hinh_8_6.png` (Navbar `Giỏ hàng của bạn: 2 sản phẩm, 240,000 đ`), `Hinh_9_2.png` (Checkout), `Hinh_9_3.png` (`Thanks!` đơn `#2`), `Hinh_9_5.png` (Footer `© 2026 – 88223020281 – Trần Anh Kiệt`), `Hinh_10_7.png` (Lưới 6 poster phim trên Somee).

---

## PHẦN B — CÁC ẢNH BẠN TỰ CHỤP TRÊN MÁY (DÙNG `Win + Shift + S`, LƯU ĐÚNG TÊN VÀO `Report/images/`)

### Nhóm 1: VS Code & Terminal (mở `D:\Kiệt\Học\PTTMDT-Kiet\ASP_CORE_LMS` trong VS Code)
```powershell
cd "D:\Kiệt\Học\PTTMDT-Kiet\ASP_CORE_LMS\ASP-CORE\SourceCode\88223020281_TranAnhKiet"
```
- **`Hinh_1_1.png`:** Terminal chạy `dotnet --version` và `dotnet --list-sdks` (thấy `10.0.405`).
- **`Hinh_2_1.png`:** Terminal chạy `dotnet restore` và `dotnet build` (thấy `Build succeeded.`).
- **`Hinh_2_2.png`:** Terminal chạy `dotnet dev-certs https --trust` (chụp hộp thoại Security Warning / xác nhận chứng chỉ).
- **`Hinh_2_3.png`:** Terminal chạy `dotnet run --launch-profile https` (thấy `Now listening on: https://localhost:7174`) kèm trình duyệt mở localhost.
- **`Hinh_2_4.png`:** Mở `Program.cs` dòng `10–14`, **khoanh đỏ** `options.UseSqlServer(connectionString);`.
- **`Hinh_4_1.png`:** Mở `appsettings.json`, **CHE MỜ `pwd=...` và `AppPassword`**, để rõ `;TrustServerCertificate=True`.
- **`Hinh_4_2.png`:** Explorer mở `Data/Migrations` thấy `20261221121753_InitialCreate.cs`.
- **`Hinh_4_3.png`:** Terminal chạy `dotnet ef database update` thấy `Build succeeded.` và `Done.` kèm Explorer `Data/Migrations`.
- **`Hinh_5_1.png`:** Explorer mở rộng `Controllers`, `Data`, `Extension`, `Models`, `Validation`, `Views`, `wwwroot` của `88223020281_TranAnhKiet`.
- **`Hinh_5_2.png`:** Mở `Data/ApplicationDbContext.cs` (dòng `1–19`) thấy đủ 5 `DbSet` không gạch đỏ.
- **`Hinh_5_5.png`:** Mở `Data/Migrations/20261221121753_InitialCreate.cs` tại đoạn `CreateTable` của `Genres` & `Movies` (`decimal(18,2)`).
- **`Hinh_5_8.png`:** Mở `Program.cs` dòng `42–48`, **khoanh đỏ** `pattern: "{controller=Movies}/{action=Index}/{id?}"`.
- **`Hinh_7_1.png`:** Explorer mở `wwwroot/images` thấy 6 file `poster-*.jpg` + `no-image.jpg` + `noimage.jpg`.
- **`Hinh_7_2.png`:** Mở `Views/Movies/Create.cshtml`, **khoanh đỏ** dòng `25` (`enctype="multipart/form-data"`) và khối `PictureUpload` (dòng `84–91`).
- **`Hinh_8_2.png`:** Mở `Program.cs`, **khoanh đỏ** `AddSession` (dòng `18–21`) và `app.UseSession();` (dòng `39`).
- **`Hinh_8_3.png`:** Mở `Extension/SessionExtensions.cs` kèm Explorer thư mục `Extension`.
- **`Hinh_8_5.png`:** Mở `Views/Shared/_LoginPartial.cshtml`, **khoanh đỏ** dòng `2–3` (`@using`) và dòng `29` (`@await Html.PartialAsync` ngay sau `</ul>`).
- **`Hinh_10_1.png`:** Terminal chạy `dotnet publish -c Release -o ./publish` thấy `88223020281_TranAnhKiet -> ...\publish\`.
- **`Hinh_10_2.png`:** Windows File Explorer mở thư mục `publish` thấy `web.config`, `wwwroot`, `88223020281_TranAnhKiet.dll` và file `publish.zip`.

### Nhóm 2: SSMS (kết nối `PTUDW_88223020281.mssql.somee.com`, login `kiet8822`, tick `Trust server certificate`)
- **`Hinh_4_6.png`:** Hộp thoại *Connect to Server* đã điền thông tin & tick `Trust server certificate` (**che mật khẩu**).
- **`Hinh_4_7.png`:** Chuột phải `dbo.AspNetUsers` → *Select Top 1000 Rows* (đã có `kiet.88223020281@ueh.demo`).
- **`Hinh_5_6.png`:** Mở rộng `Tables` thấy 5 bảng nghiệp vụ và chạy `SELECT * FROM dbo.Genres; SELECT * FROM dbo.Movies;` (đã có 4 thể loại phim & 6 phim).
- **`Hinh_9_4.png`:** Chạy `SELECT * FROM dbo.HoaDons; SELECT * FROM dbo.ChiTietHoaDons; SELECT * FROM dbo.ShippingDetails;` (đã có đơn phim `#2` trị giá `240000.00`).

### Nhóm 3: Google App Password & GitHub Public
- **`Hinh_9_1.png`:** Tạo App Password tại `https://myaccount.google.com/apppasswords` (**CHE MỜ mật khẩu 16 ký tự**).
- **`Hinh_11_1.png`:** Sau khi đẩy `ASP-CORE/` lên GitHub Public (`https://github.com/kiettran88223020281-code/PTTMTTMDT`), chụp màn hình thư mục `ASP-CORE/`.

> Sau khi lưu đủ ảnh vào `ASP-CORE/Report/images/`, chỉ cần nhắn mình **`"nhúng hết vào word"`** để tự động nhúng toàn bộ ảnh mới vào file Word sạch đẹp!
