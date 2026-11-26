using System.Globalization;
using Microsoft.EntityFrameworkCore;
using RepairShop.Application.Common.Interfaces;
using RepairShop.Application.DTOs.Reports;
using RepairShop.Application.Services.Interfaces;
using RepairShop.Domain.Enums;

namespace RepairShop.Infrastructure.Services;

public class ReportService : IReportService
{
    private readonly IAppDbContext _db;
    private static readonly PersianCalendar _persian = new();

    public ReportService(IAppDbContext db)
    {
        _db = db;
    }

    // ═══════════════════════════════════════════
    //  گزارش برای دوره (هفتگی/ماهانه/سالانه)
    // ═══════════════════════════════════════════
    public async Task<ProfitReportDto> GetProfitReportAsync(
        ReportPeriod period,
        CancellationToken ct = default)
    {
        var (from, to, title) = CalculatePeriodRange(period);
        var report = await BuildReportAsync(from, to, ct);
        report.PeriodTitle = title;
        return report;
    }

    // ═══════════════════════════════════════════
    //  گزارش برای بازه دلخواه
    // ═══════════════════════════════════════════
    public async Task<ProfitReportDto> GetProfitReportAsync(
        DateTime fromDate,
        DateTime toDate,
        CancellationToken ct = default)
    {
        // نرمال‌سازی: از ابتدای روز تا انتهای روز
        var from = fromDate.Date;
        var to = toDate.Date.AddDays(1);

        var report = await BuildReportAsync(from, to, ct);
        report.PeriodTitle = "بازه دلخواه";
        return report;
    }

    // ═══════════════════════════════════════════
    //  محاسبه بازه بر اساس دوره
    // ═══════════════════════════════════════════
    private static (DateTime From, DateTime To, string Title) CalculatePeriodRange(
        ReportPeriod period)
    {
        var now = DateTime.Now;
        var today = now.Date;

        return period switch
        {
            ReportPeriod.Weekly => (
                // ۷ روز اخیر
                From: today.AddDays(-6),  // شامل امروز = ۷ روز
                To: today.AddDays(1),
                Title: "۷ روز اخیر"
            ),

            ReportPeriod.Monthly => (
                // از اول ماه شمسی جاری
                From: GetStartOfPersianMonth(today),
                To: today.AddDays(1),
                Title: GetPersianMonthName(today)
            ),

            ReportPeriod.Yearly => (
                // از اول سال شمسی جاری
                From: GetStartOfPersianYear(today),
                To: today.AddDays(1),
                Title: $"سال {_persian.GetYear(today)}"
            ),

            _ => (
                From: today.AddDays(-6),
                To: today.AddDays(1),
                Title: "۷ روز اخیر"
            )
        };
    }

    // ═══════════════════════════════════════════
    //  ساخت گزارش از روی بازه
    // ═══════════════════════════════════════════
    private async Task<ProfitReportDto> BuildReportAsync(
        DateTime from,
        DateTime to,
        CancellationToken ct)
    {
        // ۱. جمع‌بندی کلی
        var summary = await _db.Repairs
            .AsNoTracking()
            .Where(r => r.ReceivedDate >= from && r.ReceivedDate < to)
            .GroupBy(r => 1)
            .Select(g => new
            {
                TotalRevenue = g.Sum(r => r.TotalCost),
                TotalPartsCost = g.Sum(r => r.PartsCost),
                TotalLaborCost = g.Sum(r => r.LaborCost),
                RepairsCount = g.Count(),
                DeliveredCount = g.Count(r => r.Status == RepairStatus.Delivered)
            })
            .FirstOrDefaultAsync(ct);

        var report = new ProfitReportDto
        {
            FromDate = from,
            ToDate = to.AddDays(-1),   // برای نمایش، آخرین روز رو نشون می‌دیم نه بعدش
            FromDateText = ToPersianDate(from),
            ToDateText = ToPersianDate(to.AddDays(-1))
        };

        if (summary is not null)
        {
            report.TotalRevenue = summary.TotalRevenue;
            report.TotalPartsCost = summary.TotalPartsCost;
            report.TotalLaborCost = summary.TotalLaborCost;
            report.RepairsCount = summary.RepairsCount;
            report.DeliveredCount = summary.DeliveredCount;
            report.TotalProfit = summary.TotalRevenue - summary.TotalPartsCost;
        }

        // ۲. ریز روزانه
        var dailyData = await _db.Repairs
            .AsNoTracking()
            .Where(r => r.ReceivedDate >= from && r.ReceivedDate < to)
            .GroupBy(r => r.ReceivedDate.Date)
            .Select(g => new
            {
                Date = g.Key,
                Revenue = g.Sum(r => r.TotalCost),
                PartsCost = g.Sum(r => r.PartsCost),
                Count = g.Count()
            })
            .OrderBy(x => x.Date)
            .ToListAsync(ct);

        report.DailyBreakdown = dailyData
            .Select(d => new DailyProfitDto
            {
                Date = d.Date,
                DateText = ToPersianDate(d.Date),
                Revenue = d.Revenue,
                PartsCost = d.PartsCost,
                Profit = d.Revenue - d.PartsCost,
                RepairsCount = d.Count
            })
            .ToList();

        return report;
    }

    // ═══════════════════════════════════════════
    //  کمک‌کننده‌های تقویم شمسی
    // ═══════════════════════════════════════════
    private static DateTime GetStartOfPersianMonth(DateTime date)
    {
        int year = _persian.GetYear(date);
        int month = _persian.GetMonth(date);
        return _persian.ToDateTime(year, month, 1, 0, 0, 0, 0);
    }

    private static DateTime GetStartOfPersianYear(DateTime date)
    {
        int year = _persian.GetYear(date);
        return _persian.ToDateTime(year, 1, 1, 0, 0, 0, 0);
    }

    private static string GetPersianMonthName(DateTime date)
    {
        string[] months =
        {
            "فروردین", "اردیبهشت", "خرداد",
            "تیر", "مرداد", "شهریور",
            "مهر", "آبان", "آذر",
            "دی", "بهمن", "اسفند"
        };

        int year = _persian.GetYear(date);
        int month = _persian.GetMonth(date);
        return $"{months[month - 1]} {year}";
    }

    private static string ToPersianDate(DateTime date)
    {
        int year = _persian.GetYear(date);
        int month = _persian.GetMonth(date);
        int day = _persian.GetDayOfMonth(date);
        return $"{year:0000}/{month:00}/{day:00}";
    }
}