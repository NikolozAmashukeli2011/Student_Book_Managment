using Student_Book_Managment.Attributes;
using Student_Book_Managment.Exceptions;
using Student_Book_Managment.Helpers;
using Student_Book_Managment.Models.Books;
using System.Text.Json.Serialization;

namespace Student_Managment.Models
{
    internal class Student
    {
        public static readonly HashSet<char> grades = new HashSet<char>() { 'A', 'B', 'C', 'D', 'F' }; // set of chars which is used to prevent invalid grades via .contains().

        [HideInTable]
        public HashSet<Book> BorrowedBooks { get; set; } = []; // storing the set of books that this student has borrowed from the library.

        public int Id { get; set; }

        [HideInTable]
        public DateOnly BirthDate { get; init; }

        [JsonIgnore] // serializer ignores this property
        public int Age => CalculateAge(BirthDate); // => means run the code each time someone asks (gets).

        public string Email { get; set; } = string.Empty;

        [HideInTable]
        public string PasswordHash { get; private set; }

        [HideInTable]
        public string PasswordSalt { get; private set; }

        public string Name { get; set; } = string.Empty;
        public int RollNum { get; set; }
        private static int _Count = 0;

        [HideInTable] // attribute that goes on properties, which hides them from the table (UI/Printers/TablePrinter.cs).
        public static int Count
        {
            get
            {
                return _Count;
            }

            set
            {
                _Count = Math.Max(_Count, value);
            }
        }
        private char _grade;
        public char Grade
        {
            get
            {
                return _grade;
            }

            set
            {
                if (IsValidGrade(value))
                {
                    _grade = value;
                }
                else
                {
                    throw new GradeInvalidException();
                }
            }

        }

        // jsonSerializer ignores private constructors on default, which would cause an exception in my case, since i read from json files and create student objects.
        // JsonConstructor attribute tells jsonSerializer to use this constructor.
        [JsonConstructor] 

        // private constructor is for loading data from json files.
        private Student(int id, DateOnly birthDate, string name, int rollNum, char grade, string email, string passwordHash, string passwordSalt)
        {
            Id = id;
            Name = name;
            BirthDate = birthDate;
            RollNum = rollNum;
            Grade = grade;
            Email = email;
            PasswordHash = passwordHash;
            PasswordSalt = passwordSalt;
        }

        // register is for creating brand new students.
        public static Student Register(string password, DateOnly birthDate, string name, int rollNum, char grade, string email)
        {
            Count++; // increasing id count
            int id = Count; // setting id variable to count
            (string hash, string salt) = PasswordHasher.Create(password); // creating password hash and salt.
            Student student = new Student(id, birthDate, name, rollNum, grade, email, hash, salt); // returning new student.
            return student;
        }

        public static int CalculateAge(DateOnly date)
        {
            DateOnly today = DateOnly.FromDateTime(DateTime.Today); // storing todays date

            int age = today.Year - date.Year; // substracting birthdates year from todays year

            if(date.AddYears(age) > today) // if birthdate plus age is in the future, student has not had a birthday yet
            {
                age--; // so we substract
            }

            return age;
        }

        public bool PasswordIsValid(string password) => PasswordHasher.Verify(password, PasswordHash, PasswordSalt);

        public static bool IsValidGrade(char grade) => grades.Contains(grade); // preventing invalid grade arguments.

        public override string ToString()
        {
            return $"Id: {Id}, Name: {Name}, Age: {Age}, Roll Number: {RollNum}, Grade: {Grade}, Email: {Email}.\n";
        }
    }
}
