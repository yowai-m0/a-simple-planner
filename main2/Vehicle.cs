using System;

namespace main2
{
    class Vehicle
    {
        public enum VehicleType
        {
            Машина,
            Велосипед,
            Автобус,
            Грузовик,
            Мотоцикл
        }

        private string Brand { get; set; }
        private int Speed { get; set; }
        private VehicleType Type { get; set; }

        public VehicleType GetVehicleType()
        {
            return Type; 
        }

        public int GetSpeed()
        {
            return Speed; 
        }

        public string GetBrand()
        {
            return Brand;
        }

        public Vehicle(string brand, int speed, VehicleType type)
        {
            Brand = brand;
            Speed = speed;
            Type = type;
        }
        public void GetDescription()
        {
            Console.WriteLine($"Это {Type} марки {Brand}. Max speed {Speed} км/ч");
        }
    }
}
