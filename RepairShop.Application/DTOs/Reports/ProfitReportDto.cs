namespace RepairShop.Application.DTOs.Reports;

public class ProfitReportDto
{
    public string PeriodTitle { get; set; } = string.Empty;   // «هفته اخیر» یا «آذر ۱۴۰۳»
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public string FromDateText { get; set; } = string.Empty;  // شمسی
    public string ToDateText { get; set; } = string.Empty;    // شمسی

    // خلاصه کل دوره
    public decimal TotalRevenue { get; set; }       // جمع درآمد
    public decimal TotalPartsCost { get; set; }     // جمع هزینه قطعات
    public decimal TotalLaborCost { get; set; }     // جمع دستمزد
    public decimal TotalProfit { get; set; }        // سود خالص = TotalRevenue - TotalPartsCost

    public int RepairsCount { get; set; }           // تعداد کل تعمیرات
    public int DeliveredCount { get; set; }         // تعداد تحویل داده شده

    // ریز روزانه
    public List<DailyProfitDto> DailyBreakdown { get; set; } = new();

    // ─── محاسبات کمکی برای نمایش ───

    /// <summary>میانگین درآمد هر تعمیر</summary>
    public decimal AverageRevenuePerRepair => RepairsCount > 0
        ? TotalRevenue / RepairsCount
        : 0;

    /// <summary>میانگین سود هر تعمیر</summary>
    public decimal AverageProfitPerRepair => RepairsCount > 0
        ? TotalProfit / RepairsCount
        : 0;
}