public static class MenuSystem
{
    public static int drawMenu(string msg, string[] options, bool excludeReturn = false)
    {
        int selectedIndex = 0;
        ConsoleKey key;
        List<string> optionsList = options.ToList();

        if (!excludeReturn) optionsList.Add("Return");

        UI.drawHeader();
        Console.WriteLine($"{msg}\n");
        int menuStartLine = Console.CursorTop;

        do
        {
            Console.SetCursorPosition(0, menuStartLine);

            for (int i = 0; i < optionsList.Count; i++)
            {
                if (i == selectedIndex)
                {
                    Console.BackgroundColor = ConsoleColor.Gray;
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.WriteLine($"> {optionsList[i]}");
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine($"  {optionsList[i]}");
                }
            }

            key = Console.ReadKey(true).Key;

            if (key == ConsoleKey.UpArrow)
                selectedIndex = Math.Max(0, selectedIndex - 1);
            else if (key == ConsoleKey.DownArrow)
                selectedIndex = Math.Min(optionsList.Count - 1, selectedIndex + 1);

        } while (key != ConsoleKey.Enter);

        if (!excludeReturn && selectedIndex == optionsList.Count - 1) return -1; // To handle delete method

        return selectedIndex;
    }

    public static void Pause()
    {
        Console.WriteLine("\nPress any key to continue...");
        Console.ReadKey(true);
    }

    public static List<string> getMatches(List<string> allLines, string query)
    {
        return allLines.Skip(1) //Skip the CSV header
            .Where(line => line.Split(',')[0].Contains(query, StringComparison.OrdinalIgnoreCase)).ToList();
    }

    public static int selectFromMatches(List<string> matches, string query)
    {
        if (!matches.Any()) return -2;

        string[] menuOptions = matches
            .Select(m => $"{m.Split(',')[0]} ({m.Split(',')[1]})").ToArray();
        return MenuSystem.drawMenu($"Found {matches.Count} matches for '{query}':", menuOptions);
    }

    public static string getMaskedInput(ConsoleKeyInfo? initialKey = null)
    {
        List<char> input = new List<char>();

        if (initialKey.HasValue)
        {
            ConsoleKeyInfo k = initialKey.Value;
            if (!char.IsControl(k.KeyChar))
            {
                input.Add(k.KeyChar);
                Console.Write("*");
            }
        }

        while (true)
        {
            ConsoleKeyInfo keyInfo = Console.ReadKey(true);
            ConsoleKey key = keyInfo.Key;
            if (key == ConsoleKey.Enter)
            {
                Console.WriteLine();
                return new string(input.ToArray());
            }
            else if (key == ConsoleKey.Backspace && input.Count > 0)
            {
                input.RemoveAt(input.Count - 1);
                Console.Write("\b \b");
            }
            else if (!char.IsControl(keyInfo.KeyChar))
            {
                input.Add(keyInfo.KeyChar);
                Console.Write("*");
            }
        }
    }

        public static bool hasPassword(List<string> lines)
    {
        if (lines.Count <= 1)
        {
            Console.WriteLine("No passwords found.");
            MenuSystem.Pause();
            return false;
        }
        return true;
    }
}
