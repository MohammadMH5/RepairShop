namespace RepairShop.Application.Common.Interfaces;

public interface IBackupService
{
    /// <summary>
    /// یک فایل بکاپ می‌سازد و مسیر کامل فایل را برمی‌گرداند
    /// </summary>
    Task<string> CreateBackupAsync(CancellationToken ct = default);
    /// <summary>
    /// دیتابیس را از یک فایل بکاپ بازیابی می‌کند
    /// </summary>
    Task RestoreBackupAsync(string backupFilePath, CancellationToken ct = default);
    /// <summary>
    /// لیست فایل‌های بکاپ موجود را برمی‌گرداند
    /// </summary>
    IReadOnlyList<string> ListBackups();
    /// <summary>
    /// یک فایل بکاپ را حذف می‌کند
    /// </summary>
    void DeleteBackup(string backupFilePath);
}