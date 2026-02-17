using System.Security.Cryptography;

public static class AuthSystem
{
    public static string runLogin()
    {
        string path = PasswordHandler.HashFilePath;
        PasswordHandler.InitializeStorage();

        if (!File.Exists(path))
        {
            return setupMasterPassword(path);
        }
        return authenticateUser(File.ReadAllText(path));
    }

    private static string setupMasterPassword(string path)
    {
        UI.drawHeader();
        Console.WriteLine("Welcome! No Master Password found.");
        Console.Write("Set your Master Password: ");

        string newKey = MenuSystem.getMaskedInput();

        string hashedKey = PasswordEncryption.hashForLogin(newKey);
        File.WriteAllText(path, hashedKey);

        Console.Clear();
        UI.drawHeader();
        Console.WriteLine("Master Password set successfully.");
        Console.WriteLine("You can now access the program.");

        MenuSystem.Pause();

        return newKey;
    }

    private static string authenticateUser(string savedHash)
    {
        int maxTries = 3;
        for (int tries = 1; tries <= maxTries; tries++)
        {
            UI.drawHeader();
            Console.Write("Enter your Master Password: ");
            string input = MenuSystem.getMaskedInput();

            if (PasswordEncryption.hashForLogin(input) == savedHash)
            {
                Console.WriteLine("Access granted.");
                return input;
            }

            int remaining = maxTries - tries;
            if (remaining > 0)
                Console.WriteLine($"Incorrect. {remaining} attempts left.");
        }

        Console.WriteLine("Too many incorrect attempts.");
        Environment.Exit(0);
        return "";
    }


    public static string generatePassword(int length = 16)
    {
        const string validChars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789!@#$%^&*()_+-=[]{}|;:,.<>?/";
        char[] password = new char[length];
        for (int i = 0; i < length; i++)
        {
            int randomIndex = RandomNumberGenerator.GetInt32(0, validChars.Length);
            password[i] = validChars[randomIndex];
        }
        return new string(password);
    }
}