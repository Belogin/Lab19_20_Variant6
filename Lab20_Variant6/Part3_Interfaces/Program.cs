using System;
using System.Collections;

namespace Lab20_Part3
{
    class Gen
    {
        public static Random r = new Random();
    }

    interface IInit
    {
        void Init();
        void Show();
    }

    class Place : IInit, IComparable, ICloneable
    {
        protected string name;
        protected double area;

        public string Name { get { return name; } }
        public double Area { get { return area; } }

        public Place()
        {
            name = "";
            area = 0;
        }

        public Place(string name, double area)
        {
            this.name = name;
            this.area = area;
        }

        public virtual void Init()
        {
            name = "Место_" + Gen.r.Next(1, 100);
            area = Math.Round(Gen.r.Next(10, 5000) + Gen.r.NextDouble(), 2);
        }

        public virtual void Show()
        {
            Console.WriteLine($"Место: {name}, площадь: {area} км^2");
        }

        public int CompareTo(object obj)
        {
            Place temp = (Place)obj;
            if (this.area > temp.area) return 1;
            if (this.area < temp.area) return -1;
            return 0;
        }

        public virtual object Clone()
        {
            return new Place("Клон " + name, area);
        }

        public Place ShallowCopy()
        {
            return (Place)this.MemberwiseClone();
        }
    }

    class Region : Place
    {
        protected string country;
        static string[] regionNames = { "Свердловская область", "Московская область", "Пермский край", "Тюменская область" };
        static string[] countries = { "Россия", "Беларусь", "Казахстан" };

        public Region() : base()
        {
            country = "";
        }

        public Region(string name, double area, string country) : base(name, area)
        {
            this.country = country;
        }

        public override void Init()
        {
            name = regionNames[Gen.r.Next(regionNames.Length)];
            area = Gen.r.Next(20000, 200000);
            country = countries[Gen.r.Next(countries.Length)];
        }

        public override void Show()
        {
            Console.WriteLine($"Область: {name}, страна: {country}, площадь: {area} км^2");
        }

        public override object Clone()
        {
            return new Region("Клон " + name, area, country);
        }
    }

    class City : Place
    {
        protected string regionName;
        protected int population;
        static string[] cityNames = { "Пермь", "Казань", "Самара", "Тула", "Томск", "Омск" };
        static string[] regions = { "Пермский край", "Татарстан", "Самарская область", "Томская область" };

        public City() : base()
        {
            regionName = "";
            population = 0;
        }

        public City(string name, double area, string regionName, int population) : base(name, area)
        {
            this.regionName = regionName;
            this.population = population;
        }

        public override void Init()
        {
            name = cityNames[Gen.r.Next(cityNames.Length)];
            area = Gen.r.Next(100, 1200);
            regionName = regions[Gen.r.Next(regions.Length)];
            population = Gen.r.Next(100000, 950000);
        }

        public override void Show()
        {
            Console.WriteLine($"Город: {name}, область: {regionName}, население: {population} чел., площадь: {area} км^2");
        }

        public override object Clone()
        {
            return new City("Клон " + name, area, regionName, population);
        }
    }

    class Megapolis : City
    {
        protected string[] districts;
        static string[] megaNames = { "Москва", "Санкт-Петербург", "Новосибирск", "Екатеринбург" };
        static string[] sampleDistricts = { "Центральный", "Северный", "Южный", "Западный", "Восточный", "Кировский" };

        public Megapolis() : base()
        {
            districts = Array.Empty<string>();
        }

        public Megapolis(string name, double area, string regionName, int population, string[] districts)
            : base(name, area, regionName, population)
        {
            this.districts = districts;
        }

        public void ChangeDistrict(int index, string newName)
        {
            if (index >= 0 && index < districts.Length)
                districts[index] = newName;
        }

        public override void Init()
        {
            base.Init();
            name = megaNames[Gen.r.Next(megaNames.Length)];
            area = Gen.r.Next(1000, 3000);
            population = Gen.r.Next(1500000, 13000000);
            int count = Gen.r.Next(2, 5);
            districts = new string[count];
            for (int i = 0; i < count; i++)
                districts[i] = sampleDistricts[Gen.r.Next(sampleDistricts.Length)];
        }

        public override void Show()
        {
            Console.WriteLine($"Мегаполис: {name}, население: {population} чел., площадь: {area} км^2, округов: [{string.Join(", ", districts)}]");
        }

        public override object Clone()
        {
            return new Megapolis("Клон " + name, area, regionName, population, (string[])districts.Clone());
        }
    }

    class Address : Place
    {
        protected string cityName;
        protected string street;
        protected int house;
        static string[] streets = { "Ленина", "Мира", "Пушкина", "Гагарина", "Советская" };
        static string[] cities = { "Пермь", "Москва", "Казань", "Екатеринбург" };

        public Address() : base()
        {
            cityName = "";
            street = "";
            house = 0;
        }

        public Address(string name, double area, string cityName, string street, int house) : base(name, area)
        {
            this.cityName = cityName;
            this.street = street;
            this.house = house;
        }

        public override void Init()
        {
            name = "Здание_" + Gen.r.Next(1, 50);
            area = Math.Round(Gen.r.NextDouble() * 2 + 0.01, 2);
            cityName = cities[Gen.r.Next(cities.Length)];
            street = streets[Gen.r.Next(streets.Length)];
            house = Gen.r.Next(1, 150);
        }

        public override void Show()
        {
            Console.WriteLine($"Адрес: {name} ({cityName}, ул. {street}, д. {house}), площадь: {area} км^2");
        }

        public override object Clone()
        {
            return new Address("Клон " + name, area, cityName, street, house);
        }
    }

    class Tourist : IInit
    {
        string fio;
        int visitedCities;
        static string[] fios = { "Иванов И.И.", "Петров П.П.", "Сидорова А.В.", "Кузнецов Д.С." };

        public void Init()
        {
            fio = fios[Gen.r.Next(fios.Length)];
            visitedCities = Gen.r.Next(1, 40);
        }

        public void Show()
        {
            Console.WriteLine($"Турист: {fio}, посещено городов: {visitedCities}");
        }
    }

    public class SortByName : IComparer
    {
        int IComparer.Compare(object ob1, object ob2)
        {
            Place p1 = (Place)ob1;
            Place p2 = (Place)ob2;
            return string.Compare(p1.Name, p2.Name, StringComparison.OrdinalIgnoreCase);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("=== Массив IInit (иерархия + несвязанный класс Tourist) ===");
            IInit[] arr = new IInit[5];
            arr[0] = new Region();
            arr[1] = new City();
            arr[2] = new Megapolis();
            arr[3] = new Address();
            arr[4] = new Tourist();
            foreach (IInit x in arr)
            {
                x.Init();
                x.Show();
            }

            Console.WriteLine("\n=== Массив иерархии Place ===");
            Place[] vector = new Place[6];
            vector[0] = new Region();
            vector[1] = new City();
            vector[2] = new City();
            vector[3] = new Megapolis();
            vector[4] = new Megapolis();
            vector[5] = new Address();
            foreach (Place p in vector)
            {
                p.Init();
                p.Show();
            }

            Console.WriteLine("\n=== Сортировка по площади (IComparable) ===");
            Array.Sort(vector);
            foreach (Place p in vector)
            {
                p.Show();
            }

            Console.WriteLine("\n=== Сортировка по названию (IComparer) ===");
            Array.Sort(vector, new SortByName());
            foreach (Place p in vector)
            {
                p.Show();
            }

            Console.Write("\nВведите название для бинарного поиска: ");
            string searchName = Console.ReadLine();
            int index = Array.BinarySearch(vector, new Place(searchName, 0), new SortByName());
            if (index >= 0)
            {
                Console.Write("Найден: ");
                vector[index].Show();
            }
            else
            {
                Console.WriteLine("Элемент не найден.");
            }

            Console.WriteLine("\n=== Клонирование и поверхностное копирование ===");
            Megapolis m = new Megapolis("Москва", 2561.5, "Московская область", 13149803, new string[] { "ЦАО", "САО", "ЗАО" });
            Megapolis shallow = (Megapolis)m.ShallowCopy();
            Megapolis clone = (Megapolis)m.Clone();

            Console.WriteLine("До изменения:");
            m.Show();
            shallow.Show();
            clone.Show();

            m.ChangeDistrict(0, "ИЗМЕНЕННЫЙ_ОКРУГ");
            Console.WriteLine("\nПосле изменения первого округа оригинала:");
            m.Show();
            shallow.Show();
            clone.Show();
        }
    }
}
