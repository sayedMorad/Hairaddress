using System;
using System.Security.Cryptography;
using System.Text;

public class EncryptionHelper
{
    private static readonly string EncryptionKey = "YourEncryptionKey123"; // يجب أن يكون طوله 16 أو 24 أو 32 حرفًا

    public static string Encrypt(string plainText)
    {
        // التأكد من أن المفتاح بالحجم الصحيح
        string validKey = GetValidKey(EncryptionKey);

        byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);
        using (Aes aes = Aes.Create())
        {
            aes.Key = Encoding.UTF8.GetBytes(validKey);
            aes.IV = new byte[16]; // تهيئة IV بـ 16 بايت (صفر)
            using (var encryptor = aes.CreateEncryptor(aes.Key, aes.IV))
            {
                byte[] encryptedBytes = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);
                return Convert.ToBase64String(encryptedBytes);
            }
        }
    }

    public static string Decrypt(string encryptedText)
    {
        // التأكد من أن المفتاح بالحجم الصحيح
        string validKey = GetValidKey(EncryptionKey);

        byte[] encryptedBytes = Convert.FromBase64String(encryptedText);
        using (Aes aes = Aes.Create())
        {
            aes.Key = Encoding.UTF8.GetBytes(validKey);
            aes.IV = new byte[16]; // تهيئة IV بـ 16 بايت (صفر)
            using (var decryptor = aes.CreateDecryptor(aes.Key, aes.IV))
            {
                byte[] plainBytes = decryptor.TransformFinalBlock(encryptedBytes, 0, encryptedBytes.Length);
                return Encoding.UTF8.GetString(plainBytes);
            }
        }
    }

    private static string GetValidKey(string key)
    {
        // إذا كان المفتاح أقصر من 16، 24، أو 32 حرفًا، قم بتعبئته
        if (key.Length < 16)
            return key.PadRight(16, '0'); // تعبئة المفتاح ليصبح 16 حرفًا
        else if (key.Length < 24)
            return key.PadRight(24, '0'); // تعبئة المفتاح ليصبح 24 حرفًا
        else if (key.Length < 32)
            return key.PadRight(32, '0'); // تعبئة المفتاح ليصبح 32 حرفًا
        else if (key.Length > 32)
            return key.Substring(0, 32); // تقصير المفتاح ليصبح 32 حرفًا
        return key;
    }
}