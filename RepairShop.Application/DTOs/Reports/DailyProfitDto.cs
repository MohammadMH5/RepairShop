namespace RepairShop.Application.DTOs.Reports;

public class DailyProfitDto
{
    public DateTime Date { get; set; }
    public string DateText { get; set; } = string.Empty;   // مثلاً "۱۴۰۳/۰۹/۰۵"

    public decimal Revenue { get; set; }       // درآمد کل آن روز
    public decimal PartsCost { get; set; }     // هزینه قطعات آن روز
    public decimal Profit { get; set; }        // سود خالص آن روز = Revenue - PartsCost

    public int RepairsCount { get; set; }      // تعداد تعمیرات آن روز
}