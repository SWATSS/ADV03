using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedCSharp03.Class
{
    public class Book
    {
        public string ISBN { get; set; }
        public string Title { get; set; }
        public string[] Authors { get; set; }
        public DateTime PublicationDate { get; set; }
        public decimal Price { get; set; }

        public Book(string _ISBN, string _Title, string[] _Authors, DateTime _PublicationDate, decimal _Price)
        {
            ISBN = _ISBN;
            Title = _Title;
            Authors = _Authors;
            PublicationDate = _PublicationDate;
            Price = _Price;
        }

        public override string ToString()
        {
            string authorsList = "";

            foreach (string author in Authors)
            {
                authorsList += author + ", ";
            }

            if (authorsList.Length > 2)
                authorsList = authorsList.Substring(0, authorsList.Length - 2);

            return $"Title: {Title}, Authors: {authorsList}, ISBN: {ISBN}, Price: {Price}";
        }

    }
}
