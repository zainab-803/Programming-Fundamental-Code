using System;
using OOP_LMS_Project.Student;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_LMS_Project.Book
{
    public class BookUI
    {
        BookService service = new BookService();
        StudentService studentService = new StudentService();

        // ADMIN BOOK MENU
        public void AdminBookMenu()
        {
            int choice;

            while (true)
            {
                Console.Clear();

                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine("========== ADMIN MENU ==========");
                Console.ForegroundColor = ConsoleColor.White;

                Console.WriteLine("1. Add Book");
                Console.WriteLine("2. View Books");
                Console.WriteLine("3. Search Book");
                Console.WriteLine("4. Issue Books");
                Console.WriteLine("5. Delete Book");
                Console.WriteLine("6. Update Book");
                Console.WriteLine("7. Check Availability");
                Console.WriteLine("8. Count Books");
                Console.WriteLine("9. View Student Records");
                Console.WriteLine("10. Return Books");
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("11. Exit");
                Console.ForegroundColor = ConsoleColor.White;

                Console.Write("Enter Choice: ");
                choice = int.Parse(Console.ReadLine());

                if (choice == 1)
                {
                    service.AddBook();
                    Console.ReadKey();
                }


                else if (choice == 2)
                {
                    service.ViewBooks();
                    Console.ReadKey();
                }


                else if (choice == 3)
                {
                    service.SearchBook();
                    Console.ReadKey();
                }


                else if (choice == 4)
                {
                    studentService.IssueBook();
                    Console.ReadKey();
                }


                else if (choice == 5)
                {
                    service.DeleteBook();
                    Console.ReadKey();
                }


                else if (choice == 6)
                {
                    service.UpdateBook();
                    Console.ReadKey();
                }


                else if (choice == 7)
                {
                    service.CheckAvailability();
                    Console.ReadKey();
                }


                else if (choice == 8)
                {
                    service.CountBooks();
                    Console.ReadKey();
                }


                else if (choice == 9)
                {
                    studentService.ViewStudentRecords();
                    Console.ReadKey();
                }


                else if(choice == 10)
                {
                    studentService.ReturnBook();
                    Console.ReadKey();
                }
                else if (choice == 11)
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid Choice!");
                    Console.ReadKey();
                }
            }
        }   
    }
}
