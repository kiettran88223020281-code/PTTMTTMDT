using Microsoft.EntityFrameworkCore;
using _88223020281_TranAnhKiet.Models;

namespace _88223020281_TranAnhKiet.Data;

public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("SeedData");
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        try
        {
            if (!await context.Database.CanConnectAsync())
            {
                return;
            }

            // Tự động làm sạch nếu CSDL còn lưu dữ liệu phụ kiện điện tử cũ
            var hasLegacyTechData = await context.Genres.AnyAsync(g =>
                g.Name.Contains("Bàn phím") ||
                g.Name.Contains("Case máy tính") ||
                g.Name.Contains("Chuột") ||
                g.Name.Contains("Linh kiện"));

            if (hasLegacyTechData)
            {
                context.ChiTietHoaDons.RemoveRange(context.ChiTietHoaDons);
                context.HoaDons.RemoveRange(context.HoaDons);
                context.Movies.RemoveRange(context.Movies);
                context.Genres.RemoveRange(context.Genres);
                await context.SaveChangesAsync();
            }

            if (await context.Genres.AnyAsync() || await context.Movies.AnyAsync())
            {
                return;
            }

            var gSciFi = new Genre { Name = "Khoa học viễn tưởng" };
            var gAction = new Genre { Name = "Hành động – Phiêu lưu" };
            var gAnimation = new Genre { Name = "Hoạt hình – Gia đình" };
            var gMystery = new Genre { Name = "Tâm lý – Trinh thám" };

            context.Genres.AddRange(gSciFi, gAction, gAnimation, gMystery);
            await context.SaveChangesAsync();

            var futureBase = DateTime.UtcNow.Date.AddMonths(2);

            var sampleMovies = new List<Movie>
            {
                new Movie
                {
                    Title = "Hành Tinh Băng Giá: Khởi Nguyên",
                    Summary = "Cuộc thám hiểm xuyên thiên hà của phi hành đoàn tàu Aurora nhằm giải mã tín hiệu cổ đại ẩn sâu dưới lớp băng vĩnh cửu ngoài rìa Hệ Mặt Trời.",
                    ReleaseDate = futureBase.AddDays(10),
                    Genre = gSciFi.ID.ToString(),
                    GenreID = gSciFi.ID,
                    Price = 145000m,
                    Rated = 4.9,
                    PicturePath = "/images/poster-ice-planet.jpg"
                },
                new Movie
                {
                    Title = "Mật Danh Bóng Đêm",
                    Summary = "Một đặc vụ an ninh mạng buộc phải chạy đua với thời gian qua 3 đại đô thị về đêm để ngăn chặn âm mưu đánh sập hệ thống lưới điện toàn cầu.",
                    ReleaseDate = futureBase.AddDays(16),
                    Genre = gAction.ID.ToString(),
                    GenreID = gAction.ID,
                    Price = 125000m,
                    Rated = 4.8,
                    PicturePath = "/images/poster-shadow-code.jpg"
                },
                new Movie
                {
                    Title = "Xưởng Chế Tạo Ước Mơ",
                    Summary = "Hành trình kỳ diệu của cô bé An và chú robot đồng hồ mini khám phá xưởng cơ khí phát sáng trên mây để tìm lại chiếc chìa khóa ký ức của gia đình.",
                    ReleaseDate = futureBase.AddDays(22),
                    Genre = gAnimation.ID.ToString(),
                    GenreID = gAnimation.ID,
                    Price = 95000m,
                    Rated = 5.0,
                    PicturePath = "/images/poster-dream-workshop.jpg"
                },
                new Movie
                {
                    Title = "Ký Ức Trong Mưa Sài Gòn",
                    Summary = "Một nhà báo trẻ tình cờ phát hiện cuốn nhật ký bỏ quên trong hiệu sách cũ, lần theo từng manh mối mở ra bí ẩn kéo dài suốt 20 năm giữa lòng thành phố về đêm.",
                    ReleaseDate = futureBase.AddDays(28),
                    Genre = gMystery.ID.ToString(),
                    GenreID = gMystery.ID,
                    Price = 110000m,
                    Rated = 4.7,
                    PicturePath = "/images/poster-saigon-rain.jpg"
                },
                new Movie
                {
                    Title = "Chiến Binh Cơ Khí 2099",
                    Summary = "Trong siêu đô thị neon năm 2099, một kỹ sư trẻ cùng chiến binh android sở hữu cảm xúc phải đứng lên bảo vệ ranh giới cuối cùng giữa con người và tập đoàn AI.",
                    ReleaseDate = futureBase.AddDays(34),
                    Genre = gSciFi.ID.ToString(),
                    GenreID = gSciFi.ID,
                    Price = 155000m,
                    Rated = 4.9,
                    PicturePath = "/images/poster-cyber-2099.jpg"
                },
                new Movie
                {
                    Title = "Hải Trình Đảo Sương Mù",
                    Summary = "Đoàn thám hiểm trẻ tuổi dong buồm vượt vùng biển phát quang bão tố để tìm kiếm hòn đảo huyền thoại chưa từng xuất hiện trên bất kỳ hải đồ hiện đại nào.",
                    ReleaseDate = futureBase.AddDays(40),
                    Genre = gAction.ID.ToString(),
                    GenreID = gAction.ID,
                    Price = 130000m,
                    Rated = 4.8,
                    PicturePath = "/images/poster-mist-island.jpg"
                }
            };

            context.Movies.AddRange(sampleMovies);
            await context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Chưa thể khởi tạo dữ liệu phim mẫu SeedData.");
        }
    }
}
