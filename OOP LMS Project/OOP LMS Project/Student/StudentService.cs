using System;
using OOP_LMS_Project.Book;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_LMS_Project.Student
{
    public class StudentService
    {
        StudentRepo repo = new StudentRepo();
        BookRepo bookRepo = new BookRepo();

        // LOAD STUDENTS
        public void LoadStudents()
        {
            repo.LoadStudentData();
        }

        // FIND STUDENT
        public StudentModel FindStudent(int rollNumber)
        {
            return repo.FindStudent(rollNumber);
        }

        // GET ALL STUDENTS
        public List<StudentModel> GetAllStudents()
        {
            return repo.GetAllStudents();
        }

        // ADD STUDENT
        public bool AddStudent(StudentModel student)
        {
            if (student == null)
            {
                return false;
            }

            if (repo.FindStudent(student.RollNumber) != null)
            {
                return false;
            }

            repo.AddStudent(student);
            return true;
        }



        public bool IssueBook(StudentModel student, string bookName)
        {
            if (student == null || string.IsNullOrWhiteSpace(bookName))
            {
                return false;
            }

            // Load all books
            List<BookModel> books = bookRepo.LoadData();

            BookModel selectedBook = null;

            // Find book
            for (int i = 0; i < books.Count; i++)
            {
                if (books[i].name.ToLower() == bookName.ToLower())
                {
                    selectedBook = books[i];
                    break;
                }
            }

            // Check book exists
            if (selectedBook == null)
            {
                return false;
            }

            // Check quantity
            if (selectedBook.quantity <= 0)
            {
                return false;
            }

            // Find student
            StudentModel existingStudent = repo.FindStudent(student.RollNumber);

            if (existingStudent == null)
            {
                existingStudent = student;
            }
            else if (existingStudent.Name != student.Name)
            {
                return false;
            }

            // Check maximum 3 books
            if (existingStudent.BookCount >= 3)
            {
                Console.WriteLine("Student Already issued 3 books SO!");
                return false;
            }

            // Check duplicate book
            for (int i = 0; i < existingStudent.BookCount; i++)
            {
                if (existingStudent.IssueBook[i].ToLower() == bookName.ToLower())
                {
                    return false;
                }
            }

            // Issue book to student
            existingStudent.IssueBook[existingStudent.BookCount] = selectedBook.name;
            existingStudent.BookCount++;

            // Decrease book quantity
            selectedBook.quantity--;

            // Save data
            if (repo.FindStudent(student.RollNumber) == null)
            {
                repo.AddStudent(existingStudent);
            }
            else
            {
                repo.SaveStudentData();
            }

            bookRepo.SaveData(books);

            return true;
        }


        // ISSUE BOOK
        public void IssueBook()
        {
            Console.Clear();

            Console.WriteLine("======== ISSUE BOOK ========");
            int rollNumber;
            string studentName;
            string bookName;

            Console.Write("Enter Roll Number: ");
            rollNumber = int.Parse(Console.ReadLine());

            Console.Write("Enter Student Name: ");
            studentName = Console.ReadLine();

            Console.Write("Enter Book Name: ");
            bookName = Console.ReadLine();

            StudentModel student = new StudentModel(rollNumber, studentName);

            bool result = IssueBook(student, bookName);

            if (result)
            {
                Console.WriteLine("Book Issued Successfully!");
            }
            else
            {
                Console.WriteLine("Book could not be issued!");
            }
            
            repo.SaveStudentData();
            Console.ReadKey();
        }

        // RETURN BOOK
        public bool ReturnBook(int rollNumber, string bookName)
        {
            if (string.IsNullOrWhiteSpace(bookName))
            {
                return false;
            }

            // Find student
            StudentModel student = repo.FindStudent(rollNumber);

            if (student == null)
            {
                return false;
            }

            // Load books
            List<BookModel> books = bookRepo.LoadData();

            BookModel selectedBook = null;

            // Find book in library
            for (int i = 0; i < books.Count; i++)
            {
                if (books[i].name.ToLower() == bookName.ToLower())
                {
                    selectedBook = books[i];
                    break;
                }
            }

            if (selectedBook == null)
            {
                return false;
            }

            int bookIndex = -1;

            for (int i = 0; i < student.BookCount; i++)
            {
                if (student.IssueBook[i].ToLower() == bookName.ToLower())
                {
                    bookIndex = i;
                    break;
                }
            }

            if (bookIndex == -1)
            {
                return false;
            }
            for (int i = bookIndex; i < student.BookCount - 1; i++)
            {
                student.IssueBook[i] = student.IssueBook[i + 1];
            }

            student.BookCount--;

            student.IssueBook[student.BookCount] = "";

            selectedBook.quantity++;

            repo.SaveStudentData();
            bookRepo.SaveData(books);

            return true;
        }

        // RETURN BOOK
        public void ReturnBook()
        {
            Console.Clear();

            Console.WriteLine("======== RETURN BOOK ========");
            int rollNumber;
            string bookName;

            Console.Write("Enter Roll Number: ");
            rollNumber = int.Parse(Console.ReadLine());

            Console.Write("Enter Book Name: ");
            bookName = Console.ReadLine();

            bool result = ReturnBook(rollNumber, bookName);

            if (result)
            {
                Console.WriteLine("Book Returned Successfully!");
            }
            else
            {
                Console.WriteLine("Book Return Failed!");
            }
            Console.ReadKey();
        }


        public void ViewStudentRecords()
        {
            Console.Clear();

            Console.WriteLine("======== STUDENT RECORDS ========");

            List<StudentModel> students = repo.GetAllStudents();

            if (students.Count == 0)
            {
                Console.WriteLine("No student records found.");
            }
            else
            {
                for (int i = 0; i < students.Count; i++)
                {
                    Console.WriteLine();
                    students[i].DisplayStudent();
                }
            }

            Console.WriteLine();
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }

        public void ViewMyRecords(int rollNumber)
        {
            StudentModel student = repo.FindStudent(rollNumber);

            Console.Clear();
            Console.WriteLine("========== MY RECORDS ==========");

            if (student == null)
            {
                Console.WriteLine("Student record not found!");
                return;
            }

            Console.WriteLine("Roll Number: " + student.RollNumber);
            Console.WriteLine("Student Name: " + student.Name);

            Console.WriteLine("\nIssued Books:");

            if (student.BookCount == 0)
            {
                Console.WriteLine("You have not issued any books.");
            }
            else
            {
                for (int i = 0; i < student.BookCount; i++)
                {
                    Console.WriteLine((i + 1) + ". " + student.IssueBook[i]);
                }
            }

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        public void ViewMyRecordsMenu()
        {
            Console.Clear();

            Console.WriteLine("========== VIEW MY RECORDS ==========");

            Console.Write("Enter Your Roll Number: ");
            int rollNumber = Convert.ToInt32(Console.ReadLine());

            StudentService service = new StudentService();

            service.ViewMyRecords(rollNumber);
        }

    }
}
