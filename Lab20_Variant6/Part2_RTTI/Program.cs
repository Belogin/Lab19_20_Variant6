using System;

namespace Lab20_Part2
{
    class Place
    {
        protected string name;
        protected int area;

        public string Name { get { return name; } }
        public int Area { get { return area; } }

        public Place(string n, int a)
        {
            name = n;
            area = a;
        }

        public virtual void Show()
        {
            Console.WriteLine("Место: " + name + ", площадь: " + area);
        }
    }

    class Region : Place
    {
        protected string country;

        public Region(string n, int a, string c) : base(n, a)
        {
            country = c;
        }

        public override void Show()
        {
            Console.WriteLine("Область: " + name + ", страна: " + country + ", площадь: " + area);
        }
    }

    class City : Place
    {
        protected string regionName;
        protected int population;

        public string RegionName { get { return regionName; } }
        public int Population { get { return population; } }

        public City(string n, int a, string reg, int pop) : base(n, a)
        {
            regionName = reg;
            population = pop;
        }

        public override void Show()
        {
            Console.WriteLine("Город: " + name + ", область: " + regionName + ", население: " + population + ", площадь: " + area);
        }
    }

    class Megapolis : City
    {
        protected int districtsCount;

        public Megapolis(string n, int a, string reg, int pop, int d) : base(n, a, reg, pop)
        {
            districtsCount = d;
        }

        public override void Show()
        {
            Console.WriteLine("Мегаполис: " + name + ", область: " + regionName + ", население: " + population + ", округов: " + districtsCount);
        }
    }

    class Address : Place
    {
        protected string cityName;
        protected string street;
        protected int house;

        public Address(string n, int a, string city, string st, int h) : base(n, a)
        {
            cityName = city;
            street = st;
            house = h;
        }

        public override void Show()
        {
            Console.WriteLine("Адрес: " + name + " (" + cityName + ", ул. " + street + ", д. " + house + ")");
        }
    }

    class Program
    {
        static void Query1(Place[] vector, string region)
        {
            City c;
            foreach (Place p in vector)
            {
                c = p as City;
                if (c != null && c.RegionName == region)
                {
                    Console.WriteLine("- " + c.Name);
                }
            }
        }

        static int Query2(Place[] vector, string region)
        {
            int sum = 0;
            City c;
            foreach (Place p in vector)
            {
                c = p as City;
                if (c != null && c.RegionName == region)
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

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            Place[] vector = new Place[8];
            vector[0] = new Region("Пермский край", 160236, "Россия");
            vector[1] = new Region("Московская область", 44329, "Россия");
            vector[2] = new City("Березники", 431, "Пермский край", 135000);
            vector[3] = new City("Соликамск", 167, "Пермский край", 88000);
            vector[4] = new City("Химки", 110, "Московская область", 257000);
            vector[5] = new Megapolis("Пермь", 800, "Пермский край", 1027000, 7);
            vector[6] = new Megapolis("Москва", 2561, "Московская область", 13150000, 12);
            vector[7] = new Address("Главный корпус", 500, "Пермь", "Ленина", 50);

            foreach (Place p in vector)
                p.Show();

            Console.WriteLine("\nВыберите запрос:");
            Console.WriteLine("1 - Названия всех городов заданной области");
            Console.WriteLine("2 - Суммарное количество жителей всех городов в области");
            Console.WriteLine("3 - Количество объектов указанного типа");
            int choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    Console.WriteLine("Введите название области:");
                    string reg1 = Console.ReadLine();
                    Console.WriteLine("Города в области " + reg1 + ":");
                    Query1(vector, reg1);
                    break;
                case 2:
                    Console.WriteLine("Введите название области:");
                    string reg2 = Console.ReadLine();
                    Console.WriteLine("Суммарное население: " + Query2(vector, reg2));
                    break;
                case 3:
                    Console.WriteLine("Введите тип (1 - область, 2 - город, 3 - мегаполис, 4 - адрес):");
                    int type = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("Количество: " + Query3(vector, type));
                    break;
                default:
                    Console.WriteLine("Нет такого запроса");
                    break;
            }
        }
    }
}
