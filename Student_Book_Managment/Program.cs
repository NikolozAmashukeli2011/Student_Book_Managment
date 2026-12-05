using Student_Book_Managment.Enums;
using Student_Book_Managment.Services;
using Student_Book_Managment.Services.Managers;

StudentManager.Initialize(); // InitilizeAsync method reads the data from the json files asynchronously, and refills the collections of manager classes.
BookManager.Initialize();
LibraryManager.Initialize();

SCREEN screen = SCREEN.Role;

while (screen is not SCREEN.Exit)
{
    screen = screen switch
    {
        SCREEN.Role => ScreenFlow.RoleScreen(),
        SCREEN.Auth => ScreenFlow.AuthScreen(),
        SCREEN.Menu => ScreenFlow.MenuScreen(),
        _ => SCREEN.Exit
    };
}