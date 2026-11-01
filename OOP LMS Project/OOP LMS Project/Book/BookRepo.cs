using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_LMS_Project.Book
{
    class BookRepo
    {
        string path = "books.txt";


        public List<BookModel> LoadData()
        {
            List<BookModel> books = new List<BookModel>();

            if (!File.Exists(path) || new FileInfo(path).Length == 0)
            {
                StreamWriter writer = new StreamWriter(path);

                writer.WriteLine("Programming|5");
                writer.WriteLine("Database|3");
                writer.WriteLine("OOP|4");
                writer.WriteLine("Networking|2");
                writer.WriteLine("Mathematics|6");

                writer.Close();
            }

            StreamReader file = new StreamReader(path);

            string line;

            while ((line = file.ReadLine()) != null)
            {
                string[] data = line.Split('|');

                if (data.Length == 2)
                {
                    int quantity;

                    if(int.TryParse(data[1], out quantity))
                    {
                        BookModel book = new BookModel(data[0], quantity);
                        books.Add(book);
                    }
                }
            }

            file.Close();

            return books;
        }


        public void SaveData(List<BookModel> books)
        {
            StreamWriter file = new StreamWriter(path);
            
            for (int i = 0; i < books.Count; i++)
            {
                file.WriteLine(books[i].name + "|" + books[i].quantity);
            }

            file.Close();
        }
    }
}
