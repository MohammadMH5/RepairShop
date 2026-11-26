using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using RepairShop.Application.Common.Interfaces;

namespace RepairShop.Infrastructure.Backup;

public class BackupService : IBackupService
{
    private readonly string _connectionString;
    private readonly string _databaseName;
    private readonly string _backupFolder;
    private readonly ILogger<BackupService> _logger;

    public BackupService(
        IConfiguration configuration,
        ILogger<BackupService> logger)
    {
        _logger = logger;
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string not found.");

        // استخراج نام دیتابیس از Connection String
        var builder = new SqlConnectionStringBuilder(_connectionString);
        _databaseName = builder.InitialCatalog;

        // مسیر پوشه بکاپ
        _backupFolder = configuration["Backup:FolderPath"] ?? "Backups";
        Directory.CreateDirectory(_backupFolder);
    }

    public async Task<string> CreateBackupAsync(CancellationToken ct = default)
    {
        var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        var fileName = $"{_databaseName}_{timestamp}.bak";
        var fullPath = Path.GetFullPath(Path.Combine(_backupFolder, fileName));

        // استفاده از MASTER برای بکاپ
        var masterConnection = new SqlConnectionStringBuilder(_connectionString)
        {
            InitialCatalog = "master"
        }.ConnectionString;

        await using var conn = new SqlConnection(masterConnection);
        await conn.OpenAsync(ct);

        var sql = $@"
            BACKUP DATABASE [{_databaseName}]
            TO DISK = @path
            WITH FORMAT, INIT, NAME = @name, SKIP, NOREWIND, NOUNLOAD, STATS = 10";

        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@path", fullPath);
        cmd.Parameters.AddWithValue("@name", $"Backup of {_databaseName}");

        cmd.CommandTimeout = 300; // ۵ دقیقه

        await cmd.ExecuteNonQueryAsync(ct);

        _logger.LogInformation("Backup created: {Path}", fullPath);
        return fullPath;
    }

    public async Task RestoreBackupAsync(string backupFilePath, CancellationToken ct = default)
    {
        if (!File.Exists(backupFilePath))
            throw new FileNotFoundException("فایل بکاپ پیدا نشد", backupFilePath);

        var masterConnection = new SqlConnectionStringBuilder(_connectionString)
        {
            InitialCatalog = "master"
        }.ConnectionString;

        await using var conn = new SqlConnection(masterConnection);
        await conn.OpenAsync(ct);

        // ۱. قطع همه اتصالات به دیتابیس
        var killSql = $@"
            ALTER DATABASE [{_databaseName}] 
            SET SINGLE_USER WITH ROLLBACK IMMEDIATE;";
        await using (var killCmd = new SqlCommand(killSql, conn))
        {
            await killCmd.ExecuteNonQueryAsync(ct);
        }

        try
        {
            // ۲. ریستور
            var restoreSql = $@"
                RESTORE DATABASE [{_databaseName}]
                FROM DISK = @path
                WITH REPLACE, RECOVERY";

            await using (var restoreCmd = new SqlCommand(restoreSql, conn))
            {
                restoreCmd.Parameters.AddWithValue("@path", backupFilePath);
                restoreCmd.CommandTimeout = 600; // ۱۰ دقیقه
                await restoreCmd.ExecuteNonQueryAsync(ct);
            }
        }
        finally
        {
            // ۳. برگرداندن به حالت multi-user (حتماً اجرا بشه)
            var multiUserSql = $@"
                ALTER DATABASE [{_databaseName}] 
                SET MULTI_USER;";
            await using var multiCmd = new SqlCommand(multiUserSql, conn);
            try
            {
                await multiCmd.ExecuteNonQueryAsync(ct);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to set database back to MULTI_USER");
            }
        }

        _logger.LogWarning("Database restored from: {Path}", backupFilePath);
    }

    public IReadOnlyList<string> ListBackups()
    {
        if (!Directory.Exists(_backupFolder))
            return Array.Empty<string>();

        return Directory
            .GetFiles(_backupFolder, "*.bak")
            .OrderByDescending(File.GetCreationTime)
            .ToList();
    }

    public void DeleteBackup(string backupFilePath)
    {
        if (File.Exists(backupFilePath))
        {
            File.Delete(backupFilePath);
            _logger.LogInformation("Backup deleted: {Path}", backupFilePath);
        }
    }
}