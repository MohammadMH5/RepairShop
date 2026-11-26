using RepairShop.Domain.Common;

namespace RepairShop.Domain.Entities;
public class Admin : BaseEntity
{
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public DateTime? LastLoginAt { get; set; }
}