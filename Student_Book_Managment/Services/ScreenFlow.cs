using Student_Book_Managment.Enums;
using Student_Book_Managment.Helpers.UI.Printers;
using Student_Book_Managment.Services.MenuActions;

namespace Student_Book_Managment.Services
{
    internal static class ScreenFlow
    {
        private static ROLES UserRole; // Storing the role result that was returned by PromptPrinter.SelectionPrinter called in RoleScreen method.
        private static MENU_ACTION[] AvaliableActions = []; // storing names of actions that user can run based on the role.
        private static MENU_ACTION ActionChoice; // variable storing the method user picked to run.
        private static ROLES[] roleChoices = [ROLES.Admin, ROLES.Student]; // storing role choices user can pick from selection prompt
        private static AUTH[] authChoices = [AUTH.Login, AUTH.Register, AUTH.Back]; // same here

        // method converting role enum values to markup for selection prompt
        private static string rolesConverter(ROLES role) => role switch
        {
            ROLES.Admin => "[bold yellow]Admin[/]",
            ROLES.Student => "[bold cyan]Student[/]",
            _ => role.ToString()
        };

        // auth enum item => markup
        private static string AuthOptionsConverter(AUTH option) => option switch
        {
            AUTH.Login => "[bold cyan]Login[/]",
            AUTH.Register => "[bold green]Register[/]",
            AUTH.Back => "[silver]Back[/]",
            _ => option.ToString()
        };

        public static SCREEN RoleScreen()
        {
            Session.CurrentStudent = null;
            // if user goes back to role screen, we log him out since you cant be logged in until you chose your role (Student).

            UserRole = PromptPrinter.SelectionPrinter(title: "Pick your role", choices: roleChoices, converter: rolesConverter);

            if (UserRole is ROLES.Student)
            {
                return SCREEN.Auth; // if user picked student role, we display authorizaton screen
            }
            else
            {
                return SCREEN.Menu; // else, the role is admin, so we just display menu screen
            }
        }

        public static SCREEN AuthScreen()
        {

            AUTH choice = PromptPrinter.SelectionPrinter(title: "What would you like to do?", choices: authChoices, converter: AuthOptionsConverter);

            // if user goes back from auth, we return role screen, since screen flow is
            // like this: role -> auth (if student role) -> menu (if valid auth or admin).
            if (choice is AUTH.Back) return SCREEN.Role;


            if (choice == AUTH.Login)
            {
                StudentMenuActions.Login();
            }
            else
            {
                StudentMenuActions.Register();
            }

            // we check if authentication succeeded with session.currentstudent since login/register methods return type is void, and they dont garauntee authentication since
            // user could input invalid credentials or pick "back" option
            if (Session.CurrentStudent is null)
            {
                return SCREEN.Auth; // if authentication failed, we return auth screen (login, register, back).
            }
            else
            {
                return SCREEN.Menu; // else, it succedded, so we return screen.menu
            }
        }

        public static SCREEN MenuScreen()
        {
            // we determine what actions user can role based on the role of the student, and those actions are stored inside menucatalog class
            AvaliableActions = UserRole is ROLES.Student ? MenuCatalog.StudentActions : MenuCatalog.AdminActions;

            ActionChoice = PromptPrinter.SelectionPrinter(title: "Pick your action", choices: AvaliableActions, converter: MenuCatalog.ToDisplayText, pageSize: AvaliableActions.Length);

            if (ActionChoice is MENU_ACTION.Exit)
            {
                return SCREEN.Exit;
            }
            else if (ActionChoice is MENU_ACTION.Back)
            {
                return SCREEN.Role; // if user chose to go back, we return role screen
            }
            else
            {
                MenuCatalog.ActionsMap[ActionChoice](); // if neither exit or back was picked, then the user wants to call the action displayed on menu screen, so we call it.
                return SCREEN.Menu; // and return menu once again since user didnt go back to previous screen or exited the program.
            }
        }

    }
}
