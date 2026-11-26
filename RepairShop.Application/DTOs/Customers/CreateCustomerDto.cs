using System.ComponentModel.DataAnnotations;

namespace RepairShop.Application.DTOs.Customers;
public class CreateCustomerDto
{
    [Required(ErrorMessage = "نام و نام خانوادگی الزامی است")]
    [MaxLength(100, ErrorMessage = "نام حداکثر ۱۰۰ کاراکتر است")]
    [Display(Name = "نام و نام خانوادگی")]
    public string FullName { get; set; } = string.Empty;
    [Required(ErrorMessage = "شماره تماس الزامی است")]
    [MaxLength(20)]
    [RegularExpression(@"^0\d{10}$", ErrorMessage = "شماره باید با ۰ شروع و ۱۱ رقم باشد")]
    [Display(Name = "شماره تماس")]
    public string PhoneNumber { get; set; } = string.Empty;
    [MaxLength(300, ErrorMessage = "آدرس حداکثر ۳۰۰ کاراکتر است")]
    [Display(Name = "آدرس")]
    public string? Address { get; set; }
    [MaxLength(500, ErrorMessage = "یادداشت حداکثر ۵۰۰ کاراکتر است")]
    [Display(Name = "یادداشت")]
    public string? Notes { get; set; }
}