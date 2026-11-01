using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_LMS_Project.Student
{
    public class StudentModel
    {
        public int RollNumber { get; set; }
        public string Name { get; set; }
        public string[] IssueBook { get; set; }
        public int BookCount { get; set; }

        public StudentModel()
        {
            RollNumber = 0;
            Name = "";
            IssueBook = new string[3];
            BookCount = 0;
        }

        public StudentModel(int rollNumber, string name)
        {
            RollNumber = rollNumber;
            Name = name;
            IssueBook = new string[3];
            BookCount = 0;
        }

        public void DisplayStudent()
        {
            Console.WriteLine("Roll Number: " + RollNumber);
            Console.WriteLine("Student Name: " + Name);
            Console.WriteLine("Issued Books:");

            if (BookCount == 0)
            {
                Console.WriteLine("No books currently issued.");
            }
            else
            {
                for (int i = 0; i < BookCount; i++)
                {
                    Console.WriteLine((i + 1) + ". " + IssueBook[i]);
                }
            }
        }
    }
}

