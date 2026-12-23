using System;

namespace Lab20_Part2
{
    class Place
    {
        protected string name;
        protected double area;

        public string Name { get { return name; } }
        public double Area { get { return area; } }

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

        public string Country { get { return country; } }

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

        public string RegionName { get { return regionName; } }
        public int Population { get { return population; } }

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
        protected string[] districts;

        public Megapolis(string name, double area, string regionName, int population, string[] districts)
            : base(name, area, regionName, population)
        {
            this.districts = districts;
        }

        public override void Show()
        {
            Console.WriteLine($"Мегаполис: {name}, область: {regionName}, население: {population} чел., округов: {districts.Length}, площадь: {area} км^2");
        }
    }

    class Address : Place
    {
        protected string cityName;
        protected string street;
        protected int house;

        public string CityName { get { return cityName; } }

        public Address(string name, double area, string cityName, string street, int house) : base(name, area)
        {
            this.cityName = cityName;
            this.street = street;
            this.house = house;
        }

        public override void Show()
        {
            Console.WriteLine($"Адрес: {name} ({cityName}, ул. {street}, д. {house}), площадь: {area} км^2");
        }
    }

    class Program
    {
        static void Query1(Place[] vector, string region)
        {
            bool found = false;
            foreach (Place p in vector)
            {
                City c = p as City;
                if (c != null && string.Equals(c.RegionName, region, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine($"- {c.Name} (население: {c.Population} чел.)");
                    found = true;
                }
            }
            if (!found)
                Console.WriteLine("Городов в указанной области не найдено.");
        }

        static long Query2(Place[] vector, string region)
        {
            long sum = 0;
            foreach (Place p in vector)
            {
                City c = p as City;
                if (c != null && string.Equals(c.RegionName, region, StringComparison.OrdinalIgnoreCase))
                {
                    sum += c.Population;
                }
            }
            return sum;
        }

        static int Query3(Place[] vector, int type)
        {
            int count = 0;
            foreach (Place p in vector)
            {
                if (type == 1 && p is Region) count++;
                if (type == 2 && p is City) count++;
                if (type == 3 && p is Megapolis) count++;
                if (type == 4 && p is Address) count++;
            }
            return count;
        }

        static void Query4(Place[] vector, string city)
        {
            bool found = false;
            foreach (Place p in vector)
            {
                Address a = p as Address;
                if (a != null && string.Equals(a.CityName, city, StringComparison.OrdinalIgnoreCase))
                {
                    a.Show();
                    found = true;
                }
            }
            if (!found)
                Console.WriteLine("Адресов в указанном городе не найдено.");
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            Place[] vector = new Place[9];
            vector[0] = new Region("Пермский край", 160236, "Россия");
            vector[1] = new Region("Московская область", 44329, "Россия");
            vector[2] = new City("Березники", 431.1, "Пермский край", 135533);
            vector[3] = new City("Соликамск", 166.6, "Пермский край", 87745);
            vector[4] = new City("Химки", 109.8, "Московская область", 256684);
            vector[5] = new Megapolis("Пермь", 799.7, "Пермский край", 1027153, new string[] { "Ленинский", "Дзержинский", "Свердловский", "Мотовилихинский" });
            vector[6] = new Megapolis("Москва", 2561.5, "Московская область", 13149803, new string[] { "ЦАО", "САО", "ЗАО", "ЮАО", "ВАО" });
            vector[7] = new Address("Главный корпус ПНИПУ", 0.05, "Пермь", "Комсомольский проспект", 29);
            vector[8] = new Address("Библиотека", 0.02, "Пермь", "Екатерининская", 75);

            Console.WriteLine("=== Список объектов ===");
            foreach (Place p in vector)
            {
                p.Show();
            }

            Console.WriteLine("\nВыберите запрос:");
            Console.WriteLine("1 - Названия всех городов заданной области");
            Console.WriteLine("2 - Суммарное количество жителей всех городов в области");
            Console.WriteLine("3 - Количество объектов указанного типа");
            Console.WriteLine("4 - Все адреса в заданном городе");

            if (!int.TryParse(Console.ReadLine(), out int choice))
            {
                Console.WriteLine("Некорректный ввод.");
                return;
            }

            switch (choice)
            {
                case 1:
                    Console.Write("Введите название области: ");
                    string region1 = Console.ReadLine();
                    Console.WriteLine($"Города в области \"{region1}\":");
                    Query1(vector, region1);
                    break;
                case 2:
                    Console.Write("Введите название области: ");
                    string region2 = Console.ReadLine();
                    Console.WriteLine($"Суммарное население городов в области \"{region2}\": {Query2(vector, region2)} чел.");
                    break;
                case 3:
                    Console.Write("Введите тип (1 - область, 2 - город, 3 - мегаполис, 4 - адрес): ");
                    if (int.TryParse(Console.ReadLine(), out int type))
                        Console.WriteLine($"Количество объектов: {Query3(vector, type)}");
                    break;
                case 4:
                    Console.Write("Введите название города: ");
                    string city = Console.ReadLine();
                    Console.WriteLine($"Адреса в городе \"{city}\":");
                    Query4(vector, city);
                    break;
                default:
                    Console.WriteLine("Нет такого запроса.");
                    break;
            }
        }
    }
}
