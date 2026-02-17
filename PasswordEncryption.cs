using System.Security.Cryptography;

public static class PasswordEncryption
{
    private static byte[] passwordsalt;
    private static byte[] loginSalt;
    private static string configPath = PasswordHandler.SecretsFilePath;
    static PasswordEncryption()
    {
        PasswordHandler.InitializeStorage();

        if (File.Exists(configPath))
        {
            string[] config = File.ReadAllLines(configPath);
            passwordsalt = Convert.FromBase64String(config[0]);
            loginSalt = Convert.FromBase64String(config[1]);
        }
        else
        {
            passwordsalt = RandomNumberGenerator.GetBytes(32);
            loginSalt = RandomNumberGenerator.GetBytes(32);
            File.WriteAllLines(configPath, new string[] { Convert.ToBase64String(passwordsalt), Convert.ToBase64String(loginSalt) });
        }
    }

    private static byte[] generateKey(string input)
    {
        return Rfc2898DeriveBytes.Pbkdf2(input, passwordsalt, 100000, HashAlgorithmName.SHA256, 32);
    }

    public static string hashForLogin(string input)
    {
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(input, loginSalt, 100000, HashAlgorithmName.SHA256, 32);
        return Convert.ToBase64String(hash);
    }

    public static string encrypt(string plainText, string masterKey)
    {
        using Aes aes = Aes.Create();
        aes.Key = generateKey(masterKey);

        using MemoryStream ms = new MemoryStream();
        ms.Write(aes.IV, 0, aes.IV.Length);

        using CryptoStream cs = new CryptoStream(ms, aes.CreateEncryptor(), CryptoStreamMode.Write);

        using StreamWriter sw = new StreamWriter(cs);

        sw.Write(plainText);
        sw.Close();

        return Convert.ToBase64String(ms.ToArray());
    }

    public static string decrypt(string cipherText, string masterKey)
    {
        byte[] fullCipher = Convert.FromBase64String(cipherText);
        byte[] iv = new byte[16];
        Array.Copy(fullCipher, 0, iv, 0, 16);
        int cipherLength = fullCipher.Length - 16;
        byte[] cipher = new byte[cipherLength];
        Array.Copy(fullCipher, 16, cipher, 0, cipherLength);

        using Aes aes = Aes.Create();
        byte[] key = Rfc2898DeriveBytes.Pbkdf2(masterKey, passwordsalt, 100000, HashAlgorithmName.SHA256, 32);
        aes.Key = key;
        aes.IV = iv;
        using MemoryStream ms = new MemoryStream(cipher);
        using CryptoStream cs = new CryptoStream(ms, aes.CreateDecryptor(), CryptoStreamMode.Read);

        try
        {
            using StreamReader sr = new StreamReader(cs);
            return sr.ReadToEnd();
        }
        catch
        {
            return "[ERROR : Data Corruption or Integrity Issue, please check your Master Key]";
        }
    }

}