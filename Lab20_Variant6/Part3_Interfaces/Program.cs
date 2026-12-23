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
        protected int area;

        public string Name { get { return name; } }
        public int Area { get { return area; } }

        public Place()
        {
            name = "";
            area = 0;
        }

        public Place(string n, int a)
        {
            name = n;
            area = a;
        }

        public virtual void Init()
        {
            name = "Место " + Gen.r.Next(1, 100);
            area = Gen.r.Next(100, 5000);
        }

        public virtual void Show()
        {
            Console.WriteLine("Место: " + name + ", площадь: " + area);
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
        static string[] regionNames = { "Свердловская", "Московская", "Пермский край", "Тюменская" };

        public Region() : base()
        {
            country = "";
        }

        public Region(string n, int a, string c) : base(n, a)
        {
            country = c;
        }

        public override void Init()
        {
            base.Init();
            name = regionNames[Gen.r.Next(regionNames.Length)];
            area = Gen.r.Next(20000, 200000);
            country = "Россия";
        }

        public override void Show()
        {
            Console.WriteLine("Область: " + name + ", страна: " + country + ", площадь: " + area);
        }

        public override object Clone()
        {
            return new Region("Клон " + name, area, country);
        }
    }

    class City : Place
    {
        protected int population;
        static string[] cityNames = { "Пермь", "Казань", "Самара", "Тула", "Томск" };

        public City() : base()
        {
            population = 0;
        }

        public City(string n, int a, int pop) : base(n, a)
        {
            population = pop;
        }

        public override void Init()
        {
            base.Init();
            name = cityNames[Gen.r.Next(cityNames.Length)];
            area = Gen.r.Next(100, 1200);
            population = Gen.r.Next(100000, 950000);
        }

        public override void Show()
        {
            Console.WriteLine("Город: " + name + ", площадь: " + area + ", население: " + population);
        }

        public override object Clone()
        {
            return new City("Клон " + name, area, population);
        }
    }

    class Megapolis : City
    {
        protected string[] districts;
        static string[] megaNames = { "Москва", "Санкт-Петербург", "Новосибирск", "Екатеринбург" };
        static string[] sampleDistricts = { "ЦАО", "САО", "ЮАО", "ЗАО", "ВАО" };

        public Megapolis() : base()
        {
            districts = new string[0];
        }

        public Megapolis(string n, int a, int pop, string[] d) : base(n, a, pop)
        {
            districts = d;
        }

        public void ChangeDistrict(int i, string value)
        {
            districts[i] = value;
        }

        public override void Init()
        {
            base.Init();
            name = megaNames[Gen.r.Next(megaNames.Length)];
            area = Gen.r.Next(1000, 3000);
            population = Gen.r.Next(1500000, 13000000);
            districts = new string[3];
            for (int i = 0; i < districts.Length; i++)
                districts[i] = sampleDistricts[Gen.r.Next(sampleDistricts.Length)];
        }

        public override void Show()
        {
            Console.Write("Мегаполис: " + name + ", площадь: " + area + ", население: " + population + ", округа:");
            foreach (string s in districts)
                Console.Write(" " + s);
            Console.WriteLine();
        }

        public override object Clone()
        {
            return new Megapolis("Клон " + name, area, population, (string[])districts.Clone());
        }
    }

    class Address : Place
    {
        protected string street;
        protected int house;
        static string[] streets = { "Ленина", "Мира", "Пушкина", "Гагарина" };

        public Address() : base()
        {
            street = "";
            house = 0;
        }

        public Address(string n, int a, string st, int h) : base(n, a)
        {
            street = st;
            house = h;
        }

        public override void Init()
        {
            name = "Дом " + Gen.r.Next(1, 50);
            area = Gen.r.Next(50, 500);
            street = streets[Gen.r.Next(streets.Length)];
            house = Gen.r.Next(1, 100);
        }

        public override void Show()
        {
            Console.WriteLine("Адрес: " + name + ", ул. " + street + ", д. " + house + ", площадь: " + area);
        }

        public override object Clone()
        {
            return new Address("Клон " + name, area, street, house);
        }
    }

    class Tourist : IInit
    {
        string fio;
        int visitedCities;
        static string[] fios = { "Иванов", "Петров", "Сидоров", "Кузнецов" };

        public void Init()
        {
            fio = fios[Gen.r.Next(fios.Length)];
            visitedCities = Gen.r.Next(1, 30);
        }

        public void Show()
        {
            Console.WriteLine("Турист: " + fio + ", посещено городов: " + visitedCities);
        }
    }

    public class SortByName : IComparer
    {
        int IComparer.Compare(object ob1, object ob2)
        {
            Place p1 = (Place)ob1;
            Place p2 = (Place)ob2;
            return String.Compare(p1.Name, p2.Name);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("=== Массив IInit ===");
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

            Console.WriteLine();
            Console.WriteLine("=== Массив иерархии ===");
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

            Console.WriteLine();
            Console.WriteLine("=== Сортировка по площади (IComparable) ===");
            Array.Sort(vector);
            foreach (Place p in vector)
                p.Show();

            Console.WriteLine();
            Console.WriteLine("=== Сортировка по названию (IComparer) ===");
            Array.Sort(vector, new SortByName());
            foreach (Place p in vector)
                p.Show();

            Console.WriteLine("Введите название для поиска:");
            string s = Console.ReadLine();
            int index = Array.BinarySearch(vector, new Place(s, 0), new SortByName());
            if (index >= 0)
            {
                Console.Write("Найден: ");
                vector[index].Show();
            }
            else
                Console.WriteLine("Не найден");

            Console.WriteLine();
            Console.WriteLine("=== Клонирование и поверхностное копирование ===");
            Megapolis m = new Megapolis("Москва", 2561, 13150000, new string[] { "ЦАО", "САО", "ЗАО" });
            Megapolis shallow = (Megapolis)m.ShallowCopy();
            Megapolis clone = (Megapolis)m.Clone();

            Console.WriteLine("До изменения:");
            m.Show();
            shallow.Show();
            clone.Show();

            m.ChangeDistrict(0, "ЮАО");
            Console.WriteLine("После изменения 1-го округа оригинала:");
            m.Show();
            shallow.Show();
            clone.Show();
        }
    }
}
