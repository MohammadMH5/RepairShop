using RepairShop.Domain.Common;

namespace RepairShop.Domain.Entities;
public class RepairPart : BaseEntity
{
    public int RepairId { get; set; }
    public string PartName { get; set; } = string.Empty;
    public int Quantity { get; set; } = 1;
    public decimal UnitPrice { get; set; }
    public decimal TotalPrice => Quantity * UnitPrice;
    // Navigation
    public Repair Repair { get; set; } = null!;
}