using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RepairShop.Application.Common.Interfaces;

namespace RepairShop.Web.Pages.Backup;

public class IndexModel : PageModel
{
    private readonly IBackupService _backupService;

    public IndexModel(IBackupService backupService)
    {
        _backupService = backupService;
    }

    public List<BackupFile> Backups { get; set; } = new();

    public class BackupFile
    {
        public string FilePath { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public long SizeInBytes { get; set; }
        public string SizeText => FormatSize(SizeInBytes);

        private static string FormatSize(long bytes)
        {
            if (bytes < 1024) return $"{bytes} B";
            if (bytes < 1024 * 1024) return $"{bytes / 1024.0:F1} KB";
            if (bytes < 1024 * 1024 * 1024) return $"{bytes / (1024.0 * 1024):F1} MB";
            return $"{bytes / (1024.0 * 1024 * 1024):F2} GB";
        }
    }

    [TempData]
    public string? SuccessMessage { get; set; }

    [TempData]
    public string? ErrorMessage { get; set; }

    public void OnGet()
    {
        LoadBackups();
    }

    private void LoadBackups()
    {
        var paths = _backupService.ListBackups();

        Backups = paths.Select(p =>
        {
            var fileInfo = new FileInfo(p);
            return new BackupFile
            {
                FilePath = p,
                FileName = Path.GetFileName(p),
                CreatedAt = fileInfo.CreationTime,
                SizeInBytes = fileInfo.Length
            };
        }).ToList();
    }

    public async Task<IActionResult> OnPostCreateAsync()
    {
        try
        {
            var path = await _backupService.CreateBackupAsync();
            TempData["SuccessMessage"] = $"بکاپ با موفقیت ساخته شد: {Path.GetFileName(path)}";
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"خطا در ساخت بکاپ: {ex.Message}";
        }
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostRestoreAsync(string filePath)
    {
        try
        {
            if (string.IsNullOrEmpty(filePath) || !System.IO.File.Exists(filePath))
            {
                TempData["ErrorMessage"] = "فایل بکاپ پیدا نشد.";
                return RedirectToPage();
            }

            await _backupService.RestoreBackupAsync(filePath);
            TempData["SuccessMessage"] = "دیتابیس با موفقیت بازیابی شد. لطفاً سیستم را مجدداً اجرا کنید.";
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"خطا در بازیابی: {ex.Message}";
        }
        return RedirectToPage();
    }

    public IActionResult OnPostDelete(string filePath)
    {
        try
        {
            _backupService.DeleteBackup(filePath);
            TempData["SuccessMessage"] = "فایل بکاپ با موفقیت حذف شد.";
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"خطا در حذف: {ex.Message}";
        }
        return RedirectToPage();
    }

    public IActionResult OnGetDownload(string filePath)
    {
        if (string.IsNullOrEmpty(filePath) || !System.IO.File.Exists(filePath))
            return NotFound();

        var fileName = Path.GetFileName(filePath);
        var contentType = "application/octet-stream";
        var bytes = System.IO.File.ReadAllBytes(filePath);

        return File(bytes, contentType, fileName);
    }
}