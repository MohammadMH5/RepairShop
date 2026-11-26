using RepairShop.Application.DTOs.Reports;
using RepairShop.Domain.Enums;

namespace RepairShop.Application.Services.Interfaces;

public interface IReportService
{
    /// <summary>
    /// گزارش سود برای دوره مشخص (هفتگی/ماهانه/سالانه).
    /// </summary>
    Task<ProfitReportDto> GetProfitReportAsync(
        ReportPeriod period,
        CancellationToken ct = default);

    /// <summary>
    /// گزارش سود برای یک بازه دلخواه.
    /// </summary>
    Task<ProfitReportDto> GetProfitReportAsync(
        DateTime fromDate,
        DateTime toDate,
        CancellationToken ct = default);
}