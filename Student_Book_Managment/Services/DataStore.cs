using Student_Book_Managment.Services.Managers;

namespace Student_Book_Managment.Services
{
    public static class DataStore
    {
        public static bool SaveAll() => StudentManager.SaveAll() & BookManager.SaveAll();
    }

}