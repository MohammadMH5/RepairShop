namespace RepairShop.Application.DTOs.Customers;

public class CustomerListItemDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public int RepairsCount { get; set; }
    public DateTime CreatedAt { get; set; }
}