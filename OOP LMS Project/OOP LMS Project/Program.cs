using System;
using OOP_LMS_Project.Book;
using OOP_LMS_Project.Student;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_LMS_Project
{
    class Program
    {
        static void Main(string[] args)
        {
            BookUI adminUI = new BookUI();
            StudentUI studentUI = new StudentUI();

            int choice;

            while (true)
            {
                Console.Clear();

                Console.WriteLine("==========================================================");
                Console.WriteLine("========== WELCOME TO LIBRARY MANAGEMENT SYSTEM ==========");
                Console.WriteLine("==========================================================");

                Console.WriteLine("1. Admin Login");
                Console.WriteLine("2. Student Login");
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("3. Exit");
                Console.ForegroundColor = ConsoleColor.White;

                Console.Write("Enter Choice: ");
                choice = int.Parse(Console.ReadLine());

                if (choice < 1 || choice > 3)
                {
                    Console.WriteLine("Invalid Choice!");

                    Console.WriteLine("Press any key to continue...");

                    Console.ReadKey();
                }

                if (choice == 1)
                {
                    bool loginSuccess = false;
                    for (int i = 1; i <= 3; i++)
                    {
                        Console.Clear();

                        Console.WriteLine("========== ADMIN LOGIN ==========");

                        Console.Write("Enter Username: ");
                        string username = Console.ReadLine();

                        Console.Write("Enter Password: ");
                        string password = Console.ReadLine();

                        if (username == "admin" && password == "12345")
                        {
                            loginSuccess = true;
                            adminUI.AdminBookMenu();
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Invalid Username or Password!");
                            Console.ReadKey();
                        }
                    }
                    if (loginSuccess == false)
                    {
                        Console.WriteLine("Too Many Attempts!");
                        Console.WriteLine("Press any key to continue...");
                        Console.ReadKey();
                    }
                }
                else if (choice == 2)
                {
                    bool loginSuccess = false;
                    for (int i = 1; i <= 3; i++)
                    {
                        Console.Clear();

                        Console.WriteLine("========== STUDENT LOGIN ==========");

                        Console.Write("Enter Username: ");
                        string username = Console.ReadLine();

                        Console.Write("Enter Password: ");
                        string password = Console.ReadLine();

                        if (username == "student" && password == "12345")
                        {
                            loginSuccess = true;
                            studentUI.StudentBookMenu();
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Invalid Username or Password!");
                            Console.ReadKey();
                        }
                    }
                    if (loginSuccess == false)
                    {
                        Console.WriteLine("Too Many Attempts!");
                        Console.WriteLine("Press any key to continue...");
                        Console.ReadKey();
                    }
                }

                else if (choice == 3)
                {
                    Console.WriteLine("Thank you for using LMS!");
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
