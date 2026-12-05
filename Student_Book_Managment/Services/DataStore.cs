using Student_Book_Managment.Services.Managers;

namespace Student_Book_Managment.Services
{
    public static class DataStore // separate class containing static method that saves all the changes (student and book). used in librarymaanger
    {
        public static bool SaveAll() => StudentManager.SaveAll() & BookManager.SaveAll() & LibraryManager.SaveAll();
    }

}