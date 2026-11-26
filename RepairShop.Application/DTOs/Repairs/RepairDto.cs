using RepairShop.Domain.Enums;

namespace RepairShop.Application.DTOs.Repairs;

public class RepairDto
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerPhone { get; set; } = string.Empty;

    public string DeviceType { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public string? Model { get; set; }
    public string ProblemDescription { get; set; } = string.Empty;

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
    public DateTime? DeliveredDate { get; set; }

    public decimal PartsCost { get; set; }
    public decimal LaborCost { get; set; }
    public decimal TotalCost { get; set; }

    public string? Notes { get; set; }
    public List<RepairPartDto> Parts { get; set; } = new();
}