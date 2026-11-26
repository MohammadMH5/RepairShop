using RepairShop.Domain.Enums;

namespace RepairShop.Application.DTOs.Repairs;

public class RepairListItemDto
{
    public int Id { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerPhone { get; set; } = string.Empty;
    public string DeviceType { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;

    public RepairStatus Status { get; set; }
    public string StatusText => Status switch
    {
        RepairStatus.Received => "دریافت شده",
        RepairStatus.InProgress => "در حال تعمیر",
        RepairStatus.Completed => "تکمیل شده",
        RepairStatus.Delivered => "تحویل داده شده",
        _ => "-"
    };

    public DateTime ReceivedDate { get; set; }
    public decimal TotalCost { get; set; }
}