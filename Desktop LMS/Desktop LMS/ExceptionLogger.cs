using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Desktop_LMS
{
    class ExceptionLogger
    {
        public static void Log(Exception ex)
        {
            string path = "Errors.txt";

            string error = "Date: " + DateTime.Now +
                           "\nError: " + ex.Message +
                           "\nDetails: " + ex.StackTrace +
                           "\n-----------------------------\n";

            File.AppendAllText(path, error);
        }
    }
}
