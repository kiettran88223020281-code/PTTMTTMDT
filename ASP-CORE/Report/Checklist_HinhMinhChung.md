# Danh sách kiểm tra Ảnh minh chứng Web Phim (`BaiTap_CaNhan_ASP_CORE_LMS.docx`)

> **Sinh viên:** Trần Anh Kiệt – **MSSV:** 88223020281  
> **Dự án:** `ASP-CORE/SourceCode/88223020281_TranAnhKiet` (**KietCinema – MvcMovie Store**)  
> **URL Public:** `http://anhkiet.somee.com`  
> **Lưu ý bảo mật:** Luôn **che mờ mật khẩu** ở các ảnh `3.4`, `4.1`, `4.6`, `9.1`.

| Mã hình | Nội dung cần chụp màn hình | Chú thích chuẩn trong báo cáo |
|---|---|---|
| **Hình 1.1** | Terminal chạy `dotnet --version` và `dotnet --list-sdks`, thấy dòng `10.0.405` | Kiểm tra phiên bản .NET 10 SDK trên máy cá nhân. |
| **Hình 2.1** | Terminal tạo/khôi phục và biên dịch dự án `88223020281_TranAnhKiet` (`Build succeeded`) | Khởi tạo và biên dịch thành công dự án ASP.NET Core MVC (.NET 10). |
| **Hình 2.2** | Hộp thoại *Security Warning* (nút Yes) khi chạy `dotnet dev-certs https --trust` | Tin cậy chứng chỉ bảo mật HTTPS trên localhost. |
| **Hình 2.3** | Terminal có dòng `Now listening on: https://localhost:xxxx` và trình duyệt mở localhost | Chạy thử ứng dụng ASP.NET Core MVC trên máy cá nhân. |
| **Hình 2.4** | `Program.cs` dòng `11–12`, khoanh đỏ `options.UseSqlServer(connectionString)` | Chuyển cấu hình `ApplicationDbContext` từ SQLite sang SQL Server. |
| **Hình 3.1** | Trang chủ `somee.com` gói Free .NET Hosting | Đăng ký gói Free .NET Hosting trên Somee.com. |
| **Hình 3.2** | Trang *MS SQL Databases* trên Somee (`PTUDW_88223020281`) | Giao diện quản lý cơ sở dữ liệu MS SQL trên Somee. |
| **Hình 3.3** | Form tạo database `PTUDW_88223020281` trên Somee | Thiết lập thông số khởi tạo CSDL SQL Server trên Somee. |
| **Hình 3.4** | Mục *Connection details* của `PTUDW_88223020281` (ẩn mật khẩu) | Thông tin kết nối SQL Server trên Somee (đã bảo mật mật khẩu). |
| **Hình 4.1** | `appsettings.json` với `DefaultConnection` có `;TrustServerCertificate=True` (**Che mật khẩu**) | Cấu hình chuỗi kết nối SQL Server trong `appsettings.json`. |
| **Hình 4.2** | Explorer thư mục `Data/Migrations` sau khi xóa migration SQLite của template | Tổ chức thư mục `Data/Migrations` chuẩn SQL Server. |
| **Hình 4.3** | Terminal chạy `dotnet ef database update` (`Build succeeded`, `Done.`) kèm `Data/Migrations` | Áp dụng Migration lên SQL Server Somee. |
| **Hình 4.4** | Trang `/Identity/Account/Register` đã điền email và mật khẩu | Đăng ký tài khoản người dùng mới qua ASP.NET Core Identity. |
| **Hình 4.5** | Trang *Register confirmation* có link *Click here to confirm your account* | Xác nhận kích hoạt tài khoản người dùng. |
| **Hình 4.6** | Hộp thoại *Connect to Server* trên SSMS điền `PTUDW_88223020281.mssql.somee.com` & tick *Trust server certificate* (**Che mật khẩu**) | Kết nối SSMS tới SQL Server trên Somee. |
| **Hình 4.7** | SSMS hiện bảng `dbo.AspNet*` và dữ liệu bảng `dbo.AspNetUsers` | Kiểm tra dữ liệu tài khoản người dùng trong SQL Server. |
| **Hình 5.1** | VS Code Explorer hiện đầy đủ `Controllers`, `Data`, `Extension`, `Models`, `Validation`, `Views`, `wwwroot` | Cấu trúc dự án Web Phim `88223020281_TranAnhKiet` trong VS Code. |
| **Hình 5.2** | `Data/ApplicationDbContext.cs` đủ 5 `DbSet`, không có gạch đỏ | Khai báo các tập thực thể `DbSet` trong `ApplicationDbContext.cs`. |
| **Hình 5.5** | File Migration `InitialCreate` với đoạn `CreateTable` của `Genres` và `Movies` (`decimal(18,2)`) | Nội dung Migration tạo bảng `Genres` và `Movies`. |
| **Hình 5.6** | SSMS hiển thị các bảng `dbo.Genres`, `dbo.Movies`, `dbo.HoaDons`, `dbo.ChiTietHoaDons`, `dbo.ShippingDetails` và dữ liệu 4 thể loại & 6 phim | Xác nhận đầy đủ bảng nghiệp vụ và dữ liệu phim trên SQL Server Somee. |
| **Hình 5.8** | `Program.cs` dòng `42–46` khoanh đỏ `controller=Movies`, `action=Index` | Cấu hình Route mặc định trỏ tới `Movies/Index`. |
| **Hình 6.2** | Trang `/Genres` hiển thị 4 thể loại phim (`Khoa học viễn tưởng`, `Hành động – Phiêu lưu`, `Hoạt hình – Gia đình`, `Tâm lý – Trinh thám`) | Quản lý danh sách thể loại phim (`GenresController`). |
| **Hình 7.1** | Explorer mở `wwwroot/images` thấy 6 poster phim + `no-image.jpg` + `noimage.jpg` | Tổ chức thư mục lưu trữ poster phim `wwwroot/images`. |
| **Hình 7.2** | `Views/Movies/Create.cshtml` khoanh đỏ `enctype="multipart/form-data"` và khối `PictureUpload` | Cấu hình biểu mẫu upload poster phim trong `Create.cshtml`. |
| **Hình 7.3** | Form `/Movies/Create` đã nhập thông tin một bộ phim mới và xem trước poster | Thêm mới phim kèm kiểm tra dữ liệu và upload poster. |
| **Hình 7.4** | Form `/Movies/Edit/{id}` hiển thị đường dẫn poster hiện tại `/images/poster-....jpg` | Chỉnh sửa phim giữ nguyên poster cũ khi không chọn ảnh mới. |
| **Hình 7.5** | Trang chi tiết phim `/Movies/Details/{id}` hiển thị poster và tóm tắt phim | Trang chi tiết phim hiển thị poster sắc nét từ `PicturePath`. |
| **Hình 7.6** | Trang chủ `/Movies/Index` dạng lưới `col-md-4` với tiêu đề `88223020281 – Trần Anh Kiệt`, 6 poster phim, giá, thể loại và nút `Mua` | Giao diện danh sách phim dạng lưới Bootstrap 5 responsive. |
| **Hình 8.2** | `Program.cs` khoanh `AddSession` (100 phút) và `app.UseSession()` | Đăng ký dịch vụ và middleware Session trong `Program.cs`. |
| **Hình 8.3** | `Extension/SessionExtensions.cs` kèm Explorer thấy thư mục `Extension` | Cài đặt `SessionExtensions` tuần tự hóa giỏ hàng bằng JSON. |
| **Hình 8.4** | Trang `/Movies/AddToCart/{id}` hiện giỏ hàng phim có số lượng, đơn giá, thành tiền, nút `Remove` và `Total` | Chức năng giỏ hàng Session tính chính xác thành tiền và tổng cộng. |
| **Hình 8.5** | `Views/Shared/_LoginPartial.cshtml` khoanh 2 dòng `@using` và dòng `PartialAsync` sau `</ul>` | Nhúng tóm tắt giỏ hàng `Summary.cshtml` vào `_LoginPartial.cshtml`. |
| **Hình 8.6** | Thanh menu hiện `"Giỏ hàng của bạn: n sản phẩm, ... đ"` và nút `Checkout` | Hiển thị tóm tắt giỏ hàng trực tiếp trên thanh điều hướng. |
| **Hình 9.1** | Trang *App passwords* của Google (**Che mật khẩu 16 ký tự**) | Khởi tạo Google App Password cho dịch vụ SMTP Gmail. |
| **Hình 9.2** | Trang `/Movies/Checkout` (*Check out now*) đã điền thông tin giao hàng và tóm tắt đơn phim | Biểu mẫu nhập thông tin giao hàng khi thanh toán. |
| **Hình 9.3** | Trang `CheckoutCompleted` (*Thanks!*) hiển thị mã hóa đơn và tổng tiền | Trang xác nhận hoàn tất đặt hàng phim. |
| **Hình 9.4** | SSMS hiển thị dữ liệu trong `dbo.HoaDons`, `dbo.ChiTietHoaDons`, `dbo.ShippingDetails` | Đối chiếu dữ liệu hóa đơn phim đã lưu trên SQL Server Somee. |
| **Hình 9.5** | Footer trang web hiển thị `© 2026 – 88223020281 – Trần Anh Kiệt` | Nhận diện cá nhân ở chân trang của website. |
| **Hình 10.1** | Terminal chạy `dotnet publish -c Release -o ./publish` và thư mục `publish` | Đóng gói phát hành ứng dụng ở cấu hình Release. |
| **Hình 10.2** | Thư mục `publish` có `web.config`, `wwwroot`, `88223020281_TranAnhKiet.dll` và `publish.zip` | Nén đúng cấu trúc bản publish để tải lên hosting Somee. |
| **Hình 10.3** | Trang *Websites* trên Somee (`anhkiet.somee.com`) | Quản lý website trên Somee Dashboard. |
| **Hình 10.6** | *File manager* trên Somee sau khi giải nén thấy `web.config`, `wwwroot`, `88223020281_TranAnhKiet.dll` | Cấu trúc tệp Web Phim trên máy chủ Somee sau khi giải nén. |
| **Hình 10.7** | Trình duyệt mở `http://anhkiet.somee.com` hiển thị danh sách 6 bộ phim từ SQL Server Somee | Website bán phim trực tuyến hoạt động công khai tại `http://anhkiet.somee.com`. |
| **Hình 11.1** | Repository GitHub Public `PTTMTTMDT` hiển thị thư mục `ASP-CORE/`, `SourceCode/88223020281_TranAnhKiet`, `Report/` và `README.md` | Tổ chức mã nguồn và tài liệu đầy đủ trên GitHub Public. |
