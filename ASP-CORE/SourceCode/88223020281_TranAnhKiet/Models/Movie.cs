using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using _88223020281_TranAnhKiet.Validation;

namespace _88223020281_TranAnhKiet.Models;

public class Movie
{
    public int ID { get; set; }

    [Display(Name = "Tiêu đề")]
    [Required(ErrorMessage = "Vui lòng nhập tiêu đề phim.")]
    [StringLength(200, MinimumLength = 3, ErrorMessage = "Tiêu đề phim phải từ 3 đến 200 ký tự.")]
    public string Title { get; set; }

    [Display(Name = "Tóm tắt")]
    [StringLength(int.MaxValue, MinimumLength = 3, ErrorMessage = "Nội dung tóm tắt phim tối thiểu 3 ký tự.")]
    public string Summary { get; set; }

    [Display(Name = "Ngày phát hành")]
    [DataType(DataType.Date)]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
    [CheckDateGreaterThanTodayAttribute]
    public DateTime ReleaseDate { get; set; }

    [StringLength(10)]
    [Display(Name = "Thể loại")]
    [GenreAttribute]
    public string Genre { get; set; }

    [ForeignKey("GenreObj")]
    [Display(Name = "Thể loại phim")]
    public int? GenreID { get; set; }

    public virtual Genre GenreObj { get; set; }

    [Display(Name = "Giá")]
    [Range(5000, double.MaxValue, ErrorMessage = "Giá phim tối thiểu là 5.000 VNĐ.")]
    [DisplayFormat(DataFormatString = "{0:0,000}")]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }

    [Display(Name = "Xếp hạng")]
    [Range(1, 5, ErrorMessage = "Xếp hạng phải nằm trong khoảng từ 1 đến 5.")]
    public double Rated { get; set; }

    public string PicturePath { get; set; }

    [NotMapped]
    [Display(Name = "Hình ảnh")]
    public IFormFile PictureUpload { get; set; }
}
