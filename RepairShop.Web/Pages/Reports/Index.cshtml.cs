using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RepairShop.Application.DTOs.Reports;
using RepairShop.Application.Services.Interfaces;
using RepairShop.Domain.Enums;

namespace RepairShop.Web.Pages.Reports;

public class IndexModel : PageModel
{
    private readonly IReportService _reportService;

    public IndexModel(IReportService reportService)
    {
        _reportService = reportService;
    }

    public ProfitReportDto Report { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public ReportPeriod Period { get; set; } = ReportPeriod.Weekly;

    public async Task OnGetAsync()
    {
        Report = await _reportService.GetProfitReportAsync(Period);
    }
}