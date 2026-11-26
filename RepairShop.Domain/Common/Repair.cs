using RepairShop.Domain.Common;
using RepairShop.Domain.Enums;
namespace RepairShop.Domain.Entities;
public class Repair : BaseEntity
{
    public int CustomerId { get; set; }
    public string DeviceType { get; set; } = string.Empty;        // نوع دستگاه
    public string Brand { get; set; } = string.Empty;             // برند
    public string? Model { get; set; }                            // مدل
    public string ProblemDescription { get; set; } = string.Empty; // ایراد دستگاه
    public RepairStatus Status { get; set; } = RepairStatus.Received;
    public DateTime ReceivedDate { get; set; } = DateTime.UtcNow;
    public DateTime? DeliveredDate { get; set; }
    // هزینه‌ها (دستی توسط مغازه‌دار)
    public decimal PartsCost { get; set; }       // جمع هزینه قطعات
    public decimal LaborCost { get; set; }       // دستمزد
    public decimal TotalCost { get; set; }       // هزینه کل (ذخیره‌شده)
    public string? Notes { get; set; }
    // Navigation
    public Customer Customer { get; set; } = null!;
    public ICollection<RepairPart> RepairParts { get; set; } = new List<RepairPart>();
}