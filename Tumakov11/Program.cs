using System;
using TumakovBuilding;
namespace Tumakov11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int acc1 = BankAccountFactory.CreateAccount();
            int acc2 = BankAccountFactory.CreateAccount(5000m);
            int acc3 = BankAccountFactory.CreateAccount(AccountType.Сберегательный);
            int acc4 = BankAccountFactory.CreateAccount(10000, AccountType.Текущий);
            BankAccountFactory.GetAccount(acc4).Deposit(3000);
            BankAccountFactory.GetAccount(acc2).Withdraw(800);
            BankAccountFactory.GetAccount(acc3).PrintInfo();
            BankAccountFactory.CloseAccount(acc2);
            BankAccountFactory.CloseAccount(9999);


            // Создание зданий через фабричные методы
            int building1 = Creator.CreateBuild(25.5, 9, 108, 3);
            int building2 = Creator.CreateBuild(50.0, 16, 160, 4);
            // Создаем здания для демонстрации методов
            Building demoBuilding1 = new Building(25.5, 9, 108, 3);
            Building demoBuilding2 = new Building(50.0, 16, 160, 4);
            demoBuilding1.PrintInfo();
            Console.WriteLine();
            demoBuilding2.PrintInfo();
            Console.WriteLine();
            // Демонстрация отдельных методов
            Console.WriteLine($"Высота этажа: {demoBuilding1.FloorHeight():F2} м");
            Console.WriteLine($"Квартир в подъезде: {demoBuilding1.ApartmentsPerEntrance()}");
            Console.WriteLine($"Квартир на этаже: {demoBuilding1.ApartmentsPerFloor()}");
            Console.WriteLine();
            // Попытка удалить существующее и несуществующее здание
            Creator.DeleteBuild(building1);
            Creator.DeleteBuild(9999); // несуществующее
            Console.WriteLine();
        }
    }
}
