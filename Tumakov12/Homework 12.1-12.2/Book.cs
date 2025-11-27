using System;
namespace Tumakov12.Homework_12._1_12._2
{
    internal class Book
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public string Publisher { get; set; }
        public Book(string title, string author, string publisher)
        {
            Title = title;
            Author = author;
            Publisher = publisher;
        }
        public override string ToString()
        {
            return $"{Title}, {Author}, {Publisher}";
        }
    }
}
