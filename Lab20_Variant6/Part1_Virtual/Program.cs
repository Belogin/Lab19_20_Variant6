using System;

namespace Lab20_Part1_Virtual
{
    class Place
    {
        protected string name;
        protected double area;

        public Place(string name, double area)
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

        public Region(string name, double area, string country) : base(name, area)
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

        public City(string name, double area, string regionName, int population) : base(name, area)
        {
            this.regionName = regionName;
            this.population = population;
        }

        public override void Show()
        {
            Console.WriteLine($"Город: {name}, область: {regionName}, население: {population} чел., площадь: {area} км^2");
        }
    }

    class Megapolis : City
    {
        protected int districtsCount;

        public Megapolis(string name, double area, string regionName, int population, int districtsCount)
            : base(name, area, regionName, population)
        {
            this.districtsCount = districtsCount;
        }

        public override void Show()
        {
            Console.WriteLine($"Мегаполис: {name}, область: {regionName}, население: {population} чел., округов: {districtsCount}, площадь: {area} км^2");
        }
    }

    class Address : Place
    {
        protected string cityName;
        protected string street;
        protected int house;

        public Address(string name, double area, string cityName, string street, int house) : base(name, area)
        {
            this.cityName = cityName;
            this.street = street;
            this.house = house;
        }

        public override void Show()
        {
            Console.WriteLine($"Адрес: {name} ({cityName}, ул. {street}, д. {house}), площадь участка: {area} км^2");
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
            arr[2] = new City("Пермь", 799.68, "Пермский край", 1027153);
            arr[3] = new Megapolis("Москва", 2561.5, "Московская область", 13149803, 12);
            arr[4] = new Address("Главный корпус", 0.05, "Пермь", "Ленина", 50);

            Console.WriteLine("=== С виртуальными методами ===");
            foreach (Place p in arr)
            {
                p.Show();
            }
        }
    }
}
