using Student_Book_Managment.Enums;
using Student_Book_Managment.Helpers.UI.Printers;
using Student_Book_Managment.Services.MenuActions;
using Student_Book_Managment.Services.MENUACTIONs;

namespace Student_Book_Managment.Services
{
    internal static class ScreenFlow
    {
        private static ROLES UserRole; // Storing the role result that was returned by PromptPrinter.SelectionPrinter called in RoleScreen method.
        private static MENUACTION[] AvaliableActions = []; // storing names of actions that user can run based on the role.
        private static MENUACTION ActionChoice; // variable storing the method user picked to run.


        private static ROLES[] roles = [ROLES.Admin, ROLES.Student];

        private static string rolesConverter(ROLES role) => role switch
        {
            ROLES.Admin => "[bold yellow]Admin[/]",
            ROLES.Student => "[bold cyan]Student[/]",
            _ => role.ToString()
        };

        public static SCREEN RoleScreen()
        {
            Session.CurrentStudent = null;

            UserRole = PromptPrinter.SelectionPrinter(title: "Pick your role", choices: roles, converter: rolesConverter);

            if (UserRole == ROLES.Student)
            {
                return SCREEN.Auth;
            }
            else
            {
                return SCREEN.Menu;
            }
        }

        private static string optionsConverter(AUTH option) => option switch
        {
            AUTH.Login => "Login",
            AUTH.Register => "Register",
            AUTH.Back => "Back",
            _ => option.ToString()
        };

        private static AUTH[] choices = [AUTH.Login, AUTH.Register, AUTH.Back];

        public static SCREEN AuthScreen()
        {

            AUTH choice = PromptPrinter.SelectionPrinter(title: "What would you like to do?", choices: choices, converter: optionsConverter);

            if (choice is AUTH.Back) return SCREEN.Role;


            if (choice == AUTH.Login)
            {
                StudentMenuActions.Login();
            }
            else
            {
                StudentMenuActions.Register();
            }

            if (Session.CurrentStudent is null)
            {
                return SCREEN.Auth;
            }
            else
            {
                return SCREEN.Menu;
            }
        }

        public static SCREEN MenuScreen()
        {
            AvaliableActions = UserRole == ROLES.Student ? MenuCatalog.StudentActions : MenuCatalog.AdminActions;

            ActionChoice = PromptPrinter.SelectionPrinter(title: "Pick your action", choices: AvaliableActions, converter: MenuCatalog.ToDisplayText, pageSize: AvaliableActions.Length);


            if (ActionChoice is MENUACTION.Exit)
            {
                return SCREEN.Exit;
            }
            else if (ActionChoice is MENUACTION.Back)
            {
                return SCREEN.Role;
            }
            else
            {
                MenuCatalog.Actions[ActionChoice]();
                return SCREEN.Menu;
            }

        }
    }
}
