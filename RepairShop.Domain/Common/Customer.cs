using RepairShop.Domain.Common;

namespace RepairShop.Domain.Entities;
public class Customer : BaseEntity
{
    public string FullName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string? Notes { get; set; }
    // Navigation
    public ICollection<Repair> Repairs { get; set; } = new List<Repair>();
}