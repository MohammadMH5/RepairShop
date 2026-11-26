namespace RepairShop.Application.DTOs.Customers;

public class CustomerDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string? Notes { get; set; }
    public int RepairsCount { get; set; }
    public DateTime CreatedAt { get; set; }
}