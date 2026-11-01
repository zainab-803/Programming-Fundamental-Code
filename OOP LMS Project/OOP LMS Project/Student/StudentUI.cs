using System;
using OOP_LMS_Project.Book;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_LMS_Project.Student
{
    public class StudentUI
    {
        BookService bookService = new BookService();
        StudentService studentService = new StudentService();


        public void StudentBookMenu()
        {
            int choice;

            while (true)
            {
                Console.Clear();

                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine("========== STUDENT MENU ==========");
                Console.ForegroundColor = ConsoleColor.White;

                Console.WriteLine("1. View Books");
                Console.WriteLine("2. Search Book");
                Console.WriteLine("3. Count Books");
                Console.WriteLine("4. First Book");
                Console.WriteLine("5. Last Book");
                Console.WriteLine("6. Available Books");
                Console.WriteLine("7. View Records");
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("8. Exit");
                Console.ForegroundColor = ConsoleColor.White;

                Console.Write("Enter Choice: ");
                choice = int.Parse(Console.ReadLine());

                if (choice == 1)
                {
                    bookService.ViewBooks();
                    Console.ReadKey();
                }
                else if (choice == 2)
                {
                    bookService.SearchBook();
                    Console.ReadKey();
                }
                else if (choice == 3)
                {
                    bookService.CountBooks();
                    Console.ReadKey();
                }
                else if (choice == 4)
                {
                    bookService.FirstBook();
                    Console.ReadKey();
                }
                else if (choice == 5)
                {
                    bookService.LastBook();
                    Console.ReadKey();
                }
                else if (choice == 6)
                {
                    bookService.AvailableBooks();
                    Console.ReadKey();
                }
                else if(choice == 7)
                {
                    studentService.ViewMyRecordsMenu();
                }
                else if (choice == 8)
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
