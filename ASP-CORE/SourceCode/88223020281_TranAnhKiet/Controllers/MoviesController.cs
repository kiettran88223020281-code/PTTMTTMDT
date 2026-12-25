using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using _88223020281_TranAnhKiet.Data;
using _88223020281_TranAnhKiet.Extension;
using _88223020281_TranAnhKiet.Models;

namespace _88223020281_TranAnhKiet.Controllers;

public class MoviesController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _env;
    private readonly IConfiguration _config;

    public MoviesController(ApplicationDbContext context, IWebHostEnvironment env, IConfiguration config)
    {
        _context = context;
        _env = env;
        _config = config;
    }

    // Lưu file ảnh poster phim vào wwwroot/images, trả về đường dẫn để lưu trong CSDL
    private async Task<string> SaveImageAsync(IFormFile file)
    {
        if (file == null || file.Length == 0) return null;

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" }.Contains(ext)) return null;

        var folder = Path.Combine(_env.WebRootPath, "images");
        Directory.CreateDirectory(folder);

        var fileName = Guid.NewGuid().ToString("N") + ext;
        using var stream = System.IO.File.Create(Path.Combine(folder, fileName));
        await file.CopyToAsync(stream);
        return "/images/" + fileName;
    }

    // GET: Movies
    public async Task<IActionResult> Index(string searchString, int? genreId, string sortOrder)
    {
        var query = _context.Movies
            .Include(m => m.GenreObj)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchString))
        {
            var keyword = searchString.Trim();
            query = query.Where(m =>
                m.Title.Contains(keyword) ||
                (m.Summary != null && m.Summary.Contains(keyword)) ||
                (m.GenreObj != null && m.GenreObj.Name.Contains(keyword)));
        }

        if (genreId.HasValue && genreId.Value > 0)
        {
            query = query.Where(m => m.GenreID == genreId.Value);
        }

        query = sortOrder switch
        {
            "price_asc" => query.OrderBy(m => m.Price),
            "price_desc" => query.OrderByDescending(m => m.Price),
            "rated_desc" => query.OrderByDescending(m => m.Rated),
            _ => query.OrderBy(m => m.ID)
        };

        ViewBag.Genres = await _context.Genres.OrderBy(g => g.ID).ToListAsync();
        ViewBag.SearchString = searchString;
        ViewBag.SelectedGenreId = genreId;
        ViewBag.SortOrder = sortOrder;
        ViewBag.TotalAllMovies = await _context.Movies.CountAsync();

        return View(await query.ToListAsync());
    }

    // GET: Movies/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var movie = await _context.Movies
            .Include(m => m.GenreObj)
            .FirstOrDefaultAsync(m => m.ID == id);
        if (movie == null)
        {
            return NotFound();
        }

        return View(movie);
    }

    // GET: Movies/Create
    public IActionResult Create()
    {
        ViewData["GenreID"] = new SelectList(_context.Genres, "ID", "Name");
        ViewBag.GenreList = _context.Genres.OrderBy(g => g.ID).ToList();
        return View();
    }

    // POST: Movies/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Movie movie)
    {
        if (ModelState.IsValid)
        {
            // Không upload thì dùng ảnh mặc định
            movie.PicturePath = await SaveImageAsync(movie.PictureUpload) ?? "/images/no-image.jpg";
            _context.Add(movie);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        ViewData["GenreID"] = new SelectList(_context.Genres, "ID", "Name", movie.GenreID);
        ViewBag.GenreList = _context.Genres.OrderBy(g => g.ID).ToList();
        return View(movie);
    }

    // GET: Movies/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var movie = await _context.Movies.FindAsync(id);
        if (movie == null)
        {
            return NotFound();
        }

        ViewData["GenreID"] = new SelectList(_context.Genres, "ID", "Name", movie.GenreID);
        ViewBag.GenreList = _context.Genres.OrderBy(g => g.ID).ToList();
        return View(movie);
    }

    // POST: Movies/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Movie movie)
    {
        if (id != movie.ID)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                var newPath = await SaveImageAsync(movie.PictureUpload);
                if (newPath != null)
                    movie.PicturePath = newPath;
                else if (string.IsNullOrEmpty(movie.PicturePath))
                    movie.PicturePath = "/images/no-image.jpg";

                _context.Update(movie);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MovieExists(movie.ID))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }

        ViewData["GenreID"] = new SelectList(_context.Genres, "ID", "Name", movie.GenreID);
        ViewBag.GenreList = _context.Genres.OrderBy(g => g.ID).ToList();
        return View(movie);
    }

    // GET: Movies/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var movie = await _context.Movies
            .Include(m => m.GenreObj)
            .FirstOrDefaultAsync(m => m.ID == id);
        if (movie == null)
        {
            return NotFound();
        }

        return View(movie);
    }

    // POST: Movies/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var movie = await _context.Movies.FindAsync(id);
        if (movie != null)
        {
            _context.Movies.Remove(movie);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // GET: Movies/Cart
    public ActionResult Cart()
    {
        var hoaDon = HttpContext.Session.Get<HoaDon>("HoaDon");
        return View("AddToCart", hoaDon);
    }

    // GET: Movies/AddToCart/5
    public ActionResult AddToCart(int id)
    {
        // Kiểm tra Id movie tồn tại hay không
        var movie = _context.Movies.Include(m => m.GenreObj).FirstOrDefault(x => x.ID == id);
        if (movie == null)
        {
            return RedirectToAction("Index");
        }

        var hoaDon = HttpContext.Session.Get<HoaDon>("HoaDon");

        // Kiểm tra phim đã có trong giỏ chưa
        var chiTietHoaDon = hoaDon.ChiTietHoaDons.FirstOrDefault(x => x.MaMovie == id);
        if (chiTietHoaDon == null)
        {
            chiTietHoaDon = new ChiTietHoaDon
            {
                MaMovie = id,
                MovieObj = movie,
                SoLuong = 1
            };
            hoaDon.ChiTietHoaDons.Add(chiTietHoaDon);
        }
        else
        {
            chiTietHoaDon.SoLuong++;
        }

        hoaDon.TongTien = hoaDon.ChiTietHoaDons.Sum(x => x.SoLuong * x.MovieObj.Price);
        HttpContext.Session.Set<HoaDon>("HoaDon", hoaDon);
        return View(hoaDon);
    }

    // GET: Movies/UpdateCartQuantity?maMovies=5&delta=1
    public ActionResult UpdateCartQuantity(int maMovies, int delta)
    {
        var hoaDon = HttpContext.Session.Get<HoaDon>("HoaDon");
        var chiTietHoaDon = hoaDon.ChiTietHoaDons.FirstOrDefault(x => x.MaMovie == maMovies);
        if (chiTietHoaDon != null)
        {
            chiTietHoaDon.SoLuong += delta;
            if (chiTietHoaDon.SoLuong <= 0)
            {
                hoaDon.ChiTietHoaDons.Remove(chiTietHoaDon);
            }
        }

        hoaDon.TongTien = hoaDon.ChiTietHoaDons.Sum(x => x.SoLuong * x.MovieObj.Price);
        HttpContext.Session.Set<HoaDon>("HoaDon", hoaDon);
        return View("AddToCart", hoaDon);
    }

    // GET: Movies/RemoveFromCart?maMovies=5
    public ActionResult RemoveFromCart(int maMovies)
    {
        var hoaDon = HttpContext.Session.Get<HoaDon>("HoaDon");
        var chiTietHoaDon = hoaDon.ChiTietHoaDons.FirstOrDefault(x => x.MaMovie == maMovies);
        if (chiTietHoaDon != null)
        {
            hoaDon.ChiTietHoaDons.Remove(chiTietHoaDon);
        }

        hoaDon.TongTien = hoaDon.ChiTietHoaDons.Sum(x => x.SoLuong * x.MovieObj.Price);
        HttpContext.Session.Set<HoaDon>("HoaDon", hoaDon);
        return View("AddToCart", hoaDon);
    }

    // GET: Movies/Checkout
    public ActionResult Checkout()
    {
        ViewBag.Cart = HttpContext.Session.Get<HoaDon>("HoaDon");
        return View(new ShippingDetail());
    }

    // POST: Movies/Checkout
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<ActionResult> Checkout(ShippingDetail detail)
    {
        var hoaDon = HttpContext.Session.Get<HoaDon>("HoaDon");
        if (hoaDon.ChiTietHoaDons.Count == 0)
        {
            ModelState.AddModelError("", "Sorry, your cart is empty!");
        }

        if (ModelState.IsValid)
        {
            // Lưu đơn hàng vào CSDL trên Somee
            var order = new HoaDon
            {
                NgayLap = DateTime.Now,
                TongTien = hoaDon.TongTien
            };
            foreach (var ct in hoaDon.ChiTietHoaDons)
            {
                order.ChiTietHoaDons.Add(new ChiTietHoaDon
                {
                    MaMovie = ct.MaMovie,
                    SoLuong = ct.SoLuong
                });
            }

            _context.HoaDons.Add(order);
            _context.ShippingDetails.Add(detail);
            await _context.SaveChangesAsync();

            // Soạn nội dung email (HtmlEncode để tránh chèn mã HTML)
            Func<string, string> enc = System.Net.WebUtility.HtmlEncode;
            StringBuilder body = new StringBuilder()
                .AppendLine("<p>A new movie order has been submitted at <b>KietCinema – MvcMovie (88223020281)</b></p><hr />")
                .AppendLine($"<p>Order ID: <b>#{order.MaHoaDon}</b></p>")
                .AppendLine("<p>Items:</p><ul>");

            foreach (var ct in hoaDon.ChiTietHoaDons)
            {
                var subtotal = ct.MovieObj.Price * ct.SoLuong;
                body.AppendLine($"<li>{ct.SoLuong} x {enc(ct.MovieObj.Title)} (subtotal: {subtotal:N0} VNĐ)</li>");
            }

            body.AppendLine("</ul>")
                .AppendLine($"<p>Total order value: <b>{hoaDon.TongTien:N0} VNĐ</b></p><hr />")
                .AppendLine($"<p>Ship to:<br/>{enc(detail.Name)}<br/>{enc(detail.Address)}<br/>{enc(detail.Mobile)}</p>");

            var gmail = _config["Email:Address"];
            var appPassword = _config["Email:AppPassword"];

            await EmailServiceNew.SendMailGoogleSmtp(
                gmail,
                detail.Email,
                "New order submitted!",
                body.ToString(),
                gmail,
                appPassword);

            HttpContext.Session.Remove("HoaDon");

            ViewBag.OrderId = order.MaHoaDon;
            ViewBag.CustomerName = detail.Name;
            ViewBag.CustomerEmail = detail.Email;
            ViewBag.OrderTotal = order.TongTien;

            return View("CheckoutCompleted");
        }

        ViewBag.Cart = hoaDon;
        return View(detail);
    }

    private bool MovieExists(int id)
    {
        return _context.Movies.Any(e => e.ID == id);
    }
}
