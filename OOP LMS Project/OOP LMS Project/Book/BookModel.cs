using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_LMS_Project.Book
{
    public class BookModel
    {
        public string name { get; set; }
        public int quantity { get; set; }
       

        public BookModel()
        {
            name = "";
            quantity = 0;
        }

        public BookModel(string bookName, int bookQuantity)
        {
            name = bookName;
            quantity = bookQuantity;
        }
    }
}
