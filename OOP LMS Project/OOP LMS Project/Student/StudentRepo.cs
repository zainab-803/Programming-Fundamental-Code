using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_LMS_Project.Student
{
    public class StudentRepo
    {
        List<StudentModel> students = new List<StudentModel>();

        string studentPath = "students.txt";

        // LOAD STUDENT DATA
        public void LoadStudentData()
        {
            if (!File.Exists(studentPath))
            {
                File.Create(studentPath).Close();
                return;
            }

            StreamReader file = new StreamReader(studentPath);

            string line;
            students.Clear();

            while ((line = file.ReadLine()) != null)
            {
                string[] data = line.Split('|');

                if (data.Length >= 2)
                {
                    int rollNumber;

                    if (int.TryParse(data[0], out rollNumber))
                    {
                        StudentModel student = new StudentModel(rollNumber, data[1]);

                        if (data.Length >= 3 && data[2] != "")
                        {
                            string[] issuedBooks = data[2].Split(',');

                            for (int i = 0;  i < issuedBooks.Length && i < 3; i++)
                            {
                                if (issuedBooks[i] != "")
                                {
                                    student.IssueBook[student.BookCount]= issuedBooks[i];

                                    student.BookCount++;
                                }
                            }
                        }

                        students.Add(student);
                    }
                }
            }

            file.Close();
        }

        // SAVE STUDENT DATA
        public void SaveStudentData()
        {
            StreamWriter file = new StreamWriter(studentPath);

            foreach (StudentModel student in students)
            {
                file.Write(student.RollNumber + "|" + student.Name + "|");

                for (int i = 0; i < student.BookCount; i++)
                {
                    if (i > 0)
                    {
                        file.Write(",");
                    }

                    file.Write(student.IssueBook[i]);
                }

                file.WriteLine();
            }

            file.Close();
        }

        // FIND STUDENT
        public StudentModel FindStudent(int rollNumber)
        {
            foreach (StudentModel student in students)
            {
                if (student.RollNumber == rollNumber)
                {
                    return student;
                }
            }

            return null;
        }

        public StudentRepo()
        {
            LoadStudentData();
        }

        // ADD STUDENT
        public void AddStudent(StudentModel student)
        {
            if (FindStudent(student.RollNumber) == null)
            {
                students.Add(student);
                SaveStudentData();
            }
        }

        // GET ALL STUDENTS
        public List<StudentModel> GetAllStudents()
        {
            return students;
        }
    }
}
