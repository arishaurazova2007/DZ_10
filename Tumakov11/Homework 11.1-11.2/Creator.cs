using System;
using System.Collections;
using TumakovBuilding;
namespace Tumakov11
{
    internal static class Creator
    {
        private static Hashtable buildings = new Hashtable();
        //ФАБРИЧНЫЕ МЕТОДЫ
        //создание здания без явного номера
        public static int CreateBuild(double height, int floors, int apartments, int entrances)
        {
            Building b = new Building(height, floors, apartments, entrances);
            buildings[b.BuildingNumber] = b;
            return b.BuildingNumber;
        }
        //создание здания с явным номером
        public static int CreateBuild(int number, double height, int floors, int apartments, int entrances)
        {
            Building b = new Building(number, height, floors, apartments, entrances);
            buildings[b.BuildingNumber] = b;
            return b.BuildingNumber;
        }
        //метод удаления здания
        public static bool DeleteBuild(int buildingNumber)
        {
            if (buildings.ContainsKey(buildingNumber))
            {
                buildings.Remove(buildingNumber);
                Console.WriteLine($"Здание {buildingNumber} удалено!");
                return true;
            }
            Console.WriteLine($"Здание {buildingNumber} не найдено!");
            return false;
        }
    }
}
