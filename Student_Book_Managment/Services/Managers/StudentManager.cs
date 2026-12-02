using Student_Book_Managment.DataHandlers;
using Student_Book_Managment.Exceptions;
using Student_Book_Managment.Helpers;
using Student_Book_Managment.Helpers.Printers;
using Student_Book_Managment.Helpers.Printers.TableStyles;
using Student_Book_Managment.Helpers.UI.Printers;
using Student_Book_Managment.Models.Books;
using Student_Managment.Models;

namespace Student_Book_Managment.Services.Managers
{
    static class StudentManager
    {
        private static readonly List<Student> studentsList = new List<Student>();
        public static IReadOnlyList<Student> GetAllStudents() => studentsList.AsReadOnly();
        private static readonly SortedList<char, List<Student>> BestGradeToStudentsMap = new SortedList<char, List<Student>>();
        private static readonly Dictionary<int, List<Student>> RollToStudentsMap = new Dictionary<int, List<Student>>();
        private static readonly Dictionary<int, Student> IdToStudentMap = new Dictionary<int, Student>();
        private static readonly Dictionary<string, Student> EmailToStudentMap = new Dictionary<string, Student>(StringComparer.OrdinalIgnoreCase);
        private static readonly string FilePath = Path.Combine(AppContext.BaseDirectory, "data", "students.json");

        public static void Initialize()
        {
            StudentStorageData data = JsonFIleStorage.Load<StudentStorageData>(FilePath);

            Student.Count = data.IdCount;

            foreach (Student s in data.Students)
            {
                AddToCollections(s);
            }
        }

        public static bool SaveAll() => JsonFIleStorage.Save(new StudentStorageData(studentsList, Student.Count), FilePath);

        private static void AddToCollections(Student s)
        {
            if (!BestGradeToStudentsMap.TryGetValue(s.Grade, out List<Student>? gradeStudents))
            {
                gradeStudents = new List<Student>();
                BestGradeToStudentsMap[s.Grade] = gradeStudents;
            }

            if (!RollToStudentsMap.TryGetValue(s.RollNum, out List<Student>? rollStudents))
            {
                rollStudents = new List<Student>();
                RollToStudentsMap[s.RollNum] = rollStudents;
            }

            gradeStudents.Add(s);
            rollStudents.Add(s);
            studentsList.Add(s);
            IdToStudentMap.Add(s.Id, s);
            EmailToStudentMap.Add(s.Email, s);
        }

        public static bool Login(string name, string password, string email)
        {
            // searching for Student object that has the same email as the one that is passed in by checking 
            // Email to student map dictionary, keyed by email, value being the student.
            if (EmailToStudentMap.TryGetValue(email, out Student? student))
            {
                // if the student object is found, we check if that student's property values match with the passed in ones (name & password).
                // checking if names match
                bool nameMatches = student.Name == name;

                // checking if passwords match via passwordhasher
                bool passwordMatches = PasswordHasher.Verify(password, student.PasswordHash, student.PasswordSalt);

                // if student's properties and the passed in values match, we log the student in by setting session.CurrentStudent to the student object, and return true.
                if (nameMatches && passwordMatches)
                {
                    Session.CurrentStudent = student;
                    return true;
                }
                else
                {
                    // if either one of the properties dont match with the passed in values, we return false.
                    return false;
                }
            }
            else
            {
                return false; // if student with the passed in email couldn't be found, it isn't valid, and we return false.
            }
        }

        public static bool ModifyGrade(Student student, char grade)
        {

            if (Student.IsValidGrade(grade))
            {
                if (student.Grade == grade) // if student's current grade is the same as the grade we are trying to replace with, we return false.
                {
                    return false;
                }

                char pastGrade = student.Grade; // storing the students past grade before updating it.
                student.Grade = grade; // modifying students grade with passed in grade.

                if (BestGradeToStudentsMap[pastGrade].Count == 1)
                {
                    BestGradeToStudentsMap.Remove(pastGrade); // if list of student's with the past grade is only one, that means that only student param is in that list, so we remove the kvp entirely.
                }
                else
                {
                    BestGradeToStudentsMap[pastGrade].Remove(student); // else, we remove the student from list of students keyed by past grade.
                }

                if (BestGradeToStudentsMap.TryGetValue(grade, out List<Student>? value)) // if key exists, add student to that list (value).
                {
                    value.Add(student);
                }
                else
                {
                    List<Student> students = [student];
                    BestGradeToStudentsMap.Add(grade, students); // otherwise create new kvp, key being the grade, value being new list of students containing the student.
                }

                SaveAll(); // saving to json files after modifying collection.
                return true;
            }
            else
            {
                throw new GradeInvalidException();
            }
        }

        public static void DisplayAllStudents()
        {
            if (studentsList.Count == 0)
            {
                MarkupPrinter.PrintError("There are no students.");
            }
            else
            {
                MarkupPrinter.PrintColoredHeader("STUDENTS", MethodStyles.DisplayStyles);

                foreach (Student student in studentsList)
                {
                    TablePrinter.PrintObj(student, MethodStyles.DisplayStyles);
                }
            }
        }

        public static void DisplayStudentsByGrade()
        {
            if (BestGradeToStudentsMap.Count == 0)
            {
                MarkupPrinter.PrintError("There are no students.");
            }
            else
            {
                MarkupPrinter.PrintColoredHeader("STUDENTS BY GRADE", MethodStyles.DisplayStyles);

                foreach ((char grade, List<Student> students) in BestGradeToStudentsMap)
                {
                    MarkupPrinter.PrintColoredHeader(grade.ToString(), MethodStyles.DisplayStyles);

                    foreach (Student student in students)
                    {
                        TablePrinter.PrintObj(student, MethodStyles.DisplayStyles);
                    }
                }
            }
        }

        public static bool FindStudentsByRollNum(int rollNum, out List<Student>? foundStudents)
        {
            bool rollFound = RollToStudentsMap.TryGetValue(rollNum, out List<Student>? foundList);
            foundStudents = null;

            if (rollFound)
            {
                if (foundList?.Count == 0)
                {
                    return false;
                }
                else
                {
                    foundStudents = foundList;
                    return true;
                }

            }
            else
            {
                return false;
            }
        }

        public static bool IsEmpty() => studentsList.Count == 0;
        public static bool EmailIsValid(string email) => EmailToStudentMap.ContainsKey(email);
        private static bool StudentExists(Student student) => EmailIsValid(student.Email);
        public static bool FindStudentById(int id, out Student? foundStudent) => IdToStudentMap.TryGetValue(id, out foundStudent);

        public static bool AddStudent(Student student)
        {
            if (StudentExists(student))
            {
                return false;
            }
            else
            {
                AddToCollections(student);
                SaveAll();
                return true;
            }
        }

        public static bool RemoveStudent(Student student)
        {
            if (StudentExists(student))
            {
                RemoveAllBorrowedBooks(student);

                BestGradeToStudentsMap[student.Grade].Remove(student);

                if (BestGradeToStudentsMap[student.Grade].Count is 0)
                {
                    BestGradeToStudentsMap.Remove(student.Grade);
                }

                studentsList.Remove(student);
                IdToStudentMap.Remove(student.Id);
                RollToStudentsMap[student.RollNum].Remove(student);

                if (RollToStudentsMap[student.RollNum].Count is 0)
                {
                    RollToStudentsMap.Remove(student.RollNum);
                }

                EmailToStudentMap.Remove(student.Email);

                return DataStore.SaveAll();
            }
            else
            {
                return false;
            }
        }

        public static bool RemoveAllStudents()
        {
            if (IsEmpty())
            {
                return false;
            }
            else
            {
                RemoveAllBorrowedBooks();

                studentsList.Clear();
                IdToStudentMap.Clear();
                BestGradeToStudentsMap.Clear();
                RollToStudentsMap.Clear();
                EmailToStudentMap.Clear();
                return DataStore.SaveAll();
            }
        }

        public static void RemoveAllBorrowedBooks()
        {
            foreach (Student s in studentsList)
            {
                foreach (Book b in s.BorrowedBooks)
                {
                    b.BorrowedByStudentId = null;
                }

                s.BorrowedBooks.Clear();
            }
        }

        //public static void RemoveAllBorrowedBooks(Student s)
        //{
        //    foreach (Book b in s.BorrowedBooks)
        //    {
        //        b.BorrowedByStudentId = null;
        //    }

        //    s.BorrowedBooks.Clear();
        //}

        public static void RemoveAllBorrowedBooks(Student s)
        {
            foreach (Book b in s.BorrowedBooks)
            {
                if (BookManager.GetBookById(b.Id, out Book? canonicalBook) && canonicalBook is not null)
                {
                    canonicalBook.BorrowedByStudentId = null;
                }

                b.BorrowedByStudentId = null;
                LibraryManager.ClearBorrower(b.Id);
            }

            s.BorrowedBooks.Clear();
        }

    }
}
