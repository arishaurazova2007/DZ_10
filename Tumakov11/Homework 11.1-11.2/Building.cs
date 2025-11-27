using System;
using System.Collections.Generic;
namespace TumakovBuilding
{
    internal class Building
    {
        private static int lastBuildingNumber = 1;
        public int BuildingNumber { get; private set; }
        public double Height { get; set; }
        public int Floors { get; set; }
        public int Apartments { get; set; }
        public int Entrances { get; set; }
        //Конструктор
        internal Building(double height, int floors, int apartments, int entrances)
        {
            BuildingNumber = GenerateBuildingNumber();
            Height = height;
            Floors = floors;
            Apartments = apartments;
            Entrances = entrances;
        }
        //Дополнительный internal конструктор с явным номером
        internal Building(int buildingNumber, double height, int floors, int apartments, int entrances)
        {
            BuildingNumber = buildingNumber;
            Height = height;
            Floors = floors;
            Apartments = apartments;
            Entrances = entrances;
        }
        private static int GenerateBuildingNumber()
        {
            return ++lastBuildingNumber;
        }
        // Методы
        public double FloorHeight()//высота этажа
        {
            return Height / Floors;
        }
        public int ApartmentsPerEntrance()//количество квартир в подъезде
        {
            return Apartments / Entrances;
        }
        public int ApartmentsPerFloor()//количество квартир на этаже
        {
            return Apartments / Floors;
        }
        public void PrintInfo()
        {
            Console.WriteLine($"Здание №{BuildingNumber}:");
            Console.WriteLine($"Высота: {Height} м, этажей: {Floors}, квартир: {Apartments}, подъездов: {Entrances}");
            Console.WriteLine($"Высота этажа: {FloorHeight():F2} м");
            Console.WriteLine($"Квартир в подъезде: {ApartmentsPerEntrance()}, квартир на этаже: {ApartmentsPerFloor()}");
        }
    }
}
