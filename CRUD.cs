using System.Text.RegularExpressions;

public static class CRUD
{
    public static void runCreate(string MasterKey)
    {
        UI.drawHeader();
        int choice = MenuSystem.drawMenu("You are about to create a new password entry. Do you want to continue?", new string[] { "Yes", "No" }, excludeReturn: true);
        if (choice == 1) return;

        UI.drawHeader();
        Console.Write("\nEnter website name: ");
        string site = Console.ReadLine() ?? "";
        Console.Write("Enter Username: ");
        string user = Console.ReadLine() ?? "";
        Console.Write("Enter Password (or press CTRL + G to generate a secure one): ");
        string pass;
        ConsoleKeyInfo firstKey = Console.ReadKey(true);

        if (firstKey.Modifiers.HasFlag(ConsoleModifiers.Control) && firstKey.Key == ConsoleKey.G)
        {
            pass = AuthSystem.generatePassword();
            Console.WriteLine($"\nGenerated Secure Password: {pass}");
        }

        else
        {
            pass = MenuSystem.getMaskedInput(firstKey);
        }

        string encryptedPass = PasswordEncryption.encrypt(pass, MasterKey);
        PasswordHandler.addEntry(site, user, encryptedPass);
        Console.WriteLine("\nSaved successfully!");
        MenuSystem.Pause();
    }

    public static void runRead(string MasterKey)
    {
        UI.drawHeader();
        List<string> lines = PasswordHandler.getAllLines();

        if (!MenuSystem.hasPassword(lines)) return;

        Console.CursorVisible = true;
        Console.WriteLine("Enter a website name to search for: ");
        string query = Console.ReadLine() ?? "";

        List<string> matches = MenuSystem.getMatches(lines, query);
        int choice = MenuSystem.selectFromMatches(matches, query);

        if (choice >= 0)
        {
            string[] data = matches[choice].Split(',');
            UI.drawHeader();
            Console.WriteLine($"SITE:     {data[0]}");
            Console.WriteLine($"USERNAME: {data[1]}");
            Console.WriteLine($"PASSWORD: {PasswordEncryption.decrypt(data[2], MasterKey)}");
            MenuSystem.Pause();
        }
    }

    public static void runUpdate(string MasterKey)
    {
        UI.drawHeader();
        Console.CursorVisible = true;
        List<string> lines = PasswordHandler.getAllLines();

        if (!MenuSystem.hasPassword(lines)) return;


        Console.Write("Search for a website name to update: ");
        string query = Console.ReadLine() ?? "";

        List<string> matches = MenuSystem.getMatches(lines, query);
        int choice = MenuSystem.selectFromMatches(matches, query);

        if (choice >= 0)
        {
            string originalLine = matches[choice];
            int lineIndex = lines.IndexOf(originalLine);

            string[] data = originalLine.Split(',');
            Console.WriteLine($"\nUpdating {data[0]}, username: {data[1]}");
            Console.Write("Enter new password (or press CTRL + G to generate a secure one): ");
            string pass;
            ConsoleKeyInfo firstKey = Console.ReadKey(true);

            if (firstKey.Modifiers.HasFlag(ConsoleModifiers.Control) && firstKey.Key == ConsoleKey.G)
            {
                pass = AuthSystem.generatePassword();
                Console.WriteLine($"\nGenerated Secure Password: {pass}");
            }

            else
            {
                pass = MenuSystem.getMaskedInput(firstKey);
            }

            string encryptedPass = PasswordEncryption.encrypt(pass, MasterKey);
            data[2] = encryptedPass;
            string updatedLine = string.Join(",", data);
            lines[lineIndex] = updatedLine;
            PasswordHandler.saveAllLines(lines);

            Console.WriteLine("\nUpdated successfully.");
            MenuSystem.Pause();
        }
    }

    public static void runDelete(string MasterKey)
    {
        UI.drawHeader();
        Console.CursorVisible = true;
        List<string> lines = PasswordHandler.getAllLines();

        if (!MenuSystem.hasPassword(lines)) return;

        Console.Write("Search for a website name to delete: ");
        string query = Console.ReadLine() ?? "";

        List<string> matches = MenuSystem.getMatches(lines, query);
        int choice = MenuSystem.selectFromMatches(matches, query);

        if (choice >= 0)
        {
            string lineToDelete = matches[choice];
            UI.drawHeader();
            Console.WriteLine("--- DELETE CONFIRMATION ---");

            choice = MenuSystem.drawMenu($"Are you sure you want to delete the entry for the website {matches[choice].Split(',')[0]}?", new string[] { "Yes", "No" }, excludeReturn: true);
            if (choice == 0)
            {
                lines.Remove(lineToDelete);
                PasswordHandler.saveAllLines(lines);
                Console.WriteLine("\nDeleted successfully.");
                MenuSystem.Pause();
            }
            else
            {
                Console.WriteLine("\nDeletion cancelled.");
                MenuSystem.Pause();
            }
        }
    }
}