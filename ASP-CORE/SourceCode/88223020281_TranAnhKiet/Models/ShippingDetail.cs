using System.ComponentModel.DataAnnotations;

namespace _88223020281_TranAnhKiet.Models;

public class ShippingDetail
{
    public int ID { get; set; }

    [Display(Name = "Tên")]
    [Required(ErrorMessage = "Vui lòng nhập họ và tên người nhận.")]
    public string Name { get; set; }

    [Display(Name = "Địa chỉ")]
    [Required(ErrorMessage = "Vui lòng nhập địa chỉ giao hàng.")]
    public string Address { get; set; }

    [Display(Name = "Email")]
    [Required(ErrorMessage = "Vui lòng nhập địa chỉ email.")]
    [EmailAddress(ErrorMessage = "Địa chỉ email không đúng định dạng.")]
    public string Email { get; set; }

    [Display(Name = "Mobile")]
    [Required(ErrorMessage = "Vui lòng nhập số điện thoại.")]
    [Phone(ErrorMessage = "Số điện thoại không hợp lệ.")]
    public string Mobile { get; set; }

    [Display(Name = "Ngày giao")]
    [DataType(DataType.Date)]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
    public DateTime ReleaseDate { get; set; } = DateTime.Today.AddDays(3);
}
