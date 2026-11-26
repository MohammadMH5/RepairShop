using System.ComponentModel.DataAnnotations;

namespace RepairShop.Application.DTOs.Repairs;

public class RepairPartDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "نام قطعه الزامی است")]
    [MaxLength(100, ErrorMessage = "نام قطعه حداکثر ۱۰۰ کاراکتر است")]
    [Display(Name = "نام قطعه")]
    public string PartName { get; set; } = string.Empty;

    [Range(1, 1000, ErrorMessage = "تعداد باید بین ۱ تا ۱۰۰۰ باشد")]
    [Display(Name = "تعداد")]
    public int Quantity { get; set; } = 1;

    [Range(0, 999999999, ErrorMessage = "قیمت نامعتبر است")]
    [Display(Name = "قیمت واحد")]
    public decimal UnitPrice { get; set; }
}