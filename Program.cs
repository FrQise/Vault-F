main();

void main()
{
    UI.drawSplashScreen();
    string masterKey = AuthSystem.runLogin();
    bool running = true;
    while (running)
    {
        string[] mainOptions = { "Register new password", "Search for a password", "Update a password", "Delete a password", "Exit" };
        int choice = MenuSystem.drawMenu("", mainOptions, excludeReturn: true);

        switch (choice)
        {
            case 0: CRUD.runCreate(masterKey); break;
            case 1: CRUD.runRead(masterKey); break;
            case 2: CRUD.runUpdate(masterKey); break;
            case 3: CRUD.runDelete(masterKey); break;
            case 4: running = false; Console.CursorVisible = true; break;
        }
    }
}