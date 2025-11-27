using System;
using Tumakov12.Exercise_12._1_12._2;
using Tumakov12.Homework_12._1_12._2;
using static Tumakov12.BankAccount2;
namespace Tumakov12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Упражнение12.1
            BankAccount acc1 = new BankAccount(1000);
            BankAccount acc2 = new BankAccount(1000);
            BankAccount acc3 = acc1;
            Console.WriteLine(acc1);
            Console.WriteLine(acc2);
            Console.WriteLine(acc3);
            //Сравнения
            Console.WriteLine($"acc1 == acc2 {acc1 == acc2}");// False
            Console.WriteLine($"acc1 != acc2 {acc1 != acc2}");// True
            Console.WriteLine($"acc1 == acc3 {acc1 == acc3}");// True
            Console.WriteLine($"acc1.Equals(acc2) {acc1.Equals(acc2)}");// False
            Console.WriteLine($"acc1.Equals(acc3) {acc1.Equals(acc3)}");// True

            //Упражнение12.2
            Rational r1 = new Rational(1, 2);
            Rational r2 = new Rational(3, 4);
            Console.WriteLine($"r1 = {r1}");
            Console.WriteLine($"r2 = {r2}");
            Console.WriteLine($"r1 + r2 = {r1 + r2}");
            Console.WriteLine($"r1 - r2 = {r1 - r2}");
            Console.WriteLine($"r1 * r2 = {r1 * r2}");
            Console.WriteLine($"r1 / r2 = {r1 / r2}");
            Console.WriteLine($"r1 < r2 {r1 < r2}");
            Console.WriteLine($"r1 <= r2 {r1 <= r2}");
            Console.WriteLine($"r1 > r2 {r1 > r2}");
            Console.WriteLine($"r1 >= r2 {r1 >= r2}");
            Console.WriteLine($"r1 == r2 {r1 == r2}");
            Console.WriteLine($"r1 != r2 {r1 != r2}");
            Rational r3 = ++r1;
            Console.WriteLine($"После ++r1: r1 = {r1}, r3 = {r3}");
            Rational r4 = --r2;
            Console.WriteLine($"После --r2: r2 = {r2}, r4 = {r4}");

            //Домашнее задание 12.1
            ComplexNumber a = new ComplexNumber(2, 3);
            ComplexNumber b = new ComplexNumber(1, -1);
            Console.WriteLine($"a = {a}");
            Console.WriteLine($"b = {b}");
            Console.WriteLine($"a + b = {a + b}");
            Console.WriteLine($"a - b = {a - b}");
            Console.WriteLine($"a * b = {a * b}");
            Console.WriteLine($"a == b ? {a == b}");

            //Домашнее задание 12.2
            Book[] arr =
            {
                new Book("Потомки солнца", "Хёнгён Сон", "АС"),
                new Book("Гоблин", "Ким Суен", "АСТ"),
                new Book("Король: Вечный монарх", "Ким Ынсук", "АСТ"),
                new Book("Вишнёный сад", "Чехов", "Светозар"),
            };
            Library lib = new Library(arr);

            Console.WriteLine("Сортировка по названию:");
            lib.Sort(delegate (Book aa, Book bb)
            {
                return aa.Title.CompareTo(bb.Title);
            });
            lib.Print();

            lib.Sort(delegate (Book aa, Book bb)
            {
                return aa.Author.CompareTo(bb.Author);
            });
            lib.Print();

            lib.Sort(delegate (Book aa, Book bb)
            {
                return aa.Publisher.CompareTo(bb.Publisher);
            });
            lib.Print();
        }
    }
}
