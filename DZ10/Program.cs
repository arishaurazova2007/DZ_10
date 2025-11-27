using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DZ10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //ЗАДАЧА1
            var students = File.ReadAllLines(@"..\..\TextFile1.txt").ToList();
            Console.Write("Название мероприятия: ");
            string eventName = Console.ReadLine();
            Console.Write("Дата: ");
            string date = Console.ReadLine();
            Console.Write("Сколько участников выбрать: ");
            int n;
            if (!int.TryParse(Console.ReadLine(), out n) || n <= 0)
            {
                Console.WriteLine("Неверное количество участников!");
                return;
            }
            // Случайный выбор участников
            var rnd = new Random();
            var selected = new List<string>();
            for (int i = 0; i < n; i++)
            {
                int index = rnd.Next(students.Count);
                selected.Add(students[index]);
            }
            using (var sw = new StreamWriter(@"..\..\TextFile2.txt", true))
            {
                sw.WriteLine($"{date};{eventName}");
                foreach (var s in selected)
                {
                    sw.WriteLine(s);
                }
                sw.WriteLine();
            }
            Console.WriteLine("Выбранные участники:");
            foreach (var s in selected)
                Console.WriteLine(s);


            //ЗАДАЧА 2
            // Список людей с хобби и их реакцией
            var people = new List<(string Name, string Hobby, string Reaction)>
            {
                ("Арина", "дорамы", "Скоро выйдет новая дорама!"),
                ("Алина", "танцы", "Ура! Я записалась на мастер-класс"),
                ("Маша", "фотографии", "На улице хорошая погода! Пойду фотографировать природу!")
            };
            // Пользователь вводит событие
            Console.Write("Введите событие: ");
            string evet = Console.ReadLine();
            Console.WriteLine("Реакции людей на событие:");
            foreach (var person in people)
            {
                // Если событие связано с хобби человека, показываем реакцию
                if (evet.Contains(person.Hobby))
                {
                    Console.WriteLine($"{person.Name} ({person.Hobby}): {person.Reaction}");
                }
            }
        }
    }
}
