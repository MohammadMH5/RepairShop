using System.ComponentModel.DataAnnotations;
using RepairShop.Domain.Enums;

namespace RepairShop.Application.DTOs.Repairs;

public class CreateRepairDto
{
    [Required(ErrorMessage = "انتخاب مشتری الزامی است")]
    [Range(1, int.MaxValue, ErrorMessage = "مشتری نامعتبر است")]
    [Display(Name = "مشتری")]
    public int CustomerId { get; set; }

    [Required(ErrorMessage = "نوع دستگاه الزامی است")]
    [MaxLength(100, ErrorMessage = "نوع دستگاه حداکثر ۱۰۰ کاراکتر است")]
    [Display(Name = "نوع دستگاه")]
    public string DeviceType { get; set; } = string.Empty;

    [Required(ErrorMessage = "برند الزامی است")]
    [MaxLength(100, ErrorMessage = "برند حداکثر ۱۰۰ کاراکتر است")]
    [Display(Name = "برند")]
    public string Brand { get; set; } = string.Empty;

    [MaxLength(100, ErrorMessage = "مدل حداکثر ۱۰۰ کاراکتر است")]
    [Display(Name = "مدل")]
    public string? Model { get; set; }

    [Required(ErrorMessage = "شرح ایراد الزامی است")]
    [MaxLength(1000, ErrorMessage = "شرح ایراد حداکثر ۱۰۰۰ کاراکتر است")]
    [Display(Name = "ایراد دستگاه")]
    public string ProblemDescription { get; set; } = string.Empty;

    [Display(Name = "وضعیت")]
    public RepairStatus Status { get; set; } = RepairStatus.Received;

    [Range(0, 999999999, ErrorMessage = "دستمزد نامعتبر است")]
    [Display(Name = "دستمزد (تومان)")]
    public decimal LaborCost { get; set; }

    [MaxLength(1000, ErrorMessage = "یادداشت حداکثر ۱۰۰۰ کاراکتر است")]
    [Display(Name = "یادداشت")]
    public string? Notes { get; set; }

    public List<RepairPartDto> Parts { get; set; } = new();
}