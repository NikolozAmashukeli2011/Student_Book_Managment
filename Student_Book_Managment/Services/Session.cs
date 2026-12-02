using Student_Managment.Models;

namespace Student_Book_Managment.Services
{
    internal static class Session
    {
        public static Student? CurrentStudent = null; // static class storing the current student, which is a student returned by login/register.
    }
}
