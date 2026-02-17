public static class PasswordHandler
{
    private static readonly string AppDataPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "VaultF"
    );

    public static readonly string PasswordFilePath = Path.Combine(AppDataPath, "passwords.csv");
    public static readonly string HashFilePath = Path.Combine(AppDataPath, "key.hash");
    public static readonly string SecretsFilePath = Path.Combine(AppDataPath, "secrets.config");

    public static void InitializeStorage()
    {
        // Ensure the folder exists
        if (!Directory.Exists(AppDataPath))
            Directory.CreateDirectory(AppDataPath);

        // Ensure the CSV exists with headers
        if (!File.Exists(PasswordFilePath))
            File.WriteAllText(PasswordFilePath, "Website,Username,Password" + Environment.NewLine);
    }

    public static List<string> getAllLines()
    {
        InitializeStorage();
        return File.ReadAllLines(PasswordFilePath).ToList();
    }

    public static void saveAllLines(List<string> lines)
    {
        // Check for headers and put them back if missing
        if (lines.Count == 0 || !lines[0].StartsWith("Website,"))
        {
            lines.Insert(0, "Website,Username,Password");
        }
        File.WriteAllLines(PasswordFilePath, lines);
    }

    public static void addEntry(string site, string user, string pass)
    {
        InitializeStorage();
        using (StreamWriter sw = new StreamWriter(PasswordFilePath, append: true))
        {
            sw.WriteLine($"{site},{user},{pass}");
        }
    }
}