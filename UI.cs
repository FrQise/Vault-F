public static class UI
{
    public static void drawHeader()
    {
        Console.CursorVisible = false;
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Cyan;

        Console.WriteLine(@"
 █████   █████                      ████   █████               ███████████
▒▒███   ▒▒███                      ▒▒███  ▒▒███               ▒▒███▒▒▒▒▒▒█
 ▒███    ▒███   ██████   █████ ████ ▒███  ███████              ▒███   █ ▒ 
 ▒███    ▒███  ▒▒▒▒▒███ ▒▒███ ▒███  ▒███ ▒▒▒███▒    ██████████ ▒███████   
 ▒▒███   ███    ███████  ▒███ ▒███  ▒███   ▒███    ▒▒▒▒▒▒▒▒▒▒  ▒███▒▒▒█   
  ▒▒▒█████▒    ███▒▒███  ▒███ ▒███  ▒███   ▒███ ███            ▒███  ▒    
    ▒▒███     ▒▒████████ ▒▒████████ █████  ▒▒█████             █████      
     ▒▒▒       ▒▒▒▒▒▒▒▒   ▒▒▒▒▒▒▒▒ ▒▒▒▒▒    ▒▒▒▒▒             ▒▒▒▒▒       ");

        Console.ResetColor();
        Console.WriteLine(new string('-', 74));
        Console.WriteLine(); 
    }

    public static void drawSplashScreen()
    {
        drawHeader();
        int width = 74; // Width of the ascii art
        string line1 = "FRQISE'S SECURE PASSWORD MANAGER";
        string line2 = "Version alpha 0.2\n";
        Console.ForegroundColor = ConsoleColor.Cyan;

        Console.WriteLine(line1.PadLeft((width + line1.Length) / 2).PadRight(width));
        Console.WriteLine(line2.PadLeft((width + line2.Length) / 2).PadRight(width));

        Console.ResetColor();
        Console.WriteLine(new string('-', width));
        Console.WriteLine();
    }
}