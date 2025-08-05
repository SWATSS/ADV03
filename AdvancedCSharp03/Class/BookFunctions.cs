using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedCSharp03.Class
{
    public static class BookFunctions
    {
        public static string GetTitle(Book B)
        {
            return B.Title;
        }

        public static string GetAuthors(Book B)
        {
            string result = "";
            foreach (string author in B.Authors)
            {
                result += author + ", ";
            }
            if (result.Length > 2)
                result = result.Substring(0, result.Length - 2);

            return result;
        }

        public static string GetPrice(Book B)
        {
            return B.Price.ToString("C");
        }
    }
}
