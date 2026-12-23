using System;

namespace Lab20_Part1_Virtual
{
    class Place
    {
        protected string name;
        protected int area;

        public Place(string name, int area)
        {
            this.name = name;
            this.area = area;
        }

        public virtual void Show()
        {
            Console.WriteLine($"Место: {name}, площадь: {area} км^2");
        }
    }

    class Region : Place
    {
        protected string country;

        public Region(string name, int area, string country) : base(name, area)
        {
            this.country = country;
        }

        public override void Show()
        {
            Console.WriteLine($"Область: {name}, страна: {country}, площадь: {area} км^2");
        }
    }

    class City : Place
    {
        protected string regionName;
        protected int population;

        public City(string name, int area, string regionName, int population) : base(name, area)
        {
            this.regionName = regionName;
            this.population = population;
        }

        public override void Show()
        {
            Console.WriteLine($"Город: {name}, область: {regionName}, население: {population}, площадь: {area} км^2");
        }
    }

    class Megapolis : City
    {
        protected int districtsCount;

        public Megapolis(string name, int area, string regionName, int population, int districtsCount)
            : base(name, area, regionName, population)
        {
            this.districtsCount = districtsCount;
        }

        public override void Show()
        {
            Console.WriteLine($"Мегаполис: {name}, область: {regionName}, население: {population}, округов: {districtsCount}, площадь: {area} км^2");
        }
    }

    class Address : Place
    {
        protected string cityName;
        protected string street;
        protected int house;

        public Address(string name, int area, string cityName, string street, int house) : base(name, area)
        {
            this.cityName = cityName;
            this.street = street;
            this.house = house;
        }

        public override void Show()
        {
            Console.WriteLine($"Адрес: {name}, г. {cityName}, ул. {street}, д. {house}, площадь: {area} м^2");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Place[] arr = new Place[5];
            arr[0] = new Place("Уральские горы", 250000);
            arr[1] = new Region("Свердловская область", 194307, "Россия");
            arr[2] = new City("Пермь", 800, "Пермский край", 1027000);
            arr[3] = new Megapolis("Москва", 2561, "Московская область", 13150000, 12);
            arr[4] = new Address("Главный корпус", 500, "Пермь", "Ленина", 50);

            Console.WriteLine("=== С виртуальными методами ===");
            foreach (Place p in arr)
            {
                p.Show();
            }
        }
    }
}
