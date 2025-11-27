using System;
namespace Tumakov12.Homework_12._1_12._2
{
    internal class Library
    {
        private Book[] books;

        public Library(Book[] books)
        {
            this.books = books;
        }

        public void Sort(BookCompare comparer)
        {
            for (int i = 0; i < books.Length - 1; i++)
                for (int j = i + 1; j < books.Length; j++)
                    if (comparer(books[i], books[j]) > 0)
                    {
                        var temp = books[i];
                        books[i] = books[j];
                        books[j] = temp;
                    }
        }
        public void Print()
        {
            foreach (var b in books)
                Console.WriteLine(b);
        }
    }
}
