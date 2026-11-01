using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_LMS_Project.Book
{
    class BookService
    {
        BookRepo repo = new BookRepo();
        List<BookModel> books = new List<BookModel>();

        public BookService()
        {
            books = repo.LoadData();
        }


        public void RefreshBooks()
        {
            books = repo.LoadData();
        }

        // ADD BOOK
        public void AddBook()
        {
            Console.Clear();
            Console.WriteLine("======== ADD BOOK ========");
            Console.Write("Enter Book Name: ");
            string name = Console.ReadLine();

            string[] words = name.Split(' ');

            for (int j = 0; j < words.Length; j++)
            {
                char first = words[j][0];
                first = char.ToUpper(first);
                words[j] = first + words[j].Substring(1);
            }

            name = string.Join(" ", words);

            name = name.Trim();

            for (int i = 0; i < books.Count; i++)
            {
                if (books[i].name.ToLower() == name.ToLower())
                {
                    Console.WriteLine("Book Already Exists!");
                    return;
                }
            }

            Console.Write("Enter Quantity: ");
            int quantity = int.Parse(Console.ReadLine());

            if (quantity <= 0)
            {
                Console.WriteLine("Invalid Quantity!");
                return;
            }

            books.Add(new BookModel(name, quantity));

            repo.SaveData(books);

            Console.WriteLine("Book Added Successfully!");
        }

        // VIEW BOOKS
        public void ViewBooks()
        {
            RefreshBooks();
            Console.Clear();
            Console.WriteLine("======== VIEW BOOK ========");
            if (books.Count == 0)
            {
                Console.WriteLine("No Books Available!");
                return;
            }

            for (int i = 0; i < books.Count; i++)
            {
                Console.WriteLine((i + 1) + ". " + books[i].name + " | " + books[i].quantity);
            }
        }

        // SEARCH BOOK
        public void SearchBook()
        {
            Console.Clear();
            Console.WriteLine("======== SEARCH BOOK ========");
            Console.Write("Enter Book Name: ");
            string name = Console.ReadLine();

            for (int i = 0; i < books.Count; i++)
            {
                if (books[i].name.ToLower() == name.ToLower())
                {
                    Console.WriteLine("Book Found!");
                    Console.WriteLine("Name: " + books[i].name);
                    Console.WriteLine("Quantity: " + books[i].quantity);
                    return;
                }
            }

            Console.WriteLine("Book Not Found!");
        }

        // DELETE BOOK
        public void DeleteBook()
        {
            Console.Clear();
            Console.WriteLine("======== DELETE BOOK ========");
            Console.Write("Enter Book Name: ");
            string name = Console.ReadLine();

            for (int i = 0; i < books.Count; i++)
            {
                if (books[i].name.ToLower() == name.ToLower())
                {
                    books.RemoveAt(i);
                    repo.SaveData(books);

                    Console.WriteLine("Book Deleted Successfully!");
                    return;
                }
            }

            Console.WriteLine("Book Not Found!");
        }

        // UPDATE BOOK 
        public void UpdateBook()
        {
            Console.Clear();
            Console.WriteLine("======== UPDATE BOOK ========");
            Console.Write("Enter Book Name: ");
            string name = Console.ReadLine();

            for (int i = 0; i < books.Count; i++)
            {
                if (books[i].name.ToLower() == name.ToLower())
                {
                    Console.Write("Enter New Book Name: ");
                    string Name = Console.ReadLine();

                    string[] words = Name.Split(' ');

                    for (int j = 0; j < words.Length; j++)
                    {
                        char first = words[j][0];
                        first = char.ToUpper(first);
                        words[j] = first + words[j].Substring(1);
                    }

                    Name = string.Join(" ", words);

                    Console.Write("Enter New Book Quantity: ");
                    int quantity = int.Parse(Console.ReadLine());

                    if (quantity < 0)
                    {
                        Console.WriteLine("Invalid Quantity!");
                        return;
                    }
                    books[i].name = Name;
                    books[i].quantity = quantity;
                    repo.SaveData(books);

                    Console.WriteLine("Book Updated!");
                    return;
                }
            }

            Console.WriteLine("Book Not Found!");
        }

        // CHECK AVAILABILITY
        public void CheckAvailability()
        {
            Console.Clear();
            Console.WriteLine("======== CHECK AVAILABILITY ========");
            for (int i = 0; i < books.Count; i++)
            {
                Console.WriteLine("Book: " + books[i].name);
                Console.WriteLine("Quantity: " + books[i].quantity);

                if (books[i].quantity > 0)
                {
                    Console.WriteLine("Available\n");
                }
                else
                {
                    Console.WriteLine("Not Available\n");
                }
            }
        }

        // COUNT BOOK TITLES
        public void CountBooks()
        {
            Console.Clear();

            Console.WriteLine("======== COUNT BOOK ========");

            Console.WriteLine("Total Book Titles: " + books.Count);
        }

        // FIRST BOOK
        public void FirstBook()
        {
            Console.Clear();
            Console.WriteLine("======== FIRST BOOK ========");
            if (books.Count > 0)
            {
                Console.WriteLine("First Book: " + books[0].name);
            }
            else
            {
                Console.WriteLine("No Books Available!");
            }
        }

        // LAST BOOK
        public void LastBook()
        {
            Console.Clear();
            Console.WriteLine("======== LAST BOOK ========");
            if (books.Count > 0)
            {
                Console.WriteLine("Last Book: " + books[books.Count - 1].name);
            }
            else
            {
                Console.WriteLine("No Books Available!");
            }
        }

        // AVAILABLE BOOKS
        public void AvailableBooks()
        {
            Console.Clear();
            bool found = false;
            Console.WriteLine("======== AVAILABLE BOOK ========");
            for (int i = 0; i < books.Count; i++)
            {
                if (books[i].quantity > 0)
                {
                    Console.WriteLine(books[i].name + " | Quantity: " + books[i].quantity);

                    found = true;
                }
            }

            if (!found)
            {
                Console.WriteLine("No Available Books!");
            }
        }
    }
}
