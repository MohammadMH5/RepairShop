using System.Security.Cryptography;
using RepairShop.Application.Common.Interfaces;

namespace RepairShop.Infrastructure.Security;

public class PasswordHasher : IPasswordHasher
{
    private const int SaltSize = 16;         // 128 بیت
    private const int KeySize = 32;          // 256 بیت
    private const int Iterations = 100_000;
    private static readonly HashAlgorithmName Algorithm = HashAlgorithmName.SHA256;

    public string Hash(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
            throw new ArgumentException("رمز عبور نمی‌تواند خالی باشد", nameof(password));

        // تولید Salt تصادفی
        byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);

        // مشتق‌سازی کلید
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
            password,
            salt,
            Iterations,
            Algorithm,
            KeySize);

        // فرمت ذخیره: iterations.salt.hash (همه Base64)
        return $"{Iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
    }

    public bool Verify(string password, string hash)
    {
        if (string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(hash))
            return false;

        // جدا کردن اجزای هش
        var parts = hash.Split('.', 3);
        if (parts.Length != 3)
            return false;

        try
        {
            int iterations = int.Parse(parts[0]);
            byte[] salt = Convert.FromBase64String(parts[1]);
            byte[] expectedHash = Convert.FromBase64String(parts[2]);

            // محاسبه مجدد با همون salt و iterations
            byte[] actualHash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                iterations,
                Algorithm,
                expectedHash.Length);

            // مقایسه‌ی زمان-ثابت (جلوگیری از timing attack)
            return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
        }
        catch
        {
            return false;
        }
    }
}